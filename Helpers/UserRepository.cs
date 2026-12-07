using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace PlacementPrep.Helpers
{
    /// <summary>Shared validation for database-backed user operations.</summary>
    public class UserRepository
    {
        /// <summary>
        /// Legacy in-memory authentication is disabled. Production authentication must use UserRepositoryDb.
        /// </summary>
        public AppUser GetByEmail(string email)
        {
            return null;
        }

public static bool ValidateUserForSave(AppUser user, bool isNew, out string errorMessage)
        {
            errorMessage = null;

            if (user == null)
            {
                errorMessage = "User details are required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.FullName) || user.FullName.Trim().Length < 2)
            {
                errorMessage = "Full name is required (minimum 2 characters).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Email) || !IsValidEmail(user.Email.Trim()))
            {
                errorMessage = "A valid email address is required.";
                return false;
            }

            var role = (user.UserRole ?? string.Empty).Trim();
            if (role != "Student" && role != "Faculty" && role != "Admin")
            {
                errorMessage = "Role must be Student, Faculty, or Admin.";
                return false;
            }

            user.UserRole = role;

            var status = string.IsNullOrWhiteSpace(user.AccountStatus) ? "Active" : user.AccountStatus.Trim();
            if (status != "Active" && status != "Suspended")
            {
                errorMessage = "Status must be Active or Suspended.";
                return false;
            }

            user.AccountStatus = status;

            // Validate password for new users (plaintext password passed in PasswordHash field temporarily)
            if (isNew)
            {
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    errorMessage = "Password is required for new users.";
                    return false;
                }

                // Check if it's a plaintext password (not yet hashed) - validate complexity
                if (!user.PasswordHash.StartsWith("v1$", StringComparison.Ordinal))
                {
                    if (!PasswordHelper.MeetsComplexity(user.PasswordHash, out errorMessage))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }
}
