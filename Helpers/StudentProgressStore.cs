using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace PlacementPrep.Helpers
{
    [Serializable]
    public class InterviewTurnRecord
    {
        public string Speaker { get; set; } // "Interviewer" or "Candidate"
        public string Timestamp { get; set; }
        public string Text { get; set; }
    }

    [Serializable]
    public class InterviewSessionRecord
    {
        public string SessionId { get; set; }
        public string Mode { get; set; }
        public string ModeDisplayName { get; set; }
        public string TargetRole { get; set; }
        public string InterviewerName { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public int DurationSeconds { get; set; }
        public bool IsEnded { get; set; }
        public string ScratchpadNotes { get; set; }
        public List<InterviewTurnRecord> Turns { get; set; } = new List<InterviewTurnRecord>();
        public int OverallScore { get; set; }
        public int ClarityScore { get; set; }
        public int TechnicalDepthScore { get; set; }
        public int StarScore { get; set; }
        public int ActiveListeningScore { get; set; }
        public int PaceWpm { get; set; }
        public int ConceptsMatched { get; set; }
        public int ConceptsTotal { get; set; }
        public string Verdict { get; set; }
        public string ExecutiveSummary { get; set; }
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> Improvements { get; set; } = new List<string>();
        public string DrillRecommendation { get; set; }
        public string DrillTargetUrl { get; set; }
    }

    [Serializable]
    public class ParsedResumeRecord
    {
        public string ResumeId { get; set; }
        public string FileName { get; set; }
        public string SavedPath { get; set; }
        public DateTime UploadedAt { get; set; }
        public string TargetRole { get; set; }
        public string CandidateName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
        public string LinkedIn { get; set; }
        public string Summary { get; set; }
        public string ExperienceYearsLabel { get; set; }
        public int ParsabilityScore { get; set; }
        public int AtsMatchScore { get; set; }
        public string AtsVerdict { get; set; }
        public List<ResumeEducationItem> Education { get; set; } = new List<ResumeEducationItem>();
        public List<ResumeExperienceItem> Experience { get; set; } = new List<ResumeExperienceItem>();
        public List<string> Skills { get; set; } = new List<string>();
        public List<string> MatchedSkills { get; set; } = new List<string>();
        public List<string> MissingKeywords { get; set; } = new List<string>();
        public List<string> Strengths { get; set; } = new List<string>();
        public List<string> Improvements { get; set; } = new List<string>();
        public List<string> ActionPlan { get; set; } = new List<string>();
        public string RawText { get; set; }
    }

    [Serializable]
    public class ResumeEducationItem
    {
        public string Degree { get; set; }
        public string Institution { get; set; }
        public string Period { get; set; }
        public string ScoreOrCgpa { get; set; }
    }

    [Serializable]
    public class ResumeExperienceItem
    {
        public string Role { get; set; }
        public string Company { get; set; }
        public string Period { get; set; }
        public List<string> Bullets { get; set; } = new List<string>();
    }

    [Serializable]
    public class ResumeDraftModel
    {
        public string FullName { get; set; }
        public string TargetRole { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
        public string LinkedIn { get; set; }
        public string GitHub { get; set; }
        public string Summary { get; set; }
        public string Degree { get; set; }
        public string Institution { get; set; }
        public string GraduationYear { get; set; }
        public string Cgpa { get; set; }
        public string ExpRole1 { get; set; }
        public string ExpCompany1 { get; set; }
        public string ExpPeriod1 { get; set; }
        public string ExpBullets1 { get; set; }
        public string ProjectTitle1 { get; set; }
        public string ProjectTech1 { get; set; }
        public string ProjectBullets1 { get; set; }
        public string SkillsCsv { get; set; }
        public string Certifications { get; set; }
        public string TemplateStyle { get; set; }
    }

    [Serializable]
    public class TestAttemptQuestionResult
    {
        public int Number { get; set; }
        public int QuestionId { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public string Prompt { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
        public string UserChoice { get; set; }
        public string Explanation { get; set; }
        public string StatusClass { get; set; } // correct, incorrect, unanswered
    }

    [Serializable]
    public class TestAttemptRecord
    {
        public string AttemptId { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime CompletedAt { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectCount { get; set; }
        public int IncorrectCount { get; set; }
        public int UnansweredCount { get; set; }
        public int ScorePercent { get; set; }
        public int AccuracyPercent { get; set; }
        public int TimeTakenSeconds { get; set; }
        public int TotalAllowedSeconds { get; set; }
        public List<TestAttemptQuestionResult> Questions { get; set; } = new List<TestAttemptQuestionResult>();
    }

    [Serializable]
    public class CodingSubmissionRecord
    {
        public string SubmissionId { get; set; }
        public int ProblemId { get; set; }
        public string ProblemTitle { get; set; }
        public string Language { get; set; }
        public string Verdict { get; set; }
        public string Runtime { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    /// <summary>
    /// Thread-safe in-memory progress store (zero-DB session/application persistence)
    /// demonstrating ConcurrentDictionary, Dictionary, List, and HashSet collections.
    /// </summary>
    public static class StudentProgressStore
    {
        private static readonly ConcurrentDictionary<string, InterviewSessionRecord> Interviews =
            new ConcurrentDictionary<string, InterviewSessionRecord>(StringComparer.OrdinalIgnoreCase);

        private static readonly ConcurrentDictionary<string, ParsedResumeRecord> Resumes =
            new ConcurrentDictionary<string, ParsedResumeRecord>(StringComparer.OrdinalIgnoreCase);

        private static readonly ConcurrentDictionary<string, TestAttemptRecord> TestAttempts =
            new ConcurrentDictionary<string, TestAttemptRecord>(StringComparer.OrdinalIgnoreCase);

        private static readonly ConcurrentDictionary<string, List<CodingSubmissionRecord>> CodingSubmissions =
            new ConcurrentDictionary<string, List<CodingSubmissionRecord>>(StringComparer.OrdinalIgnoreCase);

        private static readonly object SyncLock = new object();

        public static void SaveInterview(InterviewSessionRecord record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.SessionId)) return;
            Interviews[record.SessionId] = record;
        }

        public static InterviewSessionRecord GetInterview(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId)) return null;
            return Interviews.TryGetValue(sessionId.Trim(), out var rec) ? rec : null;
        }

        public static List<InterviewSessionRecord> GetCompletedInterviews()
        {
            return Interviews.Values
                .Where(i => i.IsEnded)
                .OrderByDescending(i => i.EndedAt ?? i.StartedAt)
                .ToList();
        }

        public static InterviewSessionRecord GetLatestCompletedInterview()
        {
            return GetCompletedInterviews().FirstOrDefault();
        }

        public static void SaveResume(ParsedResumeRecord record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.ResumeId)) return;
            Resumes[record.ResumeId] = record;
        }

        public static ParsedResumeRecord GetResume(string resumeIdOrFileName)
        {
            if (string.IsNullOrWhiteSpace(resumeIdOrFileName)) return GetLatestResume();

            if (Resumes.TryGetValue(resumeIdOrFileName.Trim(), out var byId))
            {
                return byId;
            }

            return Resumes.Values
                .Where(r => string.Equals(r.FileName, resumeIdOrFileName.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(r => r.UploadedAt)
                .FirstOrDefault();
        }

        public static ParsedResumeRecord GetLatestResume()
        {
            return Resumes.Values
                .OrderByDescending(r => r.UploadedAt)
                .FirstOrDefault();
        }

        public static List<ParsedResumeRecord> GetAllResumes()
        {
            return Resumes.Values
                .OrderByDescending(r => r.UploadedAt)
                .ToList();
        }

        public static void SaveTestAttempt(TestAttemptRecord attempt)
        {
            if (attempt == null || string.IsNullOrWhiteSpace(attempt.AttemptId)) return;
            TestAttempts[attempt.AttemptId] = attempt;
        }

        public static TestAttemptRecord GetTestAttempt(string attemptId)
        {
            if (string.IsNullOrWhiteSpace(attemptId)) return GetLatestTestAttempt();
            return TestAttempts.TryGetValue(attemptId.Trim(), out var rec) ? rec : null;
        }

        public static TestAttemptRecord GetLatestTestAttempt()
        {
            return TestAttempts.Values
                .OrderByDescending(t => t.CompletedAt)
                .FirstOrDefault();
        }

        public static List<TestAttemptRecord> GetAllTestAttempts()
        {
            return TestAttempts.Values
                .OrderByDescending(t => t.CompletedAt)
                .ToList();
        }

        public static void RecordCodingSubmission(string userKey, CodingSubmissionRecord sub)
        {
            if (string.IsNullOrWhiteSpace(userKey)) userKey = "default";
            lock (SyncLock)
            {
                var list = CodingSubmissions.GetOrAdd(userKey, _ => new List<CodingSubmissionRecord>());
                list.Insert(0, sub);
            }
        }

        public static List<CodingSubmissionRecord> GetCodingSubmissions(string userKey)
        {
            if (string.IsNullOrWhiteSpace(userKey)) userKey = "default";
            lock (SyncLock)
            {
                return CodingSubmissions.TryGetValue(userKey, out var list)
                    ? new List<CodingSubmissionRecord>(list)
                    : new List<CodingSubmissionRecord>();
            }
        }

        public static HashSet<int> GetSolvedProblemIds(string userKey)
        {
            var solved = new HashSet<int>();
            foreach (var sub in GetCodingSubmissions(userKey))
            {
                if (string.Equals(sub.Verdict, "Accepted", StringComparison.OrdinalIgnoreCase))
                {
                    solved.Add(sub.ProblemId);
                }
            }
            return solved;
        }
    }
}
