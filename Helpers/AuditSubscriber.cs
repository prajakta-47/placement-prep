using System;
using System.Web;
using PlacementPrep.Data;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Subscribes to repository and authentication events (delegates) and writes audit-log entries.
    /// Repositories and AuthService know nothing about auditing: loose coupling via events.
    /// Call Attach() once at application start.
    /// </summary>
    public static class AuditSubscriber
    {
        private static bool _attached;
        private static readonly object Gate = new object();

        public static void Attach()
        {
            lock (Gate)
            {
                if (_attached) return;
                _attached = true;
            }

            // Method-group + lambda subscriptions to the same generic event shape.
            SqlRepositoryBase<AppUser>.Changed += (kind, u) =>
                Write("Users", kind, u.Email, u.FullName + " (" + u.UserRole + ")");
            SqlRepositoryBase<CompanyItem>.Changed += (kind, c) =>
                Write("Companies", kind, c.CompanyName, c.Industry);
            SqlRepositoryBase<QuestionItem>.Changed += (kind, q) =>
                Write("Question Bank", kind, q.Code.StartsWith("TMP-") ? "(new question)" : q.Code, q.Category + " / " + q.Topic);

            SqlRepositoryBase<PlacementDriveItem>.Changed += (kind, d) =>
                Write("Placement Drives", kind, d.DriveCode.StartsWith("TMP-") ? "(new drive)" : d.DriveCode, d.CompanyName + " - " + d.JobRole);
            SqlRepositoryBase<TestItem>.Changed += (kind, t) =>
                Write("Mock Tests", kind, t.TestCode.StartsWith("TMP-") ? "(new test)" : t.TestCode, t.Title);

            SqlRepositoryBase<CurriculumTrack>.Changed += (kind, t) =>
                Write("Curriculum", kind, t.Title, "Track");
            SqlRepositoryBase<CurriculumUnit>.Changed += (kind, u) =>
                Write("Curriculum", kind, u.Title, "Unit " + u.UnitNumber + " (" + u.CoveragePercent + "%)");

            AuthService.LoginSucceeded += OnAuth;
            AuthService.LoginFailed += OnAuth;
            AuthService.UserRegistered += OnAuth;
        }

        private static void OnAuth(object sender, AuthEventArgs e)
        {
            new AuditLogRepository().AddLog(
                e.Email, e.Role ?? "Guest", "Authentication",
                e.Success ? "LOGIN_OK" : "LOGIN_FAILED", e.Email,
                e.Success ? "Info" : "Warning", Ip(),
                e.Detail);
        }

        private static void Write(string module, ChangeKind kind, string target, string detail)
        {
            var session = HttpContext.Current != null ? HttpContext.Current.Session : null;
            var actor = session != null ? session["UserName"] as string : null;
            var role = session != null ? session["UserRole"] as string : null;

            new AuditLogRepository().AddLog(
                actor ?? "System", role ?? "Admin", module,
                kind.ToString().ToUpperInvariant(), target,
                kind == ChangeKind.Deleted ? "Warning" : "Info", Ip(),
                module + " record " + kind.ToString().ToLowerInvariant() + ": " + detail);
        }

        private static string Ip()
        {
            return HttpContext.Current != null && HttpContext.Current.Request != null
                ? HttpContext.Current.Request.UserHostAddress : "127.0.0.1";
        }
    }
}
