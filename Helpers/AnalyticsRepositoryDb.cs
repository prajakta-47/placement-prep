using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed AnalyticsRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory AnalyticsRepository for drop-in replacement.
    /// </summary>
    public class AnalyticsRepositoryDb
    {
        public int TotalStudents
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.Students";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int EligibleStudents
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.Students WHERE CGPA >= 6.50 AND ActiveBacklogs = 0";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int PlacedStudents
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.Students WHERE Status = 'Placed' OR Status = 'Strong Fit'";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int TotalOffers
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT ISNULL(SUM(EligibleCount), 0) FROM dbo.Companies";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public double GlobalPlacementRate
        {
            get
            {
                var eligible = EligibleStudents;
                if (eligible == 0) return 0;
                return Math.Round((double)PlacedStudents * 100.0 / eligible, 1);
            }
        }

        public double AverageOverallPackageLpa
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT AVG(PackageLPA) FROM dbo.Companies WHERE PackageLPA IS NOT NULL AND PackageLPA > 0";
                    var result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Math.Round((double)Convert.ToDecimal(result), 1);
                }
            }
        }

        public double HighestOverallPackageLpa
        {
            get
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT MAX(PackageLPA) FROM dbo.Companies";
                    var result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Math.Round((double)Convert.ToDecimal(result), 1);
                }
            }
        }

        public List<SalaryBracketMetric> GetSalaryDistribution()
        {
            var list = new List<SalaryBracketMetric>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        SUM(CASE WHEN PackageLPA < 6.0 THEN EligibleCount ELSE 0 END) AS Below6,
                        SUM(CASE WHEN PackageLPA >= 6.0 AND PackageLPA < 12.0 THEN EligibleCount ELSE 0 END) AS B6to12,
                        SUM(CASE WHEN PackageLPA >= 12.0 AND PackageLPA < 25.0 THEN EligibleCount ELSE 0 END) AS B12to25,
                        SUM(CASE WHEN PackageLPA >= 25.0 THEN EligibleCount ELSE 0 END) AS Above25
                    FROM dbo.Companies";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var below6 = reader.GetInt32(0);
                        var b6to12 = reader.GetInt32(1);
                        var b12to25 = reader.GetInt32(2);
                        var above25 = reader.GetInt32(3);
                        var total = below6 + b6to12 + b12to25 + above25;
                        
                        if (total > 0)
                        {
                            list.Add(new SalaryBracketMetric { BracketLabel = "Below 6.0 LPA", OffersCount = below6, Percentage = Math.Round(below6 * 100.0 / total, 1), ColorClass = "bracket-slate" });
                            list.Add(new SalaryBracketMetric { BracketLabel = "6.0 - 12.0 LPA", OffersCount = b6to12, Percentage = Math.Round(b6to12 * 100.0 / total, 1), ColorClass = "bracket-blue" });
                            list.Add(new SalaryBracketMetric { BracketLabel = "12.0 - 25.0 LPA", OffersCount = b12to25, Percentage = Math.Round(b12to25 * 100.0 / total, 1), ColorClass = "bracket-teal" });
                            list.Add(new SalaryBracketMetric { BracketLabel = "25.0+ LPA (Dream)", OffersCount = above25, Percentage = Math.Round(above25 * 100.0 / total, 1), ColorClass = "bracket-gold" });
                        }
                    }
                }
            }
            return list;
        }

        public List<DepartmentMetric> GetDepartmentMetrics()
        {
            var list = new List<DepartmentMetric>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        Department,
                        COUNT(*) AS TotalStudents,
                        SUM(CASE WHEN Status = 'Placed' OR Status = 'Strong Fit' THEN 1 ELSE 0 END) AS PlacedCount,
                        AVG(CGPA) AS AvgCGPA
                    FROM dbo.Students
                    WHERE Department IS NOT NULL
                    GROUP BY Department
                    ORDER BY Department";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var dept = reader.GetString(0);
                        var total = reader.GetInt32(1);
                        var placed = reader.GetInt32(2);
                        var avgCgpa = reader.GetDouble(3);
                        
                        list.Add(new DepartmentMetric
                        {
                            DepartmentName = dept,
                            TotalStudents = total,
                            PlacedCount = placed,
                            PlacementPercentage = total > 0 ? Math.Round(placed * 100.0 / total, 1) : 0,
                            AveragePackageLpa = avgCgpa * 1.5, // Estimate from CGPA
                            HighestPackageLpa = avgCgpa * 3.0,
                            TopRecruiter = GetTopRecruiterForDept(dept)
                        });
                    }
                }
            }
            return list;
        }

        public List<PartnerRankingMetric> GetPartnerRankings()
        {
            var list = new List<PartnerRankingMetric>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT CompanyName, TierClassification, EligibleCount, PackageLPA, Status
                    FROM dbo.Companies
                    ORDER BY EligibleCount DESC";
                using (var reader = cmd.ExecuteReader())
                {
                    int rank = 0;
                    while (reader.Read())
                    {
                        rank++;
                        var tier = reader.GetString(1);
                        var offers = reader.GetInt32(2);
                        var avgPkg = reader.GetDecimal(3);
                        
                        list.Add(new PartnerRankingMetric
                        {
                            Rank = rank,
                            CompanyName = reader.GetString(0),
                            Tier = tier,
                            OffersMade = offers,
                            AveragePackageLpa = (double)avgPkg,
                            HighestPackageLpa = (double)avgPkg * 1.5,
                            ActiveDrives = string.Equals(reader.GetString(4), "Active", StringComparison.OrdinalIgnoreCase) ? 1 : 0
                        });
                    }
                }
            }
            return list;
        }

        public string GenerateCsvExport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Institutional Placement Analytics & Seasonal Intelligence Report");
            sb.AppendLine("Generated on: " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + " UTC");
            sb.AppendLine();

            sb.AppendLine("Global Summary Metrics");
            sb.AppendLine("Total Registered Students," + TotalStudents);
            sb.AppendLine("Eligible Candidates," + EligibleStudents);
            sb.AppendLine("Placed Students," + PlacedStudents);
            sb.AppendLine("Total Offers Extended," + TotalOffers);
            sb.AppendLine("Global Placement Rate (%)," + GlobalPlacementRate.ToString("0.0", CultureInfo.InvariantCulture) + "%");
            sb.AppendLine("Average Overall CTC (LPA)," + AverageOverallPackageLpa.ToString("0.0", CultureInfo.InvariantCulture));
            sb.AppendLine("Highest CTC (LPA)," + HighestOverallPackageLpa.ToString("0.0", CultureInfo.InvariantCulture));
            sb.AppendLine();

            sb.AppendLine("Department Performance Breakdown");
            sb.AppendLine("Department,Total Students,Placed Students,Placement Rate (%),Average Package (LPA),Highest Package (LPA),Top Recruiter");
            foreach (var d in GetDepartmentMetrics())
            {
                sb.AppendFormat(CultureInfo.InvariantCulture,
                    "\"{0}\",{1},{2},{3:0.0}%,{4:0.0},{5:0.0},\"{6}\"\r\n",
                    d.DepartmentName, d.TotalStudents, d.PlacedCount, d.PlacementPercentage, d.AveragePackageLpa, d.HighestPackageLpa, d.TopRecruiter);
            }
            sb.AppendLine();

            sb.AppendLine("Salary Compensation Distribution");
            sb.AppendLine("Salary Bracket,Total Offers,Percentage (%)");
            foreach (var s in GetSalaryDistribution())
            {
                sb.AppendFormat(CultureInfo.InvariantCulture,
                    "\"{0}\",{1},{2:0.0}%\r\n", s.BracketLabel, s.OffersCount, s.Percentage);
            }
            sb.AppendLine();

            sb.AppendLine("Top Hiring Corporate Partners");
            sb.AppendLine("Rank,Company Name,Tier,Offers Extended,Average CTC (LPA),Highest CTC (LPA),Active Drives");
            foreach (var p in GetPartnerRankings())
            {
                sb.AppendFormat(CultureInfo.InvariantCulture,
                    "{0},\"{1}\",\"{2}\",{3},{4:0.0},{5:0.0},{6}\r\n",
                    p.Rank, p.CompanyName, p.Tier, p.OffersMade, p.AveragePackageLpa, p.HighestPackageLpa, p.ActiveDrives);
            }

            return sb.ToString();
        }

        private string GetTopRecruiterForDept(string department)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT TOP 1 c.CompanyName
                    FROM dbo.Companies c
                    INNER JOIN dbo.PlacementDrives d ON c.CompanyId = d.CompanyId
                    WHERE d.EligibleDepartments LIKE '%' + @Dept + '%'
                    ORDER BY d.RegisteredStudents DESC";
                cmd.Parameters.AddWithValue("@Dept", department);
                var result = cmd.ExecuteScalar();
                return result as string ?? "Various";
            }
        }
    }
}