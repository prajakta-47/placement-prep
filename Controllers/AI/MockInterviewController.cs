using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using PlacementPrep.Helpers;

namespace PlacementPrep.Controllers.AI
{
    /// <summary>
    /// AI Mock Interview API Controller
    /// POST /api/ai/interview/start
    /// POST /api/ai/interview/respond
    /// POST /api/ai/interview/end
    /// </summary>
    [RoutePrefix("api/ai/interview")]
    public class MockInterviewController : ApiController
    {
        /// <summary>
        /// Starts a new mock interview session
        /// </summary>
        [HttpPost]
        [Route("start")]
        public async Task<IHttpActionResult> StartInterview(StartInterviewRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Role) || string.IsNullOrWhiteSpace(request.Track))
            {
                return BadRequest("Role and track are required.");
            }

            try
            {
                // Get resume summary from session or request
                var resumeSummary = request.ResumeSummary ?? "Candidate profile not provided";

                // Generate opening question using MockInterviewEngine
                var openingQuestion = MockInterviewEngine.GenerateOpeningQuestion(request.Role, request.Track, resumeSummary);

                // Create session
                var session = new InterviewSession
                {
                    SessionId = Guid.NewGuid().ToString("N").Substring(0, 12),
                    Role = request.Role,
                    Track = request.Track,
                    ResumeSummary = resumeSummary,
                    CurrentQuestion = openingQuestion,
                    Turns = new List<InterviewTurn>(),
                    StartedAt = DateTime.UtcNow
                };

                // Store session (in production, use Redis/database)
                InterviewSessionStore.Store(session);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        sessionId = session.SessionId,
                        question = new
                        {
                            questionId = openingQuestion.QuestionId,
                            sequence = openingQuestion.Sequence,
                            type = openingQuestion.Type,
                            text = openingQuestion.QuestionText,
                            expectedTopics = openingQuestion.ExpectedTopics,
                            difficulty = openingQuestion.Difficulty,
                            timeLimitSeconds = openingQuestion.TimeLimitSeconds
                        },
                        role = request.Role,
                        track = request.Track,
                        startedAt = session.StartedAt
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Interview start error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Submits answer and gets next question with evaluation
        /// </summary>
        [HttpPost]
        [Route("respond")]
        public async Task<IHttpActionResult> Respond(InterviewRespondRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SessionId) || string.IsNullOrWhiteSpace(request.Answer))
            {
                return BadRequest("Session ID and answer are required.");
            }

            try
            {
                var session = InterviewSessionStore.Get(request.SessionId);
                if (session == null)
                {
                    return NotFound();
                }

                // Evaluate answer using MockInterviewEngine
                var evaluation = MockInterviewEngine.EvaluateAnswer(session, request.Answer);

                // Update session store
                InterviewSessionStore.Store(session);

                bool isComplete = evaluation.NextQuestion == null || session.Turns.Count >= 8;

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        evaluation = new
                        {
                            questionId = evaluation.QuestionId,
                            starScores = new
                            {
                                situation = evaluation.StarScores.SituationPresent,
                                task = evaluation.StarScores.TaskPresent,
                                action = evaluation.StarScores.ActionPresent,
                                actionStrength = evaluation.StarScores.ActionStrength,
                                result = evaluation.StarScores.ResultPresent,
                                quantifiedResults = evaluation.StarScores.HasQuantifiedResults,
                                completenessScore = evaluation.StarScores.CompletenessScore
                            },
                            technicalAccuracy = evaluation.TechnicalAccuracy,
                            communicationClarity = evaluation.CommunicationClarity,
                            overallScore = evaluation.OverallScore,
                            feedback = evaluation.Feedback
                        },
                        nextQuestion = evaluation.NextQuestion != null ? new
                        {
                            questionId = evaluation.NextQuestion.QuestionId,
                            sequence = evaluation.NextQuestion.Sequence,
                            type = evaluation.NextQuestion.Type,
                            text = evaluation.NextQuestion.QuestionText,
                            expectedTopics = evaluation.NextQuestion.ExpectedTopics,
                            difficulty = evaluation.NextQuestion.Difficulty,
                            timeLimitSeconds = evaluation.NextQuestion.TimeLimitSeconds
                        } : null,
                        isComplete = isComplete,
                        turnCount = session.Turns.Count,
                        averageScore = session.Turns.Count > 0 ? 
                            Math.Round(session.Turns.Average(t => t.Evaluation?.OverallScore ?? 0), 1) : 0
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Interview respond error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Ends interview and generates final report
        /// </summary>
        [HttpPost]
        [Route("end")]
        public async Task<IHttpActionResult> EndInterview(EndInterviewRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SessionId))
            {
                return BadRequest("Session ID is required.");
            }

            try
            {
                var session = InterviewSessionStore.Get(request.SessionId);
                if (session == null)
                {
                    return NotFound();
                }

                session.CompletedAt = DateTime.UtcNow;
                InterviewSessionStore.Store(session);

                // Generate final report
                var report = GenerateFinalReport(session);

                // Clean up session
                InterviewSessionStore.Remove(request.SessionId);

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        sessionId = session.SessionId,
                        role = session.Role,
                        track = session.Track,
                        startedAt = session.StartedAt,
                        completedAt = session.CompletedAt,
                        totalTurns = session.Turns.Count,
                        averageScore = Math.Round(session.Turns.Average(t => t.Evaluation?.OverallScore ?? 0), 1),
                        report = report
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Interview end error: {ex.Message}");
                return InternalServerError(ex);
            }
        }

        private InterviewReport GenerateFinalReport(InterviewSession session)
        {
            var turnScores = session.Turns.Select(t => t.Evaluation?.OverallScore ?? 0).ToList();
            var starScores = session.Turns.Select(t => t.Evaluation?.StarScores?.CompletenessScore ?? 0).ToList();

            var strengths = new List<string>();
            var improvements = new List<string>();

            double avgScore = turnScores.Count > 0 ? turnScores.Average() : 0;
            double avgStar = starScores.Count > 0 ? starScores.Average() : 0;

            if (avgScore >= 80) strengths.Add("Strong technical knowledge demonstrated");
            else if (avgScore >= 65) strengths.Add("Solid technical foundation");
            else improvements.Add("Strengthen core technical concepts");

            if (avgStar >= 80) strengths.Add("Excellent STAR method usage");
            else if (avgStar >= 60) strengths.Add("Good behavioral response structure");
            else improvements.Add("Practice STAR method for behavioral questions");

            var typeScores = session.Turns
                .GroupBy(t => t.Question.Type)
                .ToDictionary(g => g.Key, g => g.Average(t => t.Evaluation?.OverallScore ?? 0));

            foreach (var kvp in typeScores)
            {
                if (kvp.Value >= 80) strengths.Add($"Strong in {kvp.Key} questions");
                else if (kvp.Value < 60) improvements.Add($"Improve {kvp.Key} question responses");
            }

            return new InterviewReport
            {
                OverallScore = Math.Round(avgScore, 1),
                StarAverage = Math.Round(avgStar, 1),
                TotalQuestions = session.Turns.Count,
                Strengths = strengths,
                Improvements = improvements,
                TypeBreakdown = typeScores,
                Recommendations = GenerateRecommendations(improvements, session.Role)
            };
        }

        private List<string> GenerateRecommendations(List<string> improvements, string role)
        {
            var recommendations = new List<string>();

            foreach (var imp in improvements)
            {
                if (imp.Contains("technical"))
                    recommendations.Add($"Review core {role} technical concepts - focus on system design and architecture patterns");
                else if (imp.Contains("STAR") || imp.Contains("behavioral"))
                    recommendations.Add("Practice STAR method: write out 5 behavioral stories with quantified results");
                else if (imp.Contains("concepts"))
                    recommendations.Add("Complete targeted courses on weak technical areas (LeetCode, System Design Primer)");
            }

            if (recommendations.Count == 0)
            {
                recommendations.Add("Continue practicing with mock interviews weekly");
                recommendations.Add("Build portfolio projects demonstrating " + role + " skills");
            }

            return recommendations;
        }
    }

    // Request/Response DTOs
    public class StartInterviewRequest
    {
        public string Role { get; set; }
        public string Track { get; set; } // Behavioral, Technical, System Design
        public string ResumeSummary { get; set; }
    }

    public class InterviewRespondRequest
    {
        public string SessionId { get; set; }
        public string Answer { get; set; }
    }

    public class EndInterviewRequest
    {
        public string SessionId { get; set; }
    }

    public class InterviewReport
    {
        public double OverallScore { get; set; }
        public double StarAverage { get; set; }
        public int TotalQuestions { get; set; }
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> Improvements { get; set; } = new List<string>();
        public Dictionary<string, double> TypeBreakdown { get; set; } = new Dictionary<string, double>();
        public List<string> Recommendations { get; set; } = new List<string>();
    }

    // Simple in-memory session store (replace with Redis in production)
    public static class InterviewSessionStore
    {
        private static readonly Dictionary<string, InterviewSession> _sessions = new Dictionary<string, InterviewSession>();
        private static readonly object _lock = new object();

        public static void Store(InterviewSession session)
        {
            lock (_lock)
            {
                _sessions[session.SessionId] = session;
            }
        }

        public static InterviewSession Get(string sessionId)
        {
            lock (_lock)
            {
                _sessions.TryGetValue(sessionId, out var session);
                return session;
            }
        }

        public static void Remove(string sessionId)
        {
            lock (_lock)
            {
                _sessions.Remove(sessionId);
            }
        }
    }
}