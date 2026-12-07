using System;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Mock Interview Engine with STAR evaluation and adaptive questioning.
    /// </summary>
    public static class MockInterviewEngine
    {
        /// <summary>
        /// Generates the first interview question based on role and track.
        /// </summary>
        public static InterviewQuestion GenerateOpeningQuestion(string role, string track, string resumeSummary)
        {
            var question = new InterviewQuestion
            {
                QuestionId = Guid.NewGuid().ToString("N").Substring(0, 8),
                Sequence = 1,
                Type = GetOpeningQuestionType(track),
                QuestionText = GetOpeningQuestionText(role, track),
                ExpectedTopics = GetExpectedTopics(track),
                Difficulty = "Medium",
                TimeLimitSeconds = 300,
                Metadata = new Dictionary<string, object>
                {
                    { "isOpening", true },
                    { "role", role },
                    { "track", track }
                }
            };

            return question;
        }

        /// <summary>
        /// Evaluates a candidate's answer using STAR method and generates next question.
        /// </summary>
        public static InterviewEvaluation EvaluateAnswer(InterviewSession session, string userAnswer)
        {
            var currentQuestion = session.CurrentQuestion;
            var evaluation = new InterviewEvaluation
            {
                QuestionId = currentQuestion.QuestionId,
                UserAnswer = userAnswer,
                Timestamp = DateTime.UtcNow
            };

            // STAR Analysis
            var starAnalysis = AnalyzeSTAR(userAnswer);
            evaluation.StarScores = starAnalysis;

            // Technical Accuracy (mock - in production would use AI)
            evaluation.TechnicalAccuracy = ScoreTechnicalAccuracy(userAnswer, currentQuestion.ExpectedTopics);

            // Communication Clarity
            evaluation.CommunicationClarity = ScoreCommunicationClarity(userAnswer);

            // Overall Score (weighted)
            evaluation.OverallScore = CalculateOverallScore(evaluation);

            // Generate feedback
            evaluation.Feedback = GenerateFeedback(evaluation, currentQuestion);

            // Determine next question
            evaluation.NextQuestion = GenerateNextQuestion(session, evaluation);

            // Update session
            session.Turns.Add(new InterviewTurn
            {
                TurnId = session.Turns.Count + 1,
                Question = currentQuestion,
                UserAnswer = userAnswer,
                Evaluation = evaluation,
                Timestamp = DateTime.UtcNow
            });

            session.CurrentQuestion = evaluation.NextQuestion;

            return evaluation;
        }

        /// <summary>
        /// Analyzes answer using STAR framework (Situation, Task, Action, Result).
        /// </summary>
        private static StarAnalysis AnalyzeSTAR(string answer)
        {
            var analysis = new StarAnalysis();
            var lower = answer.ToLowerInvariant();

            // Situation indicators
            analysis.SituationPresent = lower.Contains("situation") || lower.Contains("context") || 
                lower.Contains("background") || lower.Contains("when i was") || lower.Contains("in my previous");

            // Task indicators
            analysis.TaskPresent = lower.Contains("task") || lower.Contains("objective") || 
                lower.Contains("goal") || lower.Contains("responsible for") || lower.Contains("needed to");

            // Action indicators (strongest signal)
            var actionKeywords = new[] { "i developed", "i built", "i created", "i implemented", "i designed", 
                "i led", "i managed", "i optimized", "i refactored", "i automated", "i solved", "i fixed" };
            analysis.ActionPresent = actionKeywords.Any(k => lower.Contains(k));
            analysis.ActionStrength = actionKeywords.Count(k => lower.Contains(k));

            // Result indicators
            analysis.ResultPresent = lower.Contains("result") || lower.Contains("outcome") || 
                lower.Contains("achieved") || lower.Contains("improved") || lower.Contains("reduced") || 
                lower.Contains("increased") || lower.Contains("%") || lower.Contains("saved");

            // Quantified results
            analysis.HasQuantifiedResults = System.Text.RegularExpressions.Regex.IsMatch(answer, @"\d+(\.\d+)?\s*%|\$\d+|\d+\s*(hours|days|weeks|months)");

            analysis.CompletenessScore = CalculateSTARCompleteness(analysis);

            return analysis;
        }

        private static int CalculateSTARCompleteness(StarAnalysis analysis)
        {
            int score = 0;
            if (analysis.SituationPresent) score += 20;
            if (analysis.TaskPresent) score += 20;
            if (analysis.ActionPresent) score += 30;
            if (analysis.ResultPresent) score += 30;
            if (analysis.HasQuantifiedResults) score += 20; // Bonus
            return Math.Min(100, score);
        }

        private static double ScoreTechnicalAccuracy(string answer, List<string> expectedTopics)
        {
            if (expectedTopics == null || expectedTopics.Count == 0) return 70.0;

            var lower = answer.ToLowerInvariant();
            int matches = 0;
            foreach (var topic in expectedTopics)
            {
                if (lower.Contains(topic.ToLowerInvariant())) matches++;
            }
            return Math.Min(100, 40 + (matches * 100.0 / expectedTopics.Count) * 0.6);
        }

        private static double ScoreCommunicationClarity(string answer)
        {
            // Simple heuristics for communication quality
            int wordCount = answer.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
            int sentenceCount = answer.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            
            if (sentenceCount == 0) return 30.0;
            
            double avgWordsPerSentence = wordCount / (double)sentenceCount;
            
            // Ideal: 15-25 words per sentence
            if (avgWordsPerSentence >= 15 && avgWordsPerSentence <= 25) return 90.0;
            if (avgWordsPerSentence >= 10 && avgWordsPerSentence <= 30) return 75.0;
            if (avgWordsPerSentence >= 5 && avgWordsPerSentence <= 40) return 60.0;
            return 45.0;
        }

        private static double CalculateOverallScore(InterviewEvaluation eval)
        {
            return Math.Round(
                (eval.StarScores.CompletenessScore * 0.4) +
                (eval.TechnicalAccuracy * 0.35) +
                (eval.CommunicationClarity * 0.25), 1);
        }

        private static string GenerateFeedback(InterviewEvaluation eval, InterviewQuestion question)
        {
            var feedback = new List<string>();

            if (eval.StarScores.CompletenessScore < 50)
            {
                feedback.Add("Try using the STAR method: clearly describe the Situation, your Task, the Actions you took, and the Results achieved.");
            }
            else if (eval.StarScores.CompletenessScore < 75)
            {
                feedback.Add("Good STAR structure! Consider adding more quantified results (percentages, time saved, revenue impact).");
            }
            else
            {
                feedback.Add("Excellent STAR response with clear situation, action, and quantified results.");
            }

            if (eval.TechnicalAccuracy < 60)
            {
                feedback.Add($"Consider diving deeper into {string.Join(", ", question.ExpectedTopics.Take(2))} for stronger technical demonstration.");
            }

            if (eval.CommunicationClarity < 60)
            {
                feedback.Add("Try to structure answers in clear, concise sentences. Avoid overly long explanations.");
            }

            return string.Join(" ", feedback);
        }

        private static InterviewQuestion GenerateNextQuestion(InterviewSession session, InterviewEvaluation eval)
        {
            int turn = session.Turns.Count + 1;
            var track = session.Track;
            var role = session.Role;

            // Adaptive difficulty based on performance
            string difficulty = "Medium";
            if (eval.OverallScore >= 85) difficulty = "Hard";
            else if (eval.OverallScore < 60) difficulty = "Easy";

            // Question type rotation
            string type;
            if (turn <= 2) type = "Behavioral";
            else if (turn <= 4) type = "Technical";
            else if (turn <= 6) type = "System Design";
            else type = "Behavioral";

            var nextQuestion = new InterviewQuestion
            {
                QuestionId = Guid.NewGuid().ToString("N").Substring(0, 8),
                Sequence = turn,
                Type = type,
                QuestionText = GetQuestionText(type, track, role, difficulty),
                ExpectedTopics = GetExpectedTopicsForType(type, track),
                Difficulty = difficulty,
                TimeLimitSeconds = type == "System Design" ? 600 : 300,
                Metadata = new Dictionary<string, object>
                {
                    { "adaptiveDifficulty", true },
                    { "previousScore", eval.OverallScore }
                }
            };

            return nextQuestion;
        }

        // Helper methods for question generation
        private static string GetOpeningQuestionType(string track)
        {
            return track switch
            {
                "Technical" => "Technical",
                "System Design" => "System Design",
                "Behavioral" => "Behavioral",
                _ => "Behavioral"
            };
        }

        private static string GetOpeningQuestionText(string role, string track)
        {
            return track switch
            {
                "Technical" => $"Walk me through a challenging technical problem you solved recently in your {role} role. What was the problem, your approach, and the outcome?",
                "System Design" => $"Design a scalable system for a {role}-relevant use case. Start with requirements clarification.",
                "Behavioral" => $"Tell me about a time you faced a significant challenge in a project. How did you handle it and what did you learn?",
                _ => "Walk me through a project you're most proud of. What was your role and what was the impact?"
            };
        }

        private static List<string> GetExpectedTopics(string track)
        {
            return track switch
            {
                "Technical" => new List<string> { "problem solving", "debugging", "optimization", "architecture", "trade-offs" },
                "System Design" => new List<string> { "scalability", "availability", "consistency", "partitioning", "caching", "load balancing" },
                "Behavioral" => new List<string> { "leadership", "conflict resolution", "learning", "collaboration", "ownership" },
                _ => new List<string> { "problem solving", "collaboration", "learning" }
            };
        }

        private static string GetQuestionText(string type, string track, string role, string difficulty)
        {
            var questions = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>
            {
                ["Technical"] = new Dictionary<string, Dictionary<string, string>>
                {
                    ["Easy"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Explain the difference between synchronous and asynchronous processing. When would you use each?",
                        ["Frontend"] = "How does the virtual DOM work in React? What are its benefits?",
                        ["Full Stack"] = "What is REST? How does it differ from GraphQL?",
                        ["Mobile"] = "Explain the mobile app lifecycle. How do you handle background tasks?",
                        ["DevOps"] = "What is CI/CD? Describe a typical pipeline."
                    },
                    ["Medium"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "How would you handle database connection pooling in a high-concurrency microservice?",
                        ["Frontend"] = "Explain React's reconciliation algorithm. How do keys help performance?",
                        ["Full Stack"] = "Design a rate limiter for a distributed API gateway. What algorithms would you consider?",
                        ["Mobile"] = "How do you optimize mobile app startup time and memory usage?",
                        ["DevOps"] = "How would you implement blue-green deployment with zero downtime?"
                    },
                    ["Hard"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Design a distributed caching layer with cache invalidation strategies for a write-heavy workload.",
                        ["Frontend"] = "How would you implement a real-time collaborative editor (like Google Docs) in the browser?",
                        ["Full Stack"] = "Design a system to handle 1M concurrent WebSocket connections with message ordering guarantees.",
                        ["Mobile"] = "Architect an offline-first mobile app with conflict-free data synchronization.",
                        ["DevOps"] = "Design a self-healing Kubernetes infrastructure with automated failure detection and remediation."
                    }
                },
                ["System Design"] = new Dictionary<string, Dictionary<string, string>>
                {
                    ["Easy"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Design a URL shortener service like bit.ly. Focus on API design and database schema.",
                        ["Frontend"] = "Design a client-side state management architecture for a large React application.",
                        ["Full Stack"] = "Design a notification system that sends emails, SMS, and push notifications."
                    },
                    ["Medium"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Design a distributed rate limiter for an API gateway handling 100K req/s.",
                        ["Frontend"] = "Design a real-time collaborative whiteboard with conflict resolution.",
                        ["Full Stack"] = "Design a video streaming platform like YouTube (focus on encoding, CDN, adaptive bitrate)."
                    },
                    ["Hard"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Design a globally distributed, strongly consistent key-value store (like Spanner/CockroachDB).",
                        ["Frontend"] = "Design a real-time multiplayer game engine architecture with sub-100ms latency.",
                        ["Full Stack"] = "Design Uber's dispatch system: matching drivers to riders in real-time at global scale."
                    }
                },
                ["Behavioral"] = new Dictionary<string, Dictionary<string, string>>
                {
                    ["Easy"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Tell me about a time you had to learn a new technology quickly for a project.",
                        ["Frontend"] = "Describe a situation where you received critical feedback. How did you respond?",
                        ["Full Stack"] = "Tell me about a time you had to collaborate with a difficult team member.",
                        ["Mobile"] = "Give an example of when you had to make a decision with incomplete information.",
                        ["DevOps"] = "Describe a time you automated a manual process. What was the impact?"
                    },
                    ["Medium"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Tell me about a project where you had to make significant architectural changes mid-development.",
                        ["Frontend"] = "Describe a time you advocated for a technical decision that was initially unpopular.",
                        ["Full Stack"] = "Tell me about a time you had to balance technical debt vs. feature delivery.",
                        ["Mobile"] = "Give an example of when you mentored a junior developer through a complex problem.",
                        ["DevOps"] = "Describe a production incident you helped resolve. What was your role?"
                    },
                    ["Hard"] = new Dictionary<string, string>
                    {
                        ["Backend"] = "Tell me about a time you had to convince leadership to invest in technical debt reduction.",
                        ["Frontend"] = "Describe a situation where you had to sunset a feature or product. How did you handle it?",
                        ["Full Stack"] = "Tell me about a time you led a cross-functional initiative with competing priorities.",
                        ["Mobile"] = "Describe a situation where you identified a systemic issue and drove organizational change.",
                        ["DevOps"] = "Tell me about building a culture of reliability and ownership in an engineering team."
                    }
                }
            };

            // Get appropriate question
            if (questions.TryGetValue(type, out var trackDict) &&
                trackDict.TryGetValue(difficulty, out var roleDict) &&
                roleDict.TryGetValue(role, out var question))
            {
                return question;
            }

            // Fallback
            return "Describe a challenging project you worked on recently. What was your specific contribution?";
        }

        private static List<string> GetExpectedTopicsForType(string type, string track)
        {
            return type switch
            {
                "Technical" => track switch
                {
                    "Backend" => new List<string> { "concurrency", "database", "caching", "microservices", "api design" },
                    "Frontend" => new List<string> { "react", "state management", "performance", "accessibility", "testing" },
                    "Full Stack" => new List<string> { "architecture", "api design", "database", "deployment", "monitoring" },
                    "Mobile" => new List<string> { "ios/android", "offline sync", "performance", "native modules", "app store" },
                    "DevOps" => new List<string> { "kubernetes", "ci/cd", "monitoring", "infrastructure as code", "security" },
                    _ => new List<string> { "problem solving", "debugging", "optimization" }
                },
                "System Design" => new List<string> { "scalability", "availability", "consistency", "partitioning", "caching", "load balancing", "monitoring" },
                "Behavioral" => new List<string> { "leadership", "conflict resolution", "learning", "collaboration", "ownership", "communication" },
                _ => new List<string> { "problem solving", "communication" }
            };
        }
    }

    // DTOs
    public class InterviewSession
    {
        public string SessionId { get; set; }
        public string Role { get; set; }
        public string Track { get; set; }
        public string ResumeSummary { get; set; }
        public InterviewQuestion CurrentQuestion { get; set; }
        public List<InterviewTurn> Turns { get; set; } = new List<InterviewTurn>();
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public double AverageScore { get; set; }
    }

    public class InterviewQuestion
    {
        public string QuestionId { get; set; }
        public int Sequence { get; set; }
        public string Type { get; set; } // Behavioral, Technical, System Design
        public string QuestionText { get; set; }
        public List<string> ExpectedTopics { get; set; } = new List<string>();
        public string Difficulty { get; set; } // Easy, Medium, Hard
        public int TimeLimitSeconds { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }

    public class InterviewTurn
    {
        public int TurnId { get; set; }
        public InterviewQuestion Question { get; set; }
        public string UserAnswer { get; set; }
        public InterviewEvaluation Evaluation { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class InterviewEvaluation
    {
        public string QuestionId { get; set; }
        public string UserAnswer { get; set; }
        public StarAnalysis StarScores { get; set; } = new StarAnalysis();
        public double TechnicalAccuracy { get; set; }
        public double CommunicationClarity { get; set; }
        public double OverallScore { get; set; }
        public string Feedback { get; set; }
        public InterviewQuestion NextQuestion { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class StarAnalysis
    {
        public bool SituationPresent { get; set; }
        public bool TaskPresent { get; set; }
        public bool ActionPresent { get; set; }
        public int ActionStrength { get; set; }
        public bool ResultPresent { get; set; }
        public bool HasQuantifiedResults { get; set; }
        public int CompletenessScore { get; set; } // 0-100
    }
}