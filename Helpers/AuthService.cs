using System;
using System.Text.RegularExpressions;
using PlacementPrep.Data;

namespace PlacementPrep.Helpers
{
    public class AuthEventArgs : EventArgs
    {
        public string Email { get; set; }
        public string Role { get; set; }
        public bool Success { get; set; }
        public string Detail { get; set; }
    }

    /// <summary>
    /// Registration and login against the SQL Server user table (hashed passwords).
    /// Falls back to the built-in demo accounts if the database is unreachable.
    /// Publishes events so other parts (audit log) can react without being referenced here.
    /// </summary>
    public static class AuthService
    {
        public static event EventHandler<AuthEventArgs> LoginSucceeded;
        public static event EventHandler<AuthEventArgs> LoginFailed;
        public static event EventHandler<AuthEventArgs> UserRegistered;

        private static readonly Regex EmailPattern =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        // ----------------- REGISTER (Create) -----------------
        public static bool Register(string fullName, string email, string password, string confirmPassword,
            string department, out string error)
        {
            return Register(fullName, email, password, confirmPassword, department, "Student", out error);
        }

        /// <summary>
        /// Self-registration. Students are active immediately; Faculty accounts are created as
        /// "Pending" and cannot sign in until an administrator approves them.
        /// </summary>
        public static bool Register(string fullName, string email, string password, string confirmPassword,
            string department, string requestedRole, out string error)
        {
            error = null;
            fullName = (fullName ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();

            if (fullName.Length < 2) { error = "Full name is required (minimum 2 characters)."; return false; }
            if (!EmailPattern.IsMatch(email)) { error = "Enter a valid email address."; return false; }
            if (!IsStrongPassword(password, out error)) return false;
            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                error = "Passwords do not match.";
                return false;
            }

            if (!UserStore.Enabled)
            {
                error = "Registration needs the database, which is not reachable right now.";
                return false;
            }

            var role = string.Equals(requestedRole, "Faculty", StringComparison.OrdinalIgnoreCase) ? "Faculty" : "Student";

            var store = new UserStore();
            if (store.EmailExists(email))
            {
                error = "An account with this email already exists.";
                return false;
            }

            var user = new AppUser
            {
                FullName = fullName,
                Email = email,
                UserRole = role,                   // only Student or Faculty can self-register (never Admin)
                Department = string.IsNullOrWhiteSpace(department) ? null : department.Trim(),
                AccountStatus = role == "Faculty" ? "Pending" : "Active",
                PasswordHash = PasswordHelper.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var id = store.Add(user);
                user.EnrollmentId = (role == "Faculty" ? "FAC-" : "UID-") + id.ToString("D5");
                store.Update(user);
                new UserRepository().ReloadFromDatabase();
            }
            catch (Exception ex)
            {
                error = ex is ValidationFailedException ? ex.Message : "Could not create the account: " + ex.Message;
                return false;
            }

            Fire(UserRegistered, email, role, true,
                role == "Faculty" ? "Faculty self-registration (pending admin approval)" : "Self-registration");
            return true;
        }

        // ----------------- LOGIN (Read) -----------------
        public static bool TryLogin(string email, string password, out UserAccount account, out string error)
        {
            account = null;
            error = "Invalid email address or password.";
            email = (email ?? string.Empty).Trim();

            if (email.Length == 0 || string.IsNullOrEmpty(password))
            {
                error = "Please enter both Email Address and Password.";
                return false;
            }

            if (UserStore.Enabled)
            {
                var store = new UserStore();
                var user = store.GetByEmail(email);

                if (user == null || !PasswordHelper.VerifyPassword(password, user.PasswordHash))
                {
                    Fire(LoginFailed, email, null, false, "Invalid credentials");
                    return false;
                }

                if (string.Equals(user.AccountStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Your account is awaiting administrator approval. You will be able to sign in once it is approved.";
                    Fire(LoginFailed, email, user.UserRole, false, "Pending approval");
                    return false;
                }

                if (string.Equals(user.AccountStatus, "Suspended", StringComparison.OrdinalIgnoreCase))
                {
                    error = "This account is suspended. Contact the placement cell.";
                    Fire(LoginFailed, email, user.UserRole, false, "Suspended account");
                    return false;
                }

                store.TouchLastActive(user.UserId);
                account = UserAccount.Create(user);
                Fire(LoginSucceeded, email, account.Role, true, "Database login");
                return true;
            }

            // Fallback: demo accounts (database unreachable)
            string role, displayName;
            if (AuthHelper.ValidateCredentials(email, password, out role, out displayName))
            {
                account = UserAccount.Create(new AppUser { FullName = displayName, Email = email, UserRole = role });
                Fire(LoginSucceeded, email, role, true, "Demo login (no database)");
                return true;
            }

            Fire(LoginFailed, email, null, false, "Invalid credentials");
            return false;
        }

        public static bool IsStrongPassword(string password, out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                error = "Password must be at least 8 characters.";
            else if (!Regex.IsMatch(password, "[A-Za-z]") || !Regex.IsMatch(password, "[0-9]"))
                error = "Password must contain letters and numbers.";
            return error == null;
        }

        private static void Fire(EventHandler<AuthEventArgs> evt, string email, string role, bool ok, string detail)
        {
            var handler = evt;
            if (handler == null) return;
            try
            {
                handler(null, new AuthEventArgs { Email = email, Role = role, Success = ok, Detail = detail });
            }
            catch { /* listeners must not break authentication */ }
        }
    }
}
