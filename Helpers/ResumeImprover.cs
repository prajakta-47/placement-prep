using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// AI Resume Improver - rewrites sections with quantified impact statements.
    /// </summary>
    public static class ResumeImprover
    {
        private static readonly Random _random = new Random();
        
        private static readonly string[] _weakVerbs = new[]
        {
            "worked on", "helped with", "assisted", "participated in", "was involved in",
            "responsible for", "duties included", "handled", "managed", "did", "made"
        };

        private static readonly Dictionary<string, string[]> _strongVerbAlternatives = 
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                ["worked on"] = new[] { "developed", "engineered", "built", "created", "implemented" },
                ["helped with"] = new[] { "contributed to", "collaborated on", "supported", "enabled" },
                ["assisted"] = new[] { "facilitated", "supported", "enabled", "coordinated" },
                ["participated in"] = new[] { "contributed to", "played a key role in", "drove" },
                ["was involved in"] = new[] { "contributed to", "participated actively in", "spearheaded" },
                ["responsible for"] = new[] { "owned", "led", "managed", "oversaw", "directed" },
                ["duties included"] = new[] { "delivered", "executed", "implemented", "achieved" },
                ["handled"] = new[] { "managed", "processed", "resolved", "addressed" },
                ["managed"] = new[] { "led", "directed", "oversaw", "orchestrated", "spearheaded" },
                ["did"] = new[] { "executed", "implemented", "delivered", "produced", "created" },
                ["made"] = new[] { "built", "developed", "created", "designed", "engineered" }
            };

        private static readonly string[] _impactKeywords = new[]
        {
            "increased", "decreased", "reduced", "improved", "optimized", "accelerated",
            "streamlined", "automated", "saved", "generated", "delivered", "achieved",
            "launched", "scaled", "migrated", "refactored", "redesigned", "transformed"
        };

        private static readonly Dictionary<string, string[]> _quantificationPatterns = 
            new Dictionary<string, string[]>
            {
                ["performance"] = new[] { "% faster", "% latency reduction", "ms improvement", "throughput increase" },
                ["cost"] = new[] { "% cost reduction", "$ saved", "resource optimization", "budget reduction" },
                ["time"] = new[] { "% time saved", "hours saved", "days reduced", "deployment time cut" },
                ["scale"] = new[] { "users supported", "requests/sec", "concurrent connections", "data volume" },
                ["quality"] = new[] { "% bug reduction", "test coverage increase", "defect escape rate", "MTTR improvement" },
                ["revenue"] = new[] { "$ revenue generated", "% conversion increase", "ARR impact", "customer retention" }
            };

        /// <summary>
        /// Improves a resume section by adding quantified impact and strong action verbs.
        /// </summary>
        public static ResumeImprovementResult ImproveSection(string sectionName, string originalContent, string targetRole)
        {
            var result = new ResumeImprovementResult
            {
                SectionName = sectionName,
                OriginalContent = originalContent,
                TargetRole = targetRole
            };

            if (string.IsNullOrWhiteSpace(originalContent))
            {
                result.ImprovedContent = GenerateTemplate(sectionName, targetRole);
                result.Changes.Add(new ResumeChange
                {
                    Type = "Template Generated",
                    Description = "Section was empty. Generated a role-appropriate template.",
                    OriginalText = "",
                    ImprovedText = result.ImprovedContent
                });
                return result;
            }

            // Parse bullets
            var bullets = ParseBullets(originalContent);
            var improvedBullets = new List<ImprovedBullet>();

            foreach (var bullet in bullets)
            {
                var improved = ImproveBullet(bullet, targetRole);
                improvedBullets.Add(improved);
                
                if (improved.Changes.Count > 0)
                {
                    result.Changes.AddRange(improved.Changes);
                }
            }

            // Reconstruct improved content
            result.ImprovedContent = string.Join("\n", improvedBullets.Select(b => $"• {b.ImprovedText}"));
            result.Bullets = improvedBullets;
            result.OverallScore = CalculateOverallScore(improvedBullets);
            result.Strengths = IdentifyStrengths(improvedBullets);
            result.AreasForImprovement = IdentifyWeaknesses(improvedBullets, targetRole);

            return result;
        }

        /// <summary>
        /// Improves entire resume by processing all sections.
        /// </summary>
        public static FullResumeImprovement ImproveFullResume(Dictionary<string, string> sections, string targetRole)
        {
            var result = new FullResumeImprovement
            {
                TargetRole = targetRole,
                SectionResults = new Dictionary<string, ResumeImprovementResult>()
            };

            foreach (var section in sections)
            {
                result.SectionResults[section.Key] = ImproveSection(section.Key, section.Value, targetRole);
            }

            result.OverallATSScore = CalculateATSScore(result.SectionResults);
            result.Summary = GenerateSummary(result.SectionResults, targetRole);
            result.PriorityFixes = IdentifyPriorityFixes(result.SectionResults);

            return result;
        }

        private static List<string> ParseBullets(string content)
        {
            var bullets = new List<string>();
            
            // Split by common bullet markers
            var lines = content.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                // Remove bullet markers
                trimmed = Regex.Replace(trimmed, @"^[\s•\-\*\+]+", "").Trim();
                
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    bullets.Add(trimmed);
                }
            }

            return bullets;
        }

        private static ImprovedBullet ImproveBullet(string bullet, string targetRole)
        {
            var result = new ImprovedBullet
            {
                OriginalText = bullet,
                ImprovedText = bullet,
                Changes = new List<ResumeChange>()
            };

            var improved = bullet;
            bool modified = false;

            // 1. Replace weak verbs with strong alternatives
            foreach (var weakVerb in _weakVerbs)
            {
                var pattern = $@"\b{Regex.Escape(weakVerb)}\b";
                if (Regex.IsMatch(improved, pattern, RegexOptions.IgnoreCase))
                {
                    var alternatives = _strongVerbAlternatives[weakVerb];
                    var replacement = alternatives[_random.Next(alternatives.Length)];
                    improved = Regex.Replace(improved, pattern, replacement, RegexOptions.IgnoreCase);
                    modified = true;

                    result.Changes.Add(new ResumeChange
                    {
                        Type = "Verb Strengthening",
                        Description = $"Replaced weak verb '{weakVerb}' with '{replacement}'",
                        OriginalText = weakVerb,
                        ImprovedText = replacement
                    });
                }
            }

            // 2. Add quantification if missing
            if (!HasQuantification(improved))
            {
                var quantification = SuggestQuantification(improved, targetRole);
                if (!string.IsNullOrEmpty(quantification))
                {
                    improved = AddQuantification(improved, quantification);
                    modified = true;

                    result.Changes.Add(new ResumeChange
                    {
                        Type = "Quantification Added",
                        Description = $"Added quantified impact: {quantification}",
                        OriginalText = "",
                        ImprovedText = quantification
                    });
                }
            }

            // 3. Ensure STAR structure
            if (!HasSTARStructure(improved))
            {
                var starSuggestion = SuggestSTAR(improved, targetRole);
                if (!string.IsNullOrEmpty(starSuggestion))
                {
                    result.Changes.Add(new ResumeChange
                    {
                        Type = "STAR Structure",
                        Description = "Consider restructuring using STAR method: Situation, Task, Action, Result",
                        OriginalText = improved,
                        ImprovedText = starSuggestion
                    });
                }
            }

            // 4. Add relevant keywords for target role
            var missingKeywords = GetMissingKeywords(improved, targetRole);
            if (missingKeywords.Count > 0)
            {
                result.Changes.Add(new ResumeChange
                {
                    Type = "Keyword Optimization",
                    Description = $"Missing target role keywords: {string.Join(", ", missingKeywords.Take(3))}",
                    OriginalText = "",
                    ImprovedText = string.Join(", ", missingKeywords)
                });
            }

            // 5. Clean up formatting
            improved = CleanupFormatting(improved);

            result.ImprovedText = improved;
            result.WasModified = modified;

            return result;
        }

        private static bool HasQuantification(string text)
        {
            return Regex.IsMatch(text, @"\d+(\.\d+)?\s*%|\$\d+|\d+\s*(hours?|days?|weeks?|months?|years?|users?|requests?|transactions?)") ||
                   _impactKeywords.Any(k => text.ToLowerInvariant().Contains(k.ToLowerInvariant()));
        }

        private static string SuggestQuantification(string bullet, string targetRole)
        {
            var lower = bullet.ToLowerInvariant();

            // Determine context and suggest appropriate metric
            if (lower.Contains("performance") || lower.Contains("speed") || lower.Contains("latency"))
                return "X% faster / Yms latency reduction";
            if (lower.Contains("cost") || lower.Contains("budget") || lower.Contains("resource"))
                return "$X saved / Y% cost reduction";
            if (lower.Contains("time") || lower.Contains("deploy") || lower.Contains("build"))
                return "X% time saved / Y hours reduced";
            if (lower.Contains("user") || lower.Contains("customer") || lower.Contains("scale"))
                return "X% user growth / Y concurrent users";
            if (lower.Contains("bug") || lower.Contains("test") || lower.Contains("quality"))
                return "X% bug reduction / Y% test coverage";
            if (lower.Contains("revenue") || lower.Contains("sale") || lower.Contains("conversion"))
                return "$X revenue / Y% conversion increase";

            // Generic suggestions based on target role
            return targetRole switch
            {
                var r when r.Contains("Backend") => "X% latency reduction / Y requests/sec",
                var r when r.Contains("Frontend") => "X% load time improvement / Y% bundle size reduction",
                var r when r.Contains("DevOps") => "X% deployment time reduction / Y% uptime improvement",
                var r when r.Contains("Data") => "X% model accuracy improvement / Y% processing time reduction",
                var r when r.Contains("Mobile") => "X% app size reduction / Y% crash-free sessions",
                var r when r.Contains("Full Stack") => "X% feature delivery acceleration / Y% defect reduction",
                _ => "X% improvement / Y measurable outcome"
            };
        }

        private static string AddQuantification(string bullet, string quantification)
        {
            // Insert quantification naturally at the end or after action verb
            if (bullet.EndsWith(".") || bullet.EndsWith("!"))
            {
                return bullet.TrimEnd('.', '!') + $", achieving {quantification}.";
            }
            return bullet + $", resulting in {quantification}.";
        }

        private static bool HasSTARStructure(string text)
        {
            var lower = text.ToLowerInvariant();
            bool hasSituation = lower.Contains("situation") || lower.Contains("context") || lower.Contains("when") || lower.Contains("faced");
            bool hasTask = lower.Contains("task") || lower.Contains("objective") || lower.Contains("goal") || lower.Contains("needed to");
            bool hasAction = _impactKeywords.Any(k => lower.Contains(k)) || lower.Contains("implemented") || lower.Contains("developed") || lower.Contains("built");
            bool hasResult = HasQuantification(text) || lower.Contains("result") || lower.Contains("outcome") || lower.Contains("achieved");

            return hasSituation && hasTask && hasAction && hasResult;
        }

        private static string SuggestSTAR(string bullet, string targetRole)
        {
            return $"[Situation] Briefly describe context → [Task] Your specific responsibility → [Action] {bullet} → [Result] Add quantified outcome";
        }

        private static List<string> GetMissingKeywords(string bullet, string targetRole)
        {
            var roleKeywords = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Software Engineer"] = new List<string> { "scalable", "maintainable", "testable", "design patterns", "code review" },
                ["Senior Software Engineer"] = new List<string> { "architecture", "technical leadership", "mentoring", "system design", "trade-offs" },
                ["Backend Developer"] = new List<string> { "api", "database", "microservices", "caching", "concurrency" },
                ["Frontend Developer"] = new List<string> { "responsive", "accessible", "performance", "state management", "component" },
                ["Full Stack Developer"] = new List<string> { "end-to-end", "deployment", "ci/cd", "database", "api" },
                ["DevOps Engineer"] = new List<string> { "kubernetes", "terraform", "monitoring", "ci/cd", "infrastructure as code" },
                ["Data Scientist"] = new List<string> { "model", "pipeline", "feature engineering", "validation", "experiment" },
                ["ML Engineer"] = new List<string> { "model serving", "mlops", "feature store", "drift detection", "pipeline" },
                ["Mobile Developer"] = new List<string> { "offline", "push notifications", "app store", "performance", "native" },
                ["QA Engineer"] = new List<string> { "automation", "test strategy", "ci/cd integration", "regression", "performance testing" }
            };

            if (!roleKeywords.TryGetValue(targetRole, out var keywords))
                return new List<string>();

            var lower = bullet.ToLowerInvariant();
            return keywords.Where(k => !lower.Contains(k.ToLowerInvariant())).ToList();
        }

        private static string CleanupFormatting(string text)
        {
            // Ensure single space after periods
            text = Regex.Replace(text, @"\.(\S)", ". $1");
            // Remove double spaces
            text = Regex.Replace(text, @"\s{2,}", " ");
            // Ensure starts with capital
            if (text.Length > 0 && char.IsLower(text[0]))
            {
                text = char.ToUpper(text[0]) + text.Substring(1);
            }
            return text.Trim();
        }

        private static int CalculateOverallScore(List<ImprovedBullet> bullets)
        {
            if (bullets.Count == 0) return 0;

            int score = 0;
            foreach (var b in bullets)
            {
                int bulletScore = 50; // Base

                if (HasQuantification(b.ImprovedText)) bulletScore += 20;
                if (HasSTARStructure(b.ImprovedText)) bulletScore += 15;
                if (_impactKeywords.Any(k => b.ImprovedText.ToLowerInvariant().Contains(k))) bulletScore += 10;
                if (!b.ImprovedText.ToLowerInvariant().Contains("worked on") && !b.ImprovedText.ToLowerInvariant().Contains("responsible for")) bulletScore += 5;

                score += Math.Min(100, bulletScore);
            }

            return score / bullets.Count;
        }

        private static List<string> IdentifyStrengths(List<ImprovedBullet> bullets)
        {
            var strengths = new List<string>();

            int quantified = bullets.Count(b => HasQuantification(b.ImprovedText));
            int starCount = bullets.Count(b => HasSTARStructure(b.ImprovedText));
            int strongVerbs = bullets.Count(b => !b.ImprovedText.ToLowerInvariant().Contains("worked on") && !b.ImprovedText.ToLowerInvariant().Contains("responsible for"));

            if (quantified > bullets.Count * 0.6)
                strengths.Add($"Strong quantification: {quantified}/{bullets.Count} bullets have measurable outcomes");

            if (starCount > bullets.Count * 0.5)
                strengths.Add($"Good STAR structure: {starCount}/{bullets.Count} bullets follow STAR method");

            if (strongVerbs > bullets.Count * 0.7)
                strengths.Add($"Strong action verbs used consistently");

            return strengths;
        }

        private static List<string> IdentifyWeaknesses(List<ImprovedBullet> bullets, string targetRole)
        {
            var weaknesses = new List<string>();

            int noQuant = bullets.Count(b => !HasQuantification(b.ImprovedText));
            int noStar = bullets.Count(b => !HasSTARStructure(b.ImprovedText));
            int weakVerbs = bullets.Count(b => b.ImprovedText.ToLowerInvariant().Contains("worked on") || b.ImprovedText.ToLowerInvariant().Contains("responsible for"));

            if (noQuant > 0)
                weaknesses.Add($"{noQuant} bullets lack quantified results - add metrics, percentages, or dollar values");

            if (noStar > 0)
                weaknesses.Add($"{noStar} bullets could benefit from STAR structure (Situation, Task, Action, Result)");

            if (weakVerbs > 0)
                weaknesses.Add($"{weakVerbs} bullets use weak verbs - replace with strong action verbs");

            var missingKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var b in bullets)
            {
                foreach (var kw in GetMissingKeywords(b.ImprovedText, targetRole))
                    missingKeywords.Add(kw);
            }

            if (missingKeywords.Count > 0)
                weaknesses.Add($"Missing target role keywords: {string.Join(", ", missingKeywords.Take(5))}");

            return weaknesses;
        }

        private static int CalculateATSScore(Dictionary<string, ResumeImprovementResult> sections)
        {
            if (sections.Count == 0) return 0;

            int totalScore = 0;
            int sectionCount = 0;

            foreach (var section in sections)
            {
                if (section.Value.Bullets != null && section.Value.Bullets.Count > 0)
                {
                    totalScore += section.Value.OverallScore;
                    sectionCount++;
                }
            }

            return sectionCount > 0 ? totalScore / sectionCount : 0;
        }

        private static string GenerateSummary(Dictionary<string, ResumeImprovementResult> sections, string targetRole)
        {
            var totalBullets = sections.Values.Sum(s => s.Bullets?.Count ?? 0);
            var totalChanges = sections.Values.Sum(s => s.Changes?.Count ?? 0);
            var avgScore = sections.Values.Where(s => s.OverallScore > 0).Average(s => s.OverallScore);

            return $"Resume optimized for {targetRole}: {totalBullets} bullets across {sections.Count} sections improved. " +
                   $"{totalChanges} enhancements made. Average section score: {avgScore:F0}/100. " +
                   (avgScore >= 80 ? "Strong ATS readiness." : avgScore >= 60 ? "Good foundation, room for improvement." : "Significant improvements needed for ATS optimization.");
        }

        private static List<string> IdentifyPriorityFixes(Dictionary<string, ResumeImprovementResult> sections)
        {
            var fixes = new List<string>();

            foreach (var section in sections)
            {
                var criticalIssues = section.Value.Changes.Where(c => c.Type == "Quantification Added" || c.Type == "Verb Strengthening").Count();
                if (criticalIssues > 2)
                {
                    fixes.Add($"{section.Key}: {criticalIssues} high-impact improvements needed");
                }
            }

            return fixes;
        }

        private static string GenerateTemplate(string sectionName, string targetRole)
        {
            var templates = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Experience"] = new Dictionary<string, string>
                {
                    ["Software Engineer"] = "• Developed and maintained [X] microservices using [Tech Stack], serving [Y]M daily requests with 99.9% uptime\n• Optimized database queries reducing latency by [X]% and saving $[Y] annually\n• Implemented CI/CD pipelines reducing deployment time from [X]hrs to [Y]min\n• Mentored [X] junior engineers, conducting code reviews and establishing best practices",
                    ["Senior Software Engineer"] = "• Architected [system] serving [X]M users with [Y]% availability across [Z] regions\n• Led migration from monolith to microservices, reducing deployment risk by [X]%\n• Established technical standards adopted by [X] teams across the organization\n• Drove [X]% performance improvement through caching, query optimization, and async processing",
                    ["Backend Developer"] = "• Built RESTful APIs handling [X]K req/sec with [Y]ms p99 latency using [Tech Stack]\n• Designed database schema for [domain] supporting [X]M records with optimized indexing\n• Implemented caching layer (Redis) reducing DB load by [X]% and improving response time by [Y]%\n• Integrated [X] third-party services with circuit breaker and retry patterns"
                },
                ["Projects"] = new Dictionary<string, string>
                {
                    ["Software Engineer"] = "• [Project Name]: [One-line description]. Tech: [Stack]. Outcome: [Quantified result]. [GitHub/Link]\n• [Project Name]: [One-line description]. Tech: [Stack]. Outcome: [Quantified result]. [GitHub/Link]"
                },
                ["Education"] = new Dictionary<string, string>
                {
                    ["Software Engineer"] = "• [Degree] in [Major] | [University] | [Year]\n  Relevant Coursework: [Course 1], [Course 2], [Course 3]\n  Honors: [Dean's List / Scholarships / GPA]"
                },
                ["Skills"] = new Dictionary<string, string>
                {
                    ["Software Engineer"] = "• Languages: [Language 1], [Language 2], [Language 3]\n• Frameworks: [Framework 1], [Framework 2]\n• Databases: [DB 1], [DB 2]\n• Cloud/DevOps: [AWS/Azure/GCP], [Docker/K8s], [CI/CD Tool]\n• Tools: [Git], [IDE], [Monitoring], [Testing]"
                }
            };

            if (templates.TryGetValue(sectionName, out var roleTemplates) && 
                roleTemplates.TryGetValue(targetRole, out var template))
            {
                return template;
            }

            // Generic template
            return $"• [Achievement 1] using [Technology] resulting in [Quantified Outcome]\n• [Achievement 2] using [Technology] resulting in [Quantified Outcome]\n• [Achievement 3] using [Technology] resulting in [Quantified Outcome]";
        }

        // DTOs
        public class ResumeImprovementResult
        {
            public string SectionName { get; set; }
            public string TargetRole { get; set; }
            public string OriginalContent { get; set; }
            public string ImprovedContent { get; set; }
            public List<ResumeChange> Changes { get; set; } = new List<ResumeChange>();
            public List<ImprovedBullet> Bullets { get; set; } = new List<ImprovedBullet>();
            public int OverallScore { get; set; }
            public List<string> Strengths { get; set; } = new List<string>();
            public List<string> AreasForImprovement { get; set; } = new List<string>();
        }

        public class ImprovedBullet
        {
            public string OriginalText { get; set; }
            public string ImprovedText { get; set; }
            public List<ResumeChange> Changes { get; set; } = new List<ResumeChange>();
            public bool WasModified { get; set; }
        }

        public class ResumeChange
        {
            public string Type { get; set; }
            public string Description { get; set; }
            public string OriginalText { get; set; }
            public string ImprovedText { get; set; }
        }

        public class FullResumeImprovement
        {
            public string TargetRole { get; set; }
            public Dictionary<string, ResumeImprovementResult> SectionResults { get; set; } = new Dictionary<string, ResumeImprovementResult>();
            public int OverallATSScore { get; set; }
            public string Summary { get; set; }
            public List<string> PriorityFixes { get; set; } = new List<string>();
        }
    }
}