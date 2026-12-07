using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web.Http;
using PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Resume Analysis API Controller
    /// POST /api/ai/resume/analyze
    /// </summary>
    [RoutePrefix("api/ai/resume")]
    public class ResumeAnalysisController : ApiController
    {
        /// <summary>
        /// Analyzes uploaded resume against target role
        /// </summary>
        [HttpPost]
        [Route("analyze")]
        public async Task<IHttpActionResult> AnalyzeResume(ResumeAnalysisRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.ResumeText))
            {
                return BadRequest("Resume text is required.");
            }

            if (string.IsNullOrWhiteSpace(request.TargetRole))
            {
                request.TargetRole = "Software Engineer";
            }

            try
            {
                using (var aiClient = new AIServiceClient())
                {
                    var result = await aiClient.AnalyzeResumeAsync(request.ResumeText, request.TargetRole);

                    if (!string.IsNullOrEmpty(result.Error))
                    {
                        return InternalServerError(new Exception(result.Error));
                    }

                    return Ok(new
                    {
                        success = true,
                        data = new
                        {
                            atsScore = result.AtsScore,
                            keywordMatches = result.KeywordMatches,
                            missingKeywords = result.MissingKeywords,
                            improvementSuggestions = result.ImprovementSuggestions,
                            sectionScores = result.SectionScores
                        },
                        targetRole = request.TargetRole,
                        analyzedAt = DateTime.UtcNow
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Resume analysis error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Improves resume section with quantified impact statements
        /// </summary>
        [HttpPost]
        [Route("improve")]
        public async Task<IHttpActionResult> ImproveResume(ResumeImproveRequest request)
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
                System.Diagnostics.Debug.WriteLine($"Resume improvement error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Improves entire resume
        /// </summary>
        [HttpPost]
        [Route("improve-full")]
        public async Task<IHttpActionResult> ImproveFullResume(FullResumeImproveRequest request)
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
    }

    // Request/Response DTOs
    public class ResumeAnalysisRequest
    {
        public string ResumeText { get; set; }
        public string TargetRole { get; set; }
    }

    public class ResumeImproveRequest
    {
        public string SectionName { get; set; }
        public string OriginalContent { get; set; }
        public string TargetRole { get; set; }
    }

    public class FullResumeImproveRequest
    {
        public Dictionary<string, string> Sections { get; set; }
        public string TargetRole { get; set; }
    }
}