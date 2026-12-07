using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlacementPrep.Helpers
{
    public class CodeExecutionResult
    {
        public bool Success { get; set; }
        public int StatusId { get; set; }
        public string StatusDescription { get; set; }
        public string Stdout { get; set; }
        public string Stderr { get; set; }
        public string CompileOutput { get; set; }
        public string TimeSeconds { get; set; }
        public int? MemoryKb { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Client for the free Judge0 CE Code Execution API (https://ce.judge0.com).
    /// </summary>
    public static class Judge0Service
    {
        private static readonly HttpClient Http = CreateHttpClient();

        private static readonly Dictionary<string, int> LanguageIds =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "csharp", 51 },     // C# (Mono 6.6.0.161)
                { "cpp", 54 },        // C++ (GCC 9.2.0)
                { "java", 62 },       // Java (OpenJDK 13.0.1)
                { "python", 71 },     // Python (3.8.1)
                { "javascript", 63 }  // JavaScript (Node.js 12.14.0)
            };

        static Judge0Service()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(25);
            return client;
        }

        public static string GetBaseUrl()
        {
            string url = ConfigurationManager.AppSettings["Judge0ApiUrl"];
            return string.IsNullOrWhiteSpace(url) ? "https://ce.judge0.com" : url.Trim().TrimEnd('/');
        }

        public static int GetLanguageId(string langKey)
        {
            if (string.IsNullOrWhiteSpace(langKey)) return 51;
            return LanguageIds.TryGetValue(langKey.Trim(), out int id) ? id : 51;
        }

        public static CodeExecutionResult ExecuteCode(string sourceCode, string languageKey, string stdin)
        {
            if (string.IsNullOrWhiteSpace(sourceCode))
            {
                return new CodeExecutionResult
                {
                    Success = false,
                    ErrorMessage = "Source code cannot be empty."
                };
            }

            string baseUrl = GetBaseUrl();
            string endpoint = baseUrl + "/submissions?base64_encoded=false&wait=true";

            var payload = new JObject
            {
                ["source_code"] = sourceCode,
                ["language_id"] = GetLanguageId(languageKey),
                ["stdin"] = stdin ?? string.Empty
            };

            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    request.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
                    string rapidKey = ConfigurationManager.AppSettings["Judge0ApiKey"];
                    if (!string.IsNullOrWhiteSpace(rapidKey))
                    {
                        request.Headers.Add("X-RapidAPI-Key", rapidKey.Trim());
                    }

                    HttpResponseMessage response = Http.SendAsync(request).GetAwaiter().GetResult();
                    string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new CodeExecutionResult
                        {
                            Success = false,
                            ErrorMessage = string.Format("Judge0 CE API returned HTTP {0}: {1}", (int)response.StatusCode, body)
                        };
                    }

                    var obj = JObject.Parse(body);
                    int statusId = obj["status"]?["id"]?.Value<int>() ?? 0;
                    string statusDesc = obj["status"]?["description"]?.ToString() ?? "Unknown";

                    return new CodeExecutionResult
                    {
                        Success = statusId == 3, // 3 = Accepted
                        StatusId = statusId,
                        StatusDescription = statusDesc,
                        Stdout = obj["stdout"]?.ToString() ?? string.Empty,
                        Stderr = obj["stderr"]?.ToString() ?? string.Empty,
                        CompileOutput = obj["compile_output"]?.ToString() ?? string.Empty,
                        TimeSeconds = obj["time"]?.ToString() ?? "0.00",
                        MemoryKb = obj["memory"]?.Value<int?>()
                    };
                }
            }
            catch (Exception ex)
            {
                return new CodeExecutionResult
                {
                    Success = false,
                    ErrorMessage = "Judge0 CE execution error: " + ex.Message
                };
            }
        }
    }
}
