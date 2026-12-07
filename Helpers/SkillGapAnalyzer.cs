using System;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Skill Gap Analysis Engine - compares student profile vs. target role competencies.
    /// </summary>
    public static class SkillGapAnalyzer
    {
        // Role competency frameworks (in production, load from DB)
        private static readonly Dictionary<string, RoleCompetencyFramework> _roleFrameworks = 
            new Dictionary<string, RoleCompetencyFramework>(StringComparer.OrdinalIgnoreCase)
            {
                ["Software Engineer"] = new RoleCompetencyFramework
                {
                    Role = "Software Engineer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Data Structures & Algorithms"] = 4,
                        ["Object-Oriented Programming"] = 4,
                        ["Database Design (SQL)"] = 3,
                        ["Version Control (Git)"] = 4,
                        ["Testing & Debugging"] = 3,
                        ["API Design (REST)"] = 3,
                        ["Problem Solving"] = 4,
                        ["Communication"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Cloud Platforms (AWS/Azure/GCP)"] = 2,
                        ["Containerization (Docker/K8s)"] = 2,
                        ["CI/CD Pipelines"] = 2,
                        ["System Design Basics"] = 2,
                        ["Frontend Basics (HTML/CSS/JS)"] = 1
                    },
                    Certifications = new List<string> { "AWS Cloud Practitioner", "Oracle Java Certification" }
                },
                ["Senior Software Engineer"] = new RoleCompetencyFramework
                {
                    Role = "Senior Software Engineer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Advanced Data Structures & Algorithms"] = 5,
                        ["System Design & Architecture"] = 5,
                        ["Database Optimization"] = 4,
                        ["Microservices Architecture"] = 4,
                        ["Performance Optimization"] = 4,
                        ["Technical Leadership & Mentoring"] = 4,
                        ["Code Review & Quality Standards"] = 4,
                        ["Cross-functional Collaboration"] = 4
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Cloud Architecture (AWS/Azure/GCP)"] = 3,
                        ["Kubernetes & Container Orchestration"] = 3,
                        ["Distributed Systems"] = 3,
                        ["Security Best Practices"] = 3,
                        ["Observability & Monitoring"] = 2
                    },
                    Certifications = new List<string> { "AWS Solutions Architect", "CKA", "System Design Interview Prep" }
                },
                ["Backend Developer"] = new RoleCompetencyFramework
                {
                    Role = "Backend Developer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Server-side Languages (Java/C#/Go/Python/Node.js)"] = 5,
                        ["Database Design & SQL"] = 4,
                        ["API Development (REST/gRPC/GraphQL)"] = 4,
                        ["Caching Strategies (Redis/Memcached)"] = 3,
                        ["Message Queues (Kafka/RabbitMQ)"] = 3,
                        ["Authentication & Authorization (OAuth/JWT)"] = 4,
                        ["Testing (Unit/Integration/Contract)"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Microservices Patterns"] = 3,
                        ["Event-Driven Architecture"] = 2,
                        ["Database Sharding/Replication"] = 2,
                        ["Performance Profiling"] = 2
                    },
                    Certifications = new List<string> { "Spring Professional", "Node.js Certification" }
                },
                ["Frontend Developer"] = new RoleCompetencyFramework
                {
                    Role = "Frontend Developer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["JavaScript/TypeScript"] = 5,
                        ["React/Vue/Angular"] = 4,
                        ["HTML5/CSS3/Responsive Design"] = 4,
                        ["State Management (Redux/Vuex/Context)"] = 3,
                        ["Build Tools (Webpack/Vite)"] = 3,
                        ["Testing (Jest/Cypress/Playwright)"] = 3,
                        ["Browser Performance Optimization"] = 3,
                        ["Accessibility (WCAG)"] = 2
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Next.js/SSR"] = 2,
                        ["GraphQL/Apollo"] = 2,
                        ["Design Systems/Storybook"] = 2,
                        ["WebAssembly"] = 1
                    },
                    Certifications = new List<string> { "React Certification", "Google UX Design" }
                },
                ["Full Stack Developer"] = new RoleCompetencyFramework
                {
                    Role = "Full Stack Developer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Frontend Framework (React/Vue/Angular)"] = 4,
                        ["Backend Language/Framework"] = 4,
                        ["Database Design (SQL/NoSQL)"] = 3,
                        ["API Development & Integration"] = 4,
                        ["Git & Version Control"] = 4,
                        ["Deployment & CI/CD"] = 3,
                        ["Testing (E2E/Unit)"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Cloud Deployment (Vercel/AWS/Heroku)"] = 2,
                        ["Docker/Containers"] = 2,
                        ["GraphQL"] = 2,
                        ["Mobile Basics (React Native/Flutter)"] = 1
                    },
                    Certifications = new List<string> { "Full Stack Bootcamp", "Cloud Practitioner" }
                },
                ["DevOps Engineer"] = new RoleCompetencyFramework
                {
                    Role = "DevOps Engineer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Linux/Unix Administration"] = 4,
                        ["Containerization (Docker)"] = 5,
                        ["Orchestration (Kubernetes)"] = 4,
                        ["CI/CD Pipelines (Jenkins/GitLab/GitHub Actions)"] = 4,
                        ["Infrastructure as Code (Terraform/Ansible)"] = 4,
                        ["Cloud Platforms (AWS/Azure/GCP)"] = 4,
                        ["Monitoring & Observability (Prometheus/Grafana/ELK)"] = 3,
                        ["Scripting (Python/Bash/Go)"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Service Mesh (Istio/Linkerd)"] = 2,
                        ["GitOps (ArgoCD/Flux)"] = 2,
                        ["Security/Compliance (SOC2, PCI)"] = 2,
                        ["Chaos Engineering"] = 1
                    },
                    Certifications = new List<string> { "CKA", "AWS DevOps Pro", "Terraform Associate" }
                },
                ["Data Scientist"] = new RoleCompetencyFramework
                {
                    Role = "Data Scientist",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Python/R"] = 5,
                        ["Statistics & Probability"] = 5,
                        ["Machine Learning Algorithms"] = 4,
                        ["Data Visualization (Matplotlib/Seaborn/Tableau)"] = 3,
                        ["SQL & Data Wrangling"] = 4,
                        ["Feature Engineering"] = 4,
                        ["Model Evaluation & Validation"] = 4,
                        ["Communication & Storytelling"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Deep Learning (PyTorch/TensorFlow)"] = 2,
                        ["MLOps (MLflow/Kubeflow)"] = 2,
                        ["Big Data (Spark/Hadoop)"] = 2,
                        ["NLP/Computer Vision"] = 2
                    },
                    Certifications = new List<string> { "AWS ML Specialty", "Google ML Engineer" }
                },
                ["ML Engineer"] = new RoleCompetencyFramework
                {
                    Role = "ML Engineer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Python & ML Libraries"] = 5,
                        ["ML Algorithms & Math"] = 4,
                        ["Model Deployment & Serving"] = 4,
                        ["MLOps & Pipeline Automation"] = 4,
                        ["Containerization & Orchestration"] = 3,
                        ["Feature Stores"] = 3,
                        ["Model Monitoring & Drift Detection"] = 3,
                        ["Software Engineering Practices"] = 4
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Kubeflow/Vertex AI"] = 2,
                        ["ONNX/TensorRT"] = 2,
                        ["Distributed Training"] = 2,
                        ["Edge Deployment"] = 1
                    },
                    Certifications = new List<string> { "Google ML Engineer", "AWS ML Specialty" }
                },
                ["Mobile Developer"] = new RoleCompetencyFramework
                {
                    Role = "Mobile Developer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["iOS (Swift/SwiftUI) or Android (Kotlin/Jetpack Compose)"] = 5,
                        ["Mobile Architecture Patterns (MVVM/Clean/VIPER)"] = 4,
                        ["Networking & API Integration"] = 4,
                        ["Local Storage (CoreData/Realm/SQLite/Room)"] = 3,
                        ["Push Notifications & Background Tasks"] = 3,
                        ["Testing (Unit/UI/Integration)"] = 3,
                        ["App Store Deployment & CI/CD"] = 3,
                        ["Performance Profiling & Memory Management"] = 3
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Cross-platform (Flutter/React Native)"] = 2,
                        ["Bluetooth/BLE/IoT"] = 1,
                        ["AR/VR (ARKit/ARCore)"] = 1,
                        ["Mobile Security"] = 2
                    },
                    Certifications = new List<string> { "Google Associate Android", "Apple iOS Developer" }
                },
                ["QA Engineer"] = new RoleCompetencyFramework
                {
                    Role = "QA Engineer",
                    RequiredSkills = new Dictionary<string, int>
                    {
                        ["Test Planning & Strategy"] = 4,
                        ["Automation Frameworks (Selenium/Playwright/Cypress)"] = 4,
                        ["API Testing (Postman/RestAssured)"] = 3,
                        ["Performance Testing (JMeter/k6)"] = 2,
                        ["CI/CD Integration"] = 3,
                        ["Bug Reporting & Tracking"] = 4,
                        ["Programming (Python/Java/JavaScript)"] = 3,
                        ["Database Testing (SQL)"] = 2
                    },
                    PreferredSkills = new Dictionary<string, int>
                    {
                        ["Contract Testing (Pact)"] = 2,
                        ["Visual Regression Testing"] = 2,
                        ["Chaos Engineering"] = 1,
                        ["Security Testing Basics"] = 2
                    },
                    Certifications = new List<string> { "ISTQB", "Certified Selenium Professional" }
                }
            };

        /// <summary>
        /// Analyzes skill gaps between candidate profile and target role.
        /// </summary>
        public static SkillGapAnalysis Analyze(string targetRole, StudentProfile candidate)
        {
            if (!_roleFrameworks.TryGetValue(targetRole, out var framework))
            {
                return new SkillGapAnalysis
                {
                    TargetRole = targetRole,
                    Error = $"Role '{targetRole}' not found in competency framework",
                    MatchPercentage = 0
                };
            }

            var analysis = new SkillGapAnalysis
            {
                TargetRole = targetRole,
                CandidateName = candidate.FullName,
                AnalyzedAt = DateTime.UtcNow
            };

            // Analyze required skills
            foreach (var reqSkill in framework.RequiredSkills)
            {
                var candidateLevel = GetCandidateSkillLevel(candidate, reqSkill.Key);
                var gap = reqSkill.Value - candidateLevel;

                analysis.SkillGaps.Add(new SkillGap
                {
                    SkillName = reqSkill.Key,
                    Category = "Required",
                    RequiredLevel = reqSkill.Value,
                    CurrentLevel = candidateLevel,
                    Gap = gap,
                    Priority = gap > 2 ? "Critical" : gap > 0 ? "High" : "Met",
                    RecommendedActions = GetRecommendedActions(reqSkill.Key, gap)
                });
            }

            // Analyze preferred skills
            foreach (var prefSkill in framework.PreferredSkills)
            {
                var candidateLevel = GetCandidateSkillLevel(candidate, prefSkill.Key);
                var gap = prefSkill.Value - candidateLevel;

                if (gap > 0)
                {
                    analysis.SkillGaps.Add(new SkillGap
                    {
                        SkillName = prefSkill.Key,
                        Category = "Preferred",
                        RequiredLevel = prefSkill.Value,
                        CurrentLevel = candidateLevel,
                        Gap = gap,
                        Priority = gap > 2 ? "High" : "Medium",
                        RecommendedActions = GetRecommendedActions(prefSkill.Key, gap)
                    });
                }
            }

            // Calculate overall match
            var requiredGaps = analysis.SkillGaps.Where(g => g.Category == "Required").ToList();
            var totalRequired = requiredGaps.Sum(g => g.RequiredLevel);
            var totalCurrent = requiredGaps.Sum(g => g.CurrentLevel);
            analysis.MatchPercentage = totalRequired > 0 ? Math.Round((double)totalCurrent / totalRequired * 100, 1) : 0;

            // Generate summary
            analysis.Summary = GenerateSummary(analysis, framework);
            analysis.CertificationRecommendations = framework.Certifications.Where(c => 
                analysis.SkillGaps.Any(g => g.Priority == "Critical" || g.Priority == "High")).ToList();

            return analysis;
        }

        private static int GetCandidateSkillLevel(StudentProfile candidate, string skillName)
        {
            // In production, this would query the candidate's actual skill assessments
            // For now, simulate based on resume keywords and CGPA
            var skillKeywords = skillName.ToLowerInvariant();

            int baseLevel = 1; // Minimum awareness

            // Check technical skills from resume
            if (candidate.TechnicalSkills != null)
            {
                var skills = candidate.TechnicalSkills.ToLowerInvariant();
                
                // Direct keyword matching
                if (skills.Contains(skillKeywords)) baseLevel = Math.Max(baseLevel, 3);
                
                // Related keyword matching
                var relatedKeywords = GetRelatedKeywords(skillName);
                foreach (var kw in relatedKeywords)
                {
                    if (skills.Contains(kw.ToLowerInvariant()))
                    {
                        baseLevel = Math.Max(baseLevel, 2);
                        break;
                    }
                }
            }

            // CGPA factor (academic foundation)
            if (candidate.Cgpa >= 8.5) baseLevel = Math.Max(baseLevel, 3);
            else if (candidate.Cgpa >= 7.5) baseLevel = Math.Max(baseLevel, 2);

            // Readiness score factor
            if (candidate.ReadinessScore >= 85) baseLevel = Math.Max(baseLevel, 4);
            else if (candidate.ReadinessScore >= 70) baseLevel = Math.Max(baseLevel, 3);

            // Assessments completed
            if (candidate.AssessmentsCompleted >= 15) baseLevel = Math.Max(baseLevel, 3);

            return Math.Min(5, baseLevel); // Cap at 5
        }

        private static List<string> GetRelatedKeywords(string skillName)
        {
            var keywordMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Data Structures & Algorithms"] = new List<string> { "dsa", "algorithms", "data structures", "leetcode", "competitive programming" },
                ["Object-Oriented Programming"] = new List<string> { "oop", "solid", "design patterns", "inheritance", "polymorphism" },
                ["Database Design (SQL)"] = new List<string> { "sql", "mysql", "postgresql", "database", "queries", "joins" },
                ["Version Control (Git)"] = new List<string> { "git", "github", "gitlab", "version control", "branching" },
                ["Testing & Debugging"] = new List<string> { "unit testing", "integration testing", "jest", "junit", "pytest", "debugging" },
                ["API Design (REST)"] = new List<string> { "rest", "api", "restful", "endpoint", "http", "json" },
                ["Cloud Platforms (AWS/Azure/GCP)"] = new List<string> { "aws", "azure", "gcp", "cloud", "ec2", "s3", "lambda" },
                ["Containerization (Docker/K8s)"] = new List<string> { "docker", "kubernetes", "k8s", "container", "orchestration" },
                ["CI/CD Pipelines"] = new List<string> { "ci/cd", "jenkins", "gitlab", "github actions", "pipeline", "deployment" },
                ["System Design Basics"] = new List<string> { "system design", "architecture", "scalability", "microservices", "load balancing" },
                ["Frontend Basics (HTML/CSS/JS)"] = new List<string> { "html", "css", "javascript", "frontend", "dom", "responsive" },
                ["React/Vue/Angular"] = new List<string> { "react", "vue", "angular", "frontend framework", "spa" },
                ["State Management (Redux/Vuex/Context)"] = new List<string> { "redux", "vuex", "context api", "state management", "flux" },
                ["Build Tools (Webpack/Vite)"] = new List<string> { "webpack", "vite", "bundler", "build tool", "module bundler" },
                ["Testing (Jest/Cypress/Playwright)"] = new List<string> { "jest", "cypress", "playwright", "e2e testing", "unit testing" },
                ["Microservices Architecture"] = new List<string> { "microservices", "distributed systems", "service mesh", "api gateway" },
                ["Performance Optimization"] = new List<string> { "performance", "optimization", "profiling", "latency", "throughput" },
                ["Technical Leadership & Mentoring"] = new List<string> { "leadership", "mentoring", "code review", "team lead", "architect" },
                ["Cross-functional Collaboration"] = new List<string> { "collaboration", "agile", "scrum", "stakeholder", "product manager" },
                ["Python/R"] = new List<string> { "python", "r", "pandas", "numpy", "scikit-learn" },
                ["Statistics & Probability"] = new List<string> { "statistics", "probability", "hypothesis testing", "regression", "bayesian" },
                ["Machine Learning Algorithms"] = new List<string> { "machine learning", "ml", "supervised", "unsupervised", "regression", "classification" },
                ["Data Visualization (Matplotlib/Seaborn/Tableau)"] = new List<string> { "visualization", "matplotlib", "seaborn", "tableau", "plotly", "charts" },
                ["MLOps (MLflow/Kubeflow)"] = new List<string> { "mlops", "mlflow", "kubeflow", "model deployment", "pipeline" },
                ["Kubernetes"] = new List<string> { "kubernetes", "k8s", "container orchestration", "helm", "operator" },
                ["Infrastructure as Code (Terraform/Ansible)"] = new List<string> { "terraform", "ansible", "iac", "infrastructure as code", "provisioning" },
                ["Monitoring & Observability (Prometheus/Grafana/ELK)"] = new List<string> { "prometheus", "grafana", "elk", "monitoring", "observability", "logging" }
            };

            return keywordMap.TryGetValue(skillName, out var keywords) ? keywords : new List<string>();
        }

        private static List<string> GetRecommendedActions(string skillName, int gap)
        {
            var actions = new List<string>();

            if (gap >= 3)
            {
                actions.Add($"Enroll in a structured course for {skillName} (e.g., Coursera, edX, Udemy)");
                actions.Add($"Complete 2-3 hands-on projects demonstrating {skillName}");
                actions.Add($"Earn a recognized certification in {skillName}");
            }
            else if (gap >= 1)
            {
                actions.Add($"Review advanced topics in {skillName} through documentation/tutorials");
                actions.Add($"Build a portfolio project showcasing {skillName}");
                actions.Add($"Practice with real-world scenarios on platforms like LeetCode/AWS Labs");
            }
            else
            {
                actions.Add($"Maintain proficiency - teach/mentor others in {skillName}");
                actions.Add($"Stay updated with latest developments in {skillName}");
            }

            return actions;
        }

        private static string GenerateSummary(SkillGapAnalysis analysis, RoleCompetencyFramework framework)
        {
            var criticalGaps = analysis.SkillGaps.Count(g => g.Priority == "Critical");
            var highGaps = analysis.SkillGaps.Count(g => g.Priority == "High");
            var metSkills = analysis.SkillGaps.Count(g => g.Priority == "Met");

            return $"Profile matches {analysis.MatchPercentage}% of {framework.Role} requirements. " +
                   $"{criticalGaps} critical gaps, {highGaps} high-priority gaps, {metSkills} requirements met. " +
                   (criticalGaps > 0 ? "Focus on critical gaps first for maximum impact." : 
                   highGaps > 0 ? "Address high-priority gaps to strengthen candidacy." : 
                   "Strong alignment! Consider preferred skills for competitive advantage.");
        }
    }

    // DTOs
    public class RoleCompetencyFramework
    {
        public string Role { get; set; }
        public Dictionary<string, int> RequiredSkills { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> PreferredSkills { get; set; } = new Dictionary<string, int>();
        public List<string> Certifications { get; set; } = new List<string>();
    }

    public class StudentProfile
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string TechnicalSkills { get; set; }
        public double Cgpa { get; set; }
        public int ReadinessScore { get; set; }
        public int AssessmentsCompleted { get; set; }
        public string TargetRole { get; set; }
        public int GraduationYear { get; set; }
    }

    public class SkillGapAnalysis
    {
        public string TargetRole { get; set; }
        public string CandidateName { get; set; }
        public double MatchPercentage { get; set; }
        public List<SkillGap> SkillGaps { get; set; } = new List<SkillGap>();
        public string Summary { get; set; }
        public List<string> CertificationRecommendations { get; set; } = new List<string>();
        public DateTime AnalyzedAt { get; set; }
        public string Error { get; set; }
    }

    public class SkillGap
    {
        public string SkillName { get; set; }
        public string Category { get; set; } // Required, Preferred
        public int RequiredLevel { get; set; } // 1-5
        public int CurrentLevel { get; set; } // 1-5
        public int Gap { get; set; }
        public string Priority { get; set; } // Critical, High, Medium, Met
        public List<string> RecommendedActions { get; set; } = new List<string>();
    }
}