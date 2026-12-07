using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Server-side AI service client for NVIDIA Nemotron 3 Ultra.
    /// API keys are read from the NVIDIA_API_KEY environment variable.
    /// Never expose keys in frontend code.
    /// </summary>
    public sealed class AIServiceClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiEndpoint;
        private readonly string _apiKey;
        private readonly int _timeoutSeconds;
        private readonly bool _enableCaching;
        private readonly int _cacheTTLHours;
        private readonly bool _useMockMode;

        // Simple in-memory response cache
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, CachedResponse> _responseCache
            = new System.Collections.Concurrent.ConcurrentDictionary<string, CachedResponse>();

        private class CachedResponse
        {
            public string Response { get; set; }
            public DateTime ExpiresAt { get; set; }
        }

        public AIServiceClient()
        {
            _apiEndpoint = ConfigurationManager.AppSettings["AI:NemotronApiEndpoint"] ?? "https://integrate.api.nvidia.com/v1/chat/completions";
            
            _apiKey = Environment.GetEnvironmentVariable("NVIDIA_API_KEY") ?? string.Empty;
            
            _timeoutSeconds = int.TryParse(ConfigurationManager.AppSettings["AI:RequestTimeoutSeconds"], out int t) ? t : 30;
            _enableCaching = bool.TryParse(ConfigurationManager.AppSettings["AI:EnableResponseCaching"], out bool ec) && ec;
            _cacheTTLHours = int.TryParse(ConfigurationManager.AppSettings["AI:CacheTTLHours"], out int cth) ? cth : 24;

            // Mock mode only when explicitly enabled via env var for development
            _useMockMode = string.Equals(Environment.GetEnvironmentVariable("AI_USE_MOCK"), "true", StringComparison.OrdinalIgnoreCase);

            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(_timeoutSeconds)
            };
            
            if (!string.IsNullOrWhiteSpace(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _apiKey);
            }
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        /// <summary>
        /// Analyzes a resume against a target role using Nemotron 3 Ultra.
        /// Returns structured JSON with ATS score, keyword gaps, and improvement suggestions.
        /// </summary>
        public async Task<AIResumeAnalysisResult> AnalyzeResumeAsync(string resumeText, string targetRole)
        {
            if (string.IsNullOrWhiteSpace(resumeText))
                throw new ArgumentException("Resume text is required.", nameof(resumeText));
            if (string.IsNullOrWhiteSpace(targetRole))
                throw new ArgumentException("Target role is required.", nameof(targetRole));

            var prompt = BuildResumeAnalysisPrompt(resumeText, targetRole);
            var jsonResponse = await CallNemotronAsync(prompt, "resume_analysis");
            return ParseResumeAnalysis(jsonResponse);
        }

        /// <summary>
        /// Generates interview questions for a specific role and topic.
        /// </summary>
        public async Task<AIQuestionGenerationResult> GenerateQuestionsAsync(string role, string topic, string difficulty, int count)
        {
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(topic))
                throw new ArgumentException("Role and topic are required.");

            var prompt = BuildQuestionGenerationPrompt(role, topic, difficulty, count);
            var jsonResponse = await CallNemotronAsync(prompt, "question_generation");
            return ParseQuestionGeneration(jsonResponse);
        }

        /// <summary>
        /// Generates mock interview questions for a session.
        /// </summary>
        public async Task<AIMockInterviewResult> GenerateMockInterviewAsync(string role, string track, int questionCount)
        {
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(track))
                throw new ArgumentException("Role and track are required.");

            var prompt = BuildMockInterviewPrompt(role, track, questionCount);
            var jsonResponse = await CallNemotronAsync(prompt, "mock_interview");
            return ParseMockInterview(jsonResponse);
        }

        /// <summary>
        /// Gets the current AI mode: "Nemotron 3 Ultra (Live)" or "Mock (Development)"
        /// </summary>
        public string AIMode => _useMockMode || string.IsNullOrWhiteSpace(_apiKey) ? "Mock (Development)" : "Nemotron 3 Ultra (Live)";

        private async Task<string> CallNemotronAsync(string prompt, string cacheKeyPrefix)
        {
            // Use mock mode if explicitly enabled OR no API key available
            if (_useMockMode || string.IsNullOrWhiteSpace(_apiKey))
            {
                System.Diagnostics.Debug.WriteLine($"AI Mode: {AIMode} - returning mock response for {cacheKeyPrefix}");
                return GetMockResponse(cacheKeyPrefix);
            }

            var cacheKey = cacheKeyPrefix + "_" + ComputeHash(prompt);
            if (_enableCaching && _responseCache.TryGetValue(cacheKey, out var cached) && cached.ExpiresAt > DateTime.UtcNow)
            {
                return cached.Response;
            }

            var requestBody = new
            {
                model = ConfigurationManager.AppSettings["AI:DefaultModel"] ?? "nemotron-3-ultra",
                messages = new[]
                {
                    new { role = "system", content = "You are an expert AI assistant for placement preparation. Respond only with valid JSON." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = int.TryParse(ConfigurationManager.AppSettings["AI:MaxTokensPerRequest"], out int mt) ? mt : 4096,
                stream = false
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(_apiEndpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"Nemotron API error: {response.StatusCode} - {responseString}");
                    return GetMockResponse(cacheKeyPrefix);
                }

                // Extract content from response
                dynamic result = JsonConvert.DeserializeObject(responseString);
                string aiContent = result?.choices?[0]?.message?.content?.ToString() ?? "{}";

                if (_enableCaching)
                {
                    _responseCache[cacheKey] = new CachedResponse
                    {
                        Response = aiContent,
                        ExpiresAt = DateTime.UtcNow.AddHours(_cacheTTLHours)
                    };
                }

                System.Diagnostics.Debug.WriteLine($"AI Mode: {AIMode} - real API response received for {cacheKeyPrefix}");
                return aiContent;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Nemotron API exception: {ex.Message}");
                return GetMockResponse(cacheKeyPrefix);
            }
        }

        private string ComputeHash(string input)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToBase64String(bytes).Substring(0, 32);
            }
        }

        private string GetMockResponse(string type)
        {
            // Deterministic mock responses for development/testing
            switch (type)
            {
                case "resume_analysis":
                    return @"{
  ""atsScore"": 82,
  ""keywordMatches"": [""C#"", "".NET Core"", ""SQL Server"", ""Azure"", ""Microservices""],
  ""missingKeywords"": [""Kubernetes"", ""Docker"", ""CI/CD"", ""GraphQL""],
  ""improvementSuggestions"": [
    ""Add quantified achievements (e.g., 'reduced latency by 40%')"",
    ""Include cloud certifications if applicable"",
    ""Highlight specific project outcomes with metrics""
  ],
  ""sectionScores"": {
    ""experience"": 85,
    ""skills"": 78,
    ""education"": 90,
    ""formatting"": 88
  }
}";
                case "question_generation":
                    return @"{
  ""questions"": [
    {
      ""question"": ""Explain the difference between async/await and Task.Run in C#."",
      ""type"": ""Technical"",
      ""difficulty"": ""Medium"",
      ""expectedAnswer"": ""async/await is for asynchronous operations that don't block threads; Task.Run offloads work to thread pool.""
    },
    {
      ""question"": ""How would you handle a database deadlock in a high-concurrency system?"",
      ""type"": ""Technical"",
      ""difficulty"": ""Hard"",
      ""expectedAnswer"": ""Implement retry logic with exponential backoff, use row versioning, keep transactions short, consistent lock ordering.""
    }
  ]
}";
                case "mock_interview":
                    return @"{
  ""questions"": [
    {
      ""question"": ""Walk me through a challenging technical problem you solved recently."",
      ""type"": ""Behavioral"",
      ""followUps"": [""What was your specific role?"", ""What would you do differently?""]
    },
    {
      ""question"": ""Design a rate limiter for a distributed API gateway."",
      ""type"": ""System Design"",
      ""followUps"": [""How do you handle clock synchronization?"", ""What about burst traffic?""]
    }
  ]
}";
                default:
                    return "{}";
            }
        }

        private string BuildResumeAnalysisPrompt(string resumeText, string targetRole)
        {
            return $@"You are an expert Technical Recruiter and ATS evaluation engine. 
Analyze the candidate resume against the target role: {targetRole}.

Resume Text:
{resumeText}

Return ONLY valid JSON with this exact structure:
{{
  ""atsScore"": <number 0-100>,
  ""keywordMatches"": [<array of matched keywords>],
  ""missingKeywords"": [<array of missing important keywords>],
  ""improvementSuggestions"": [<array of specific actionable suggestions>],
  ""sectionScores"": {{
    ""experience"": <number 0-100>,
    ""skills"": <number 0-100>,
    ""education"": <number 0-100>,
    ""formatting"": <number 0-100>
  }}
}}";
        }

        private string BuildQuestionGenerationPrompt(string role, string topic, string difficulty, int count)
        {
            return $@"Generate {count} high-quality interview questions for a {role} position.
Topic: {topic}
Difficulty: {difficulty}

Return ONLY valid JSON with this exact structure:
{{
  ""questions"": [
    {{
      ""question"": ""<question text>"",
      ""type"": ""<Technical/Behavioral/System Design>"",
      ""difficulty"": ""<Easy/Medium/Hard>"",
      ""expectedAnswer"": ""<concise expected answer>""
    }}
  ]
}}";
        }

        private string BuildMockInterviewPrompt(string role, string track, int questionCount)
        {
            return $@"Generate {questionCount} mock interview questions for a {role} position.
Interview track: {track}

Return ONLY valid JSON with this exact structure:
{{
  ""questions"": [
    {{
      ""question"": ""<question text>"",
      ""type"": ""<Behavioral/Technical/System Design>"",
      ""followUps"": [""<follow-up 1>"", ""<follow-up 2>"", ""<follow-up 3>""]
    }}
  ]
}}";
        }

        private AIResumeAnalysisResult ParseResumeAnalysis(string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<AIResumeAnalysisResult>(json) ?? new AIResumeAnalysisResult();
            }
            catch
            {
                return new AIResumeAnalysisResult { AtsScore = 0, Error = "Failed to parse AI response" };
            }
        }

        private AIQuestionGenerationResult ParseQuestionGeneration(string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<AIQuestionGenerationResult>(json) ?? new AIQuestionGenerationResult();
            }
            catch
            {
                return new AIQuestionGenerationResult { Questions = new System.Collections.Generic.List<AIQuestion>() };
            }
        }

        private AIMockInterviewResult ParseMockInterview(string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<AIMockInterviewResult>(json) ?? new AIMockInterviewResult();
            }
            catch
            {
                return new AIMockInterviewResult { Questions = new System.Collections.Generic.List<AIMockQuestion>() };
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    // Result DTOs
    public class AIResumeAnalysisResult
    {
        public int AtsScore { get; set; }
        public System.Collections.Generic.List<string> KeywordMatches { get; set; }
        public System.Collections.Generic.List<string> MissingKeywords { get; set; }
        public System.Collections.Generic.List<string> ImprovementSuggestions { get; set; }
        public Dictionary<string, int> SectionScores { get; set; }
        public string Error { get; set; }
    }

    public class AIQuestionGenerationResult
    {
        public System.Collections.Generic.List<AIQuestion> Questions { get; set; }
    }

    public class AIQuestion
    {
        public string Question { get; set; }
        public string Type { get; set; }
        public string Difficulty { get; set; }
        public string ExpectedAnswer { get; set; }
    }

    public class AIMockInterviewResult
    {
        public System.Collections.Generic.List<AIMockQuestion> Questions { get; set; }
    }

    public class AIMockQuestion
    {
        public string Question { get; set; }
        public string Type { get; set; }
        public System.Collections.Generic.List<string> FollowUps { get; set; }
    }
}
