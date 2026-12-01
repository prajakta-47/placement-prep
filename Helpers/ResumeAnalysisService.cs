using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace PlacementPrep.Helpers
{
    public static class ResumeAnalysisService
    {
        public static ParsedResumeRecord ParseAndEvaluateFile(string filePath, string originalFileName, string targetRole, out string warningMessage)
        {
            warningMessage = null;
            string role = string.IsNullOrWhiteSpace(targetRole) ? "Full Stack Software Engineer" : targetRole.Trim();
            string ext = Path.GetExtension(originalFileName ?? filePath ?? string.Empty).ToLowerInvariant();
            string mimeType;
            string extractedText = ResumeParserHelper.ExtractTextFromFile(filePath, out mimeType);

            string systemPrompt =
                "You are an expert technical recruiter and ATS Resume Parser. Extract structured candidate information and evaluate ATS readiness for the Target Role.\n" +
                "Return STRICT JSON with keys:\n" +
                "candidateName (string),\n" +
                "email (string),\n" +
                "phone (string),\n" +
                "location (string),\n" +
                "linkedIn (string),\n" +
                "experienceYearsLabel (string, e.g. 'Fresher' or '2+ YOE'),\n" +
                "summary (string, 2-3 sentence professional summary),\n" +
                "parsabilityScore (int 0..100),\n" +
                "atsMatchScore (int 0..100),\n" +
                "atsVerdict (string, e.g. 'Strong Match', 'Good Match', 'Needs Tailoring'),\n" +
                "education (array of { degree, institution, period, scoreOrCgpa }),\n" +
                "experience (array of { role, company, period, bullets: [string] }),\n" +
                "skills (array of strings),\n" +
                "matchedSkills (array of strings),\n" +
                "missingKeywords (array of strings),\n" +
                "strengths (array of strings),\n" +
                "improvements (array of strings),\n" +
                "actionPlan (array of strings).";

            string userPrompt = string.Format(
                "Target Role: {0}\nFilename: {1}\n\n{2}",
                role,
                originalFileName,
                string.IsNullOrWhiteSpace(extractedText) ? "Parse the attached resume document." : "Resume Text:\n" + extractedText);

            GeminiResult result;
            if (ext == ".pdf" && File.Exists(filePath))
            {
                byte[] pdfBytes = File.ReadAllBytes(filePath);
                result = GeminiService.GenerateWithDocument(systemPrompt, userPrompt, pdfBytes, "application/pdf", temperature: 0.2, maxTokens: 2500, expectJson: true);
            }
            else
            {
                result = GeminiService.GenerateText(systemPrompt, userPrompt, temperature: 0.2, maxTokens: 2500, expectJson: true);
            }

            var record = new ParsedResumeRecord
            {
                ResumeId = "RES-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant(),
                FileName = originalFileName,
                SavedPath = filePath,
                UploadedAt = DateTime.UtcNow,
                TargetRole = role,
                RawText = extractedText
            };

            if (result.Success)
            {
                if (!TryPopulateFromJson(record, result.Content))
                {
                    warningMessage = "Gemini returned non-standard JSON; showing extracted text fallback.";
                    PopulateFallbackRecord(record, extractedText);
                }
            }
            else
            {
                warningMessage = result.ErrorMessage;
                PopulateFallbackRecord(record, extractedText);
            }

            StudentProgressStore.SaveResume(record);
            return record;
        }

        public static ParsedResumeRecord EvaluateTextForRole(ParsedResumeRecord existing, string targetRole, out string warningMessage)
        {
            warningMessage = null;
            if (existing == null) return null;

            string role = string.IsNullOrWhiteSpace(targetRole) ? existing.TargetRole : targetRole.Trim();
            if (!string.IsNullOrWhiteSpace(existing.SavedPath) && File.Exists(existing.SavedPath))
            {
                var updated = ParseAndEvaluateFile(existing.SavedPath, existing.FileName, role, out warningMessage);
                updated.ResumeId = existing.ResumeId;
                StudentProgressStore.SaveResume(updated);
                return updated;
            }

            string resumeSummaryText = string.Format(
                "Name: {0}\nSummary: {1}\nSkills: {2}\nExperience: {3}\nEducation: {4}\nRaw: {5}",
                existing.CandidateName,
                existing.Summary,
                string.Join(", ", existing.Skills ?? new List<string>()),
                string.Join(" | ", (existing.Experience ?? new List<ResumeExperienceItem>()).Select(e => e.Role + " at " + e.Company + ": " + string.Join("; ", e.Bullets ?? new List<string>()))),
                string.Join(" | ", (existing.Education ?? new List<ResumeEducationItem>()).Select(e => e.Degree + " at " + e.Institution)),
                existing.RawText ?? string.Empty);

            string systemPrompt =
                "You are an expert ATS evaluator. Evaluate the candidate resume against the Target Role and return STRICT JSON with keys:\n" +
                "atsMatchScore (int 0..100), atsVerdict (string), matchedSkills (array of strings), missingKeywords (array of strings), " +
                "strengths (array of strings), improvements (array of strings), actionPlan (array of strings).";

            var result = GeminiService.GenerateText(
                systemPrompt,
                "Target Role: " + role + "\n\nResume:\n" + resumeSummaryText,
                temperature: 0.2,
                maxTokens: 1500,
                expectJson: true);

            existing.TargetRole = role;
            if (result.Success)
            {
                try
                {
                    var obj = JObject.Parse(result.Content);
                    existing.AtsMatchScore = Math.Max(0, Math.Min(100, obj["atsMatchScore"]?.Value<int?>() ?? existing.AtsMatchScore));
                    existing.AtsVerdict = obj["atsVerdict"]?.ToString() ?? existing.AtsVerdict;
                    existing.MatchedSkills = obj["matchedSkills"]?.ToObject<List<string>>() ?? existing.MatchedSkills;
                    existing.MissingKeywords = obj["missingKeywords"]?.ToObject<List<string>>() ?? existing.MissingKeywords;
                    existing.Strengths = obj["strengths"]?.ToObject<List<string>>() ?? existing.Strengths;
                    existing.Improvements = obj["improvements"]?.ToObject<List<string>>() ?? existing.Improvements;
                    existing.ActionPlan = obj["actionPlan"]?.ToObject<List<string>>() ?? existing.ActionPlan;
                }
                catch
                {
                    warningMessage = "Could not parse Gemini re-analysis JSON.";
                }
            }
            else
            {
                warningMessage = result.ErrorMessage;
            }

            StudentProgressStore.SaveResume(existing);
            return existing;
        }

        private static bool TryPopulateFromJson(ParsedResumeRecord record, string jsonText)
        {
            try
            {
                var obj = JObject.Parse(jsonText);
                record.CandidateName = obj["candidateName"]?.ToString() ?? "Candidate";
                record.Email = obj["email"]?.ToString() ?? "";
                record.Phone = obj["phone"]?.ToString() ?? "";
                record.Location = obj["location"]?.ToString() ?? "";
                record.LinkedIn = obj["linkedIn"]?.ToString() ?? "";
                record.ExperienceYearsLabel = obj["experienceYearsLabel"]?.ToString() ?? "Campus Candidate";
                record.Summary = obj["summary"]?.ToString() ?? "";
                record.ParsabilityScore = Math.Max(0, Math.Min(100, obj["parsabilityScore"]?.Value<int?>() ?? 85));
                record.AtsMatchScore = Math.Max(0, Math.Min(100, obj["atsMatchScore"]?.Value<int?>() ?? 78));
                record.AtsVerdict = obj["atsVerdict"]?.ToString() ?? (record.AtsMatchScore >= 80 ? "Strong Match" : "Good Match");

                record.Skills = obj["skills"]?.ToObject<List<string>>() ?? new List<string>();
                record.MatchedSkills = obj["matchedSkills"]?.ToObject<List<string>>() ?? new List<string>();
                record.MissingKeywords = obj["missingKeywords"]?.ToObject<List<string>>() ?? new List<string>();
                record.Strengths = obj["strengths"]?.ToObject<List<string>>() ?? new List<string>();
                record.Improvements = obj["improvements"]?.ToObject<List<string>>() ?? new List<string>();
                record.ActionPlan = obj["actionPlan"]?.ToObject<List<string>>() ?? new List<string>();

                var eduArr = obj["education"] as JArray;
                if (eduArr != null)
                {
                    foreach (var item in eduArr)
                    {
                        record.Education.Add(new ResumeEducationItem
                        {
                            Degree = item["degree"]?.ToString() ?? "",
                            Institution = item["institution"]?.ToString() ?? "",
                            Period = item["period"]?.ToString() ?? "",
                            ScoreOrCgpa = item["scoreOrCgpa"]?.ToString() ?? ""
                        });
                    }
                }

                var expArr = obj["experience"] as JArray;
                if (expArr != null)
                {
                    foreach (var item in expArr)
                    {
                        record.Experience.Add(new ResumeExperienceItem
                        {
                            Role = item["role"]?.ToString() ?? "",
                            Company = item["company"]?.ToString() ?? "",
                            Period = item["period"]?.ToString() ?? "",
                            Bullets = item["bullets"]?.ToObject<List<string>>() ?? new List<string>()
                        });
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void PopulateFallbackRecord(ParsedResumeRecord record, string extractedText)
        {
            record.CandidateName = Path.GetFileNameWithoutExtension(record.FileName ?? "Candidate Resume").Replace("_", " ");
            record.Email = "candidate@placementprep.local";
            record.Phone = "";
            record.Location = "Campus Profile";
            record.ExperienceYearsLabel = "Parsed Offline";
            record.Summary = string.IsNullOrWhiteSpace(extractedText)
                ? "Uploaded document saved. Configure GeminiApiKey in Web.config for full AI parsing and ATS scoring."
                : (extractedText.Length > 320 ? extractedText.Substring(0, 320) + "..." : extractedText);
            record.ParsabilityScore = string.IsNullOrWhiteSpace(extractedText) ? 60 : 82;
            record.AtsMatchScore = 72;
            record.AtsVerdict = "Pending AI Key";

            var knownSkills = new[] { "C#", "Java", "Python", "JavaScript", "TypeScript", "React", "ASP.NET", "SQL", "Docker", "AWS", "Git", "Node.js", "C++" };
            foreach (var sk in knownSkills)
            {
                if (!string.IsNullOrWhiteSpace(extractedText) && extractedText.IndexOf(sk, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    record.Skills.Add(sk);
                    record.MatchedSkills.Add(sk);
                }
            }
            if (record.Skills.Count == 0)
            {
                record.Skills.AddRange(new[] { "C#", "SQL Server", "Git" });
                record.MatchedSkills.AddRange(new[] { "C#", "SQL Server" });
            }

            record.MissingKeywords.AddRange(new[] { "Docker", "System Design", "CI/CD" });
            record.Strengths.Add("Resume file uploaded and stored for ATS review.");
            record.Improvements.Add("Add your Google AI Studio GeminiApiKey in Web.config to unlock full AI parsing & tailored bullet rewrites.");
            record.ActionPlan.Add("Configure GeminiApiKey in Web.config and click Re-Analyze.");
        }
    }
}
