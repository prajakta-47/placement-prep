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
    /// Database-backed TestRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory TestRepository for drop-in replacement.
    /// Uses the Assessments table.
    /// </summary>
    public class TestRepositoryDb
    {
        public TestKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Assessments) AS TotalTests,
                        (SELECT COUNT(*) FROM dbo.Assessments WHERE Status = 'Published') AS PublishedTests,
                        (SELECT COUNT(*) FROM dbo.Assessments WHERE Status = 'Draft') AS DraftTests,
                        (SELECT COUNT(*) FROM dbo.Assessments WHERE Status = 'Scheduled') AS ScheduledTests;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new TestKpiSummary
                        {
                            TotalTests = reader.GetInt32(0),
                            PublishedTests = reader.GetInt32(1),
                            DraftTests = reader.GetInt32(2),
                            ScheduledTests = reader.GetInt32(3)
                        };
                    }
                }
            }
            return new TestKpiSummary();
        }

        public List<string> GetCompanies()
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT TrackType FROM dbo.Assessments WHERE TrackType IS NOT NULL ORDER BY TrackType";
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

        public TestSearchResult SearchTests(string query, string status, string testType, string company, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<TestItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(Title LIKE @Query OR SystemCode LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrEmpty(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Status = @Status");
                    parameters.Add(new SqlParameter("@Status", status.Trim()));
                }

                if (!string.IsNullOrEmpty(testType) && !string.Equals(testType, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("TrackType = @TestType");
                    parameters.Add(new SqlParameter("@TestType", testType.Trim()));
                }

                if (!string.IsNullOrEmpty(company) && !string.Equals(company, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("TrackType = @Company");
                    parameters.Add(new SqlParameter("@Company", company.Trim()));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Assessments " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT AssessmentId, Title, SystemCode, TrackType, TargetDepartment, TargetBatch,
                           WindowStart, WindowEnd, DurationMinutes, TotalMarks, PassingScore,
                           EnableNegativeMarking, NegativeMarkValue, EnableFullscreenLockdown,
                           EnableWebcamMonitor, ShuffleQuestions, LinkedPlacementDriveId, Status,
                           Description, Instructions, CreatedBy
                    FROM dbo.Assessments
                    {whereClause}
                    ORDER BY AssessmentId DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapTest(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new TestSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public TestItem GetById(int testId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT AssessmentId, Title, SystemCode, TrackType, TargetDepartment, TargetBatch,
                           WindowStart, WindowEnd, DurationMinutes, TotalMarks, PassingScore,
                           EnableNegativeMarking, NegativeMarkValue, EnableFullscreenLockdown,
                           EnableWebcamMonitor, ShuffleQuestions, LinkedPlacementDriveId, Status,
                           Description, Instructions, CreatedBy
                    FROM dbo.Assessments
                    WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapTest(reader);
                    }
                }
            }
            return null;
        }

        public void CreateTest(TestItem test)
        {
            if (test == null) throw new ArgumentNullException(nameof(test));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Assessments (Title, SystemCode, TrackType, TargetDepartment, TargetBatch,
                            WindowStart, WindowEnd, DurationMinutes, TotalMarks, PassingScore,
                            EnableNegativeMarking, NegativeMarkValue, EnableFullscreenLockdown,
                            EnableWebcamMonitor, ShuffleQuestions, LinkedPlacementDriveId, Status,
                            Description, Instructions, CreatedBy)
                    VALUES (@Title, @SystemCode, @TrackType, @TargetDepartment, @TargetBatch,
                            @WindowStart, @WindowEnd, @DurationMinutes, @TotalMarks, @PassingScore,
                            @EnableNegativeMarking, @NegativeMarkValue, @EnableFullscreenLockdown,
                            @EnableWebcamMonitor, @ShuffleQuestions, @LinkedPlacementDriveId, @Status,
                            @Description, @Instructions, @CreatedBy);
                    SELECT SCOPE_IDENTITY();";

                cmd.Parameters.AddWithValue("@Title", test.Title ?? "");
                cmd.Parameters.AddWithValue("@SystemCode", test.TestCode ?? "TST-" + DateTime.UtcNow.Ticks.ToString().Substring(10));
                cmd.Parameters.AddWithValue("@TrackType", test.TestType ?? "Mixed");
                cmd.Parameters.AddWithValue("@TargetDepartment", test.TargetDepartment ?? "All Departments");
                cmd.Parameters.AddWithValue("@TargetBatch", test.TargetBatch ?? "Batch 2025");
                cmd.Parameters.AddWithValue("@WindowStart", test.ScheduledStart.HasValue ? (object)test.ScheduledStart.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@WindowEnd", test.ScheduledEnd.HasValue ? (object)test.ScheduledEnd.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DurationMinutes", test.DurationMinutes);
                cmd.Parameters.AddWithValue("@TotalMarks", test.TotalMarks);
                cmd.Parameters.AddWithValue("@PassingScore", test.PassingPercentage > 0 ? test.PassingPercentage : 65);
                cmd.Parameters.AddWithValue("@EnableNegativeMarking", test.NegativeMarking);
                cmd.Parameters.AddWithValue("@NegativeMarkValue", test.NegativeMarkValue);
                cmd.Parameters.AddWithValue("@EnableFullscreenLockdown", true);
                cmd.Parameters.AddWithValue("@EnableWebcamMonitor", false);
                cmd.Parameters.AddWithValue("@ShuffleQuestions", test.ShuffleQuestions);
                cmd.Parameters.AddWithValue("@LinkedPlacementDriveId", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", test.Status ?? "Draft");
                cmd.Parameters.AddWithValue("@Description", test.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Instructions", test.Instructions ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", test.CreatedBy ?? "Admin Superuser");

                var result = cmd.ExecuteScalar();
                test.TestId = Convert.ToInt32(result);
            }
        }

        public void UpdateTest(TestItem test)
        {
            if (test == null) throw new ArgumentNullException(nameof(test));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Assessments SET
                        Title = @Title,
                        SystemCode = @SystemCode,
                        TrackType = @TrackType,
                        TargetDepartment = @TargetDepartment,
                        TargetBatch = @TargetBatch,
                        WindowStart = @WindowStart,
                        WindowEnd = @WindowEnd,
                        DurationMinutes = @DurationMinutes,
                        TotalMarks = @TotalMarks,
                        PassingScore = @PassingScore,
                        EnableNegativeMarking = @EnableNegativeMarking,
                        NegativeMarkValue = @NegativeMarkValue,
                        EnableFullscreenLockdown = @EnableFullscreenLockdown,
                        EnableWebcamMonitor = @EnableWebcamMonitor,
                        ShuffleQuestions = @ShuffleQuestions,
                        LinkedPlacementDriveId = @LinkedPlacementDriveId,
                        Status = @Status,
                        Description = @Description,
                        Instructions = @Instructions
                    WHERE AssessmentId = @AssessmentId";

                cmd.Parameters.AddWithValue("@AssessmentId", test.TestId);
                cmd.Parameters.AddWithValue("@Title", test.Title ?? "");
                cmd.Parameters.AddWithValue("@SystemCode", test.TestCode ?? "");
                cmd.Parameters.AddWithValue("@TrackType", test.TestType ?? "Mixed");
                cmd.Parameters.AddWithValue("@TargetDepartment", test.TargetDepartment ?? "All Departments");
                cmd.Parameters.AddWithValue("@TargetBatch", test.TargetBatch ?? "Batch 2025");
                cmd.Parameters.AddWithValue("@WindowStart", test.ScheduledStart.HasValue ? (object)test.ScheduledStart.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@WindowEnd", test.ScheduledEnd.HasValue ? (object)test.ScheduledEnd.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DurationMinutes", test.DurationMinutes);
                cmd.Parameters.AddWithValue("@TotalMarks", test.TotalMarks);
                cmd.Parameters.AddWithValue("@PassingScore", test.PassingPercentage > 0 ? test.PassingPercentage : 65);
                cmd.Parameters.AddWithValue("@EnableNegativeMarking", test.NegativeMarking);
                cmd.Parameters.AddWithValue("@NegativeMarkValue", test.NegativeMarkValue);
                cmd.Parameters.AddWithValue("@EnableFullscreenLockdown", true);
                cmd.Parameters.AddWithValue("@EnableWebcamMonitor", false);
                cmd.Parameters.AddWithValue("@ShuffleQuestions", test.ShuffleQuestions);
                cmd.Parameters.AddWithValue("@LinkedPlacementDriveId", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", test.Status ?? "Draft");
                cmd.Parameters.AddWithValue("@Description", test.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Instructions", test.Instructions ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void PublishTest(int testId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Assessments SET Status = 'Published' WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ScheduleTest(int testId, DateTime? start = null, DateTime? end = null)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Assessments SET Status = 'Scheduled', WindowStart = @Start, WindowEnd = @End WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);
                cmd.Parameters.AddWithValue("@Start", start.HasValue ? (object)start.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@End", end.HasValue ? (object)end.Value : DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void RevertToDraft(int testId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Assessments SET Status = 'Draft' WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ArchiveTest(int testId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Assessments SET Status = 'Archived' WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteTest(int testId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.Assessments WHERE AssessmentId = @AssessmentId";
                cmd.Parameters.AddWithValue("@AssessmentId", testId);
                cmd.ExecuteNonQuery();
            }
        }

        private static TestItem MapTest(IDataReader reader)
        {
            var testId = reader.GetInt32(0);
            var title = reader.GetString(1);
            var systemCode = reader.GetString(2);
            var trackType = reader.GetString(3);
            var targetDepartment = reader.GetString(4);
            var targetBatch = reader.GetString(5);
            var windowStart = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6);
            var windowEnd = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7);
            var durationMinutes = reader.GetInt32(8);
            var totalMarks = reader.GetInt32(9);
            var passingScore = reader.GetDecimal(10);
            var enableNegativeMarking = reader.GetBoolean(11);
            var negativeMarkValue = reader.GetDecimal(12);
            var enableFullscreenLockdown = reader.GetBoolean(13);
            var enableWebcamMonitor = reader.GetBoolean(14);
            var shuffleQuestions = reader.GetBoolean(15);
            var linkedPlacementDriveId = reader.IsDBNull(16) ? null : reader.GetString(16);
            var status = reader.GetString(17);
            var description = reader.IsDBNull(18) ? null : reader.GetString(18);
            var instructions = reader.IsDBNull(19) ? null : reader.GetString(19);
            var createdBy = reader.IsDBNull(20) ? null : reader.GetString(20);

            return new TestItem
            {
                TestId = testId,
                TestCode = systemCode,
                Title = title,
                Company = trackType, // Using TrackType as Company for display
                TestType = trackType,
                Description = description,
                DurationMinutes = durationMinutes,
                TotalMarks = totalMarks,
                TotalQuestions = 0, // Not in DB
                ScheduledStart = windowStart,
                ScheduledEnd = windowEnd,
                Status = status,
                Instructions = instructions,
                CreatedBy = createdBy,
                PassingPercentage = (int)passingScore,
                TargetDepartment = targetDepartment,
                TargetBatch = targetBatch,
                ProctoringLevel = enableFullscreenLockdown ? "Strict Lockdown (Webcam + Fullscreen)" : "Standard",
                NegativeMarking = enableNegativeMarking,
                NegativeMarkValue = (double)negativeMarkValue,
                ShuffleQuestions = shuffleQuestions,
                SelectedQuestionCodes = new List<string>(),
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}