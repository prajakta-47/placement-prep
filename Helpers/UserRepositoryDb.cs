using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed UserRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory UserRepository for drop-in replacement.
    /// </summary>
    public class UserRepositoryDb
    {
        public UserKpiSummary GetKpiSummary()
        {
            // Return live counts from DB
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Users) AS TotalAccounts,
                        (SELECT COUNT(*) FROM dbo.Users WHERE UserRole = 'Faculty') AS FacultyMembers,
                        (SELECT COUNT(*) FROM dbo.Users WHERE UserRole = 'Student') AS EnrolledStudents,
                        (SELECT COUNT(*) FROM dbo.Users WHERE UserRole = 'Admin') AS Administrators,
                        (SELECT COUNT(*) FROM dbo.Users WHERE AccountStatus = 'Active') AS ActiveCount,
                        (SELECT COUNT(DISTINCT Department) FROM dbo.Users WHERE Department IS NOT NULL) AS FacultyDepartments;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserKpiSummary
                        {
                            TotalAccounts = reader.GetInt32(0),
                            FacultyMembers = reader.GetInt32(1),
                            EnrolledStudents = reader.GetInt32(2),
                            Administrators = reader.GetInt32(3),
                            ActiveCount = reader.GetInt32(4),
                            FacultyDepartments = reader.GetInt32(5)
                        };
                    }
                }
            }
            return new UserKpiSummary();
        }

        public AppUser GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT UserId, FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, ProfilePictureUrl, LastActiveAt, CreatedAt FROM dbo.Users WHERE Email = @Email AND AccountStatus = 'Active'";
                cmd.Parameters.AddWithValue("@Email", email.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public AppUser GetByEmailForSecurity(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT UserId, FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, ProfilePictureUrl, LastActiveAt, CreatedAt FROM dbo.Users WHERE Email=@Email";
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email.Trim();
                using (var reader = cmd.ExecuteReader()) return reader.Read() ? MapUser(reader) : null;
            }
        }

        public AppUser GetById(int userId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT UserId, FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, ProfilePictureUrl, LastActiveAt, CreatedAt FROM dbo.Users WHERE UserId = @UserId";
                cmd.Parameters.AddWithValue("@UserId", userId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public int CreateUser(AppUser user, string passwordHash)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Users (FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, ProfilePictureUrl, LastActiveAt, CreatedAt)
                    OUTPUT INSERTED.UserId
                    VALUES (@FullName, @Email, @PasswordHash, @EnrollmentId, @UserRole, @Department, @AccountStatus, @IsOnboardingCompleted, @ProfilePictureUrl, @LastActiveAt, @CreatedAt);";

                cmd.Parameters.AddWithValue("@FullName", user.FullName?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@Email", user.Email?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@EnrollmentId", (object)user.EnrollmentId?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserRole", user.UserRole ?? "Student");
                cmd.Parameters.AddWithValue("@Department", (object)user.Department?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AccountStatus", user.AccountStatus?.Trim() ?? "Active");
                cmd.Parameters.AddWithValue("@IsOnboardingCompleted", user.IsOnboardingCompleted);
                cmd.Parameters.AddWithValue("@ProfilePictureUrl", (object)user.ProfilePictureUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public void UpdateUser(AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Users SET
                        FullName = @FullName,
                        Email = @Email,
                        EnrollmentId = @EnrollmentId,
                        UserRole = @UserRole,
                        Department = @Department,
                        AccountStatus = @AccountStatus,
                        IsOnboardingCompleted = @IsOnboardingCompleted,
                        ProfilePictureUrl = @ProfilePictureUrl,
                        LastActiveAt = @LastActiveAt
                    WHERE UserId = @UserId;";

                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                cmd.Parameters.AddWithValue("@FullName", user.FullName?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@Email", user.Email?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@EnrollmentId", (object)user.EnrollmentId?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserRole", user.UserRole ?? "Student");
                cmd.Parameters.AddWithValue("@Department", (object)user.Department?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AccountStatus", user.AccountStatus?.Trim() ?? "Active");
                cmd.Parameters.AddWithValue("@IsOnboardingCompleted", user.IsOnboardingCompleted);
                cmd.Parameters.AddWithValue("@ProfilePictureUrl", (object)user.ProfilePictureUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);

                cmd.ExecuteNonQuery();
            }
        }

        public bool EmailExists(string email, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                if (excludeUserId.HasValue)
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email AND UserId <> @ExcludeUserId";
                    cmd.Parameters.AddWithValue("@ExcludeUserId", excludeUserId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";
                }
                cmd.Parameters.AddWithValue("@Email", email.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public IList<string> GetDepartments()
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Department FROM dbo.Users WHERE Department IS NOT NULL ORDER BY Department";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }
            }
            return list;
        }

        public int? GetPrimaryAdminUserId()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT TOP 1 UserId FROM dbo.Users WHERE UserRole = 'Admin' AND AccountStatus = 'Active' ORDER BY UserId";
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : (int?)null;
            }
        }

        public void ResetPasswordHash(int userId, string passwordHash)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Users SET PasswordHash = @PasswordHash, LastActiveAt = @LastActiveAt WHERE UserId = @UserId";
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Updates user profile information (full name, email, department, enrollment ID).
        /// </summary>
        public void UpdateUserProfile(int userId, string fullName, string email, string department, string enrollmentId)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Users SET
                        FullName = @FullName,
                        Email = @Email,
                        Department = @Department,
                        EnrollmentId = @EnrollmentId,
                        LastActiveAt = @LastActiveAt
                    WHERE UserId = @UserId";

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@FullName", fullName?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@Email", email?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@Department", (object)department?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EnrollmentId", (object)enrollmentId?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateProfilePicture(int userId, string profilePictureUrl)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            if (string.IsNullOrWhiteSpace(profilePictureUrl) || profilePictureUrl.Length > 500 ||
                !profilePictureUrl.StartsWith("~/Uploads/avatars/", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("A valid profile photo path is required.", nameof(profilePictureUrl));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Users SET ProfilePictureUrl = @Url WHERE UserId = @UserId";
                cmd.Parameters.Add("@Url", SqlDbType.NVarChar, 500).Value = profilePictureUrl;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Profile was not found.");
            }
        }

        /// <summary>
        /// Creates a new user account with Student role and links to a student profile.
        /// Returns the new UserId.
        /// </summary>
        public int CreateStudentUser(AppUser user, string passwordHash, out int studentId)
        {
            studentId = 0;

            if (user == null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    cmd.Transaction = tx;

                    try
                    {
                        // 1. Create user account
                        cmd.CommandText = @"
                            INSERT INTO dbo.Users (FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, CreatedAt, LastActiveAt)
                            OUTPUT INSERTED.UserId
                            VALUES (@FullName, @Email, @PasswordHash, @EnrollmentId, @UserRole, @Department, @AccountStatus, @IsOnboardingCompleted, @CreatedAt, @LastActiveAt);";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@FullName", user.FullName?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Email", user.Email?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        cmd.Parameters.AddWithValue("@EnrollmentId", (object)user.EnrollmentId?.Trim() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@UserRole", user.UserRole ?? "Student");
                        cmd.Parameters.AddWithValue("@Department", (object)user.Department?.Trim() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@AccountStatus", user.AccountStatus ?? "Active");
                        cmd.Parameters.AddWithValue("@IsOnboardingCompleted", user.IsOnboardingCompleted);
                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);

                        var userIdObj = cmd.ExecuteScalar();
                        int newUserId = Convert.ToInt32(userIdObj);
                        user.UserId = newUserId;

                        // 2. Create student profile linked to user
                        if (!string.IsNullOrWhiteSpace(user.EnrollmentId))
                        {
                            var studentRepo = new StudentRepositoryDb();
                            var student = new StudentItem
                            {
                                StudentId = newUserId,
                                FullName = user.FullName,
                                EnrollmentId = user.EnrollmentId,
                                Email = user.Email,
                                Department = user.Department ?? "Computer Science",
                                Cgpa = 0.0,
                                GraduationYear = DateTime.UtcNow.Year + 1,
                                TechnicalSkills = "",
                                PlacementEligibility = "Ineligible",
                                PlacementStatus = "Unplaced",
                                ReadinessScore = 0,
                                AssessmentsCompleted = 0,
                                InterviewCount = 0
                            };
                            studentRepo.CreateStudent(student);
                            studentId = newUserId; // Use the user ID as student ID link
                        }

                        tx.Commit();
                        return newUserId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Validates current password and updates to new password hash.
        /// Returns true if current password was valid and update succeeded.
        /// </summary>
        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var user = GetById(userId);
            if (user == null) return false;

            if (!PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash))
            {
                return false;
            }

            var newHash = PasswordHelper.HashPassword(newPassword);
            ResetPasswordHash(userId, newHash);
            return true;
        }

        /// <summary>
        /// Searches users with filters and pagination (matches in-memory UserRepository interface).
        /// </summary>
        public PagedResult<AppUser> SearchUsers(
            string search,
            string role,
            string status,
            string department,
            int pageIndex,
            int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<AppUser>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    where.Add("(FullName LIKE @Search OR Email LIKE @Search OR EnrollmentId LIKE @Search OR UserId LIKE @Search)");
                    parameters.Add(new SqlParameter("@Search", "%" + term + "%"));
                }

                if (!string.IsNullOrWhiteSpace(role) && !string.Equals(role, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("UserRole = @Role");
                    parameters.Add(new SqlParameter("@Role", role.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("AccountStatus = @Status");
                    parameters.Add(new SqlParameter("@Status", status.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(department) && !string.Equals(department, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Department = @Department");
                    parameters.Add(new SqlParameter("@Department", department.Trim()));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Users " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT UserId, FullName, Email, PasswordHash, EnrollmentId, UserRole, Department, AccountStatus, IsOnboardingCompleted, ProfilePictureUrl, LastActiveAt, CreatedAt
                    FROM dbo.Users
                    {whereClause}
                    ORDER BY UserId
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapUser(reader));
                    }
                }
            }

            return new PagedResult<AppUser>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Imports users from CSV data (matches in-memory UserRepository interface).
        /// </summary>
        public UserImportResult ImportUsers(IEnumerable<AppUser> rows, Func<AppUser, string> passwordFactory)
        {
            var result = new UserImportResult();
            if (rows == null) return result;

            var rowNumber = 1;
            foreach (var row in rows)
            {
                rowNumber++;
                try
                {
                    string validationError;
                    if (!UserRepository.ValidateUserForSave(row, isNew: true, out validationError))
                    {
                        result.Failed++;
                        result.Messages.Add("Row " + rowNumber + ": " + validationError);
                        continue;
                    }

                    if (EmailExists(row.Email))
                    {
                        result.Skipped++;
                        result.Messages.Add("Row " + rowNumber + ": skipped duplicate email '" + row.Email + "'.");
                        continue;
                    }

                    var tempPassword = passwordFactory != null ? passwordFactory(row) : PasswordHelper.DefaultTempPassword;
                    var hash = PasswordHelper.HashPassword(tempPassword);

                    if (string.IsNullOrWhiteSpace(row.AccountStatus))
                    {
                        row.AccountStatus = "Active";
                    }

                    CreateUser(row, hash);
                    result.Created++;
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.Messages.Add("Row " + rowNumber + ": " + ex.Message);
                }
            }

            return result;
        }

        /// <summary>
        /// Sets account status (matches in-memory UserRepository interface).
        /// </summary>
        public void SetAccountStatus(int userId, string status)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
            if (string.IsNullOrWhiteSpace(status)) throw new ArgumentException("Status is required.", nameof(status));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Users SET AccountStatus = @Status, LastActiveAt = @LastActiveAt WHERE UserId = @UserId";
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Status", status.Trim());
                cmd.Parameters.AddWithValue("@LastActiveAt", DateTime.UtcNow);
                cmd.ExecuteNonQuery();
            }
        }

        private static AppUser MapUser(IDataReader reader)
        {
            return new AppUser
            {
                UserId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                PasswordHash = reader.GetString(3),
                EnrollmentId = reader.IsDBNull(4) ? null : reader.GetString(4),
                UserRole = reader.GetString(5),
                Department = reader.IsDBNull(6) ? null : reader.GetString(6),
                AccountStatus = reader.GetString(7),
                IsOnboardingCompleted = reader.GetBoolean(8),
                ProfilePictureUrl = reader.IsDBNull(9) ? null : reader.GetString(9),
                LastActiveAt = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                CreatedAt = reader.GetDateTime(11)
            };
        }
    }
}
