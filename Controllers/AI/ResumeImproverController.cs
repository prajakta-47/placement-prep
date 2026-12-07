using System;
using System.Collections.Generic;
using System.Web.Http;
using PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Resume Improver API Controller
    /// POST /api/ai/resume/improve
    /// POST /api/ai/resume/improve-full
    /// </summary>
    [RoutePrefix("api/ai/resume")]
    public class ResumeImproverController : ApiController
    {
        /// <summary>
        /// Improves a single resume section
        /// </summary>
        [HttpPost]
        [Route("improve-section")]
        public IHttpActionResult ImproveSection(ResumeImproveRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SectionName) || string.IsNullOrWhiteSpace(request.OriginalContent))
            {
                return BadRequest("Section name and original content are required.");
            }

            if (string.IsNullOrWhiteSpace(request.TargetRole))
            {
                request.TargetRole = "Software Engineer";
            }

            try
            {
                var result = ResumeImprover.ImproveSection(request.SectionName, request.OriginalContent, request.TargetRole);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        sectionName = result.SectionName,
                        targetRole = result.TargetRole,
                        originalContent = result.OriginalContent,
                        improvedContent = result.ImprovedContent,
                        changes = result.Changes,
                        overallScore = result.OverallScore,
                        strengths = result.Strengths,
                        areasForImprovement = result.AreasForImprovement
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Resume section improvement error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Improves entire resume
        /// </summary>
        [HttpPost]
        [Route("improve-full")]
        public IHttpActionResult ImproveFullResume(FullResumeImproveRequest request)
        {
            if (request == null || request.Sections == null || request.Sections.Count == 0)
            {
                return BadRequest("At least one section is required.");
            }

            if (string.IsNullOrWhiteSpace(request.TargetRole))
            {
                request.TargetRole = "Software Engineer";
            }

            try
            {
                var result = ResumeImprover.ImproveFullResume(request.Sections, request.TargetRole);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        targetRole = result.TargetRole,
                        sectionResults = result.SectionResults,
                        overallATSScore = result.OverallATSScore,
                        summary = result.Summary,
                        priorityFixes = result.PriorityFixes
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Full resume improvement error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Gets available section templates for a target role
        /// </summary>
        [HttpGet]
        [Route("templates/{targetRole}")]
        public IHttpActionResult GetTemplates(string targetRole)
        {
            if (string.IsNullOrWhiteSpace(targetRole))
            {
                targetRole = "Software Engineer";
            }

            try
            {
                var templates = GetSectionTemplates(targetRole);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        targetRole = targetRole,
                        templates = templates
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Templates error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        private Dictionary<string, string> GetSectionTemplates(string targetRole)
        {
            var templates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Experience"] = GetExperienceTemplate(targetRole),
                ["Projects"] = GetProjectsTemplate(targetRole),
                ["Education"] = GetEducationTemplate(targetRole),
                ["Skills"] = GetSkillsTemplate(targetRole)
            };

            return templates;
        }

        private string GetExperienceTemplate(string targetRole)
        {
            var templates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Software Engineer"] = "• Developed and maintained [X] microservices using [Tech Stack], serving [Y]M daily requests with 99.9% uptime\n• Optimized database queries reducing latency by [X]% and saving $[Y] annually\n• Implemented CI/CD pipelines reducing deployment time from [X]hrs to [Y]min\n• Mentored [X] junior engineers, conducting code reviews and establishing best practices",
                ["Senior Software Engineer"] = "• Architected [system] serving [X]M users with [Y]% availability across [Z] regions\n• Led migration from monolith to microservices, reducing deployment risk by [X]%\n• Established technical standards adopted by [X] teams across the organization\n• Drove [X]% performance improvement through caching, query optimization, and async processing",
                ["Backend Developer"] = "• Built RESTful APIs handling [X]K req/sec with [Y]ms p99 latency using [Tech Stack]\n• Designed database schema for [domain] supporting [X]M records with optimized indexing\n• Implemented caching layer (Redis) reducing DB load by [X]% and improving response time by [Y]%\n• Integrated [X] third-party services with circuit breaker and retry patterns"
            };

            return templates.TryGetValue(targetRole, out var template) ? template : templates["Software Engineer"];
        }

        private string GetProjectsTemplate(string targetRole)
        {
            return "• [Project Name]: [One-line description]. Tech: [Stack]. Outcome: [Quantified result]. [GitHub/Link]\n• [Project Name]: [One-line description]. Tech: [Stack]. Outcome: [Quantified result]. [GitHub/Link]";
        }

        private string GetEducationTemplate(string targetRole)
        {
            return "• [Degree] in [Major] | [University] | [Year]\n  Relevant Coursework: [Course 1], [Course 2], [Course 3]\n  Honors: [Dean's List / Scholarships / GPA]";
        }

        private string GetSkillsTemplate(string targetRole)
        {
            return "• Languages: [Language 1], [Language 2], [Language 3]\n• Frameworks: [Framework 1], [Framework 2]\n• Databases: [DB 1], [DB 2]\n• Cloud/DevOps: [AWS/Azure/GCP], [Docker/K8s], [CI/CD Tool]\n• Tools: [Git], [IDE], [Monitoring], [Testing]";
        }
    }
}