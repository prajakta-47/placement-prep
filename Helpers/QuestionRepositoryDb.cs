using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed QuestionRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory QuestionRepository for drop-in replacement.
    /// </summary>
    public class QuestionRepositoryDb
    {
        public QuestionKpiSummary GetKpiSummary()
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM dbo.Questions) AS TotalItems,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Aptitude') AS AptitudeCount,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Technical') AS TechnicalCount,
                        (SELECT COUNT(*) FROM dbo.Questions WHERE QuestionBankType = 'Coding') AS CodingCount,
                        (SELECT CASE WHEN COUNT(*) = 0 THEN 0 ELSE CAST(SUM(CASE WHEN IsVerified = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) AS DECIMAL(5,2)) END FROM dbo.Questions) AS VerifiedPercent;";
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new QuestionKpiSummary
                        {
                            TotalItems = reader.GetInt32(0),
                            AptitudeCount = reader.GetInt32(1),
                            TechnicalCount = reader.GetInt32(2),
                            CodingCount = reader.GetInt32(3),
                            VerifiedPercent = (double)reader.GetDecimal(4)
                        };
                    }
                }
            }
            return new QuestionKpiSummary();
        }

        public List<string> GetTopics(string category = null)
        {
            var list = new List<string>();
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
                {
                    cmd.CommandText = "SELECT DISTINCT Topic FROM dbo.Questions WHERE Topic IS NOT NULL AND QuestionBankType = @Category ORDER BY Topic";
                    cmd.Parameters.AddWithValue("@Category", category);
                }
                else
                {
                    cmd.CommandText = "SELECT DISTINCT Topic FROM dbo.Questions WHERE Topic IS NOT NULL ORDER BY Topic";
                }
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

        public QuestionSearchResult SearchQuestions(string query, string category, string difficulty, string status, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var items = new List<QuestionItem>();
            int totalCount = 0;

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var where = new List<string>();
                var parameters = new List<SqlParameter>();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var term = query.Trim();
                    where.Add("(QuestionText LIKE @Query OR Topic LIKE @Query)");
                    parameters.Add(new SqlParameter("@Query", "%" + term + "%"));
                }

                if (!string.IsNullOrEmpty(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("QuestionBankType = @Category");
                    parameters.Add(new SqlParameter("@Category", category.Trim()));
                }

                if (!string.IsNullOrEmpty(difficulty) && !string.Equals(difficulty, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("Difficulty = @Difficulty");
                    parameters.Add(new SqlParameter("@Difficulty", difficulty.Trim()));
                }

                if (!string.IsNullOrEmpty(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("CASE WHEN IsVerified = 1 THEN 'Verified' ELSE 'Review Needed' END = @Status");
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
                        items.Add(MapQuestion(reader));
                    }
                }
            }

            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));

            return new QuestionSearchResult
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public QuestionItem GetById(int questionId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT QuestionId, QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified
                    FROM dbo.Questions
                    WHERE QuestionId = @QuestionId";
                cmd.Parameters.AddWithValue("@QuestionId", questionId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapQuestion(reader);
                    }
                }
            }
            return null;
        }

        public void CreateQuestion(QuestionItem question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO dbo.Questions (QuestionBankType, Category, Topic, Difficulty, QuestionText, OptionsJson, CorrectAnswer, Explanation, CodingTestCasesJson, DefaultMarks, NegativeMarks, IsVerified)
                    VALUES (@QuestionBankType, @Category, @Topic, @Difficulty, @QuestionText, @OptionsJson, @CorrectAnswer, @Explanation, @CodingTestCasesJson, @DefaultMarks, @NegativeMarks, @IsVerified);
                    SELECT SCOPE_IDENTITY();";

                var questionBankType = question.Category != null && question.Category.ToLower().Contains("coding") ? "Coding" :
                                      question.Category != null && question.Category.ToLower().Contains("technical") ? "Technical" : "Aptitude";
                
                cmd.Parameters.AddWithValue("@QuestionBankType", questionBankType);
                cmd.Parameters.AddWithValue("@Category", question.Category ?? "");
                cmd.Parameters.AddWithValue("@Topic", question.Topic ?? "");
                cmd.Parameters.AddWithValue("@Difficulty", question.Difficulty ?? "Medium");
                cmd.Parameters.AddWithValue("@QuestionText", question.Prompt ?? "");
                
                // Build OptionsJson from OptionA-D
                var optionsJson = string.IsNullOrWhiteSpace(question.OptionA) ? "{}" :
                    string.Format("{{\"A\":\"{0}\",\"B\":\"{1}\",\"C\":\"{2}\",\"D\":\"{3}\"}}", 
                        question.OptionA?.Replace("\"", "\\\"") ?? "",
                        question.OptionB?.Replace("\"", "\\\"") ?? "",
                        question.OptionC?.Replace("\"", "\\\"") ?? "",
                        question.OptionD?.Replace("\"", "\\\"") ?? "");
                cmd.Parameters.AddWithValue("@OptionsJson", optionsJson);
                
                cmd.Parameters.AddWithValue("@CorrectAnswer", question.CorrectOption ?? "");
                cmd.Parameters.AddWithValue("@Explanation", question.Explanation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodingTestCasesJson", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DefaultMarks", question.Marks);
                cmd.Parameters.AddWithValue("@NegativeMarks", question.NegativeMarks);
                cmd.Parameters.AddWithValue("@IsVerified", string.Equals(question.ValidationStatus, "Verified", StringComparison.OrdinalIgnoreCase) ? 1 : 0);

                var result = cmd.ExecuteScalar();
                question.QuestionId = Convert.ToInt32(result);
            }
        }

        public void UpdateQuestion(QuestionItem question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));

            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE dbo.Questions SET
                        QuestionBankType = @QuestionBankType,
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
                    WHERE QuestionId = @QuestionId";

                var questionBankType = question.Category != null && question.Category.ToLower().Contains("coding") ? "Coding" :
                                      question.Category != null && question.Category.ToLower().Contains("technical") ? "Technical" : "Aptitude";

                var optionsJson = string.IsNullOrWhiteSpace(question.OptionA) ? "{}" :
                    string.Format("{{\"A\":\"{0}\",\"B\":\"{1}\",\"C\":\"{2}\",\"D\":\"{3}\"}}", 
                        question.OptionA?.Replace("\"", "\\\"") ?? "",
                        question.OptionB?.Replace("\"", "\\\"") ?? "",
                        question.OptionC?.Replace("\"", "\\\"") ?? "",
                        question.OptionD?.Replace("\"", "\\\"") ?? "");

                cmd.Parameters.AddWithValue("@QuestionId", question.QuestionId);
                cmd.Parameters.AddWithValue("@QuestionBankType", questionBankType);
                cmd.Parameters.AddWithValue("@Category", question.Category ?? "");
                cmd.Parameters.AddWithValue("@Topic", question.Topic ?? "");
                cmd.Parameters.AddWithValue("@Difficulty", question.Difficulty ?? "Medium");
                cmd.Parameters.AddWithValue("@QuestionText", question.Prompt ?? "");
                cmd.Parameters.AddWithValue("@OptionsJson", optionsJson);
                cmd.Parameters.AddWithValue("@CorrectAnswer", question.CorrectOption ?? "");
                cmd.Parameters.AddWithValue("@Explanation", question.Explanation ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodingTestCasesJson", (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DefaultMarks", question.Marks);
                cmd.Parameters.AddWithValue("@NegativeMarks", question.NegativeMarks);
                cmd.Parameters.AddWithValue("@IsVerified", string.Equals(question.ValidationStatus, "Verified", StringComparison.OrdinalIgnoreCase) ? 1 : 0);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteQuestion(int questionId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.Questions WHERE QuestionId = @QuestionId";
                cmd.Parameters.AddWithValue("@QuestionId", questionId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ToggleStatus(int questionId)
        {
            using (var conn = DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE dbo.Questions SET IsVerified = CASE WHEN IsVerified = 1 THEN 0 ELSE 1 END WHERE QuestionId = @QuestionId";
                cmd.Parameters.AddWithValue("@QuestionId", questionId);
                cmd.ExecuteNonQuery();
            }
        }

        private static QuestionItem MapQuestion(IDataReader reader)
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

            // Parse options from JSON
            string optA = "", optB = "", optC = "", optD = "";
            try
            {
                var json = System.Web.Helpers.Json.Decode(optionsJson);
                optA = json?.A ?? "";
                optB = json?.B ?? "";
                optC = json?.C ?? "";
                optD = json?.D ?? "";
            }
            catch { }

            // Generate code from ID
            var prefix = questionBankType.Substring(0, Math.Min(3, questionBankType.Length)).ToUpperInvariant();
            var code = string.Format(CultureInfo.InvariantCulture, "QB-{0}-{1:D4}", prefix, questionId);

            return new QuestionItem
            {
                QuestionId = questionId,
                Code = code,
                Category = category,
                Topic = topic,
                Difficulty = difficulty,
                Prompt = questionText,
                OptionA = optA,
                OptionB = optB,
                OptionC = optC,
                OptionD = optD,
                CorrectOption = correctAnswer,
                Explanation = explanation,
                Marks = (int)defaultMarks,
                NegativeMarks = (double)negativeMarks,
                ValidationStatus = isVerified ? "Verified" : "Review Needed",
                UsageCount = 0,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}