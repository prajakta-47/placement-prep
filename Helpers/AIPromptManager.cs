using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Manages AI prompt templates from database with versioning and caching.
    /// </summary>
    public static class AIPromptManager
    {
        private static readonly object _cacheLock = new object();
        private static readonly Dictionary<string, CachedPrompt> _promptCache = new Dictionary<string, CachedPrompt>();
        private static DateTime _lastCacheRefresh = DateTime.MinValue;
        private static readonly TimeSpan _cacheTTL = TimeSpan.FromMinutes(30);

        private class CachedPrompt
        {
            public string SystemPrompt { get; set; }
            public string ModelEngine { get; set; }
            public double Temperature { get; set; }
            public int MaxTokens { get; set; }
            public bool StrictJsonEnforcement { get; set; }
            public DateTime CachedAt { get; set; }
        }

        /// <summary>
        /// Gets prompt configuration for a specific module.
        /// </summary>
        public static PromptConfig GetPromptConfig(string moduleId)
        {
            RefreshCacheIfNeeded();

            lock (_cacheLock)
            {
                if (_promptCache.TryGetValue(moduleId, out var cached))
                {
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = cached.SystemPrompt,
                        ModelEngine = cached.ModelEngine,
                        Temperature = cached.Temperature,
                        MaxTokens = cached.MaxTokens,
                        StrictJsonEnforcement = cached.StrictJsonEnforcement
                    };
                }
            }

            // Fallback to default configs if not in DB
            return GetDefaultConfig(moduleId);
        }

        /// <summary>
        /// Refreshes cache from database if TTL expired.
        /// </summary>
        private static void RefreshCacheIfNeeded()
        {
            if (DateTime.UtcNow - _lastCacheRefresh < _cacheTTL) return;

            lock (_cacheLock)
            {
                if (DateTime.UtcNow - _lastCacheRefresh < _cacheTTL) return;

                try
                {
                    using (var conn = DbHelper.GetOpenConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            SELECT ModuleId, SystemPromptText, ModelEngine, Temperature, MaxTokens, StrictJsonEnforcement
                            FROM dbo.AIPromptModules
                            WHERE ModuleId IN ('MOD_RESUME_PARSER', 'MOD_MOCK_INTERVIEW', 'MOD_QUESTION_GEN', 'MOD_SKILL_GAP', 'MOD_LEARNING_RECOMMENDER', 'MOD_RESUME_IMPROVER')";

                        using (var reader = cmd.ExecuteReader())
                        {
                            _promptCache.Clear();
                            while (reader.Read())
                            {
                                var moduleId = reader.GetString(0);
                                _promptCache[moduleId] = new CachedPrompt
                                {
                                    SystemPrompt = reader.GetString(1),
                                    ModelEngine = reader.GetString(2),
                                    Temperature = reader.GetDouble(3),
                                    MaxTokens = reader.GetInt32(4),
                                    StrictJsonEnforcement = reader.GetBoolean(5),
                                    CachedAt = DateTime.UtcNow
                                };
                            }
                        }
                    }
                    _lastCacheRefresh = DateTime.UtcNow;
                }
                catch
                {
                    // Ignore cache refresh errors, use defaults
                }
            }
        }

        private static PromptConfig GetDefaultConfig(string moduleId)
        {
            switch (moduleId)
            {
                case "MOD_RESUME_PARSER":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are an expert Technical Recruiter and ATS evaluation engine. Analyze the candidate resume against the target role. Return ONLY valid JSON with: atsScore (0-100), keywordMatches (array), missingKeywords (array), improvementSuggestions (array), sectionScores (experience, skills, education, formatting).",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.2,
                        MaxTokens = 2048,
                        StrictJsonEnforcement = true
                    };

                case "MOD_MOCK_INTERVIEW":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are a Senior Principal Engineer conducting a technical interview. Ask deep follow-up questions, evaluate answers for accuracy and clarity using STAR method, provide constructive feedback in structured JSON.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.7,
                        MaxTokens = 3072,
                        StrictJsonEnforcement = true
                    };

                case "MOD_QUESTION_GEN":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "Generate high-quality multiple choice and coding questions adhering to Bloom's taxonomy for the specified syllabus topic. Output strictly formatted JSON with options, correct answer index, and step-by-step rationale.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.5,
                        MaxTokens = 2048,
                        StrictJsonEnforcement = true
                    };

                case "MOD_SKILL_GAP":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are a Career Strategist analyzing skill gaps between a candidate's profile and target role requirements. Compare resume skills, experience, and projects against role competencies. Return prioritized gaps with learning resources.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.3,
                        MaxTokens = 3072,
                        StrictJsonEnforcement = true
                    };

                case "MOD_LEARNING_RECOMMENDER":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are an AI Learning Coach creating personalized 30-day study plans. Consider weak topics, upcoming placement drives, peer benchmarks, and available time. Return adaptive day-by-day plan with specific resources.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.4,
                        MaxTokens = 3072,
                        StrictJsonEnforcement = true
                    };

                case "MOD_RESUME_IMPROVER":
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are an expert Technical Resume Writer. Rewrite resume sections with quantified impact statements, STAR methodology, and ATS-optimized keywords. Return improved version with change explanations.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.3,
                        MaxTokens = 3072,
                        StrictJsonEnforcement = true
                    };

                default:
                    return new PromptConfig
                    {
                        ModuleId = moduleId,
                        SystemPrompt = "You are an AI assistant for placement preparation. Respond with valid JSON.",
                        ModelEngine = "nemotron-3-ultra",
                        Temperature = 0.5,
                        MaxTokens = 2048,
                        StrictJsonEnforcement = true
                    };
            }
        }

        /// <summary>
        /// Invalidates cache for a specific module (call after DB update).
        /// </summary>
        public static void InvalidateCache(string moduleId = null)
        {
            lock (_cacheLock)
            {
                if (string.IsNullOrEmpty(moduleId))
                {
                    _promptCache.Clear();
                }
                else
                {
                    _promptCache.Remove(moduleId);
                }
                _lastCacheRefresh = DateTime.MinValue;
            }
        }
    }

    /// <summary>
    /// Prompt configuration DTO.
    /// </summary>
    public class PromptConfig
    {
        public string ModuleId { get; set; }
        public string SystemPrompt { get; set; }
        public string ModelEngine { get; set; }
        public double Temperature { get; set; }
        public int MaxTokens { get; set; }
        public bool StrictJsonEnforcement { get; set; }
    }
}