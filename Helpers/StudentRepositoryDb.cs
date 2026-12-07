using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed StudentRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory StudentRepository for drop-in replacement.
    /// </summary>
    public class StudentRepositoryDb
    {
        public StudentKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Students) AS TotalStudents,
                        (SELECT COUNT(*) FROM dbo.Students WHERE CGPA >= 6.50 AND ActiveBacklogs = 0) AS EligibleCount,
                        (SELECT COUNT(*) FROM dbo.Students WHERE PlacementStatus = 'Placed') AS PlacedCount,
                        (SELECT COUNT(*) FROM dbo.Students WHERE Skills IS NULL OR Skills = '') AS ProfilesIncomplete;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new StudentKpiSummary
                        {
                            TotalStudents = reader.GetInt32(0),
                            EligibleCount = reader.GetInt32(1),
                            PlacedCount = reader.GetInt32(2),
                            ProfilesIncomplete = reader.GetInt32(3)
                        };
                    }
                }
            }
            return new StudentKpiSummary();
        }

        public List<string> GetDepartments()
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Department FROM dbo.Students WHERE Department IS NOT NULL ORDER BY Department";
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

        public List<int> GetGraduationYears()
        {
            var list = new List<int>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT GraduationYear FROM dbo.Students WHERE GraduationYear > 0 ORDER BY GraduationYear";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetInt32(0));
                    }
                }
            }
            return list;
        }

        public bool EnrollmentIdExists(string enrollmentId, int? excludeStudentId)
        {
            if (string.IsNullOrWhiteSpace(enrollmentId)) return false;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                if (excludeStudentId.HasValue)
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Students WHERE RollNo = @EnrollmentId AND RollNo <> @ExcludeId";
                    cmd.Parameters.AddWithValue("@ExcludeId", excludeStudentId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Students WHERE RollNo = @EnrollmentId";
                }
                cmd.Parameters.AddWithValue("@EnrollmentId", enrollmentId.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool EmailExists(string email, int? excludeStudentId)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                if (excludeStudentId.HasValue)
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Students WHERE Email = @Email AND RollNo <> @ExcludeId";
                    cmd.Parameters.AddWithValue("@ExcludeId", excludeStudentId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Students WHERE Email = @Email";
                }
                cmd.Parameters.AddWithValue("@Email", email.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public StudentSearchResult SearchStudents(string query, string department, string gradYear, string eligibility, string placementStatus, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<StudentItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var q = query.Trim();
                    where.Add("(Name LIKE @Query OR RollNo LIKE @Query OR Email LIKE @Query OR CompanyPlaced LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + q + "%"));
                }

                if (!string.IsNullOrEmpty(department) && !string.Equals(department, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Department = @Department");
                    parameters.Add(new SqlParameter("@Department", department.Trim()));
                }

                int yearVal;
                if (!string.IsNullOrEmpty(gradYear) && !string.Equals(gradYear, "All", StringComparison.OrdinalIgnoreCase) && int.TryParse(gradYear, out yearVal))
                {
                    where.Add("GraduationYear = @GradYear");
                    parameters.Add(new SqlParameter("@GradYear", yearVal));
                }

                if (!string.IsNullOrEmpty(eligibility) && !string.Equals(eligibility, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("CASE WHEN CGPA >= 6.50 AND ActiveBacklogs = 0 THEN 'Eligible' ELSE 'Ineligible' END = @Eligibility");
                    parameters.Add(new SqlParameter("@Eligibility", eligibility.Trim()));
                }

                if (!string.IsNullOrEmpty(placementStatus) && !string.Equals(placementStatus, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("PlacementStatus = @PlacementStatus");
                    parameters.Add(new SqlParameter("@PlacementStatus", placementStatus.Trim()));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Students " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    {whereClause}
                    ORDER BY s.RollNo
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapStudent(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new StudentSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public StudentItem GetById(int studentId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    WHERE s.RollNo = @RollNo";
                cmd.Parameters.AddWithValue("@RollNo", studentId.ToString()); // Note: StudentId in memory is int, but RollNo is string
                
                // Try by RollNo first, if not found try by UserId
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapStudent(reader);
                    }
                }

                // Try by UserId
                cmd.CommandText = @"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    WHERE u.UserId = @UserId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@UserId", studentId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapStudent(reader);
                    }
                }
            }
            return null;
        }

        public StudentItem GetByRollNo(string rollNo)
        {
            if (string.IsNullOrWhiteSpace(rollNo)) return null;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    WHERE s.RollNo = @RollNo";
                cmd.Parameters.AddWithValue("@RollNo", rollNo.Trim());

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapStudent(reader);
                    }
                }
            }
            return null;
        }

        public List<StudentItem> GetAllStudents()
        {
            var list = new List<StudentItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    ORDER BY s.RollNo";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }
            return list;
        }

        public void CreateStudent(StudentItem student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Students (RollNo, Name, Department, ClassYear, CGPA, AvgScore, TestsCompleted,
                            Status, Trend, Email, ReadinessIndex, Skills,
                            GraduationYear, ActiveBacklogs, AttendancePercentage, UserId)
                    VALUES (@RollNo, @Name, @Department, @ClassYear, @CGPA, @AvgScore, @TestsCompleted,
                            @Status, @Trend, @Email, @ReadinessIndex, @Skills,
                            @GraduationYear, @ActiveBacklogs, @AttendancePercentage, @UserId)";
                
                cmd.Parameters.AddWithValue("@RollNo", student.EnrollmentId ?? "STU-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper());
                cmd.Parameters.AddWithValue("@Name", student.FullName ?? "");
                cmd.Parameters.AddWithValue("@Department", student.Department ?? "");
                cmd.Parameters.AddWithValue("@ClassYear", student.GraduationYear > 0 ? "Final Year (" + student.GraduationYear + ")" : "Final Year");
                cmd.Parameters.AddWithValue("@CGPA", student.Cgpa);
                cmd.Parameters.AddWithValue("@AvgScore", (double)student.ReadinessScore);
                cmd.Parameters.AddWithValue("@TestsCompleted", student.AssessmentsCompleted);
                cmd.Parameters.AddWithValue("@Status", student.PlacementEligibility ?? "Eligible");
                cmd.Parameters.AddWithValue("@Trend", "+0%");
                cmd.Parameters.AddWithValue("@Email", student.Email ?? "");
                cmd.Parameters.AddWithValue("@ReadinessIndex", (double)student.ReadinessScore);
                cmd.Parameters.AddWithValue("@Skills", (object)student.TechnicalSkills ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GraduationYear", student.GraduationYear > 0 ? student.GraduationYear : DateTime.UtcNow.Year);
                cmd.Parameters.AddWithValue("@ActiveBacklogs", 0);
                cmd.Parameters.AddWithValue("@AttendancePercentage", 100.0);
                cmd.Parameters.AddWithValue("@UserId", student.StudentId > 0 ? (object)student.StudentId : DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public List<StudentItem> GetAll()
        {
            var list = new List<StudentItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT s.RollNo, s.Name, s.Department, s.ClassYear, s.CGPA, s.AvgScore, s.TestsCompleted,
                           s.Status, s.Trend, s.Email, s.ReadinessIndex, s.BatchRank, s.TotalSolved, s.Skills,
                           s.GraduationYear, s.ActiveBacklogs, s.AttendancePercentage,
                           u.UserId,
                           s.GithubProfile, s.LinkedinProfile, s.Phone, s.College, s.TargetRole, s.LinkedInUrl, s.GitHubUrl, s.CodingProfileUrl
                    FROM dbo.Students s
                    LEFT JOIN dbo.Users u ON s.UserId = u.UserId
                    ORDER BY s.RollNo";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapStudent(reader));
                    }
                }
            }
            return list;
        }

        public void Update(StudentItem student)
        {
            UpdateStudent(student);
        }

        public void UpdateStudent(StudentItem student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Students SET
                        Name = @Name,
                        Department = @Department,
                        ClassYear = @ClassYear,
                        CGPA = @CGPA,
                        AvgScore = @AvgScore,
                        TestsCompleted = @TestsCompleted,
                        Status = @Status,
                        Trend = @Trend,
                        Email = @Email,
                        ReadinessIndex = @ReadinessIndex,
                        Skills = @Skills,
                        GraduationYear = @GraduationYear,
                        ActiveBacklogs = @ActiveBacklogs,
                        AttendancePercentage = @AttendancePercentage,
                        GithubProfile = @GithubProfile,
                        LinkedinProfile = @LinkedinProfile,
                        Phone = @Phone,
                        College = @College,
                        TargetRole = @TargetRole,
                        LinkedInUrl = @LinkedInUrl,
                        GitHubUrl = @GitHubUrl,
                        CodingProfileUrl = @CodingProfileUrl
                    WHERE RollNo = @RollNo";

                cmd.Parameters.AddWithValue("@RollNo", student.EnrollmentId ?? "");
                cmd.Parameters.AddWithValue("@Name", student.FullName ?? "");
                cmd.Parameters.AddWithValue("@Department", (object)student.Department ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClassYear", student.GraduationYear > 0 ? "Final Year (" + student.GraduationYear + ")" : "Final Year");
                cmd.Parameters.AddWithValue("@CGPA", student.Cgpa);
                cmd.Parameters.AddWithValue("@AvgScore", (double)student.ReadinessScore);
                cmd.Parameters.AddWithValue("@TestsCompleted", student.AssessmentsCompleted);
                cmd.Parameters.AddWithValue("@Status", student.PlacementEligibility ?? "Eligible");
                cmd.Parameters.AddWithValue("@Trend", "+0%");
                cmd.Parameters.AddWithValue("@Email", student.Email ?? "");
                cmd.Parameters.AddWithValue("@ReadinessIndex", (double)student.ReadinessScore);
                cmd.Parameters.AddWithValue("@Skills", (object)student.TechnicalSkills ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GraduationYear", student.GraduationYear > 0 ? student.GraduationYear : DateTime.UtcNow.Year);
                cmd.Parameters.AddWithValue("@ActiveBacklogs", 0);
                cmd.Parameters.AddWithValue("@AttendancePercentage", 100.0);
                cmd.Parameters.AddWithValue("@GithubProfile", (object)student.GithubProfile ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LinkedinProfile", (object)student.LinkedinProfile ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)student.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@College", (object)student.College ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TargetRole", (object)student.TargetRole ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LinkedInUrl", (object)student.LinkedInUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GitHubUrl", (object)student.GitHubUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CodingProfileUrl", (object)student.CodingProfileUrl ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void ToggleEligibility(int studentId)
        {
            var student = GetById(studentId);
            if (student != null)
            {
                student.PlacementEligibility = string.Equals(student.PlacementEligibility, "Eligible", StringComparison.OrdinalIgnoreCase)
                    ? "Ineligible"
                    : "Eligible";
                UpdateStudent(student);
            }
        }

        public void DeleteStudent(int studentId)
        {
            var student = GetById(studentId);
            if (student != null)
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM dbo.Students WHERE RollNo = @RollNo";
                    cmd.Parameters.AddWithValue("@RollNo", student.EnrollmentId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static StudentItem MapStudent(IDataReader reader)
        {
            var rollNo = reader.GetString(0);
            var userId = reader.IsDBNull(17) ? 0 : Convert.ToInt32(reader.GetValue(17), CultureInfo.InvariantCulture);
            var cgpa = reader.GetDecimal(4); // Ensure decimal or DBNull, cast safely
            var readinessIndex = reader.GetDecimal(10);
            var activeBacklogs = Convert.ToInt32(reader.GetValue(15), CultureInfo.InvariantCulture);

            string placementEligibility = (cgpa >= 6.50m && activeBacklogs == 0) ? "Eligible" : "Ineligible";
            string placementStatus = reader.GetString(7); // Status column

            return new StudentItem
            {
                StudentId = userId > 0 ? userId : int.TryParse(rollNo.Replace("STU-", "").Replace("EN-", "").Replace("CS", "").Replace("IT", "").Replace("EC", "").Replace("ME", ""), out int id) ? id : 0,
                FullName = reader.GetString(1),
                EnrollmentId = rollNo,
                Email = reader.GetString(9),
                Department = reader.GetString(2),
                GraduationYear = Convert.ToInt32(reader.GetValue(14), CultureInfo.InvariantCulture),
                Cgpa = !reader.IsDBNull(4) ? (double)reader.GetDecimal(4) : 0.0,
                PlacementEligibility = placementEligibility,
                PlacementStatus = placementStatus,
                CompanyPlaced = placementStatus == "Placed" ? "Company" : null,
                PackageLpa = null,
                TechnicalSkills = reader.IsDBNull(13) ? "" : reader.GetString(13),
                ResumeStatus = "Parsed & ATS Verified",
                AtsScore = (int)Math.Round((double)readinessIndex),
                ReadinessScore = (int)Math.Round((double)readinessIndex),
                AverageScore = reader.IsDBNull(5) ? 0.0 : (double)reader.GetDecimal(5),
                AssessmentsCompleted = Convert.ToInt32(reader.GetValue(6), CultureInfo.InvariantCulture),
                InterviewCount = 0,
                ActiveApplications = "None",
                GithubProfile = reader.IsDBNull(18) ? null : reader.GetString(18),
                LinkedinProfile = reader.IsDBNull(19) ? null : reader.GetString(19),
                Phone = reader.IsDBNull(20) ? null : reader.GetString(20),
                College = reader.IsDBNull(21) ? null : reader.GetString(21),
                TargetRole = reader.IsDBNull(22) ? null : reader.GetString(22),
                LinkedInUrl = reader.IsDBNull(23) ? null : reader.GetString(23),
                GitHubUrl = reader.IsDBNull(24) ? null : reader.GetString(24),
                CodingProfileUrl = reader.IsDBNull(25) ? null : reader.GetString(25),
                AvatarClass = "users-avatar avatar-blue",
                CreatedAt = DateTime.UtcNow.AddDays(-180),
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
