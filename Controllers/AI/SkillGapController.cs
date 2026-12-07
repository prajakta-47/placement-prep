using System;
using System.Collections.Generic;
using System.Web.Http;
using PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Skill Gap Analysis API Controller
    /// POST /api/ai/skillgap/analyze
    /// GET /api/ai/skillgap/roadmap/{studentId}
    /// </summary>
    [RoutePrefix("api/ai/skillgap")]
    public class SkillGapController : ApiController
    {
        /// <summary>
        /// Analyzes skill gaps between candidate profile and target role
        /// </summary>
        [HttpPost]
        [Route("analyze")]
        public IHttpActionResult AnalyzeSkillGap(SkillGapAnalysisRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TargetRole))
            {
                return BadRequest("Target role is required.");
            }

            if (request.Candidate == null)
            {
                return BadRequest("Candidate profile is required.");
            }

            try
            {
                var analysis = SkillGapAnalyzer.Analyze(request.TargetRole, request.Candidate);

                if (!string.IsNullOrEmpty(analysis.Error))
                {
                    return BadRequest(analysis.Error);
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        targetRole = analysis.TargetRole,
                        candidateName = analysis.CandidateName,
                        matchPercentage = analysis.MatchPercentage,
                        skillGaps = analysis.SkillGaps,
                        summary = analysis.Summary,
                        certificationRecommendations = analysis.CertificationRecommendations,
                        analyzedAt = analysis.AnalyzedAt
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Skill gap analysis error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Gets personalized learning roadmap based on skill gaps
        /// </summary>
        [HttpGet]
        [Route("roadmap/{studentId}")]
        public IHttpActionResult GetLearningRoadmap(string studentId, string targetRole)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return BadRequest("Student ID is required.");
            }

            if (string.IsNullOrWhiteSpace(targetRole))
            {
                targetRole = "Software Engineer";
            }

            try
            {
                // In production, fetch candidate from database
                // For now, create mock candidate
                var candidate = new StudentProfile
                {
                    FullName = "Student " + studentId,
                    Email = "student" + studentId + "@university.edu",
                    TechnicalSkills = "C#, .NET Core, SQL Server, JavaScript, React",
                    Cgpa = 8.2,
                    ReadinessScore = 78,
                    AssessmentsCompleted = 12,
                    TargetRole = targetRole,
                    GraduationYear = DateTime.UtcNow.Year + 1
                };

                // Get skill gap analysis first
                var skillGapAnalysis = SkillGapAnalyzer.Analyze(targetRole, candidate);

                // Get upcoming drives (mock)
                var upcomingDrives = GetUpcomingDrives();

                // Generate learning plan
                var plan = LearningRecommender.GeneratePlan(skillGapAnalysis, candidate, upcomingDrives);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        studentId = studentId,
                        targetRole = targetRole,
                        skillGapAnalysis = new
                        {
                            matchPercentage = skillGapAnalysis.MatchPercentage,
                            skillGaps = skillGapAnalysis.SkillGaps,
                            summary = skillGapAnalysis.Summary
                        },
                        learningPlan = new
                        {
                            candidateName = plan.CandidateName,
                            targetRole = plan.TargetRole,
                            startDate = plan.StartDate,
                            endDate = plan.EndDate,
                            days = plan.Days,
                            milestones = plan.Milestones,
                            weeklyGoals = plan.WeeklyGoals,
                            resourceRecommendations = plan.ResourceRecommendations
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Learning roadmap error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        private List<PlacementDriveInfo> GetUpcomingDrives()
        {
            // Mock data - in production, fetch from database
            return new List<PlacementDriveInfo>
            {
                new PlacementDriveInfo
                {
                    CompanyName = "TCS",
                    Role = "Software Engineer",
                    DaysUntilDrive = 15,
                    EligibleDepartments = "CSE,IT",
                    MinCgpa = 7.0
                },
                new PlacementDriveInfo
                {
                    CompanyName = "Infosys",
                    Role = "Systems Engineer",
                    DaysUntilDrive = 30,
                    EligibleDepartments = "CSE,IT,ECE",
                    MinCgpa = 7.5
                }
            };
        }
    }

    // Request/Response DTOs
    public class SkillGapAnalysisRequest
    {
        public string TargetRole { get; set; }
        public StudentProfile Candidate { get; set; }
    }
}