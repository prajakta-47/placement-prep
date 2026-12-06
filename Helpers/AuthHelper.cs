using System;
using System.Collections.Generic;
using System.Web;
using System.Web.SessionState;

namespace PlacementPrep.Helpers
{
    public class DemoCredential
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string DisplayName { get; set; }
    }

    /// <summary>
    /// Centralized authentication and authorization helper for development demo credentials and role-based page protection.
    /// </summary>
    public static class AuthHelper
    {
        public const string AdminEmail = "admin@placementprep.local";
        public const string AdminPassword = "Admin@123";

        public const string FacultyEmail = "faculty@placementprep.local";
        public const string FacultyPassword = "Faculty@123";

        public const string StudentEmail = "student@placementprep.local";
        public const string StudentPassword = "Student@123";

        // Collections Implementation:
        // 1. Dictionary<string, DemoCredential> for O(1) key-based credential lookup by email.
        private static readonly Dictionary<string, DemoCredential> CredentialStore =
            new Dictionary<string, DemoCredential>(StringComparer.OrdinalIgnoreCase);

        // 2. Dictionary<string, string> for O(1) role-to-dashboard route resolution.
        private static readonly Dictionary<string, string> RoleDashboardMap =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Admin", "~/Admin/AdminDashboard.aspx" },
                { "Faculty", "~/Faculty/Dashboard.aspx" },
                { "Student", "~/Student/Dashboard.aspx" }
            };

        // 3. HashSet<string> for O(1) role membership validation.
        private static readonly HashSet<string> ValidRoles =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Admin",
                "Faculty",
                "Student"
            };

        // 4. Queue<string> for FIFO tracking of recent authentication attempts (audit trace).
        private static readonly Queue<string> RecentAuthAuditQueue = new Queue<string>();
        private static readonly object QueueLock = new object();
        private const int MaxAuditHistory = 25;

        static AuthHelper()
        {
            // Seed credential dictionary
            var accounts = new[]
            {
                new DemoCredential
                {
                    Email = AdminEmail,
                    Password = AdminPassword,
                    Role = "Admin",
                    DisplayName = "Administrator"
                },
                new DemoCredential
                {
                    Email = FacultyEmail,
                    Password = FacultyPassword,
                    Role = "Faculty",
                    DisplayName = "Faculty Coordinator"
                },
                new DemoCredential
                {
                    Email = StudentEmail,
                    Password = StudentPassword,
                    Role = "Student",
                    DisplayName = "Student Candidate"
                }
            };

            foreach (var acc in accounts)
            {
                CredentialStore[acc.Email] = acc;
            }
        }

        /// <summary>
        /// Read-only snapshot of demo credentials projected from the internal Dictionary.
        /// </summary>
        public static IReadOnlyList<DemoCredential> DemoAccounts => new List<DemoCredential>(CredentialStore.Values);

        /// <summary>
        /// Validates login credentials using Dictionary<string, DemoCredential> O(1) key lookup.
        /// Email comparison is case-insensitive; password comparison must match exactly.
        /// </summary>
        public static bool ValidateCredentials(string email, string password, out string role, out string displayName)
        {
            role = null;
            displayName = null;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                RecordAuthAttempt(email ?? "Unknown", false, "Missing credentials");
                return false;
            }

            var cleanEmail = email.Trim();

            // O(1) Dictionary lookup instead of O(N) linear iteration
            if (CredentialStore.TryGetValue(cleanEmail, out var credential))
            {
                if (string.Equals(credential.Password, password, StringComparison.Ordinal))
                {
                    role = credential.Role;
                    displayName = credential.DisplayName;
                    RecordAuthAttempt(cleanEmail, true, role);
                    return true;
                }
            }

            RecordAuthAttempt(cleanEmail, false, "Invalid password or user not found");
            return false;
        }

        /// <summary>
        /// Enqueues an authentication event into the FIFO audit queue.
        /// </summary>
        private static void RecordAuthAttempt(string user, bool success, string detail)
        {
            lock (QueueLock)
            {
                string entry = string.Format("[{0:HH:mm:ss}] User: {1} | Status: {2} | Details: {3}",
                    DateTime.Now, user, success ? "SUCCESS" : "FAILED", detail);
                RecentAuthAuditQueue.Enqueue(entry);
                while (RecentAuthAuditQueue.Count > MaxAuditHistory)
                {
                    RecentAuthAuditQueue.Dequeue();
                }
            }
        }

        /// <summary>
        /// Retrieves the recent authentication audit trail from the FIFO queue.
        /// </summary>
        public static List<string> GetRecentAuthAudit()
        {
            lock (QueueLock)
            {
                return new List<string>(RecentAuthAuditQueue);
            }
        }

        /// <summary>
        /// Checks whether a given role string is in the valid roles HashSet.
        /// </summary>
        public static bool IsValidRole(string role)
        {
            return !string.IsNullOrEmpty(role) && ValidRoles.Contains(role);
        }

        /// <summary>
        /// Populates active session state upon successful authentication.
        /// </summary>
        public static void SetAuthSession(HttpSessionState session, string email, string role, string displayName = null, int userId = 0)
        {
            if (session == null) return;

            session["UserId"] = userId;
            session["LoginTime"] = DateTime.UtcNow;

            session["UserEmail"] = email;
            session["UserRole"] = role;
            session["UserName"] = displayName ?? email;

            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                session["AdminFullName"] = displayName ?? "Administrator";
                session["AdminEmail"] = email;
            }
            else if (string.Equals(role, "Faculty", StringComparison.OrdinalIgnoreCase))
            {
                session["FacultyFullName"] = displayName ?? "Faculty Coordinator";
                session["FacultyEmail"] = email;
            }
            else if (string.Equals(role, "Student", StringComparison.OrdinalIgnoreCase))
            {
                session["StudentFullName"] = displayName ?? "Student Candidate";
                session["StudentEmail"] = email;
            }
        }

        /// <summary>
        /// Completely clears and abandons the authentication session upon logout.
        /// </summary>
        public static void SignOut(HttpSessionState session)
        {
            if (session == null) return;
            session.Clear();
            session.Abandon();
        }

        /// <summary>
        /// Returns the verified route destination for each role via Dictionary lookup.
        /// </summary>
        public static string GetDashboardUrl(string role)
        {
            if (!string.IsNullOrEmpty(role) && RoleDashboardMap.TryGetValue(role.Trim(), out var targetUrl))
            {
                return targetUrl;
            }

            return "~/Login.aspx";
        }

        /// <summary>
        /// Server-side role guard for master pages and individual pages.
        /// If not authenticated, redirects to Login.aspx.
        /// If authenticated but lacking the required role, redirects to the user's permitted dashboard.
        /// </summary>
        public static bool CheckAuthorization(HttpSessionState session, HttpResponse response, string requiredRole)
        {
            if (session == null || response == null) return false;

            var userRole = session["UserRole"] as string;

            // Unauthenticated users are redirected to Login.aspx
            if (string.IsNullOrEmpty(userRole))
            {
                response.Redirect("~/Login.aspx", true);
                return false;
            }

            // Role mismatch redirect to authorized dashboard
            if (!string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase))
            {
                response.Redirect(GetDashboardUrl(userRole), true);
                return false;
            }

            return true;
        }
    }
}
