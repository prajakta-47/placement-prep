using System;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Personalized Learning Recommender - creates adaptive 30-day study plans.
    /// </summary>
    public static class LearningRecommender
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Generates a personalized 30-day learning plan based on skill gaps, upcoming drives, and peer benchmarks.
        /// </summary>
        public static LearningPlan GeneratePlan(SkillGapAnalysis skillGapAnalysis, StudentProfile candidate, List<PlacementDriveInfo> upcomingDrives)
        {
            var plan = new LearningPlan
            {
                CandidateName = candidate.FullName,
                TargetRole = skillGapAnalysis.TargetRole,
                StartDate = DateTime.UtcNow.Date,
                EndDate = DateTime.UtcNow.Date.AddDays(30),
                GeneratedAt = DateTime.UtcNow,
                Days = new List<LearningDay>()
            };

            // Prioritize gaps
            var criticalGaps = skillGapAnalysis.SkillGaps
                .Where(g => g.Priority == "Critical")
                .OrderByDescending(g => g.Gap)
                .ToList();

            var highGaps = skillGapAnalysis.SkillGaps
                .Where(g => g.Priority == "High")
                .OrderByDescending(g => g.Gap)
                .ToList();

            var preferredGaps = skillGapAnalysis.SkillGaps
                .Where(g => g.Priority == "Medium")
                .OrderByDescending(g => g.Gap)
                .ToList();

            // Get drive-relevant skills
            var driveSkills = GetDriveRelevantSkills(upcomingDrives);

            // Allocate days (30 days total)
            int day = 1;
            var remainingCritical = new List<SkillGap>(criticalGaps);
            var remainingHigh = new List<SkillGap>(highGaps);
            var remainingPreferred = new List<SkillGap>(preferredGaps);

            while (day <= 30)
            {
                var learningDay = new LearningDay
                {
                    DayNumber = day,
                    Date = plan.StartDate.AddDays(day - 1),
                    Activities = new List<LearningActivity>(),
                    FocusAreas = new List<string>(),
                    EstimatedHours = 0
                };

                // Weekend: lighter load, review/mock
                bool isWeekend = learningDay.Date.DayOfWeek == DayOfWeek.Saturday || learningDay.Date.DayOfWeek == DayOfWeek.Sunday;

                if (isWeekend)
                {
                    // Weekend activities
                    learningDay.Activities.Add(new LearningActivity
                    {
                        Type = "Mock Assessment",
                        Title = "Weekly Mock Test",
                        Description = "Take a timed mock test covering this week's focus areas",
                        DurationMinutes = 90,
                        Resources = new List<string> { "PlacementPrep Mock Tests", "Previous company papers" },
                        IsMandatory = true
                    });

                    learningDay.Activities.Add(new LearningActivity
                    {
                        Type = "Review",
                        Title = "Weekly Review & Retrospective",
                        Description = "Review mistakes from mock test, update notes, plan next week",
                        DurationMinutes = 60,
                        Resources = new List<string> { "Personal notes", "Error log" },
                        IsMandatory = true
                    });

                    learningDay.Activities.Add(new LearningActivity
                    {
                        Type = "Project",
                        Title = "Portfolio Project Work",
                        Description = "Spend time on portfolio project demonstrating target role skills",
                        DurationMinutes = 120,
                        Resources = new List<string> { "GitHub", "Project template" },
                        IsMandatory = false
                    });

                    learningDay.FocusAreas.Add("Review");
                    learningDay.FocusAreas.Add("Practice");
                    learningDay.EstimatedHours = 4.5;
                }
                else
                {
                    // Weekday: structured learning
                    var activities = new List<LearningActivity>();
                    double totalHours = 0;

                    // Morning: Core skill gap (1.5-2 hrs)
                    var primaryGap = GetNextGap(remainingCritical, remainingHigh, remainingPreferred, driveSkills);
                    if (primaryGap != null)
                    {
                        var (activity, hours) = CreateSkillActivity(primaryGap, "Morning Deep Work");
                        activities.Add(activity);
                        totalHours += hours;
                    }

                    // Midday: Practice/Application (1 hr)
                    activities.Add(new LearningActivity
                    {
                        Type = "Practice",
                        Title = "Applied Practice Problems",
                        Description = $"Solve 3-5 problems related to {primaryGap?.SkillName ?? "core concepts"}",
                        DurationMinutes = 60,
                        Resources = new List<string> { "LeetCode", "HackerRank", "PlacementPrep Question Bank" },
                        IsMandatory = true
                    });
                    totalHours += 1.0;

                    // Evening: Light review or drive prep (0.5-1 hr)
                    if (upcomingDrives.Any(d => d.DaysUntilDrive <= 14))
                    {
                        var nextDrive = upcomingDrives.OrderBy(d => d.DaysUntilDrive).First();
                        activities.Add(new LearningActivity
                        {
                            Type = "Drive Prep",
                            Title = $"Prep for {nextDrive.CompanyName} - {nextDrive.Role}",
                            Description = $"Review {nextDrive.CompanyName} specific topics, past papers, and company values",
                            DurationMinutes = 45,
                            Resources = new List<string> { "Company website", "Glassdoor interviews", "PlacementPrep Drive Details" },
                            IsMandatory = true
                        });
                        totalHours += 0.75;
                    }
                    else
                    {
                        activities.Add(new LearningActivity
                        {
                            Type = "Review",
                            Title = "Daily Review & Flashcards",
                            Description = "Review key concepts, update flashcards, note questions for tomorrow",
                            DurationMinutes = 30,
                            Resources = new List<string> { "Anki/Quizlet", "Personal notes" },
                            IsMandatory = true
                        });
                        totalHours += 0.5;
                    }

                    learningDay.Activities = activities;
                    learningDay.FocusAreas = activities.Select(a => a.Type).Distinct().ToList();
                    learningDay.EstimatedHours = Math.Round(totalHours, 1);
                }

                plan.Days.Add(learningDay);
                day++;
            }

            // Generate milestones
            plan.Milestones = GenerateMilestones(plan);
            plan.WeeklyGoals = GenerateWeeklyGoals(plan, criticalGaps, highGaps);
            plan.ResourceRecommendations = GenerateResources(skillGapAnalysis, candidate);

            return plan;
        }

        private static SkillGap GetNextGap(List<SkillGap> critical, List<SkillGap> high, List<SkillGap> preferred, List<string> driveSkills)
        {
            // Prioritize: critical gaps that are also drive-relevant > critical > high > preferred
            var candidate = critical.FirstOrDefault(g => driveSkills.Contains(g.SkillName, StringComparer.OrdinalIgnoreCase));
            if (candidate != null)
            {
                critical.Remove(candidate);
                return candidate;
            }

            if (critical.Count > 0)
            {
                candidate = critical[0];
                critical.RemoveAt(0);
                return candidate;
            }

            candidate = high.FirstOrDefault(g => driveSkills.Contains(g.SkillName, StringComparer.OrdinalIgnoreCase));
            if (candidate != null)
            {
                high.Remove(candidate);
                return candidate;
            }

            if (high.Count > 0)
            {
                candidate = high[0];
                high.RemoveAt(0);
                return candidate;
            }

            if (preferred.Count > 0)
            {
                candidate = preferred[0];
                preferred.RemoveAt(0);
                return candidate;
            }

            return null;
        }

        private static (LearningActivity Activity, double Hours) CreateSkillActivity(SkillGap gap, string timeSlot)
        {
            var resources = GetResourcesForSkill(gap.SkillName);

            return (new LearningActivity
            {
                Type = "Skill Building",
                Title = $"{timeSlot}: {gap.SkillName}",
                Description = $"Target: Reach level {gap.RequiredLevel}/5. Current: {gap.CurrentLevel}/5. Gap: {gap.Gap} levels.",
                DurationMinutes = 120,
                Resources = resources,
                IsMandatory = true
            }, 2.0);
        }

        private static List<string> GetDriveRelevantSkills(List<PlacementDriveInfo> drives)
        {
            var skills = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var drive in drives)
            {
                if (drive.DaysUntilDrive <= 30)
                {
                    // Extract skills from drive requirements
                    if (!string.IsNullOrEmpty(drive.EligibleDepartments))
                    {
                        // Would map departments to skills in production
                    }
                }
            }

            return skills.ToList();
        }

        private static List<string> GetResourcesForSkill(string skillName)
        {
            var resourceMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Data Structures & Algorithms"] = new List<string> 
                { 
                    "LeetCode (Blind 75, Grind 169)", 
                    "NeetCode.io Roadmap", 
                    "CP-Algorithms.com", 
                    "MIT 6.006 (YouTube)" 
                },
                ["System Design & Architecture"] = new List<string> 
                { 
                    "Designing Data-Intensive Applications (DDIA)", 
                    "System Design Primer (GitHub)", 
                    "Alex Xu's System Design Interview", 
                    "High Scalability Blog" 
                },
                ["Database Design (SQL)"] = new List<string> 
                { 
                    "Use The Index, Luke!", 
                    "SQL Performance Explained", 
                    "PostgreSQL Documentation", 
                    "LeetCode Database Problems" 
                },
                ["Microservices Architecture"] = new List<string> 
                { 
                    "Building Microservices (Sam Newman)", 
                    "Microservices Patterns (Chris Richardson)", 
                    "CNCF Landscape", 
                    "Martin Fowler Articles" 
                },
                ["Cloud Platforms (AWS/Azure/GCP)"] = new List<string> 
                { 
                    "AWS Well-Architected Framework", 
                    "A Cloud Guru / Linux Academy", 
                    "Cloud Provider Free Tier Labs", 
                    "Certification Study Guides" 
                },
                ["Containerization (Docker/K8s)"] = new List<string> 
                { 
                    "Kubernetes the Hard Way", 
                    "Kubernetes Documentation", 
                    "CKA Exam Curriculum", 
                    "Helm Charts Tutorial" 
                },
                ["CI/CD Pipelines"] = new List<string> 
                { 
                    "GitLab CI/CD Docs", 
                    "GitHub Actions Workflow Syntax", 
                    "Jenkins Pipeline Tutorial", 
                    "ArgoCD/GitOps Guide" 
                },
                ["React/Vue/Angular"] = new List<string> 
                { 
                    "Official Framework Documentation", 
                    "Epic React / Vue Mastery", 
                    "Kent C. Dodds Blog", 
                    "Component Design Patterns" 
                },
                ["Testing & Debugging"] = new List<string> 
                { 
                    "Testing Library Docs", 
                    "Cypress/Playwright Best Practices", 
                    "Kent C. Dodds Testing Course", 
                    "Mutation Testing Intro" 
                },
                ["Python/R"] = new List<string> 
                { 
                    "Python Data Science Handbook", 
                    "R for Data Science (Hadley Wickham)", 
                    "Kaggle Learn", 
                    "Fast.ai Course" 
                },
                ["Statistics & Probability"] = new List<string> 
                { 
                    "Statistical Thinking for Data Science", 
                    "Khan Academy Statistics", 
                    "StatQuest YouTube Channel", 
                    "An Introduction to Statistical Learning" 
                },
                ["Machine Learning Algorithms"] = new List<string> 
                { 
                    "Hands-On ML with Scikit-Learn & TensorFlow", 
                    "CS229 Stanford (Andrew Ng)", 
                    "Fast.ai Course", 
                    "Papers With Code" 
                },
                ["MLOps (MLflow/Kubeflow)"] = new List<string> 
                { 
                    "MLflow Documentation", 
                    "Kubeflow Pipelines Tutorial", 
                    "MLOps Engineering at Scale", 
                    "MLOps Community Resources" 
                }
            };

            return resourceMap.TryGetValue(skillName, out var resources) ? resources : new List<string> { "Google Search", "Official Documentation", "YouTube Tutorials" };
        }

        private static List<Milestone> GenerateMilestones(LearningPlan plan)
        {
            return new List<Milestone>
            {
                new Milestone
                {
                    Day = 7,
                    Title = "Week 1 Complete",
                    Description = "Completed first week of structured learning. Review progress on critical gaps.",
                    Criteria = "Completed 5 weekdays + 1 weekend mock test"
                },
                new Milestone
                {
                    Day = 14,
                    Title = "Week 2 Complete - Midpoint Review",
                    Description = "Halfway through plan. Assess progress and adjust remaining days.",
                    Criteria = "Completed 2 mock tests, measurable progress on top 3 gaps"
                },
                new Milestone
                {
                    Day = 21,
                    Title = "Week 3 Complete",
                    Description = "Three weeks in. Should see measurable improvement in primary focus areas.",
                    Criteria = "At least 2 critical gaps reduced by 1+ level"
                },
                new Milestone
                {
                    Day = 30,
                    Title = "Plan Complete - Final Assessment",
                    Description = "30-day plan complete. Take final assessment and plan next steps.",
                    Criteria = "Final mock test, updated skill profile, next 30-day plan drafted"
                }
            };
        }

        private static List<WeeklyGoal> GenerateWeeklyGoals(LearningPlan plan, List<SkillGap> critical, List<SkillGap> high)
        {
            return new List<WeeklyGoal>
            {
                new WeeklyGoal
                {
                    Week = 1,
                    Theme = "Foundation & Critical Gaps",
                    Goals = critical.Take(3).Select(g => $"Reduce gap in {g.SkillName} by 1 level").ToList(),
                    SuccessMetrics = new List<string> { "Complete 5 weekdays + weekend mock", "Log 15+ hours study time" }
                },
                new WeeklyGoal
                {
                    Week = 2,
                    Theme = "Core Competency Building",
                    Goals = critical.Skip(3).Take(3).Concat(high.Take(2)).Select(g => $"Progress on {g.SkillName}").ToList(),
                    SuccessMetrics = new List<string> { "Second mock test score improvement", "Portfolio project milestone" }
                },
                new WeeklyGoal
                {
                    Week = 3,
                    Theme = "Advanced Topics & Drive Prep",
                    Goals = high.Skip(2).Take(3).Select(g => $"Strengthen {g.SkillName}").ToList(),
                    SuccessMetrics = new List<string> { "Drive-specific prep complete", "Mock interview practice" }
                },
                new WeeklyGoal
                {
                    Week = 4,
                    Theme = "Polish & Final Assessment",
                    Goals = new List<string> { "Final mock test", "Update resume/portfolio", "Plan next 30 days" },
                    SuccessMetrics = new List<string> { "Final mock test > 80%", "All critical gaps addressed" }
                }
            };
        }

        private static List<ResourceRecommendation> GenerateResources(SkillGapAnalysis analysis, StudentProfile candidate)
        {
            var resources = new List<ResourceRecommendation>();

            // Critical gap resources
            foreach (var gap in analysis.SkillGaps.Where(g => g.Priority == "Critical").Take(3))
            {
                resources.Add(new ResourceRecommendation
                {
                    Skill = gap.SkillName,
                    Type = "Course",
                    Title = $"{gap.SkillName} - Structured Learning Path",
                    Url = GetCourseUrl(gap.SkillName),
                    EstimatedHours = 15,
                    Priority = "Critical"
                });
            }

            // Practice platforms
            resources.Add(new ResourceRecommendation
            {
                Skill = "General Practice",
                Type = "Platform",
                Title = "LeetCode / Codeforces / HackerRank",
                Url = "https://leetcode.com",
                EstimatedHours = 0,
                Priority = "Daily"
            });

            resources.Add(new ResourceRecommendation
            {
                Skill = "System Design",
                Type = "Book/Guide",
                Title = "Designing Data-Intensive Applications (DDIA)",
                Url = "https://dataintensiveapplications.com",
                EstimatedHours = 20,
                Priority = "High"
            });

            return resources;
        }

        private static string GetCourseUrl(string skill)
        {
            var urls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Data Structures & Algorithms"] = "https://neetcode.io/roadmap",
                ["System Design & Architecture"] = "https://github.com/donnemartin/system-design-primer",
                ["Database Design (SQL)"] = "https://use-the-index-luke.com",
                ["Microservices Architecture"] = "https://microservices.io/patterns",
                ["Cloud Platforms (AWS/Azure/GCP)"] = "https://aws.amazon.com/training/",
                ["Containerization (Docker/K8s)"] = "https://kubernetes.io/docs/tutorials/kubernetes-basics/",
                ["CI/CD Pipelines"] = "https://docs.gitlab.com/ee/ci/",
                ["React/Vue/Angular"] = "https://react.dev/learn",
                ["Testing & Debugging"] = "https://testing-library.com/docs/",
                ["Python/R"] = "https://www.fast.ai/",
                ["Statistics & Probability"] = "https://www.khanacademy.org/math/statistics-probability",
                ["Machine Learning Algorithms"] = "https://www.coursera.org/learn/machine-learning",
                ["MLOps (MLflow/Kubeflow)"] = "https://mlflow.org/docs/latest/tutorials.html"
            };

            return urls.TryGetValue(skill, out var url) ? url : "https://www.google.com/search?q=" + Uri.EscapeDataString(skill + " course");
        }
    }

    // DTOs
    public class LearningPlan
    {
        public string CandidateName { get; set; }
        public string TargetRole { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime GeneratedAt { get; set; }
        public List<LearningDay> Days { get; set; } = new List<LearningDay>();
        public List<Milestone> Milestones { get; set; } = new List<Milestone>();
        public List<WeeklyGoal> WeeklyGoals { get; set; } = new List<WeeklyGoal>();
        public List<ResourceRecommendation> ResourceRecommendations { get; set; } = new List<ResourceRecommendation>();
    }

    public class LearningDay
    {
        public int DayNumber { get; set; }
        public DateTime Date { get; set; }
        public List<LearningActivity> Activities { get; set; } = new List<LearningActivity>();
        public List<string> FocusAreas { get; set; } = new List<string>();
        public double EstimatedHours { get; set; }
    }

    public class LearningActivity
    {
        public string Type { get; set; } // Skill Building, Practice, Review, Mock Assessment, Drive Prep, Project
        public string Title { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public List<string> Resources { get; set; } = new List<string>();
        public bool IsMandatory { get; set; }
    }

    public class Milestone
    {
        public int Day { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Criteria { get; set; }
    }

    public class WeeklyGoal
    {
        public int Week { get; set; }
        public string Theme { get; set; }
        public List<string> Goals { get; set; } = new List<string>();
        public List<string> SuccessMetrics { get; set; } = new List<string>();
    }

    public class ResourceRecommendation
    {
        public string Skill { get; set; }
        public string Type { get; set; } // Course, Book, Platform, Book/Guide
        public string Title { get; set; }
        public string Url { get; set; }
        public int EstimatedHours { get; set; }
        public string Priority { get; set; } // Critical, High, Daily
    }

    public class PlacementDriveInfo
    {
        public string CompanyName { get; set; }
        public string Role { get; set; }
        public int DaysUntilDrive { get; set; }
        public string EligibleDepartments { get; set; }
        public double MinCgpa { get; set; }
    }
}