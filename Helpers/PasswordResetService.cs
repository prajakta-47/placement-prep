using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    // Raw random values are returned only to the mail transport; SQL stores SHA-256 hashes.
    public static class PasswordResetService
    {
        private const int SmtpTimeoutMilliseconds = 15000;
        private const string SmtpHostName = "SMTP_HOST";
        private const string SmtpPortName = "SMTP_PORT";
        private const string SmtpUsernameName = "SMTP_USERNAME";
        private const string SmtpPasswordName = "SMTP_PASSWORD";
        private const string SmtpFromName = "SMTP_FROM_EMAIL";
        private const string SmtpSslName = "SMTP_ENABLE_SSL";

        public static bool IsEmailConfigured
        {
            get { return GetMissingSmtpVariables().Length == 0; }
        }

        public static string[] GetMissingSmtpVariables()
        {
            var names = new[] { SmtpHostName, SmtpPortName, SmtpUsernameName, SmtpPasswordName, SmtpFromName, SmtpSslName };
            var missing = new System.Collections.Generic.List<string>();
            foreach (var name in names)
                if (string.IsNullOrWhiteSpace(GetEnvironmentSetting(name))) missing.Add(name);

            int port;
            if (!missing.Contains(SmtpPortName) &&
                (!int.TryParse(GetEnvironmentSetting(SmtpPortName), out port) || port < 1 || port > 65535))
                missing.Add(SmtpPortName + " (must be a valid port)");
            bool ssl;
            if (!missing.Contains(SmtpSslName) && !bool.TryParse(GetEnvironmentSetting(SmtpSslName), out ssl))
                missing.Add(SmtpSslName + " (must be true or false)");
            return missing.ToArray();
        }

        public static bool IssueEmailVerification(int userId, string email, string baseUrl)
        {
            return IssueToken(userId, "VerifyEmail", email, baseUrl, "Verify your PlacementPrep email", "VerifyEmail.aspx#token=");
        }

        public static bool RequestPasswordReset(string email, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var user = new UserRepositoryDb().GetByEmailForSecurity(email.Trim());
            if (user == null) return false;
            return IssueToken(user.UserId, "PasswordReset", user.Email, baseUrl, "Reset your PlacementPrep password", "ForgotPassword.aspx?mode=reset#token=");
        }

        private static bool IssueToken(int userId, string purpose, string email, string baseUrl, string subject, string path)
        {
            var missing = GetMissingSmtpVariables();
            if (missing.Length > 0) throw new InvalidOperationException("SMTP environment configuration is incomplete: " + string.Join(", ", missing));
            if (userId <= 0 || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("A valid account, recipient and application URL are required.");
            byte[] bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string token = BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token));

            using (var conn = DbHelper.GetOpenConnection())
            using (var tx = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE dbo.AccountSecurityTokens SET UsedAtUtc=SYSUTCDATETIME() WHERE UserId=@UserId AND Purpose=@Purpose AND UsedAtUtc IS NULL; INSERT dbo.AccountSecurityTokens(UserId,Purpose,TokenHash,ExpiresAtUtc,CreatedAtUtc) VALUES(@UserId,@Purpose,@Hash,DATEADD(minute,@Minutes,SYSUTCDATETIME()),SYSUTCDATETIME())";
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Purpose", SqlDbType.NVarChar, 30).Value = purpose;
                cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = hash;
                cmd.Parameters.Add("@Minutes", SqlDbType.Int).Value = purpose == "VerifyEmail" ? 1440 : 30;
                cmd.ExecuteNonQuery();
                tx.Commit();
            }
            try
            {
                Send(email, subject, baseUrl.TrimEnd('/') + "/" + path + Uri.EscapeDataString(token));
                return true;
            }
            catch
            {
                RevokeToken(hash);
                throw;
            }
        }

        public static bool VerifyEmailToken(string token)
        {
            return ConsumeToken(token, "VerifyEmail", null);
        }

        public static bool ExecutePasswordReset(string token, string newPassword, out string errorMessage)
        {
            errorMessage = null;
            if (!PasswordHelper.MeetsComplexity(newPassword, out errorMessage)) return false;
            return ConsumeToken(token, "PasswordReset", PasswordHelper.HashPassword(newPassword));
        }

        private static bool ConsumeToken(string token, string purpose, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length > 128) return false;
            byte[] hash;
            using (var sha = SHA256.Create()) hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token.Trim()));
            using (var conn = DbHelper.GetOpenConnection())
            using (var tx = conn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "SELECT UserId FROM dbo.AccountSecurityTokens WITH (UPDLOCK,ROWLOCK) WHERE TokenHash=@Hash AND Purpose=@Purpose AND UsedAtUtc IS NULL AND ExpiresAtUtc>SYSUTCDATETIME()";
                cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = hash;
                cmd.Parameters.Add("@Purpose", SqlDbType.NVarChar, 30).Value = purpose;
                object id = cmd.ExecuteScalar();
                if (id == null) { tx.Rollback(); return false; }
                int userId = Convert.ToInt32(id);
                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE dbo.AccountSecurityTokens SET UsedAtUtc=SYSUTCDATETIME() WHERE TokenHash=@Hash AND UsedAtUtc IS NULL;" +
                    (purpose == "VerifyEmail" ? " UPDATE dbo.Users SET AccountStatus='Active' WHERE UserId=@UserId;" : " UPDATE dbo.Users SET PasswordHash=@PasswordHash WHERE UserId=@UserId;") +
                    " UPDATE dbo.AccountSecurityTokens SET UsedAtUtc=SYSUTCDATETIME() WHERE UserId=@UserId AND Purpose='PasswordReset' AND UsedAtUtc IS NULL;";
                cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = hash;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                if (passwordHash != null) cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = passwordHash;
                cmd.ExecuteNonQuery();
                tx.Commit();
                return true;
            }
        }

        private static void Send(string email, string subject, string link)
        {
            var host = GetEnvironmentSetting(SmtpHostName);
            int port = int.Parse(GetEnvironmentSetting(SmtpPortName), System.Globalization.CultureInfo.InvariantCulture);
            var username = GetEnvironmentSetting(SmtpUsernameName);
            var password = GetEnvironmentSetting(SmtpPasswordName);
            var fromAddress = GetEnvironmentSetting(SmtpFromName);
            bool enableSsl = bool.Parse(GetEnvironmentSetting(SmtpSslName));
            using (var message = new MailMessage(fromAddress, email, subject,
                "Use this single-use link before it expires: " + link))
            using (var client = new SmtpClient(host, port))
            {
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(username, password);
                client.EnableSsl = enableSsl;
                client.Timeout = SmtpTimeoutMilliseconds;
                client.Send(message);
            }
        }

        private static void RevokeToken(byte[] tokenHash)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.AccountSecurityTokens SET UsedAtUtc=SYSUTCDATETIME() WHERE TokenHash=@Hash AND UsedAtUtc IS NULL";
                cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = tokenHash;
                cmd.ExecuteNonQuery();
            }
        }

        private static string GetEnvironmentSetting(string name)
        {
            var processValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.Process);
            if (!string.IsNullOrWhiteSpace(processValue)) return processValue;
            return Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);
        }
    }
}
