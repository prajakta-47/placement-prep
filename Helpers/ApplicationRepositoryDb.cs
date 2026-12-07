using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    public sealed class ApplicationStatusChangedEventArgs : EventArgs
    {
        public int ApplicationId { get; private set; }
        public string Status { get; private set; }
        public ApplicationStatusChangedEventArgs(int applicationId, string status) { ApplicationId = applicationId; Status = status; }
    }

    public class ApplicationKpiSummary
    {
        public int TotalApplications { get; set; }
        public int AppliedCount { get; set; }
        public int ShortlistedCount { get; set; }
        public int InProcessCount { get; set; }
        public int OfferedCount { get; set; }
        public int RejectedCount { get; set; }
        public int WithdrawnCount { get; set; }
    }

    public class ApplicationSearchResult
    {
        public List<ApplicationItem> Items { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ApplicationItem
    {
        public int ApplicationId { get; set; }
        public string StudentRollNo { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentDepartment { get; set; }
        public double StudentCgpa { get; set; }
        public string DriveId { get; set; }
        public string DriveCode { get; set; }
        public string CompanyName { get; set; }
        public string JobTitle { get; set; }
        public string JobRole => JobTitle;
        public string ApplicationStatus => Status;
        public string OfferPackageDisplay => OfferPackageLpa.HasValue ? OfferPackageLpa.Value.ToString("0.0", CultureInfo.InvariantCulture) + " LPA" : "Not disclosed";
        public string Location { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; }
        public string RecruitmentStage { get; set; }
        public double? OfferPackageLpa { get; set; }
        public string ResumeVersion { get; set; }

        public string StatusClass
        {
            get
            {
                switch ((Status ?? string.Empty).Trim().ToLowerInvariant())
                {
                    case "applied": return "status-pill status-draft";
                    case "shortlisted": return "status-pill status-process";
                    case "in process": return "status-pill status-process";
                    case "offered": return "status-pill status-active";
                    case "rejected": return "status-pill status-suspended";
                    case "withdrawn": return "status-pill status-draft";
                    default: return "status-pill status-draft";
                }
            }
        }
    }

    public class ApplicationRepositoryDb
    {
        public event EventHandler<ApplicationStatusChangedEventArgs> ApplicationStatusChanged;
        public ApplicationKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Applications) AS TotalApplications,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'Applied') AS AppliedCount,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'Shortlisted') AS ShortlistedCount,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'In Process') AS InProcessCount,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'Offered') AS OfferedCount,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'Rejected') AS RejectedCount,
                        (SELECT COUNT(*) FROM dbo.Applications WHERE Status = 'Withdrawn') AS WithdrawnCount;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ApplicationKpiSummary
                        {
                            TotalApplications = reader.GetInt32(0),
                            AppliedCount = reader.GetInt32(1),
                            ShortlistedCount = reader.GetInt32(2),
                            InProcessCount = reader.GetInt32(3),
                            OfferedCount = reader.GetInt32(4),
                            RejectedCount = reader.GetInt32(5),
                            WithdrawnCount = reader.GetInt32(6)
                        };
                    }
                }
            }
            return new ApplicationKpiSummary();
        }

        public ApplicationSearchResult SearchApplications(string studentRollNo, string driveId, string companyName, string status, int pageIndex, int pageSize)
        {
            var items = new List<ApplicationItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string> { "1=1" };
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(studentRollNo))
                {
                    where.Add("a.StudentRollNo = @StudentRollNo");
                    parameters.Add(new SqlParameter("@StudentRollNo", studentRollNo.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(driveId))
                {
                    where.Add("a.DriveId = @DriveId");
                    parameters.Add(new SqlParameter("@DriveId", driveId.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(companyName) && !string.Equals(companyName, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("d.CompanyName = @CompanyName");
                    parameters.Add(new SqlParameter("@CompanyName", companyName.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("a.Status = @Status");
                    parameters.Add(new SqlParameter("@Status", status.Trim()));
                }

                var whereClause = "WHERE " + string.Join(" AND ", where);

                // Get total count
                cmd.CommandText = $@"
                    SELECT COUNT(*) 
                    FROM dbo.Applications a
                    INNER JOIN dbo.Students s ON a.StudentRollNo = s.RollNo
                    INNER JOIN dbo.PlacementDrives d ON a.DriveId = d.DriveId
                    {whereClause}";
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT 
                        a.ApplicationId, a.StudentRollNo, a.DriveId, a.ApplicationDate, a.Status, 
                        a.RecruitmentStage, a.OfferPackageLpa, a.ResumeVersion,
                        s.Name as StudentName, s.Email as StudentEmail, s.Department as StudentDepartment, s.CGPA as StudentCgpa,
                        d.DriveId as DriveCode, d.CompanyName, d.JobTitle, d.Location
                    FROM dbo.Applications a
                    INNER JOIN dbo.Students s ON a.StudentRollNo = s.RollNo
                    INNER JOIN dbo.PlacementDrives d ON a.DriveId = d.DriveId
                    {whereClause}
                    ORDER BY a.ApplicationDate DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapApplication(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new ApplicationSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public List<ApplicationItem> GetStudentApplications(string studentRollNo)
        {
            var items = new List<ApplicationItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        a.ApplicationId, a.StudentRollNo, a.DriveId, a.ApplicationDate, a.Status, 
                        a.RecruitmentStage, a.OfferPackageLpa, a.ResumeVersion,
                        s.Name as StudentName, s.Email as StudentEmail, s.Department as StudentDepartment, s.CGPA as StudentCgpa,
                        d.DriveId as DriveCode, d.CompanyName, d.JobTitle, d.Location
                    FROM dbo.Applications a
                    INNER JOIN dbo.Students s ON a.StudentRollNo = s.RollNo
                    INNER JOIN dbo.PlacementDrives d ON a.DriveId = d.DriveId
                    WHERE a.StudentRollNo = @StudentRollNo
                    ORDER BY a.ApplicationDate DESC";
                cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapApplication(reader));
                    }
                }
            }
            return items;
        }

        public List<ApplicationItem> GetDriveApplications(string driveId)
        {
            var items = new List<ApplicationItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        a.ApplicationId, a.StudentRollNo, a.DriveId, a.ApplicationDate, a.Status, 
                        a.RecruitmentStage, a.OfferPackageLpa, a.ResumeVersion,
                        s.Name as StudentName, s.Email as StudentEmail, s.Department as StudentDepartment, s.CGPA as StudentCgpa,
                        d.DriveId as DriveCode, d.CompanyName, d.JobTitle, d.Location
                    FROM dbo.Applications a
                    INNER JOIN dbo.Students s ON a.StudentRollNo = s.RollNo
                    INNER JOIN dbo.PlacementDrives d ON a.DriveId = d.DriveId
                    WHERE a.DriveId = @DriveId
                    ORDER BY 
                        CASE a.Status 
                            WHEN 'Offered' THEN 1 
                            WHEN 'In Process' THEN 2 
                            WHEN 'Shortlisted' THEN 3 
                            WHEN 'Applied' THEN 4 
                            ELSE 5 
                        END,
                        a.ApplicationDate";
                cmd.Parameters.AddWithValue("@DriveId", driveId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapApplication(reader));
                    }
                }
            }
            return items;
        }

        public ApplicationItem GetById(int applicationId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        a.ApplicationId, a.StudentRollNo, a.DriveId, a.ApplicationDate, a.Status, 
                        a.RecruitmentStage, a.OfferPackageLpa, a.ResumeVersion,
                        s.Name as StudentName, s.Email as StudentEmail, s.Department as StudentDepartment, s.CGPA as StudentCgpa,
                        d.DriveId as DriveCode, d.CompanyName, d.JobTitle, d.Location
                    FROM dbo.Applications a
                    INNER JOIN dbo.Students s ON a.StudentRollNo = s.RollNo
                    INNER JOIN dbo.PlacementDrives d ON a.DriveId = d.DriveId
                    WHERE a.ApplicationId = @ApplicationId";
                cmd.Parameters.AddWithValue("@ApplicationId", applicationId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapApplication(reader);
                    }
                }
            }
            return null;
        }

        public bool ApplyForDrive(string studentRollNo, string driveId, string resumeVersion, out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(studentRollNo) || string.IsNullOrWhiteSpace(driveId))
            {
                error = "Student and Drive are required.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                try
                {
                    // Check if student exists
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Students WHERE RollNo = @StudentRollNo";
                    cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        error = "Student not found.";
                        return false;
                    }

                    // Check if drive exists and is open for applications
                    cmd.CommandText = "SELECT DriveId, Status, ApplicationDeadline FROM dbo.PlacementDrives WHERE DriveId = @DriveId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@DriveId", driveId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            error = "Placement drive not found.";
                            return false;
                        }
                        string driveStatus = reader.GetString(1);
                        DateTime deadline = reader.GetDateTime(2);
                        reader.Close();

                        if (!string.Equals(driveStatus, "Scheduled", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(driveStatus, "Open", StringComparison.OrdinalIgnoreCase))
                        {
                            error = "Applications are not open for this drive.";
                            return false;
                        }

                        if (DateTime.UtcNow > deadline)
                        {
                            error = "Application deadline has passed.";
                            return false;
                        }
                    }

                    // Check for duplicate application
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Applications WHERE StudentRollNo = @StudentRollNo AND DriveId = @DriveId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);
                    cmd.Parameters.AddWithValue("@DriveId", driveId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        error = "You have already applied for this drive.";
                        return false;
                    }

                    // Check eligibility
                    cmd.CommandText = @"
                        SELECT s.CGPA, s.ActiveBacklogs, s.GraduationYear, d.EligibilityMinCgpa, d.MaxAllowedBacklogs, d.GraduationBatch
                        FROM dbo.Students s
                        CROSS JOIN dbo.PlacementDrives d
                        WHERE s.RollNo = @StudentRollNo AND d.DriveId = @DriveId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);
                    cmd.Parameters.AddWithValue("@DriveId", driveId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            double studentCgpa = (double)reader.GetDecimal(0);
                            int activeBacklogs = reader.GetInt32(1);
                            int graduationYear = reader.GetInt32(2);
                            double minCgpa = (double)reader.GetDecimal(3);
                            int maxBacklogs = reader.GetInt32(4);
                            int targetBatch = reader.GetInt32(5);

                            if (studentCgpa < minCgpa)
                            {
                                error = $"Your CGPA ({studentCgpa:F2}) is below the required minimum ({minCgpa:F2}).";
                                return false;
                            }
                            if (activeBacklogs > maxBacklogs)
                            {
                                error = $"You have {activeBacklogs} active backlogs, maximum allowed is {maxBacklogs}.";
                                return false;
                            }
                            if (graduationYear != targetBatch)
                            {
                                error = $"This drive is for batch {targetBatch}, you are in batch {graduationYear}.";
                                return false;
                            }
                        }
                        else
                        {
                            error = "Could not verify eligibility.";
                            return false;
                        }
                    }

                    // Insert application
                    cmd.CommandText = @"
                        INSERT INTO dbo.Applications (StudentRollNo, DriveId, Status, RecruitmentStage, ResumeVersion)
                        VALUES (@StudentRollNo, @DriveId, 'Applied', 'Application Submitted', @ResumeVersion);
                        SELECT SCOPE_IDENTITY();";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);
                    cmd.Parameters.AddWithValue("@DriveId", driveId);
                    cmd.Parameters.AddWithValue("@ResumeVersion", (object)resumeVersion ?? DBNull.Value);

                    var result = cmd.ExecuteScalar();
                    return result != null;
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627) // Unique constraint violation
                {
                    error = "You have already applied for this drive.";
                    return false;
                }
                catch (Exception ex)
                {
                    error = "Application failed: " + ex.Message;
                    return false;
                }
            }
        }

        public bool UpdateApplicationStatus(int applicationId, string status, string recruitmentStage, double? offerPackage, out string error)
        {
            error = null;

            var allowedStatuses = new[] { "Applied", "Shortlisted", "In Process", "Offered", "Rejected", "Withdrawn" };
            if (applicationId <= 0 || string.IsNullOrWhiteSpace(status) ||
                !allowedStatuses.Any(value => string.Equals(value, status.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                error = "A valid application and status are required.";
                return false;
            }
            if (recruitmentStage != null && recruitmentStage.Trim().Length > 100)
            {
                error = "Recruitment stage must be 100 characters or fewer.";
                return false;
            }
            if (offerPackage.HasValue && (offerPackage.Value < 0 || offerPackage.Value > 9999.99))
            {
                error = "Offer package must be between 0 and 9,999.99 LPA.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Applications SET
                        Status = @Status,
                        RecruitmentStage = @RecruitmentStage,
                        OfferPackageLpa = @OfferPackageLpa,
                        UpdatedAt = GETDATE()
                    WHERE ApplicationId = @ApplicationId";

                cmd.Parameters.AddWithValue("@ApplicationId", applicationId);
                cmd.Parameters.AddWithValue("@Status", allowedStatuses.First(value => string.Equals(value, status.Trim(), StringComparison.OrdinalIgnoreCase)));
                cmd.Parameters.AddWithValue("@RecruitmentStage", (object)recruitmentStage ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfferPackageLpa", (object)offerPackage ?? DBNull.Value);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    error = "Application not found.";
                    return false;
                }
                var handler = ApplicationStatusChanged;
                if (handler != null) handler(this, new ApplicationStatusChangedEventArgs(applicationId, allowedStatuses.First(value => string.Equals(value, status.Trim(), StringComparison.OrdinalIgnoreCase))));
                return true;
            }
        }

        public bool WithdrawApplication(int applicationId, string studentRollNo, out string error)
        {
            error = null;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                // Check ownership
                cmd.CommandText = "SELECT StudentRollNo, Status FROM dbo.Applications WHERE ApplicationId = @ApplicationId";
                cmd.Parameters.AddWithValue("@ApplicationId", applicationId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Application not found.";
                        return false;
                    }

                    string ownerRollNo = reader.GetString(0);
                    string currentStatus = reader.GetString(1);
                    reader.Close();

                    if (!string.Equals(ownerRollNo, studentRollNo, StringComparison.OrdinalIgnoreCase))
                    {
                        error = "You can only withdraw your own applications.";
                        return false;
                    }

                    if (string.Equals(currentStatus, "Offered", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(currentStatus, "Rejected", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(currentStatus, "Withdrawn", StringComparison.OrdinalIgnoreCase))
                    {
                        error = $"Cannot withdraw application with status '{currentStatus}'.";
                        return false;
                    }
                }

                cmd.CommandText = @"
                    UPDATE dbo.Applications SET
                        Status = 'Withdrawn',
                        UpdatedAt = GETDATE()
                    WHERE ApplicationId = @ApplicationId";

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool IsStudentApplied(string studentRollNo, string driveId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM dbo.Applications WHERE StudentRollNo = @StudentRollNo AND DriveId = @DriveId";
                cmd.Parameters.AddWithValue("@StudentRollNo", studentRollNo);
                cmd.Parameters.AddWithValue("@DriveId", driveId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static ApplicationItem MapApplication(IDataReader reader)
        {
            return new ApplicationItem
            {
                ApplicationId = reader.GetInt32(0),
                StudentRollNo = reader.GetString(1),
                DriveId = reader.GetString(2),
                ApplicationDate = reader.GetDateTime(3),
                Status = reader.GetString(4),
                RecruitmentStage = reader.IsDBNull(5) ? null : reader.GetString(5),
                OfferPackageLpa = reader.IsDBNull(6) ? (double?)null : (double)reader.GetDecimal(6),
                ResumeVersion = reader.IsDBNull(7) ? null : reader.GetString(7),
                StudentName = reader.GetString(8),
                StudentEmail = reader.GetString(9),
                StudentDepartment = reader.GetString(10),
                StudentCgpa = (double)reader.GetDecimal(11),
                DriveCode = reader.GetString(12),
                CompanyName = reader.GetString(13),
                JobTitle = reader.GetString(14),
                Location = reader.IsDBNull(15) ? null : reader.GetString(15)
            };
        }
    }
}
