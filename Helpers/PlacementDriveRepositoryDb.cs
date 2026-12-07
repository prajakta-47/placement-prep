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
    /// Database-backed PlacementDriveRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory PlacementDriveRepository for drop-in replacement.
    /// </summary>
    public class PlacementDriveRepositoryDb
    {
        public DriveKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.PlacementDrives) AS TotalDrives,
                        (SELECT COUNT(*) FROM dbo.PlacementDrives WHERE Status IN ('Scheduled', 'Open')) AS OpenDrivesCount,
                        (SELECT COUNT(*) FROM dbo.PlacementDrives WHERE Status = 'Upcoming') AS UpcomingDrivesCount,
                        (SELECT SUM(Openings) FROM dbo.PlacementDrives) AS TotalOpeningsCount;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new DriveKpiSummary
                        {
                            TotalDrives = reader.GetInt32(0),
                            OpenDrivesCount = reader.GetInt32(1),
                            UpcomingDrivesCount = reader.GetInt32(2),
                            TotalOpeningsCount = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                        };
                    }
                }
            }
            return new DriveKpiSummary();
        }

        public List<string> GetStatuses()
        {
            return new List<string>
            {
                "Open",
                "Upcoming",
                "Closed",
                "Completed",
                "Draft",
                "Scheduled"
            };
        }

        public DriveSearchResult Search(string query, string company, string status, string department, int pageIndex, int pageSize, bool upcomingOnly = false, bool availableOnly = false)
        {
            var items = new List<PlacementDriveItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(CompanyName LIKE @Query OR JobTitle LIKE @Query OR DriveId LIKE @Query OR Location LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrWhiteSpace(company) && !string.Equals(company, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("CompanyName = @Company");
                    parameters.Add(new SqlParameter("@Company", company.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    var statuses = status.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(value => value.Trim())
                        .Where(value => value.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    if (statuses.Count == 1)
                    {
                        where.Add("Status = @Status0");
                        parameters.Add(new SqlParameter("@Status0", statuses[0]));
                    }
                    else if (statuses.Count > 1)
                    {
                        var statusParameters = new List<string>();
                        for (int i = 0; i < statuses.Count; i++)
                        {
                            var parameterName = "@Status" + i;
                            statusParameters.Add(parameterName);
                            parameters.Add(new SqlParameter(parameterName, statuses[i]));
                        }
                        where.Add("Status IN (" + string.Join(",", statusParameters) + ")");
                    }
                }

                if (!string.IsNullOrWhiteSpace(department) && !string.Equals(department, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("(EligibilityDepartments LIKE @Dept OR Location LIKE @Dept)");
                    parameters.Add(new SqlParameter("@Dept", "%" + department.Trim() + "%"));
                }

                if (upcomingOnly)
                {
                    where.Add("TRY_CONVERT(date, EventDate, 106) >= @Today");
                    parameters.Add(new SqlParameter("@Today", DateTime.Today));
                }
                if (availableOnly)
                {
                    where.Add("ApplicationDeadline >= @ApplicationToday");
                    parameters.Add(new SqlParameter("@ApplicationToday", DateTime.Today));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.PlacementDrives " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM dbo.PlacementDrives
                    {whereClause}
                    ORDER BY EventDate DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapDrive(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new DriveSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public PlacementDriveItem GetById(int driveId)
        {
            // Note: DriveId in DB is string, but we'll try to find by numeric ID if possible
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM dbo.PlacementDrives
                    WHERE DriveId = @DriveId";
                cmd.Parameters.AddWithValue("@DriveId", "DRV-" + DateTime.UtcNow.Year + "-" + driveId.ToString("D3"));

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapDrive(reader);
                    }
                }

                // Try to get by row number
                cmd.CommandText = @"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM (
                        SELECT *, ROW_NUMBER() OVER (ORDER BY EventDate DESC) as rn
                        FROM dbo.PlacementDrives
                    ) t
                    WHERE rn = @RowNum";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RowNum", driveId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapDrive(reader);
                    }
                }
            }
            return null;
        }

        public PlacementDriveItem GetByCode(string driveCode)
        {
            if (string.IsNullOrWhiteSpace(driveCode)) return null;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM dbo.PlacementDrives WHERE DriveId = @DriveId";
                cmd.Parameters.AddWithValue("@DriveId", driveCode.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? MapDrive(reader) : null;
                }
            }
        }

        public List<PlacementDriveItem> GetByCompanyId(int companyId)
        {
            var list = new List<PlacementDriveItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM dbo.PlacementDrives
                    WHERE CompanyId = @CompanyId
                    ORDER BY EventDate DESC";
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapDrive(reader));
                    }
                }
            }
            return list;
        }

        public List<PlacementDriveItem> GetByCompanyName(string companyName)
        {
            var list = new List<PlacementDriveItem>();
            if (string.IsNullOrWhiteSpace(companyName)) return list;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                           Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                           EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                           EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings
                    FROM dbo.PlacementDrives
                    WHERE CompanyName = @CompanyName
                    ORDER BY EventDate DESC";
                cmd.Parameters.AddWithValue("@CompanyName", companyName.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapDrive(reader));
                    }
                }
            }
            return list;
        }

        public bool Add(PlacementDriveItem item, out string error)
        {
            error = null;
            if (item == null)
            {
                error = "Drive payload is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.CompanyName))
            {
                error = "Sponsoring company is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.JobRole))
            {
                error = "Job role is required.";
                return false;
            }

            if (item.ApplicationDeadline > item.DriveDate)
            {
                error = "Application deadline cannot be later than the drive execution date.";
                return false;
            }

            if (item.Openings <= 0)
            {
                error = "Openings count must be a positive integer.";
                return false;
            }

            if (item.MinCgpa < 0 || item.MinCgpa > 10.0)
            {
                error = "Minimum CGPA must be between 0.00 and 10.00.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.PlacementDrives (DriveId, CompanyId, CompanyName, JobTitle, EventDate, TimeWindow, Location,
                            Status, RegisteredStudents, MinCtcOffered, MaxCtcOffered,
                            EligibilityMinCgpa, MaxAllowedBacklogs, AssessmentCutoffScore,
                            EligibleDepartments, GraduationBatch, ApplicationDeadline, Openings)
                    VALUES (@DriveId, @CompanyId, @CompanyName, @JobTitle, @EventDate, @TimeWindow, @Location,
                            @Status, @RegisteredStudents, @MinCtcOffered, @MaxCtcOffered,
                            @EligibilityMinCgpa, @MaxAllowedBacklogs, @AssessmentCutoffScore,
                            @EligibleDepartments, @GraduationBatch, @ApplicationDeadline, @Openings)";

                var driveCode = item.DriveCode ?? string.Format("DRV-{0}-{1:D3}", DateTime.UtcNow.Year, new Random().Next(100, 999));
                cmd.Parameters.AddWithValue("@DriveId", driveCode);
                cmd.Parameters.AddWithValue("@CompanyId", item.CompanyId > 0 ? (object)item.CompanyId : DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyName", item.CompanyName.Trim());
                cmd.Parameters.AddWithValue("@JobTitle", item.JobRole.Trim());
                cmd.Parameters.AddWithValue("@EventDate", item.DriveDate);
                cmd.Parameters.AddWithValue("@TimeWindow", "09:00 AM - 05:00 PM");
                cmd.Parameters.AddWithValue("@Location", item.WorkLocation ?? "Campus");
                cmd.Parameters.AddWithValue("@Status", item.DriveStatus ?? "Scheduled");
                cmd.Parameters.AddWithValue("@RegisteredStudents", 0);
                cmd.Parameters.AddWithValue("@MinCtcOffered", (double)item.PackageMinLpa);
                cmd.Parameters.AddWithValue("@MaxCtcOffered", (double)item.PackageMaxLpa);
                cmd.Parameters.AddWithValue("@EligibilityMinCgpa", item.MinCgpa);
                cmd.Parameters.AddWithValue("@MaxAllowedBacklogs", 0);
                cmd.Parameters.AddWithValue("@AssessmentCutoffScore", 60.0);
                cmd.Parameters.AddWithValue("@EligibleDepartments", item.EligibleDepartments ?? "");
                cmd.Parameters.AddWithValue("@GraduationBatch", item.GraduationBatch > 0 ? item.GraduationBatch : DateTime.UtcNow.Year);
                cmd.Parameters.AddWithValue("@ApplicationDeadline", item.ApplicationDeadline == DateTime.MinValue ? item.DriveDate.AddDays(-7) : item.ApplicationDeadline);
                cmd.Parameters.AddWithValue("@Openings", item.Openings);

                cmd.ExecuteNonQuery();
                return true;
            }
        }

        public bool Update(PlacementDriveItem item, out string error)
        {
            error = null;
            if (item == null)
            {
                error = "Drive payload is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.CompanyName))
            {
                error = "Sponsoring company is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.JobRole))
            {
                error = "Job role is required.";
                return false;
            }

            if (item.ApplicationDeadline > item.DriveDate)
            {
                error = "Application deadline cannot be later than the drive execution date.";
                return false;
            }

            if (item.Openings <= 0)
            {
                error = "Openings count must be a positive integer.";
                return false;
            }

            if (item.MinCgpa < 0 || item.MinCgpa > 10.0)
            {
                error = "Minimum CGPA must be between 0.00 and 10.00.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.PlacementDrives SET
                        CompanyId = @CompanyId,
                        CompanyName = @CompanyName,
                        JobTitle = @JobTitle,
                        EventDate = @EventDate,
                        TimeWindow = @TimeWindow,
                        Location = @Location,
                        Status = @Status,
                        MinCtcOffered = @MinCtcOffered,
                        MaxCtcOffered = @MaxCtcOffered,
                        EligibilityMinCgpa = @EligibilityMinCgpa,
                        MaxAllowedBacklogs = @MaxAllowedBacklogs,
                        AssessmentCutoffScore = @AssessmentCutoffScore,
                        EligibleDepartments = @EligibleDepartments,
                        GraduationBatch = @GraduationBatch,
                        ApplicationDeadline = @ApplicationDeadline,
                        Openings = @Openings
                    WHERE DriveId = @DriveId";

                cmd.Parameters.AddWithValue("@DriveId", item.DriveCode ?? "");
                cmd.Parameters.AddWithValue("@CompanyId", item.CompanyId > 0 ? (object)item.CompanyId : DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyName", item.CompanyName.Trim());
                cmd.Parameters.AddWithValue("@JobTitle", item.JobRole.Trim());
                cmd.Parameters.AddWithValue("@EventDate", item.DriveDate);
                cmd.Parameters.AddWithValue("@TimeWindow", "09:00 AM - 05:00 PM");
                cmd.Parameters.AddWithValue("@Location", item.WorkLocation ?? "Campus");
                cmd.Parameters.AddWithValue("@Status", item.DriveStatus ?? "Scheduled");
                cmd.Parameters.AddWithValue("@MinCtcOffered", (double)item.PackageMinLpa);
                cmd.Parameters.AddWithValue("@MaxCtcOffered", (double)item.PackageMaxLpa);
                cmd.Parameters.AddWithValue("@EligibilityMinCgpa", item.MinCgpa);
                cmd.Parameters.AddWithValue("@MaxAllowedBacklogs", 0);
                cmd.Parameters.AddWithValue("@AssessmentCutoffScore", 60.0);
                cmd.Parameters.AddWithValue("@EligibleDepartments", item.EligibleDepartments ?? "");
                cmd.Parameters.AddWithValue("@GraduationBatch", item.GraduationBatch > 0 ? item.GraduationBatch : DateTime.UtcNow.Year);
                cmd.Parameters.AddWithValue("@ApplicationDeadline", item.ApplicationDeadline == DateTime.MinValue ? item.DriveDate.AddDays(-7) : item.ApplicationDeadline);
                cmd.Parameters.AddWithValue("@Openings", item.Openings);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool Delete(int driveId, out string error)
        {
            error = null;
            var drive = GetById(driveId);
            if (drive == null)
            {
                error = "Placement drive not found.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.PlacementDrives WHERE DriveId = @DriveId";
                cmd.Parameters.AddWithValue("@DriveId", drive.DriveCode);
                cmd.ExecuteNonQuery();
                return true;
            }
        }

        public bool ToggleStatus(int driveId)
        {
            var drive = GetById(driveId);
            if (drive == null) return false;

            var newStatus = string.Equals(drive.DriveStatus, "Open", StringComparison.OrdinalIgnoreCase) ? "Closed" : "Open";

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.PlacementDrives SET Status = @Status WHERE DriveId = @DriveId";
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@DriveId", drive.DriveCode);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Evaluates students from the database against this drive's eligibility rules.
        /// Demonstrates live candidate qualification metrics.
        /// </summary>
        public List<DriveCandidateEvaluation> EvaluateCandidates(int driveId, List<StudentItem> students)
        {
            var drive = GetById(driveId);
            if (drive == null || students == null) return new List<DriveCandidateEvaluation>();

            var eligibleDepts = (drive.EligibleDepartments ?? string.Empty)
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(d => d.Trim().ToLowerInvariant())
                .ToList();

            var evaluations = new List<DriveCandidateEvaluation>();

            foreach (var s in students)
            {
                var reasons = new List<string>();
                bool eligible = true;

                // 1. CGPA check
                if (s.Cgpa < drive.MinCgpa)
                {
                    eligible = false;
                    reasons.Add(string.Format("CGPA {0:F2} is below required {1:F2}", s.Cgpa, drive.MinCgpa));
                }

                // 2. Department check
                if (eligibleDepts.Count > 0)
                {
                    var sDept = (s.Department ?? string.Empty).Trim().ToLowerInvariant();
                    bool deptMatches = eligibleDepts.Any(ed => sDept.Contains(ed) || ed.Contains(sDept));
                    if (!deptMatches)
                    {
                        eligible = false;
                        reasons.Add(string.Format("Dept '{0}' not in eligible streams", s.Department));
                    }
                }

                // 3. Batch check
                if (drive.GraduationBatch > 0 && s.GraduationYear != drive.GraduationBatch)
                {
                    eligible = false;
                    reasons.Add(string.Format("Batch {0} does not match target {1}", s.GraduationYear, drive.GraduationBatch));
                }

                // Determine simulation application stage
                string stage = "Not Applied";
                if (eligible)
                {
                    if (s.Cgpa >= 9.0)
                    {
                        stage = "Technical Round 2";
                    }
                    else if (s.Cgpa >= 8.0)
                    {
                        stage = "Online Assessment Cleared";
                    }
                    else
                    {
                        stage = "Application Submitted";
                    }
                }

                evaluations.Add(new DriveCandidateEvaluation
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    EnrollmentId = s.EnrollmentId,
                    Email = s.Email,
                    Department = s.Department,
                    GraduationYear = s.GraduationYear,
                    Cgpa = s.Cgpa,
                    IsEligible = eligible,
                    EligibilityReason = eligible
                        ? string.Format("Eligible: CGPA {0:F2} meets cutoff ({1:F2}+), Dept & Batch matched", s.Cgpa, drive.MinCgpa)
                        : string.Join("; ", reasons),
                    ApplicationStage = stage,
                    AvatarClass = s.AvatarClass,
                    Initials = s.Initials
                });
            }

            return evaluations.OrderByDescending(e => e.IsEligible)
                              .ThenByDescending(e => e.Cgpa)
                              .ToList();
        }

        private static PlacementDriveItem MapDrive(IDataReader reader)
        {
            // Columns 0-13 contain core drive information; the remaining values are persisted eligibility and schedule fields.
            var driveId = reader.IsDBNull(0) ? "" : reader.GetString(0);
            DateTime driveDate;
            if (reader.IsDBNull(4) || !DateTime.TryParse(reader.GetString(4), out driveDate))
                driveDate = DateTime.UtcNow;
            
            return new PlacementDriveItem
            {
                DriveId = 0, // Not used, DriveCode is the key
                DriveCode = driveId,
                CompanyId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                CompanyName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                JobRole = reader.IsDBNull(3) ? "" : reader.GetString(3),
                DriveDate = driveDate,
                ApplicationDeadline = reader.FieldCount > 16 && !reader.IsDBNull(16) ? reader.GetDateTime(16) : driveDate.AddDays(-7),
                EligibleDepartments = reader.FieldCount > 14 && !reader.IsDBNull(14) ? reader.GetString(14) : "",
                GraduationBatch = reader.FieldCount > 15 && !reader.IsDBNull(15) ? reader.GetInt32(15) : DateTime.UtcNow.Year,
                MinCgpa = reader.IsDBNull(11) ? 7.00 : (double)reader.GetDecimal(11),
                PackageMinLpa = reader.IsDBNull(9) ? 0 : (double)reader.GetDecimal(9),
                PackageMaxLpa = reader.IsDBNull(10) ? 0 : (double)reader.GetDecimal(10),
                Openings = reader.FieldCount > 17 && !reader.IsDBNull(17) ? reader.GetInt32(17) : 0,
                DriveStatus = reader.IsDBNull(7) ? "Scheduled" : reader.GetString(7),
                WorkLocation = reader.IsDBNull(6) ? "Campus" : reader.GetString(6),
                TimeWindow = reader.IsDBNull(5) ? "" : reader.GetString(5),
                ApplicantCount = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                ShortlistedCount = 0,
                OfferedCount = 0,
                RecruitmentStages = "Online Assessment, Technical Interview 1, Technical Interview 2, HR Round",
                BondDetails = "No Service Bond",
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
