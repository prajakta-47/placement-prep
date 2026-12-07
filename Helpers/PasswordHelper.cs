using System;
using System.Security.Cryptography;
using System.Text;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Secure password hashing using PBKDF2 with HMAC-SHA256.
    /// Compatible with .NET Framework 4.7.2.
    /// 
    /// Storage format: v1${iterations}${saltBase64}${hashBase64}
    /// Example: v1$100000$base64salt$base64hash
    /// </summary>
    public static class PasswordHelper
    {
        // Current version and default parameters
        private const int CurrentVersion = 1;
        private const int DefaultIterations = 600000; // OWASP 2024 recommendation for PBKDF2-HMAC-SHA256
        private const int SaltSizeBytes = 16;         // 128-bit salt
        private const int HashSizeBytes = 32;         // 256-bit hash (SHA256)
        private const string VersionPrefix = "v1";

        public static string DefaultTempPassword { get { return GenerateTemporaryPassword(); } }

        /// <summary>
        /// Hashes a plaintext password using PBKDF2-HMAC-SHA256.
        /// Returns a self-contained string with version, iterations, salt, and hash.
        /// </summary>
        public static string HashPassword(string plaintextPassword, int iterations = DefaultIterations)
        {
            if (string.IsNullOrWhiteSpace(plaintextPassword))
            {
                throw new ArgumentException("Password is required.", nameof(plaintextPassword));
            }

            if (iterations < 10000)
            {
                throw new ArgumentOutOfRangeException(nameof(iterations), "Iterations must be at least 10,000.");
            }

            // Generate cryptographically secure random salt
            byte[] salt = new byte[SaltSizeBytes];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Derive key using PBKDF2
            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(plaintextPassword, salt, iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSizeBytes);
            }

            // Format: v1${iterations}${saltBase64}${hashBase64}
            return $"{VersionPrefix}${iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Verifies a plaintext password against a stored hash.
        /// Supports versioned hash formats for future algorithm upgrades.
        /// </summary>
        public static bool VerifyPassword(string plaintextPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(plaintextPassword) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            try
            {
                // Parse the stored hash format
                var parts = storedHash.Split('$');
                if (parts.Length != 4)
                {
                    // Legacy format or invalid - reject
                    return false;
                }

                string version = parts[0];
                if (!int.TryParse(parts[1], out int iterations))
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                // Validate parameters
                if (salt.Length != SaltSizeBytes || expectedHash.Length != HashSizeBytes)
                {
                    return false;
                }

                if (iterations < 10000)
                {
                    // Too weak - reject for security
                    return false;
                }

                // Verify using same parameters
                byte[] computedHash;
                using (var pbkdf2 = new Rfc2898DeriveBytes(plaintextPassword, salt, iterations, HashAlgorithmName.SHA256))
                {
                    computedHash = pbkdf2.GetBytes(HashSizeBytes);
                }

                // Constant-time comparison to prevent timing attacks
                return FixedTimeEquals(computedHash, expectedHash);
            }
            catch (FormatException)
            {
                // Invalid base64 or format
                return false;
            }
            catch
            {
                // Any other error - fail securely
                return false;
            }
        }

        /// <summary>
        /// Constant-time byte array comparison to prevent timing attacks.
        /// </summary>
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }

        /// <summary>
        /// Checks if a stored hash uses current parameters and should be rehashed on next login.
        /// </summary>
        public static bool NeedsRehash(string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
            {
                return true;
            }

            try
            {
                var parts = storedHash.Split('$');
                if (parts.Length != 4 || parts[0] != VersionPrefix)
                {
                    return true; // Legacy or unknown format
                }

                if (!int.TryParse(parts[1], out int iterations))
                {
                    return true;
                }

                // Rehash if iterations are below current default
                return iterations < DefaultIterations;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Generates a cryptographically secure temporary password for admin reset / CSV import.
        /// The caller must hash before persisting and may show the plaintext once.
        /// </summary>
        public static string GenerateTemporaryPassword(int length = 16)
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%&*";
            var bytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            var sb = new StringBuilder(length);
            for (var i = 0; i < length; i++)
            {
                sb.Append(alphabet[bytes[i] % alphabet.Length]);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Validates password complexity requirements.
        /// Minimum 12 characters with uppercase, lowercase, digit, and special character.
        /// </summary>
        public static bool MeetsComplexity(string password, out string errorMessage)
        {
            errorMessage = null;
            if (string.IsNullOrEmpty(password) || password.Length < 12)
            {
                errorMessage = "Password must be at least 12 characters.";
                return false;
            }

            var hasUpper = false;
            var hasLower = false;
            var hasDigit = false;
            var hasSpecial = false;
            foreach (var ch in password)
            {
                if (char.IsUpper(ch)) hasUpper = true;
                else if (char.IsLower(ch)) hasLower = true;
                else if (char.IsDigit(ch)) hasDigit = true;
                else if (!char.IsLetterOrDigit(ch)) hasSpecial = true;
            }

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                errorMessage = "Password must be at least 8 characters and include an uppercase letter, a lowercase letter, a number, and a special character.";
                return false;
            }

            return true;
        }
    }
}
