using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using Helpers = PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Learning Recommender API Controller
    /// GET /api/ai/recommendations/{studentId}
    /// </summary>
    [RoutePrefix("api/ai/recommendations")]
    public class LearningRecommenderController : ApiController
    {
        /// <summary>
        /// Gets personalized learning recommendations for a student
        /// </summary>
        [HttpGet]
        [Route("{studentId}")]
        public IHttpActionResult GetRecommendations(string studentId, string targetRole = "Software Engineer")
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return BadRequest("Student ID is required.");
            }

            try
            {
                // In production, fetch candidate from database
                var candidate = GetMockCandidate(studentId);

                // Get skill gap analysis
                var skillGapAnalysis = Helpers.SkillGapAnalyzer.Analyze(targetRole, candidate);

                // Get upcoming drives
                var upcomingDrives = GetUpcomingDrives();

                // Generate learning plan
                var plan = Helpers.LearningRecommender.GeneratePlan(skillGapAnalysis, candidate, GetUpcomingDrives());

                // Get adaptive recommendations for immediate next steps
                var immediateRecommendations = GetImmediateRecommendations(skillGapAnalysis, candidate);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        studentId = studentId,
                        targetRole = targetRole,
                        generatedAt = DateTime.UtcNow,
                        skillGapSummary = new
                        {
                            matchPercentage = skillGapAnalysis.MatchPercentage,
                            criticalGaps = skillGapAnalysis.SkillGaps.Count(g => g.Priority == "Critical"),
                            highPriorityGaps = skillGapAnalysis.SkillGaps.Count(g => g.Priority == "High"),
                            summary = skillGapAnalysis.Summary
                        },
                        learningPlan = new
                        {
                            startDate = plan.StartDate,
                            endDate = plan.EndDate,
                            milestones = plan.Milestones,
                            weeklyGoals = plan.WeeklyGoals,
                            resourceRecommendations = plan.ResourceRecommendations
                        },
                        immediateRecommendations = immediateRecommendations,
                        upcomingDrives = GetUpcomingDrives()
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Recommendations error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Gets daily study recommendation
        /// </summary>
        [HttpGet]
        [Route("daily/{studentId}")]
        public IHttpActionResult GetDailyRecommendation(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return BadRequest("Student ID is required.");
            }

            try
            {
                var candidate = GetMockCandidate(studentId);
                var skillGapAnalysis = Helpers.SkillGapAnalyzer.Analyze("Software Engineer", candidate);

                var today = DateTime.UtcNow.Date;
                var recommendation = new
                {
                    date = today,
                    focusSkill = GetTopPrioritySkill(skillGapAnalysis),
                    activities = new[]
                    {
                        new { type = "Deep Work", title = "Morning: Core skill building", duration = "2 hours", description = "Focused study on top priority skill gap" },
                        new { type = "Practice", title = "Midday: Applied problems", duration = "1 hour", description = "Solve 3-5 problems on focus topic" },
                        new { type = "Review", title = "Evening: Light review", duration = "30 min", description = "Flashcards and quick recap" }
                    },
                    estimatedHours = 3.5,
                    motivationTip = GetMotivationTip()
                };

                return Ok(new
                {
                    success = true,
                    data = recommendation
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Daily recommendation error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        private Helpers.StudentProfile GetMockCandidate(string studentId)
        {
            // In production, fetch from database
            return new Helpers.StudentProfile
            {
                FullName = "Student " + studentId,
                Email = "student" + studentId + "@university.edu",
                TechnicalSkills = "C#, .NET Core, SQL Server, JavaScript, React, Git",
                Cgpa = 8.2,
                ReadinessScore = 78,
                AssessmentsCompleted = 12,
                TargetRole = "Software Engineer",
                GraduationYear = DateTime.UtcNow.Year + 1
            };
        }

        private List<Helpers.PlacementDriveInfo> GetUpcomingDrives()
        {
            return new List<Helpers.PlacementDriveInfo>
            {
                new Helpers.PlacementDriveInfo
                {
                    CompanyName = "TCS",
                    Role = "Software Engineer",
                    DaysUntilDrive = 15,
                    EligibleDepartments = "CSE,IT",
                    MinCgpa = 7.0
                },
                new Helpers.PlacementDriveInfo
                {
                    CompanyName = "Infosys",
                    Role = "Systems Engineer",
                    DaysUntilDrive = 30,
                    EligibleDepartments = "CSE,IT,ECE",
                    MinCgpa = 7.5
                }
            };
        }

        private object GetImmediateRecommendations(Helpers.SkillGapAnalysis analysis, Helpers.StudentProfile candidate)
        {
            var criticalGaps = analysis.SkillGaps.Where(g => g.Priority == "Critical").Take(3).ToList();
            var highGaps = analysis.SkillGaps.Where(g => g.Priority == "High").Take(2).ToList();

            return new
            {
                criticalFocus = criticalGaps.Select(g => new
                {
                    skill = g.SkillName,
                    currentLevel = g.CurrentLevel,
                    targetLevel = g.RequiredLevel,
                    gap = g.Gap,
                    topAction = g.RecommendedActions.FirstOrDefault()
                }),
                highPriority = highGaps.Select(g => new
                {
                    skill = g.SkillName,
                    currentLevel = g.CurrentLevel,
                    targetLevel = g.RequiredLevel,
                    gap = g.Gap,
                    topAction = g.RecommendedActions.FirstOrDefault()
                }),
                certifications = analysis.CertificationRecommendations.Take(3).ToList(),
                dailyTimeRecommendation = "3-4 hours (weekdays) / 4-5 hours (weekends)"
            };
        }

        private string GetTopPrioritySkill(Helpers.SkillGapAnalysis analysis)
        {
            var critical = analysis.SkillGaps.FirstOrDefault(g => g.Priority == "Critical");
            if (critical != null) return critical.SkillName;

            var high = analysis.SkillGaps.FirstOrDefault(g => g.Priority == "High");
            if (high != null) return high.SkillName;

            return "Core Fundamentals";
        }

        private string GetMotivationTip()
        {
            var tips = new[]
            {
                "Small daily progress compounds into massive results over 30 days.",
                "The expert was once a beginner. Keep going!",
                "Consistency beats intensity. Show up every day.",
                "Your future self will thank you for today's effort.",
                "Every mock test is a step closer to your dream company."
            };

            var random = new Random();
            return tips[random.Next(tips.Length)];
        }
    }
}