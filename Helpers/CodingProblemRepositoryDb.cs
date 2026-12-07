using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed CodingProblemRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory CodingProblemRepository for drop-in replacement.
    /// Uses the Questions table with QuestionBankType = 'Coding'.
    /// </summary>
    public class CodingProblemRepositoryDb
    {
        public CodingProblemKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Coding') AS TotalProblems,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Coding' AND Difficulty = 'Easy') AS EasyCount,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Coding' AND Difficulty = 'Medium') AS MediumCount,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Coding' AND Difficulty = 'Hard') AS HardCount,
                        (SELECT CASE WHEN COUNT(*) = 0 THEN 0 ELSE CAST(SUM(CASE WHEN IsVerified = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) END FROM dbo.Questions WHERE QuestionBankType = 'Coding') AS PublishedPercent;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new CodingProblemKpiSummary
                        {
                            TotalProblems = reader.GetInt32(0),
                            EasyCount = reader.GetInt32(1),
                            MediumCount = reader.GetInt32(2),
                            HardCount = reader.GetInt32(3),
                            PublishedPercent = (double)reader.GetDecimal(4)
                        };
                    }
                }
            }
            return new CodingProblemKpiSummary();
        }

        public List<string> GetTopics()
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT Topic FROM dbo.Questions WHERE QuestionBankType = 'Coding' AND Topic IS NOT NULL ORDER BY Topic";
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

        public CodingProblemSearchResult SearchProblems(string query, string topic, string difficulty, string status, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<CodingProblemItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string> { "QuestionBankType = 'Coding'" };
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(QuestionText LIKE @Query OR Topic LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrEmpty(topic) && !string.Equals(topic, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Topic = @Topic");
                    parameters.Add(new SqlParameter("@Topic", topic.Trim()));
                }

                if (!string.IsNullOrEmpty(difficulty) && !string.Equals(difficulty, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Difficulty = @Difficulty");
                    parameters.Add(new SqlParameter("@Difficulty", difficulty.Trim()));
                }

                if (!string.IsNullOrEmpty(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("CASE WHEN IsVerified = 1 THEN 'Published' ELSE 'Draft' END = @Status");
                    parameters.Add(new SqlParameter("@Status", status.Trim()));
                }

                var whereClause = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

                // Get total count
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.Questions " + whereClause;
                cmd.Parameters.AddRange(parameters.ToArray());
                totalCount = Convert.ToInt32(cmd.ExecuteScalar());

                // Get paged data
                cmd.Parameters.Clear();
                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandText = $@"
                    SELECT QuestionId, QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified
                    FROM dbo.Questions
                    {whereClause}
                    ORDER BY QuestionId DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                cmd.Parameters.Add(new SqlParameter("@Offset", (pageIndex - 1) * pageSize));
                cmd.Parameters.Add(new SqlParameter("@PageSize", pageSize));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapCodingProblem(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new CodingProblemSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public CodingProblemItem GetById(int problemId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT QuestionId, QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified
                    FROM dbo.Questions
                    WHERE QuestionId = @QuestionId AND QuestionBankType = 'Coding'";
                cmd.Parameters.AddWithValue("@QuestionId", problemId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapCodingProblem(reader);
                    }
                }
            }
            return null;
        }

        public void CreateProblem(CodingProblemItem problem)
        {
            if (problem == null) throw new ArgumentNullException(nameof(problem));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Questions (QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified)
                    VALUES ('Coding', @Category, @Topic, @Difficulty, @QuestionText, @OptionsJson, @CorrectAnswer, @Explanation, @CodingTestCasesJson, @DefaultMarks, @NegativeMarks, @IsVerified);
                    SELECT SCOPE_IDENTITY();";

                // Build OptionsJson from sample input/output
                var optionsJson = string.Format("{{\"SampleInput\":\"{0}\",\"SampleOutput\":\"{1}\",\"Constraints\":\"{2}\",\"StarterCode\":\"{3}\"}}",
                    problem.SampleInput?.Replace("\"", "\\\"") ?? "",
                    problem.SampleOutput?.Replace("\"", "\\\"") ?? "",
                    problem.Constraints?.Replace("\"", "\\\"") ?? "",
                    problem.StarterCode?.Replace("\"", "\\\"") ?? "");

                cmd.Parameters.AddWithValue("@Category", problem.Topic ?? "Algorithms");
                cmd.Parameters.AddWithValue("@Topic", problem.Topic ?? "");
                cmd.Parameters.AddWithValue("@Difficulty", problem.Difficulty ?? "Medium");
                cmd.Parameters.AddWithValue("@QuestionText", problem.Statement ?? "");
                cmd.Parameters.AddWithValue("@OptionsJson", optionsJson);
                cmd.Parameters.AddWithValue("@CorrectAnswer", problem.SampleOutput ?? "");
                cmd.Parameters.AddWithValue("@Explanation", problem.Explanation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodingTestCasesJson", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DefaultMarks", problem.Marks);
                cmd.Parameters.AddWithValue("@NegativeMarks", 0.0);
                cmd.Parameters.AddWithValue("@IsVerified", string.Equals(problem.Status, "Published", StringComparison.OrdinalIgnoreCase) ? 1 : 0);

                var result = cmd.ExecuteScalar();
                problem.ProblemId = Convert.ToInt32(result);
            }
        }

        public void UpdateProblem(CodingProblemItem problem)
        {
            if (problem == null) throw new ArgumentNullException(nameof(problem));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Questions SET
                        Category = @Category,
                        Topic = @Topic,
                        Difficulty = @Difficulty,
                        QuestionText = @QuestionText,
                        OptionsJson = @OptionsJson,
                        CorrectAnswer = @CorrectAnswer,
                        Explanation = @Explanation,
                        CodingTestCasesJson = @CodingTestCasesJson,
                        DefaultMarks = @DefaultMarks,
                        NegativeMarks = @NegativeMarks,
                        IsVerified = @IsVerified
                    WHERE QuestionId = @QuestionId AND QuestionBankType = 'Coding'";

                var optionsJson = string.Format("{{\"SampleInput\":\"{0}\",\"SampleOutput\":\"{1}\",\"Constraints\":\"{2}\",\"StarterCode\":\"{3}\"}}",
                    problem.SampleInput?.Replace("\"", "\\\"") ?? "",
                    problem.SampleOutput?.Replace("\"", "\\\"") ?? "",
                    problem.Constraints?.Replace("\"", "\\\"") ?? "",
                    problem.StarterCode?.Replace("\"", "\\\"") ?? "");

                cmd.Parameters.AddWithValue("@QuestionId", problem.ProblemId);
                cmd.Parameters.AddWithValue("@Category", problem.Topic ?? "Algorithms");
                cmd.Parameters.AddWithValue("@Topic", problem.Topic ?? "");
                cmd.Parameters.AddWithValue("@Difficulty", problem.Difficulty ?? "Medium");
                cmd.Parameters.AddWithValue("@QuestionText", problem.Statement ?? "");
                cmd.Parameters.AddWithValue("@OptionsJson", optionsJson);
                cmd.Parameters.AddWithValue("@CorrectAnswer", problem.SampleOutput ?? "");
                cmd.Parameters.AddWithValue("@Explanation", problem.Explanation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodingTestCasesJson", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DefaultMarks", problem.Marks);
                cmd.Parameters.AddWithValue("@NegativeMarks", 0.0);
                cmd.Parameters.AddWithValue("@IsVerified", string.Equals(problem.Status, "Published", StringComparison.OrdinalIgnoreCase) ? 1 : 0);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProblem(int problemId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.Questions WHERE QuestionId = @QuestionId AND QuestionBankType = 'Coding'";
                cmd.Parameters.AddWithValue("@QuestionId", problemId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ToggleStatus(int problemId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Questions SET IsVerified = CASE WHEN IsVerified = 1 THEN 0 ELSE 1 END WHERE QuestionId = @QuestionId AND QuestionBankType = 'Coding'";
                cmd.Parameters.AddWithValue("@QuestionId", problemId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<CodingProblemItem> GetAll()
        {
            var list = new List<CodingProblemItem>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT QuestionId, QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified
                    FROM dbo.Questions
                    WHERE QuestionBankType = 'Coding'
                    ORDER BY QuestionId DESC";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapCodingProblem(reader));
                    }
                }
            }
            return list;
        }

        private static CodingProblemItem MapCodingProblem(IDataReader reader)
        {
            var questionId = reader.GetInt32(0);
            var questionBankType = reader.GetString(1);
            var category = reader.GetString(2);
            var topic = reader.GetString(3);
            var difficulty = reader.GetString(4);
            var questionText = reader.GetString(5);
            var optionsJson = reader.IsDBNull(6) ? "{}" : reader.GetString(6);
            var correctAnswer = reader.GetString(7);
            var explanation = reader.IsDBNull(8) ? null : reader.GetString(8);
            var codingTestCasesJson = reader.IsDBNull(9) ? null : reader.GetString(9);
            var defaultMarks = reader.GetDecimal(10);
            var negativeMarks = reader.GetDecimal(11);
            var isVerified = reader.GetBoolean(12);

            // Parse sample data from OptionsJson
            string sampleInput = "", sampleOutput = "", constraints = "", starterCode = "";
            try
            {
                var json = System.Web.Helpers.Json.Decode(optionsJson);
                sampleInput = json?.SampleInput ?? "";
                sampleOutput = json?.SampleOutput ?? "";
                constraints = json?.Constraints ?? "";
                starterCode = json?.StarterCode ?? "";
            }
            catch { }

            var code = string.Format(CultureInfo.InvariantCulture, "COD-{0:D3}", questionId);

            return new CodingProblemItem
            {
                ProblemId = questionId,
                Code = code,
                Title = topic,
                Topic = topic,
                Difficulty = difficulty,
                Statement = questionText,
                InputFormat = "",
                OutputFormat = "",
                Constraints = constraints,
                SampleInput = sampleInput,
                SampleOutput = sampleOutput,
                Explanation = explanation,
                StarterCode = starterCode,
                TestCaseCount = 10,
                Marks = (int)defaultMarks,
                Status = isVerified ? "Published" : "Draft",
                SubmissionsCount = 0,
                AcceptanceRate = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}