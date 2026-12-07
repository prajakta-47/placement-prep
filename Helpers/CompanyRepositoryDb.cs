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
    /// Database-backed CompanyRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory CompanyRepository for drop-in replacement.
    /// </summary>
    public class CompanyRepositoryDb
    {
        public CompanyKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Companies) AS TotalCompanies,
                        (SELECT COUNT(*) FROM dbo.Companies WHERE Status = 'Active') AS ActiveHiringCount,
                        (SELECT COUNT(*) FROM dbo.PlacementDrives WHERE Status IN ('Scheduled', 'In Progress', 'Open')) AS ActiveDrivesCount,
                        (SELECT ISNULL(SUM(EligibleCount), 0) FROM dbo.Companies) AS TotalOffersPlaced;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new CompanyKpiSummary
                        {
                            TotalCompanies = reader.GetInt32(0),
                            ActiveHiringCount = reader.GetInt32(1),
                            ActiveDrivesCount = reader.GetInt32(2),
                            TotalOffersPlaced = reader.GetInt32(3)
                        };
                    }
                }
            }
            return new CompanyKpiSummary();
        }

        public List<string> GetIndustries()
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Industry FROM dbo.Companies WHERE Industry IS NOT NULL ORDER BY Industry";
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

        public List<string> GetHiringStatuses()
        {
            return new List<string>
            {
                "Hiring This Season",
                "Active Partner",
                "Upcoming",
                "Inactive"
            };
        }

        public bool CompanyExists(string companyName, int? excludeCompanyId)
        {
            if (string.IsNullOrWhiteSpace(companyName)) return false;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                if (excludeCompanyId.HasValue)
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Companies WHERE CompanyName = @CompanyName AND CompanyId <> @ExcludeId";
                    cmd.Parameters.AddWithValue("@ExcludeId", excludeCompanyId.Value);
                }
                else
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Companies WHERE CompanyName = @CompanyName";
                }
                cmd.Parameters.AddWithValue("@CompanyName", companyName.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public CompanySearchResult Search(string query, string industry, string hiringStatus, int pageIndex, int pageSize)
        {
            var items = new List<CompanyItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(CompanyName LIKE @Query OR Industry LIKE @Query OR RecruiterName LIKE @Query OR Locations LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrWhiteSpace(industry) && !string.Equals(industry, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Industry = @Industry");
                    parameters.Add(new SqlParameter("@Industry", industry.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(hiringStatus) && !string.Equals(hiringStatus, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Status = @HiringStatus");
                    parameters.Add(new SqlParameter("@HiringStatus", hiringStatus.Trim()));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Companies " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT CompanyId, CompanyName, Industry, Role, TierClassification, MinCgpa, PackageLPA, DriveDate,
                           RecruiterContactName, RecruiterEmail, MouStatus, Status, EligibleCount,
                           WebsiteUrl, About, Locations
                    FROM dbo.Companies
                    {whereClause}
                    ORDER BY CompanyName
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapCompany(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new CompanySearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public CompanyItem GetById(int companyId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT CompanyId, CompanyName, Industry, Role, TierClassification, MinCgpa, PackageLPA, DriveDate,
                           RecruiterContactName, RecruiterEmail, MouStatus, Status, EligibleCount,
                           WebsiteUrl, About, Locations
                    FROM dbo.Companies
                    WHERE CompanyId = @CompanyId";
                cmd.Parameters.AddWithValue("@CompanyId", companyId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapCompany(reader);
                    }
                }
            }
            return null;
        }

        public bool Add(CompanyItem item, out string error)
        {
            error = null;
            if (item == null)
            {
                error = "Company payload is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.CompanyName))
            {
                error = "Company name is required.";
                return false;
            }

            if (CompanyExists(item.CompanyName, null))
            {
                error = "A company with this name is already registered.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Companies (CompanyName, Industry, Role, TierClassification, MinCgpa, PackageLPA, DriveDate,
                            RecruiterContactName, RecruiterEmail, MouStatus, Status, EligibleCount,
                            WebsiteUrl, About, Locations)
                    VALUES (@CompanyName, @Industry, @Role, @TierClassification, @MinCgpa, @PackageLPA, @DriveDate,
                            @RecruiterContactName, @RecruiterEmail, @MouStatus, @Status, @EligibleCount,
                            @WebsiteUrl, @About, @Locations);
                    SELECT SCOPE_IDENTITY();";

                cmd.Parameters.AddWithValue("@CompanyName", item.CompanyName.Trim());
                cmd.Parameters.AddWithValue("@Industry", item.Industry ?? "");
                cmd.Parameters.AddWithValue("@Role", "Software Engineer"); // Default role
                cmd.Parameters.AddWithValue("@TierClassification", item.Tier ?? "Tier 2");
                cmd.Parameters.AddWithValue("@MinCgpa", 7.0); // Default
                cmd.Parameters.AddWithValue("@PackageLPA", item.AveragePackageLpa);
                cmd.Parameters.AddWithValue("@DriveDate", DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@RecruiterContactName", (object)item.RecruiterName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RecruiterEmail", (object)item.RecruiterEmail ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MouStatus", "Active");
                cmd.Parameters.AddWithValue("@Status", item.HiringStatus ?? "Upcoming");
                cmd.Parameters.AddWithValue("@EligibleCount", item.TotalOffersMade);
                cmd.Parameters.AddWithValue("@WebsiteUrl", (object)item.WebsiteUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@About", (object)item.About ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Locations", (object)item.Locations ?? DBNull.Value);

                var result = cmd.ExecuteScalar();
                item.CompanyId = Convert.ToInt32(result);
                return true;
            }
        }

        public bool Update(CompanyItem item, out string error)
        {
            error = null;
            if (item == null)
            {
                error = "Company payload is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.CompanyName))
            {
                error = "Company name is required.";
                return false;
            }

            if (CompanyExists(item.CompanyName, item.CompanyId))
            {
                error = "Another company with this name already exists.";
                return false;
            }

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Companies SET
                        CompanyName = @CompanyName,
                        Industry = @Industry,
                        Role = @Role,
                        TierClassification = @TierClassification,
                        MinCgpa = @MinCgpa,
                        PackageLPA = @PackageLPA,
                        DriveDate = @DriveDate,
                        RecruiterContactName = @RecruiterContactName,
                        RecruiterEmail = @RecruiterEmail,
                        MouStatus = @MouStatus,
                        Status = @Status,
                        EligibleCount = @EligibleCount,
                        WebsiteUrl = @WebsiteUrl,
                        About = @About,
                        Locations = @Locations
                    WHERE CompanyId = @CompanyId";

                cmd.Parameters.AddWithValue("@CompanyId", item.CompanyId);
                cmd.Parameters.AddWithValue("@CompanyName", item.CompanyName.Trim());
                cmd.Parameters.AddWithValue("@Industry", item.Industry ?? "");
                cmd.Parameters.AddWithValue("@Role", "Software Engineer"); // Default
                cmd.Parameters.AddWithValue("@TierClassification", item.Tier ?? "Tier 2");
                cmd.Parameters.AddWithValue("@MinCgpa", 7.0); // Default
                cmd.Parameters.AddWithValue("@PackageLPA", item.AveragePackageLpa);
                cmd.Parameters.AddWithValue("@DriveDate", DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@RecruiterContactName", (object)item.RecruiterName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RecruiterEmail", (object)item.RecruiterEmail ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MouStatus", "Active");
                cmd.Parameters.AddWithValue("@Status", item.HiringStatus ?? "Upcoming");
                cmd.Parameters.AddWithValue("@EligibleCount", item.TotalOffersMade);
                cmd.Parameters.AddWithValue("@WebsiteUrl", (object)item.WebsiteUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@About", (object)item.About ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Locations", (object)item.Locations ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int companyId, out string error)
        {
            error = null;
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                // Check if company has associated drives
                cmd.CommandText = "SELECT COUNT(1) FROM dbo.PlacementDrives WHERE CompanyId = @CompanyId";
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                int driveCount = Convert.ToInt32(cmd.ExecuteScalar());

                if (driveCount > 0)
                {
                    error = "Cannot delete company with associated placement drives. Remove drives first.";
                    return false;
                }

                cmd.CommandText = "DELETE FROM dbo.Companies WHERE CompanyId = @CompanyId";
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ToggleHiringStatus(int companyId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Status FROM dbo.Companies WHERE CompanyId = @CompanyId";
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                var currentStatus = cmd.ExecuteScalar() as string;

                if (string.IsNullOrEmpty(currentStatus)) return false;

                string newStatus = string.Equals(currentStatus, "Active", StringComparison.OrdinalIgnoreCase) ? "Inactive" : "Active";

                cmd.CommandText = "UPDATE dbo.Companies SET Status = @Status WHERE CompanyId = @CompanyId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@CompanyId", companyId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private static CompanyItem MapCompany(IDataReader reader)
        {
            return new CompanyItem
            {
                CompanyId = reader.GetInt32(0),
                CompanyName = reader.GetString(1),
                Industry = reader.GetString(2),
                // Role = reader.GetString(3), // Not in CompanyItem
                Tier = reader.GetString(4), // TierClassification
                // MinCgpa not in CompanyItem
                AveragePackageLpa = (double)reader.GetDecimal(6), // PackageLPA
                // DriveDate not in CompanyItem
                RecruiterName = reader.IsDBNull(8) ? null : reader.GetString(8),
                RecruiterEmail = reader.IsDBNull(9) ? null : reader.GetString(9),
                HiringStatus = reader.GetString(11), // Status -> HiringStatus
                // EligibleCount not in CompanyItem
                WebsiteUrl = reader.IsDBNull(13) ? null : reader.GetString(13),
                About = reader.IsDBNull(14) ? null : reader.GetString(14),
                Locations = reader.IsDBNull(15) ? null : reader.GetString(15),
                AvatarClass = "users-avatar avatar-teal",
                CreatedAt = DateTime.UtcNow.AddDays(-180),
                UpdatedAt = DateTime.UtcNow,
                // Additional mappings for display
                HighestPackageLpa = (double)reader.GetDecimal(6), // Use same as average for now
                TotalOffersMade = reader.GetInt32(12), // EligibleCount as TotalOffersMade
                ActiveDrivesCount = 0 // Will be computed separately if needed
            };
        }
    }
}