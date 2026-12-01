using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using Newtonsoft.Json.Linq;
using PlacementPrep.Helpers;
using PlacementPrep.Models;

namespace PlacementPrep
{
    public partial class LiveInterview : System.Web.UI.Page
    {
        protected string InitialMode { get; private set; }
        protected string InitialRole { get; private set; }
        protected bool IsGeminiConfigured { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            IsGeminiConfigured = GeminiService.IsConfigured();
            InitialMode = NormalizeMode(Request.QueryString["mode"]);
            InitialRole = Request.QueryString["role"];
            if (string.IsNullOrWhiteSpace(InitialRole))
            {
                InitialRole = Session["TargetInterviewRole"] as string ?? "Full Stack Software Engineer";
            }

            if (!IsPostBack)
            {
                lblModeTitle.Text = GetModeDisplayName(InitialMode) + " • " + InitialRole;
                lblInterviewerHeader.Text = "Dr. Sarah Chen • Google Gemini AI";
                pnlApiMissingWarning.Visible = !IsGeminiConfigured;
            }
        }

        private static string NormalizeMode(string rawMode)
        {
            switch ((rawMode ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "behavioral":
                    return "behavioral";
                case "systemdesign":
                    return "systemdesign";
                case "business":
                case "businesscase":
                    return "business";
                case "technical":
                default:
                    return "technical";
            }
        }

        private static string GetModeDisplayName(string mode)
        {
            switch (mode)
            {
                case "behavioral":
                    return "Behavioral & Culture Fit (STAR)";
                case "systemdesign":
                    return "System Design & Architecture";
                case "business":
                    return "Business Case & Problem Solving";
                default:
                    return "Technical Core & Algorithmic Design";
            }
        }

        [WebMethod(EnableSession = true)]
        public static object StartInterview(string mode, string targetRole)
        {
            string normalizedMode = NormalizeMode(mode);
            string role = string.IsNullOrWhiteSpace(targetRole)
                ? (HttpContext.Current?.Session?["TargetInterviewRole"] as string ?? "Full Stack Software Engineer")
                : targetRole.Trim();

            var sessionId = "INT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant();
            var modeDisplay = GetModeDisplayName(normalizedMode);

            var record = new InterviewSessionRecord
            {
                SessionId = sessionId,
                Mode = normalizedMode,
                ModeDisplayName = modeDisplay,
                TargetRole = role,
                InterviewerName = "Dr. Sarah Chen",
                StartedAt = DateTime.UtcNow,
                IsEnded = false,
                ConceptsTotal = 10
            };

            string resumeContext = BuildResumeContextSnippet();
            string basePrompt = AIConfigDataStore.GetModule("PROMPT-MOCK")?.SystemPromptText ??
                "You are Dr. Sarah Chen, a Senior Principal Engineer conducting a realistic placement interview.";

            string systemPrompt = string.Format(
                "{0}\n\nInterview Mode: {1}\nTarget Role: {2}\n{3}\n" +
                "Rules:\n" +
                "1. You are the AI Interviewer. Always ask ONE focused, clear interview question at a time.\n" +
                "2. Never end the interview on your own — the student controls when to end the interview. Keep asking relevant follow-ups or progressing through stages (1: Warmup/Intro, 2: Core Depth, 3: Trade-offs/Edge Cases, 4: Advanced Scenarios).\n" +
                "3. Keep each interviewer turn concise (2-4 sentences) so it reads and speaks naturally.\n" +
                "4. Return strict JSON with keys: questionText (string), stageNumber (int 1..4), stageLabel (string).",
                basePrompt, modeDisplay, role, resumeContext);

            string openingUserPrompt = string.Format(
                "Begin the {0} interview for a candidate targeting {1}. Greet them briefly as Dr. Sarah Chen and ask your opening question (Stage 1).",
                modeDisplay, role);

            var result = GeminiService.GenerateText(systemPrompt, openingUserPrompt, temperature: 0.6, maxTokens: 512, expectJson: true);
            if (!result.Success)
            {
                return new
                {
                    success = false,
                    isKeyMissing = result.IsKeyMissing,
                    errorMessage = result.ErrorMessage,
                    sessionId = sessionId,
                    modeDisplay = modeDisplay,
                    targetRole = role
                };
            }

            string questionText = result.Content;
            int stageNumber = 1;
            string stageLabel = "Introduction & Warm-up";
            try
            {
                var obj = JObject.Parse(result.Content);
                questionText = obj["questionText"]?.ToString() ?? result.Content;
                stageNumber = obj["stageNumber"]?.Value<int?>() ?? 1;
                stageLabel = obj["stageLabel"]?.ToString() ?? stageLabel;
            }
            catch
            {
                // Fallback to raw text if Gemini returned plain text
            }

            record.Turns.Add(new InterviewTurnRecord
            {
                Speaker = "Interviewer",
                Timestamp = "00:00",
                Text = questionText
            });

            StudentProgressStore.SaveInterview(record);
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["ActiveInterviewSessionId"] = sessionId;
            }

            return new
            {
                success = true,
                sessionId = sessionId,
                modeDisplay = modeDisplay,
                targetRole = role,
                interviewerName = record.InterviewerName,
                questionText = questionText,
                timestamp = "00:00",
                stageNumber = stageNumber,
                stageLabel = stageLabel,
                latencyMs = result.LatencyMs
            };
        }

        [WebMethod(EnableSession = true)]
        public static object SubmitCandidateAnswer(string sessionId, string answerText, int elapsedSeconds, string notes)
        {
            if (string.IsNullOrWhiteSpace(answerText))
            {
                return new { success = false, errorMessage = "Please enter or dictate your answer before sending." };
            }

            var record = StudentProgressStore.GetInterview(sessionId);
            if (record == null)
            {
                return new { success = false, errorMessage = "Interview session not found. Please restart the interview." };
            }

            if (record.IsEnded)
            {
                return new { success = false, errorMessage = "This interview session has already been concluded." };
            }

            string formattedTime = FormatDuration(elapsedSeconds);
            record.DurationSeconds = Math.Max(record.DurationSeconds, elapsedSeconds);
            record.ScratchpadNotes = notes;
            record.Turns.Add(new InterviewTurnRecord
            {
                Speaker = "Candidate",
                Timestamp = formattedTime,
                Text = answerText.Trim()
            });

            var geminiTurns = new List<GeminiChatTurn>();
            foreach (var t in record.Turns)
            {
                geminiTurns.Add(new GeminiChatTurn
                {
                    Role = string.Equals(t.Speaker, "Interviewer", StringComparison.OrdinalIgnoreCase) ? "model" : "user",
                    Text = t.Text
                });
            }

            string basePrompt = AIConfigDataStore.GetModule("PROMPT-MOCK")?.SystemPromptText ??
                "You are Dr. Sarah Chen, a Senior Principal Engineer conducting a placement mock interview.";

            int candidateTurnCount = record.Turns.Count(t => string.Equals(t.Speaker, "Candidate", StringComparison.OrdinalIgnoreCase));
            string systemPrompt = string.Format(
                "{0}\n\nInterview Mode: {1}\nTarget Role: {2}\nCandidate Turn Count: {3}\n{4}\n" +
                "Instructions:\n" +
                "1. Evaluate the candidate's latest answer briefly and ask the next logical follow-up or next-stage interview question.\n" +
                "2. NEVER terminate the interview on your own; the student decides when to click End Interview.\n" +
                "3. Keep your spoken/written reply crisp (2-4 sentences).\n" +
                "4. Respond strictly as JSON with keys:\n" +
                "   interviewerReply (string), stageNumber (int 1..4), stageLabel (string), " +
                "   technicalAccuracy (int 0..100), clarityLabel (string: 'High'|'Moderate'|'Developing'), " +
                "   conceptsMatched (int 1..10), conceptsTotal (int, 10).",
                basePrompt, record.ModeDisplayName, record.TargetRole, candidateTurnCount, BuildResumeContextSnippet());

            var result = GeminiService.GenerateChatResponse(systemPrompt, geminiTurns, temperature: 0.6, maxTokens: 700, expectJson: true);
            if (!result.Success)
            {
                return new
                {
                    success = false,
                    isKeyMissing = result.IsKeyMissing,
                    errorMessage = result.ErrorMessage
                };
            }

            string reply = result.Content;
            int stageNum = Math.Min(4, Math.Max(1, (candidateTurnCount / 2) + 1));
            string stageLabel = GetDefaultStageLabel(record.Mode, stageNum);
            int accuracy = 82;
            string clarity = "High";
            int conceptsMatched = Math.Min(10, 4 + candidateTurnCount);
            int conceptsTotal = 10;

            try
            {
                var obj = JObject.Parse(result.Content);
                reply = obj["interviewerReply"]?.ToString() ?? result.Content;
                stageNum = obj["stageNumber"]?.Value<int?>() ?? stageNum;
                stageLabel = obj["stageLabel"]?.ToString() ?? stageLabel;
                accuracy = ClampScore(obj["technicalAccuracy"]?.Value<int?>() ?? accuracy);
                clarity = obj["clarityLabel"]?.ToString() ?? clarity;
                conceptsMatched = Math.Max(1, Math.Min(10, obj["conceptsMatched"]?.Value<int?>() ?? conceptsMatched));
                conceptsTotal = Math.Max(conceptsMatched, obj["conceptsTotal"]?.Value<int?>() ?? 10);
            }
            catch
            {
                // Keep plain-text reply fallback
            }

            int wordCount = record.Turns
                .Where(t => t.Speaker == "Candidate")
                .Sum(t => (t.Text ?? string.Empty).Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length);
            double minutes = Math.Max(0.4, elapsedSeconds / 60.0);
            int wpm = Math.Max(85, Math.Min(185, (int)Math.Round(wordCount / minutes)));

            record.TechnicalDepthScore = accuracy;
            record.ConceptsMatched = conceptsMatched;
            record.ConceptsTotal = conceptsTotal;
            record.PaceWpm = wpm;
            record.Turns.Add(new InterviewTurnRecord
            {
                Speaker = "Interviewer",
                Timestamp = formattedTime,
                Text = reply
            });

            StudentProgressStore.SaveInterview(record);

            return new
            {
                success = true,
                interviewerReply = reply,
                timestamp = formattedTime,
                stageNumber = stageNum,
                stageLabel = stageLabel,
                technicalAccuracy = accuracy,
                clarityLabel = clarity,
                conceptsMatched = conceptsMatched,
                conceptsTotal = conceptsTotal,
                wpm = wpm,
                latencyMs = result.LatencyMs
            };
        }

        [WebMethod(EnableSession = true)]
        public static object EndInterview(string sessionId, string notes, int elapsedSeconds)
        {
            var record = StudentProgressStore.GetInterview(sessionId);
            if (record == null)
            {
                return new { success = false, errorMessage = "No active interview session found." };
            }

            record.ScratchpadNotes = notes;
            record.DurationSeconds = Math.Max(record.DurationSeconds, elapsedSeconds);
            record.EndedAt = DateTime.UtcNow;
            record.IsEnded = true;

            int candidateTurns = record.Turns.Count(t => t.Speaker == "Candidate");
            string transcriptText = string.Join("\n", record.Turns.Select(t => string.Format("[{0}] {1}: {2}", t.Timestamp, t.Speaker, t.Text)));

            string evalSystemPrompt =
                "You are a senior hiring committee evaluator. Analyze the following mock interview transcript and candidate scratchpad notes.\n" +
                "Return STRICT JSON with keys:\n" +
                "overallScore (int 0..100),\n" +
                "clarityScore (int 0..100),\n" +
                "technicalDepthScore (int 0..100),\n" +
                "starScore (int 0..100),\n" +
                "activeListeningScore (int 0..100),\n" +
                "conceptsMatched (int 0..10),\n" +
                "conceptsTotal (int, 10),\n" +
                "verdict (string, e.g. 'Strong Hire', 'Hire', 'Leaning Hire', 'Needs Practice'),\n" +
                "executiveSummary (string, 2-3 sentences),\n" +
                "wrapUpMessage (string, 1-2 sentences from Dr. Sarah Chen thanking the candidate),\n" +
                "strengths (array of 2-3 concise strings),\n" +
                "improvements (array of 2-3 concise strings),\n" +
                "drillRecommendation (string, specific 15-min topic to practice next).";

            string evalUserPrompt = string.Format(
                "Interview Mode: {0}\nTarget Role: {1}\nDuration Seconds: {2}\nCandidate Responses: {3}\n\nTranscript:\n{4}\n\nCandidate Notes:\n{5}",
                record.ModeDisplayName, record.TargetRole, record.DurationSeconds, candidateTurns, transcriptText, notes ?? "(none)");

            var evalResult = GeminiService.GenerateText(evalSystemPrompt, evalUserPrompt, temperature: 0.3, maxTokens: 1024, expectJson: true);

            string wrapUpMessage = "Thank you for completing this simulation! Your full evaluation report has been generated and saved to your Feedback Hub.";
            if (evalResult.Success)
            {
                try
                {
                    var obj = JObject.Parse(evalResult.Content);
                    record.OverallScore = ClampScore(obj["overallScore"]?.Value<int?>() ?? 78);
                    record.ClarityScore = ClampScore(obj["clarityScore"]?.Value<int?>() ?? 80);
                    record.TechnicalDepthScore = ClampScore(obj["technicalDepthScore"]?.Value<int?>() ?? 78);
                    record.StarScore = ClampScore(obj["starScore"]?.Value<int?>() ?? 76);
                    record.ActiveListeningScore = ClampScore(obj["activeListeningScore"]?.Value<int?>() ?? 85);
                    record.ConceptsMatched = Math.Max(0, Math.Min(10, obj["conceptsMatched"]?.Value<int?>() ?? 7));
                    record.ConceptsTotal = Math.Max(record.ConceptsMatched, obj["conceptsTotal"]?.Value<int?>() ?? 10);
                    record.Verdict = obj["verdict"]?.ToString() ?? "Hire";
                    record.ExecutiveSummary = obj["executiveSummary"]?.ToString() ?? "Solid overall interview session.";
                    wrapUpMessage = obj["wrapUpMessage"]?.ToString() ?? wrapUpMessage;
                    record.Strengths = obj["strengths"]?.ToObject<List<string>>() ?? new List<string> { "Clear communication during technical walkthrough." };
                    record.Improvements = obj["improvements"]?.ToObject<List<string>>() ?? new List<string> { "Provide deeper edge-case and trade-off analysis." };
                    record.DrillRecommendation = obj["drillRecommendation"]?.ToString() ?? "Practice algorithmic complexity proofs and system trade-offs.";
                }
                catch
                {
                    ApplyFallbackEvaluation(record, candidateTurns);
                }
            }
            else
            {
                ApplyFallbackEvaluation(record, candidateTurns);
            }

            if (record.PaceWpm <= 0)
            {
                record.PaceWpm = 132;
            }
            record.DrillTargetUrl = record.Mode == "behavioral"
                ? "~/Student/InterviewPrep.aspx"
                : "~/Student/CodingProblems.aspx";

            record.Turns.Add(new InterviewTurnRecord
            {
                Speaker = "Interviewer",
                Timestamp = FormatDuration(record.DurationSeconds),
                Text = wrapUpMessage
            });

            StudentProgressStore.SaveInterview(record);
            if (HttpContext.Current?.Session != null)
            {
                HttpContext.Current.Session["LatestInterviewId"] = record.SessionId;
            }

            return new
            {
                success = true,
                aiEvaluated = evalResult.Success,
                warningMessage = evalResult.Success ? null : evalResult.ErrorMessage,
                sessionId = record.SessionId,
                modeDisplay = record.ModeDisplayName,
                durationFormatted = FormatDuration(record.DurationSeconds),
                overallScore = record.OverallScore,
                clarityScore = record.ClarityScore,
                technicalDepthScore = record.TechnicalDepthScore,
                starScore = record.StarScore,
                paceWpm = record.PaceWpm,
                conceptsMatched = record.ConceptsMatched,
                conceptsTotal = record.ConceptsTotal,
                verdict = record.Verdict,
                executiveSummary = record.ExecutiveSummary,
                wrapUpMessage = wrapUpMessage,
                strengths = record.Strengths,
                improvements = record.Improvements,
                feedbackReportUrl = VirtualPathUtility.ToAbsolute("~/Student/InterviewFeedback.aspx?sessionId=" + HttpUtility.UrlEncode(record.SessionId))
            };
        }

        private static void ApplyFallbackEvaluation(InterviewSessionRecord record, int candidateTurns)
        {
            int baseScore = candidateTurns == 0 ? 45 : Math.Min(88, 65 + candidateTurns * 5);
            record.OverallScore = baseScore;
            record.ClarityScore = Math.Min(90, baseScore + 2);
            record.TechnicalDepthScore = baseScore;
            record.StarScore = Math.Max(50, baseScore - 2);
            record.ActiveListeningScore = 84;
            record.ConceptsMatched = Math.Min(10, Math.Max(2, candidateTurns * 2));
            record.ConceptsTotal = 10;
            record.Verdict = candidateTurns == 0 ? "Incomplete Session" : (baseScore >= 80 ? "Strong Hire" : "Leaning Hire");
            record.ExecutiveSummary = candidateTurns == 0
                ? "Session ended before candidate answers were recorded. Complete at least 2-3 turns for full Gemini rubric evaluation."
                : "Completed " + candidateTurns + " interview turns. Configure GeminiApiKey in Web.config for detailed AI rubric feedback.";
            record.Strengths = new List<string>
            {
                "Participated in structured " + record.ModeDisplayName + " simulation."
            };
            record.Improvements = new List<string>
            {
                "Add more detailed trade-off and edge-case reasoning in responses."
            };
            record.DrillRecommendation = "Review core DSA and structured STAR response patterns.";
        }

        private static string BuildResumeContextSnippet()
        {
            var latestResume = StudentProgressStore.GetLatestResume();
            if (latestResume == null) return string.Empty;

            var skills = latestResume.Skills != null && latestResume.Skills.Count > 0
                ? string.Join(", ", latestResume.Skills.Take(12))
                : "General CS";
            return string.Format("Candidate Resume Context: Skills=[{0}]; Summary={1}", skills, latestResume.Summary ?? "");
        }

        private static string GetDefaultStageLabel(string mode, int stage)
        {
            if (mode == "behavioral")
            {
                switch (stage)
                {
                    case 1: return "Background & Motivation";
                    case 2: return "Leadership & Ownership";
                    case 3: return "Conflict & Adaptability";
                    default: return "Culture Alignment";
                }
            }

            switch (stage)
            {
                case 1: return "Introduction";
                case 2: return "Core Problem Solving";
                case 3: return "Architecture & Trade-offs";
                default: return "Deep-Dive Follow-up";
            }
        }

        private static int ClampScore(int val)
        {
            return Math.Max(0, Math.Min(100, val));
        }

        private static string FormatDuration(int totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            return string.Format("{0:D2}:{1:D2}", mins, secs);
        }
    }
}
