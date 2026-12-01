using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlacementPrep.Helpers
{
    public class GeminiChatTurn
    {
        public string Role { get; set; } // "user" or "model"
        public string Text { get; set; }
    }

    public class GeminiResult
    {
        public bool Success { get; set; }
        public bool IsKeyMissing { get; set; }
        public string Content { get; set; }
        public string ErrorMessage { get; set; }
        public string ModelUsed { get; set; }
        public long LatencyMs { get; set; }
    }

    /// <summary>
    /// Unified AI client for Google AI Studio (Gemini) with automatic fallback to
    /// free OpenAI-compatible endpoints (Pollinations zero-key by default, Groq, OpenRouter, Cerebras).
    /// </summary>
    public static class GeminiService
    {
        private static readonly HttpClient Http = CreateHttpClient();
        private const string PlaceholderKey = "YOUR_GOOGLE_AI_STUDIO_API_KEY";
        private const string DefaultPollinationsUrl = "https://text.pollinations.ai/openai";

        static GeminiService()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(45);
            return client;
        }

        public static string GetAiProvider()
        {
            string mode = ConfigurationManager.AppSettings["AiProvider"];
            return string.IsNullOrWhiteSpace(mode) ? "Auto" : mode.Trim();
        }

        public static string GetApiKey()
        {
            string key = ConfigurationManager.AppSettings["GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(key) || string.Equals(key.Trim(), PlaceholderKey, StringComparison.OrdinalIgnoreCase))
            {
                string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
                if (!string.IsNullOrWhiteSpace(envKey))
                {
                    return envKey.Trim();
                }
                return string.Empty;
            }
            return key.Trim();
        }

        public static string GetModel()
        {
            string model = ConfigurationManager.AppSettings["GeminiModel"];
            return string.IsNullOrWhiteSpace(model) ? "gemini-2.5-flash" : model.Trim();
        }

        public static string GetOpenAiCompatibleUrl()
        {
            string url = ConfigurationManager.AppSettings["OpenAiCompatibleUrl"];
            return string.IsNullOrWhiteSpace(url) ? DefaultPollinationsUrl : url.Trim();
        }

        public static string GetOpenAiCompatibleKey()
        {
            string key = ConfigurationManager.AppSettings["OpenAiCompatibleKey"];
            return string.IsNullOrWhiteSpace(key) ? string.Empty : key.Trim();
        }

        public static string GetOpenAiCompatibleModel()
        {
            string model = ConfigurationManager.AppSettings["OpenAiCompatibleModel"];
            return string.IsNullOrWhiteSpace(model) ? "openai" : model.Trim();
        }

        public static bool IsConfigured()
        {
            string provider = GetAiProvider();
            if (string.Equals(provider, "Gemini", StringComparison.OrdinalIgnoreCase))
            {
                return !string.IsNullOrWhiteSpace(GetApiKey());
            }
            // Auto, Pollinations, or OpenAICompatible can use the zero-key Pollinations endpoint or a configured key
            return !string.IsNullOrWhiteSpace(GetOpenAiCompatibleUrl()) || !string.IsNullOrWhiteSpace(GetApiKey());
        }

        public static string GetActiveProviderSummary()
        {
            string provider = GetAiProvider();
            if (string.Equals(provider, "Gemini", StringComparison.OrdinalIgnoreCase))
            {
                return "Gemini (" + GetModel() + ")";
            }
            if (string.Equals(provider, "Pollinations", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(provider, "OpenAICompatible", StringComparison.OrdinalIgnoreCase))
            {
                return "OpenAI-Compatible (" + GetOpenAiCompatibleModel() + ")";
            }
            return !string.IsNullOrWhiteSpace(GetApiKey())
                ? "Auto: Gemini (" + GetModel() + ") -> Fallback (" + GetOpenAiCompatibleModel() + ")"
                : "Auto: Free Pollinations (" + GetOpenAiCompatibleModel() + ")";
        }

        public static GeminiResult GenerateText(
            string systemInstruction,
            string prompt,
            double temperature = 0.4,
            int maxTokens = 2048,
            bool expectJson = false)
        {
            var turns = new List<GeminiChatTurn>
            {
                new GeminiChatTurn { Role = "user", Text = prompt ?? string.Empty }
            };
            return GenerateChatResponse(systemInstruction, turns, temperature, maxTokens, expectJson);
        }

        public static GeminiResult GenerateChatResponse(
            string systemInstruction,
            IList<GeminiChatTurn> turns,
            double temperature = 0.6,
            int maxTokens = 1024,
            bool expectJson = false)
        {
            var contents = new JArray();
            if (turns != null)
            {
                foreach (var turn in turns)
                {
                    if (turn == null || string.IsNullOrWhiteSpace(turn.Text)) continue;
                    string role = string.Equals(turn.Role, "model", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                    contents.Add(new JObject
                    {
                        ["role"] = role,
                        ["parts"] = new JArray(new JObject { ["text"] = turn.Text })
                    });
                }
            }

            if (contents.Count == 0)
            {
                contents.Add(new JObject
                {
                    ["role"] = "user",
                    ["parts"] = new JArray(new JObject { ["text"] = "Hello" })
                });
            }

            return SendRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
        }

        public static GeminiResult GenerateWithDocument(
            string systemInstruction,
            string prompt,
            byte[] fileBytes,
            string mimeType,
            double temperature = 0.2,
            int maxTokens = 2048,
            bool expectJson = true)
        {
            var parts = new JArray();
            if (!string.IsNullOrWhiteSpace(prompt))
            {
                parts.Add(new JObject { ["text"] = prompt });
            }
            if (fileBytes != null && fileBytes.Length > 0 && !string.IsNullOrWhiteSpace(mimeType))
            {
                parts.Add(new JObject
                {
                    ["inline_data"] = new JObject
                    {
                        ["mime_type"] = mimeType,
                        ["data"] = Convert.ToBase64String(fileBytes)
                    }
                });
            }

            var contents = new JArray
            {
                new JObject
                {
                    ["role"] = "user",
                    ["parts"] = parts
                }
            };

            return SendRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
        }

        private static GeminiResult SendRequest(
            string systemInstruction,
            JArray contents,
            double temperature,
            int maxTokens,
            bool expectJson)
        {
            string provider = GetAiProvider();

            if (string.Equals(provider, "Pollinations", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(provider, "OpenAICompatible", StringComparison.OrdinalIgnoreCase))
            {
                return SendOpenAiCompatibleRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
            }

            if (string.Equals(provider, "Gemini", StringComparison.OrdinalIgnoreCase))
            {
                return SendGeminiRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
            }

            // Auto mode: try Gemini first when a key is present, otherwise/on failure fall back to free OpenAI-compatible (Pollinations)
            if (!string.IsNullOrWhiteSpace(GetApiKey()))
            {
                var geminiRes = SendGeminiRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
                if (geminiRes.Success)
                {
                    return geminiRes;
                }

                var fallbackRes = SendOpenAiCompatibleRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
                if (fallbackRes.Success)
                {
                    return fallbackRes;
                }

                return new GeminiResult
                {
                    Success = false,
                    ModelUsed = geminiRes.ModelUsed + " / " + fallbackRes.ModelUsed,
                    ErrorMessage = geminiRes.ErrorMessage + " | Fallback error: " + fallbackRes.ErrorMessage
                };
            }

            return SendOpenAiCompatibleRequest(systemInstruction, contents, temperature, maxTokens, expectJson);
        }

        private static GeminiResult SendGeminiRequest(
            string systemInstruction,
            JArray contents,
            double temperature,
            int maxTokens,
            bool expectJson)
        {
            string apiKey = GetApiKey();
            string model = GetModel();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return new GeminiResult
                {
                    Success = false,
                    IsKeyMissing = true,
                    ModelUsed = model,
                    ErrorMessage = "Google AI Studio API key is not configured."
                };
            }

            var generationConfig = new JObject
            {
                ["temperature"] = temperature,
                ["maxOutputTokens"] = maxTokens
            };

            if (expectJson)
            {
                generationConfig["responseMimeType"] = "application/json";
            }

            var payload = new JObject
            {
                ["contents"] = contents,
                ["generationConfig"] = generationConfig
            };

            if (!string.IsNullOrWhiteSpace(systemInstruction))
            {
                payload["systemInstruction"] = new JObject
                {
                    ["parts"] = new JArray(new JObject { ["text"] = systemInstruction })
                };
            }

            string endpoint = string.Format(
                "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent?key={1}",
                Uri.EscapeDataString(model),
                Uri.EscapeDataString(apiKey));

            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                using (var content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = Http.PostAsync(endpoint, content).GetAwaiter().GetResult();
                    string rawBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    sw.Stop();

                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = ExtractApiError(rawBody, (int)response.StatusCode, "Gemini API");
                        return new GeminiResult
                        {
                            Success = false,
                            ModelUsed = model,
                            LatencyMs = sw.ElapsedMilliseconds,
                            ErrorMessage = detail
                        };
                    }

                    JObject json = JObject.Parse(rawBody);
                    string text = ExtractCandidateText(json);
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        return new GeminiResult
                        {
                            Success = false,
                            ModelUsed = model,
                            LatencyMs = sw.ElapsedMilliseconds,
                            ErrorMessage = "Gemini returned an empty response."
                        };
                    }

                    if (expectJson)
                    {
                        text = ExtractFirstJsonObject(StripMarkdownCodeFence(text));
                    }

                    return new GeminiResult
                    {
                        Success = true,
                        ModelUsed = model,
                        LatencyMs = sw.ElapsedMilliseconds,
                        Content = text.Trim()
                    };
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new GeminiResult
                {
                    Success = false,
                    ModelUsed = model,
                    LatencyMs = sw.ElapsedMilliseconds,
                    ErrorMessage = "Gemini API request failed: " + ex.Message
                };
            }
        }

        private static GeminiResult SendOpenAiCompatibleRequest(
            string systemInstruction,
            JArray contents,
            double temperature,
            int maxTokens,
            bool expectJson)
        {
            string endpoint = GetOpenAiCompatibleUrl();
            string apiKey = GetOpenAiCompatibleKey();
            string model = GetOpenAiCompatibleModel();

            var messages = new JArray();
            if (!string.IsNullOrWhiteSpace(systemInstruction))
            {
                messages.Add(new JObject
                {
                    ["role"] = "system",
                    ["content"] = systemInstruction
                });
            }

            if (contents != null)
            {
                foreach (var item in contents)
                {
                    string role = string.Equals(item["role"]?.ToString(), "model", StringComparison.OrdinalIgnoreCase)
                        ? "assistant"
                        : "user";
                    var parts = item["parts"] as JArray;
                    var sb = new StringBuilder();
                    if (parts != null)
                    {
                        foreach (var p in parts)
                        {
                            string t = p?["text"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(t))
                            {
                                if (sb.Length > 0) sb.AppendLine();
                                sb.Append(t);
                            }
                        }
                    }

                    string text = sb.ToString().Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        messages.Add(new JObject
                        {
                            ["role"] = role,
                            ["content"] = text
                        });
                    }
                }
            }

            var payload = new JObject
            {
                ["model"] = model,
                ["messages"] = messages,
                ["temperature"] = temperature,
                ["max_tokens"] = maxTokens
            };

            if (expectJson)
            {
                payload["response_format"] = new JObject { ["type"] = "json_object" };
            }

            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                {
                    request.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
                    if (!string.IsNullOrWhiteSpace(apiKey))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    }

                    HttpResponseMessage response = Http.SendAsync(request).GetAwaiter().GetResult();
                    string rawBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    sw.Stop();

                    if (!response.IsSuccessStatusCode)
                    {
                        string detail = ExtractApiError(rawBody, (int)response.StatusCode, "OpenAI-Compatible API");
                        return new GeminiResult
                        {
                            Success = false,
                            ModelUsed = model,
                            LatencyMs = sw.ElapsedMilliseconds,
                            ErrorMessage = detail
                        };
                    }

                    JObject json = JObject.Parse(rawBody);
                    string text = json["choices"]?[0]?["message"]?["content"]?.ToString();
                    string actualModel = json["model"]?.ToString() ?? model;

                    if (string.IsNullOrWhiteSpace(text))
                    {
                        return new GeminiResult
                        {
                            Success = false,
                            ModelUsed = actualModel,
                            LatencyMs = sw.ElapsedMilliseconds,
                            ErrorMessage = "AI provider returned an empty response."
                        };
                    }

                    if (expectJson)
                    {
                        text = ExtractFirstJsonObject(StripMarkdownCodeFence(text));
                    }

                    return new GeminiResult
                    {
                        Success = true,
                        ModelUsed = actualModel,
                        LatencyMs = sw.ElapsedMilliseconds,
                        Content = text.Trim()
                    };
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new GeminiResult
                {
                    Success = false,
                    ModelUsed = model,
                    LatencyMs = sw.ElapsedMilliseconds,
                    ErrorMessage = "AI API request failed: " + ex.Message
                };
            }
        }

        private static string ExtractCandidateText(JObject json)
        {
            var candidates = json["candidates"] as JArray;
            if (candidates == null || candidates.Count == 0) return string.Empty;

            var parts = candidates[0]?["content"]?["parts"] as JArray;
            if (parts == null || parts.Count == 0) return string.Empty;

            var sb = new StringBuilder();
            foreach (var part in parts)
            {
                string t = part?["text"]?.ToString();
                if (!string.IsNullOrEmpty(t))
                {
                    sb.Append(t);
                }
            }
            return sb.ToString();
        }

        private static string ExtractApiError(string rawBody, int statusCode, string providerLabel)
        {
            try
            {
                var obj = JObject.Parse(rawBody);
                string msg = obj["error"]?["message"]?.ToString() ?? obj["message"]?.ToString();
                if (!string.IsNullOrWhiteSpace(msg))
                {
                    return string.Format("{0} ({1}): {2}", providerLabel, statusCode, msg);
                }
            }
            catch
            {
                // Ignore parse error and fall back to status code
            }
            return string.Format("{0} returned HTTP {1}.", providerLabel, statusCode);
        }

        public static string StripMarkdownCodeFence(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            string trimmed = input.Trim();
            trimmed = Regex.Replace(trimmed, @"^```(?:json)?\s*", string.Empty, RegexOptions.IgnoreCase);
            trimmed = Regex.Replace(trimmed, @"\s*```$", string.Empty);
            return trimmed.Trim();
        }

        /// <summary>
        /// Extracts the first balanced JSON object {...} in case a provider concatenates duplicate JSON payloads.
        /// </summary>
        public static string ExtractFirstJsonObject(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            int start = input.IndexOf('{');
            if (start < 0) return input.Trim();

            int depth = 0;
            bool inString = false;
            bool escaped = false;

            for (int i = start; i < input.Length; i++)
            {
                char c = input[i];
                if (escaped)
                {
                    escaped = false;
                    continue;
                }
                if (c == '\\' && inString)
                {
                    escaped = true;
                    continue;
                }
                if (c == '"')
                {
                    inString = !inString;
                    continue;
                }
                if (!inString)
                {
                    if (c == '{') depth++;
                    else if (c == '}')
                    {
                        depth--;
                        if (depth == 0)
                        {
                            return input.Substring(start, i - start + 1).Trim();
                        }
                    }
                }
            }
            return input.Substring(start).Trim();
        }
    }
}
