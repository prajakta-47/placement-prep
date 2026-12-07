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
    /// Database-backed AuditLogRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory AuditLogRepository for drop-in replacement.
    /// Uses the SystemLogs table.
    /// </summary>
    public class AuditLogRepositoryDb
    {
        public List<string> GetModules()
        {
            return new List<string>
            {
                "User Management",
                "Test Engine",
                "Proctoring",
                "Company Management",
                "Student Operations",
                "System Operations"
            };
        }

        public List<string> GetSeverities()
        {
            return new List<string>
            {
                "Info",
                "Warning",
                "Security Alert",
                "Error"
            };
        }

        public AuditLogSearchResult Search(string query, string module, string severity, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<AuditLogItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(ActionSynopsis LIKE @Query OR Actor LIKE @Query OR EventName LIKE @Query OR Module LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrWhiteSpace(module) && !string.Equals(module, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Module = @Module");
                    parameters.Add(new SqlParameter("@Module", module.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(severity) && !string.Equals(severity, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Severity = @Severity");
                    parameters.Add(new SqlParameter("@Severity", severity.Trim()));
                }

                if (startDate.HasValue)
                {
                    where.Add("Timestamp >= @StartDate");
                    parameters.Add(new SqlParameter("@StartDate", startDate.Value.Date));
                }

                if (endDate.HasValue)
                {
                    var endOfDay = endDate.Value.Date.AddDays(1).AddTicks(-1);
                    where.Add("Timestamp <= @EndDate");
                    parameters.Add(new SqlParameter("@EndDate", endOfDay));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.SystemLogs " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT EventId, Timestamp, Actor, Module, EventName, Severity, ActionSynopsis
                    FROM dbo.SystemLogs
                    {whereClause}
                    ORDER BY Timestamp DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapLog(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new AuditLogSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public AuditLogItem GetById(int eventId)
        {
            // EventId in DB is nvarchar, but we'll try to find by it
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT EventId, Timestamp, Actor, Module, EventName, Severity, ActionSynopsis
                    FROM dbo.SystemLogs
                    WHERE EventId = @EventId";
                cmd.Parameters.AddWithValue("@EventId", eventId.ToString());

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapLog(reader);
                    }
                }

                // Try by row number
                cmd.CommandText = @"
                    SELECT EventId, Timestamp, Actor, Module, EventName, Severity, ActionSynopsis
                    FROM (
                        SELECT *, ROW_NUMBER() OVER (ORDER BY Timestamp DESC) as rn
                        FROM dbo.SystemLogs
                    ) t
                    WHERE rn = @RowNum";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RowNum", eventId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapLog(reader);
                    }
                }
            }
            return null;
        }

        public void AddLog(string actorName, string actorRole, string module, string action, string target, string severity, string ip, string message, string detailsJson = null)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.SystemLogs (EventId, Timestamp, Actor, Module, EventName, Severity, ActionSynopsis)
                    VALUES (@EventId, @Timestamp, @Actor, @Module, @EventName, @Severity, @ActionSynopsis)";

                var eventId = "EVT-" + DateTime.UtcNow.Ticks.ToString().Substring(10);
                cmd.Parameters.AddWithValue("@EventId", eventId);
                cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@Actor", actorName ?? "System");
                cmd.Parameters.AddWithValue("@Module", module ?? "General");
                cmd.Parameters.AddWithValue("@EventName", action ?? "AUDIT");
                cmd.Parameters.AddWithValue("@Severity", severity ?? "Info");
                cmd.Parameters.AddWithValue("@ActionSynopsis", message ?? string.Empty);

                cmd.ExecuteNonQuery();
            }
        }

        public void ClearLogs()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.SystemLogs";
                cmd.ExecuteNonQuery();
                
                // Add a system log entry
                AddLog("System Supervisor", "Root Admin", "System Operations", "LOGS_CLEARED", "AuditRepository", "Info", "127.0.0.1", "Audit trail logs cleared by administrator.");
            }
        }

        public string ExportToCsv(string query, string module, string severity)
        {
            var sb = new StringBuilder();
            sb.AppendLine("EventId,Timestamp,ActorName,ActorRole,Module,Action,TargetEntity,Severity,IpAddress,Message");

            var result = Search(query, module, severity, null, null, 1, 10000);
            foreach (var l in result.Items)
            {
                sb.AppendFormat(CultureInfo.InvariantCulture,
                    "\"{0}\",\"{1:yyyy-MM-dd HH:mm:ss}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\"\r\n",
                    l.EventId,
                    l.Timestamp,
                    EscapeCsv(l.ActorName),
                    EscapeCsv(l.ActorRole),
                    EscapeCsv(l.Module),
                    EscapeCsv(l.Action),
                    EscapeCsv(l.TargetEntity),
                    EscapeCsv(l.Severity),
                    EscapeCsv(l.IpAddress),
                    EscapeCsv(l.Message));
            }

            return sb.ToString();
        }

        private static string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("\"", "\"\"");
        }

        private static AuditLogItem MapLog(IDataReader reader)
        {
            var eventIdStr = reader.GetString(0);
            int eventId = 0;
            int.TryParse(eventIdStr.Replace("EVT-", ""), out eventId);

            return new AuditLogItem
            {
                EventId = eventId,
                Timestamp = reader.GetDateTime(1),
                ActorName = reader.GetString(2),
                ActorRole = "Admin", // Not in DB
                Module = reader.GetString(3),
                Action = reader.GetString(4),
                TargetEntity = "System", // Not in DB
                Severity = reader.GetString(5),
                IpAddress = "127.0.0.1", // Not in DB
                Message = reader.GetString(6),
                DetailsJson = "{}" // Not in DB
            };
        }
    }
}