using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// In-memory rate limiter for API endpoints and AI calls.
    /// For production, replace with distributed cache (Redis).
    /// </summary>
    public static class RateLimiter
    {
        private static readonly ConcurrentDictionary<string, RateLimitBucket> _buckets = 
            new ConcurrentDictionary<string, RateLimitBucket>();

        private static readonly object _cleanupLock = new object();
        private static DateTime _lastCleanup = DateTime.UtcNow;
        private static readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Checks if the request is within rate limits.
        /// </summary>
        /// <param name="key">Unique identifier (e.g., userId:endpoint, ip:endpoint).</param>
        /// <param name="maxRequests">Maximum requests allowed in the window.</param>
        /// <param name="window">Time window for rate limiting.</param>
        /// <returns>Rate limit result with remaining requests and reset time.</returns>
        public static RateLimitResult CheckLimit(string key, int maxRequests, TimeSpan window)
        {
            CleanupExpiredBuckets();

            var bucket = _buckets.GetOrAdd(key, k => new RateLimitBucket { Key = k, WindowStart = DateTime.UtcNow });
            
            lock (bucket)
            {
                var now = DateTime.UtcNow;
                
                // Reset window if expired
                if (now - bucket.WindowStart >= window)
                {
                    bucket.RequestCount = 0;
                    bucket.WindowStart = now;
                }

                bucket.RequestCount++;
                
                int remaining = Math.Max(0, maxRequests - bucket.RequestCount);
                var resetTime = bucket.WindowStart.Add(window);
                var retryAfter = resetTime > now ? (int)(resetTime - now).TotalSeconds : 0;

                return new RateLimitResult
                {
                    Allowed = bucket.RequestCount <= maxRequests,
                    Remaining = remaining,
                    ResetTime = resetTime,
                    RetryAfterSeconds = retryAfter,
                    Limit = maxRequests,
                    Current = bucket.RequestCount
                };
            }
        }

        /// <summary>
        /// Checks rate limit for AI endpoints with user-specific limits.
        /// </summary>
        public static RateLimitResult CheckAiLimit(int userId, string endpoint, int dailyLimit = 50000, int perRequestTokens = 4096)
        {
            string dateKey = DateTime.UtcNow.ToString("yyyyMMdd");
            string key = $"ai:{userId}:{dateKey}";
            
            // Daily token limit
            var tokenResult = CheckLimit(key, dailyLimit, TimeSpan.FromDays(1));
            
            // Per-minute request limit (prevent burst)
            string minuteKey = $"ai:req:{userId}:{DateTime.UtcNow:yyyyMMddHHmm}";
            var requestResult = CheckLimit(minuteKey, 30, TimeSpan.FromMinutes(1)); // 30 requests/minute

            return new RateLimitResult
            {
                Allowed = tokenResult.Allowed && requestResult.Allowed,
                Remaining = Math.Min(tokenResult.Remaining, requestResult.Remaining),
                ResetTime = tokenResult.ResetTime < requestResult.ResetTime ? tokenResult.ResetTime : requestResult.ResetTime,
                RetryAfterSeconds = Math.Max(tokenResult.RetryAfterSeconds, requestResult.RetryAfterSeconds),
                Limit = dailyLimit,
                Current = tokenResult.Current
            };
        }

        /// <summary>
        /// Checks rate limit for API endpoints by IP.
        /// </summary>
        public static RateLimitResult CheckApiLimit(string ipAddress, string endpoint, int maxRequests = 100, int windowMinutes = 1)
        {
            string key = $"api:{ipAddress}:{endpoint}:{DateTime.UtcNow:yyyyMMddHHmm}";
            return CheckLimit(key, maxRequests, TimeSpan.FromMinutes(windowMinutes));
        }

        /// <summary>
        /// Resets rate limit for a specific key (admin only).
        /// </summary>
        public static void ResetLimit(string key)
        {
            _buckets.TryRemove(key, out _);
        }

        /// <summary>
        /// Gets current rate limit status without incrementing.
        /// </summary>
        public static RateLimitResult GetStatus(string key, int maxRequests, TimeSpan window)
        {
            if (_buckets.TryGetValue(key, out var bucket))
            {
                lock (bucket)
                {
                    var now = DateTime.UtcNow;
                    if (now - bucket.WindowStart >= window)
                    {
                        return new RateLimitResult
                        {
                            Allowed = true,
                            Remaining = maxRequests,
                            ResetTime = now.Add(window),
                            RetryAfterSeconds = 0,
                            Limit = maxRequests,
                            Current = 0
                        };
                    }

                    int remaining = Math.Max(0, maxRequests - bucket.RequestCount);
                    var resetTime = bucket.WindowStart.Add(window);
                    var retryAfter = resetTime > now ? (int)(resetTime - now).TotalSeconds : 0;

                    return new RateLimitResult
                    {
                        Allowed = bucket.RequestCount < maxRequests,
                        Remaining = remaining,
                        ResetTime = resetTime,
                        RetryAfterSeconds = retryAfter,
                        Limit = maxRequests,
                        Current = bucket.RequestCount
                    };
                }
            }

            return new RateLimitResult
            {
                Allowed = true,
                Remaining = maxRequests,
                ResetTime = DateTime.UtcNow.Add(window),
                RetryAfterSeconds = 0,
                Limit = maxRequests,
                Current = 0
            };
        }

        private static void CleanupExpiredBuckets()
        {
            var now = DateTime.UtcNow;
            if (now - _lastCleanup < _cleanupInterval)
                return;

            lock (_cleanupLock)
            {
                if (now - _lastCleanup < _cleanupInterval)
                    return;

                foreach (var kvp in _buckets)
                {
                    if (now - kvp.Value.WindowStart > TimeSpan.FromHours(1))
                    {
                        _buckets.TryRemove(kvp.Key, out _);
                    }
                }
                _lastCleanup = now;
            }
        }
    }

    /// <summary>
    /// Represents a rate limit bucket for a specific key.
    /// </summary>
    internal class RateLimitBucket
    {
        public string Key { get; set; }
        public int RequestCount { get; set; }
        public DateTime WindowStart { get; set; }
    }

    /// <summary>
    /// Result of a rate limit check.
    /// </summary>
    public class RateLimitResult
    {
        public bool Allowed { get; set; }
        public int Remaining { get; set; }
        public DateTime ResetTime { get; set; }
        public int RetryAfterSeconds { get; set; }
        public int Limit { get; set; }
        public int Current { get; set; }

        /// <summary>
        /// Adds rate limit headers to HTTP response.
        /// </summary>
        public void AddHeaders(HttpResponseBase response)
        {
            response.Headers["X-RateLimit-Limit"] = Limit.ToString();
            response.Headers["X-RateLimit-Remaining"] = Remaining.ToString();
            response.Headers["X-RateLimit-Reset"] = ((DateTimeOffset)ResetTime).ToUnixTimeSeconds().ToString();
            
            if (!Allowed)
            {
                response.Headers["Retry-After"] = RetryAfterSeconds.ToString();
            }
        }

        /// <summary>
        /// Adds rate limit headers to Web API response.
        /// </summary>
        public void AddHeaders(System.Net.Http.HttpResponseMessage response)
        {
            response.Headers.Add("X-RateLimit-Limit", Limit.ToString());
            response.Headers.Add("X-RateLimit-Remaining", Remaining.ToString());
            response.Headers.Add("X-RateLimit-Reset", ((DateTimeOffset)ResetTime).ToUnixTimeSeconds().ToString());
            
            if (!Allowed)
            {
                response.Headers.Add("Retry-After", RetryAfterSeconds.ToString());
            }
        }
    }

    /// <summary>
    /// MVC Action Filter for rate limiting.
    /// </summary>
    public class RateLimitAttribute : ActionFilterAttribute
    {
        public int MaxRequests { get; set; } = 100;
        public int WindowMinutes { get; set; } = 1;
        public string KeyPrefix { get; set; } = "mvc";

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var ip = GetClientIp(request);
            var action = filterContext.ActionDescriptor.ActionName;
            var controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            var key = $"{KeyPrefix}:{ip}:{controller}.{action}";

            var result = RateLimiter.CheckLimit(key, MaxRequests, TimeSpan.FromMinutes(WindowMinutes));
            result.AddHeaders(filterContext.HttpContext.Response);

            if (!result.Allowed)
            {
                filterContext.Result = new HttpStatusCodeResult(429, "Too Many Requests");
                filterContext.HttpContext.Response.StatusCode = 429;
                filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
            }

            base.OnActionExecuting(filterContext);
        }

        private string GetClientIp(HttpRequestBase request)
        {
            string ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrEmpty(ip))
            {
                return ip.Split(',')[0].Trim();
            }
            return request.UserHostAddress;
        }
    }

    /// <summary>
    /// Web API Action Filter for rate limiting.
    /// </summary>
    public class ApiRateLimitAttribute : System.Web.Http.Filters.ActionFilterAttribute
    {
        public int MaxRequests { get; set; } = 100;
        public int WindowMinutes { get; set; } = 1;
        public string KeyPrefix { get; set; } = "api";

        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            var request = actionContext.Request;
            var ip = GetClientIp(request);
            var controller = actionContext.ControllerContext.ControllerDescriptor.ControllerName;
            var action = actionContext.ActionDescriptor.ActionName;
            var key = $"{KeyPrefix}:{ip}:{controller}.{action}";

            var result = RateLimiter.CheckLimit(key, MaxRequests, TimeSpan.FromMinutes(WindowMinutes));
            result.AddHeaders(actionContext.Response);

            if (!result.Allowed)
            {
                actionContext.Response = new System.Net.Http.HttpResponseMessage((System.Net.HttpStatusCode)429)
                {
                    Content = new System.Net.Http.StringContent("Rate limit exceeded. Please try again later."),
                    ReasonPhrase = "Too Many Requests"
                };
            }

            base.OnActionExecuting(actionContext);
        }

        private string GetClientIp(System.Net.Http.HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey("MS_HttpContext"))
            {
                var ctx = (HttpContextWrapper)request.Properties["MS_HttpContext"];
                return GetClientIp(ctx.Request);
            }
            return "unknown";
        }

        private string GetClientIp(HttpRequestBase request)
        {
            string ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrEmpty(ip))
            {
                return ip.Split(',')[0].Trim();
            }
            return request.UserHostAddress;
        }
    }
}