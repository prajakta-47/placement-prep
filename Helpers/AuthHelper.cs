using System;
using System.Collections.Generic;
using System.Web;
using System.Web.SessionState;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Centralized authentication and authorization helper for database-backed authentication and role-based page protection.
    /// Uses PBKDF2 password hashing via PasswordHelper. Never stores plaintext passwords.
    /// </summary>
    public static class AuthHelper
    {

        /// <summary>
        /// Validates credentials against a user repository (for database-backed auth).
        /// </summary>
        public static bool ValidateCredentials(UserRepository repo, string email, string password, out string role, out string displayName, out int userId)
        {
            role = null;
            displayName = null;
            userId = 0;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            var user = repo.GetByEmail(email.Trim());
            if (user == null || !user.IsOnboardingCompleted || !string.Equals(user.AccountStatus, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Verify password hash from database
            if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                return false;
            }

            role = user.UserRole;
            displayName = user.FullName;
            userId = user.UserId;
            return true;
        }

        /// <summary>
        /// Validates credentials against database-backed user repository.
        /// </summary>
        public static bool ValidateCredentials(UserRepositoryDb repo, string email, string password, out string role, out string displayName, out int userId)
        {
            role = null;
            displayName = null;
            userId = 0;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            var user = repo.GetByEmail(email.Trim());
            if (user == null || !user.IsOnboardingCompleted || !string.Equals(user.AccountStatus, "Active", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Verify password hash from database
            if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
            {
                return false;
            }

            role = user.UserRole;
            displayName = user.FullName;
            userId = user.UserId;
            return true;
        }

        /// <summary>
        /// Populates active session state upon successful authentication.
        /// </summary>
        public static void SetAuthSession(HttpSessionState session, string email, string role, string displayName = null, int userId = 0)
        {
            if (session == null) return;

            session["UserEmail"] = email;
            session["UserRole"] = role;
            session["UserName"] = displayName ?? email;
            session["UserId"] = userId;
            session["LoginTime"] = DateTime.UtcNow;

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
        /// Returns the verified route destination for each role.
        /// </summary>
        public static string GetDashboardUrl(string role)
        {
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return "~/Admin/AdminDashboard.aspx";
            }
            if (string.Equals(role, "Faculty", StringComparison.OrdinalIgnoreCase))
            {
                return "~/Faculty/Dashboard.aspx";
            }
            if (string.Equals(role, "Student", StringComparison.OrdinalIgnoreCase))
            {
                return "~/Student/Dashboard.aspx";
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

        /// <summary>
        /// Checks if the current session is authenticated (any role).
        /// </summary>
        public static bool IsAuthenticated(HttpSessionState session)
        {
            return session != null && !string.IsNullOrEmpty(session["UserRole"] as string);
        }

        /// <summary>
        /// Gets the current user's role from session.
        /// </summary>
        public static string GetCurrentUserRole(HttpSessionState session)
        {
            return session?["UserRole"] as string;
        }

        /// <summary>
        /// Gets the current user's ID from session.
        /// </summary>
        public static int GetCurrentUserId(HttpSessionState session)
        {
            return session?["UserId"] as int? ?? 0;
        }
    }
}