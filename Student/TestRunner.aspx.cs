using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class TestRunner : System.Web.UI.Page
    {
        protected string QuestionsJson { get; private set; }
        protected int DurationSeconds { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            string cat = Request.QueryString["cat"];
            string mockId = Request.QueryString["mock"];

            var selectedQuestions = LoadQuestions(cat, mockId, out string title, out string categoryLabel, out int mins);
            DurationSeconds = mins * 60;

            if (!IsPostBack)
            {
                lblTestTitle.Text = title;
                lblCategoryTag.Text = categoryLabel;
                hfTestTitle.Value = title;
                hfTestCategory.Value = categoryLabel;
                hfTotalSeconds.Value = DurationSeconds.ToString();

                var payload = selectedQuestions.Select((q, idx) => new
                {
                    number = idx + 1,
                    questionId = q.QuestionId,
                    topic = q.Topic,
                    difficulty = q.Difficulty,
                    prompt = q.Prompt,
                    optionA = q.OptionA,
                    optionB = q.OptionB,
                    optionC = q.OptionC,
                    optionD = q.OptionD
                }).ToList();

                QuestionsJson = JsonConvert.SerializeObject(payload);
                hfQuestionIds.Value = string.Join(",", selectedQuestions.Select(q => q.QuestionId));
            }
        }

        private List<QuestionItem> LoadQuestions(string cat, string mockId, out string title, out string categoryLabel, out int durationMinutes)
        {
            var repo = new QuestionRepository();
            var all = repo.SearchQuestions(null, "All", "All", "All", 1, 200).Items;
            List<QuestionItem> filtered;

            if (!string.IsNullOrWhiteSpace(mockId))
            {
                categoryLabel = "Mock Test #" + mockId;
                title = "Placement Mock Assessment #" + mockId;
                durationMinutes = 30;
                filtered = all.Take(10).ToList();
            }
            else
            {
                switch ((cat ?? "Quant").Trim().ToLowerInvariant())
                {
                    case "logical":
                        categoryLabel = "Logical Reasoning";
                        title = "Logical Reasoning Practice Set";
                        durationMinutes = 15;
                        filtered = all.Where(q => (q.Topic ?? "").IndexOf("Logical", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                  (q.Topic ?? "").IndexOf("Puzzle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                  (q.Category ?? "").Equals("Aptitude", StringComparison.OrdinalIgnoreCase)).Take(8).ToList();
                        break;
                    case "verbal":
                        categoryLabel = "Verbal Ability";
                        title = "Verbal Ability & Comprehension Set";
                        durationMinutes = 15;
                        filtered = all.Where(q => (q.Topic ?? "").IndexOf("Verbal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                                  (q.Category ?? "").Equals("Aptitude", StringComparison.OrdinalIgnoreCase)).Take(8).ToList();
                        break;
                    case "di":
                        categoryLabel = "Data Interpretation";
                        title = "Data Interpretation Benchmark Set";
                        durationMinutes = 20;
                        filtered = all.Where(q => (q.Category ?? "").Equals("Aptitude", StringComparison.OrdinalIgnoreCase)).Take(8).ToList();
                        break;
                    default:
                        categoryLabel = "Quantitative Aptitude";
                        title = "Quantitative Aptitude Practice Set";
                        durationMinutes = 20;
                        filtered = all.Where(q => (q.Category ?? "").Equals("Aptitude", StringComparison.OrdinalIgnoreCase)).Take(8).ToList();
                        break;
                }
            }

            if (filtered.Count < 5)
            {
                foreach (var item in all)
                {
                    if (!filtered.Any(x => x.QuestionId == item.QuestionId))
                    {
                        filtered.Add(item);
                    }
                    if (filtered.Count >= 8) break;
                }
            }

            return filtered;
        }

        protected void btnSubmitTest_Click(object sender, EventArgs e)
        {
            var repo = new QuestionRepository();
            var ids = (hfQuestionIds.Value ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s, out int id) ? id : 0)
                .Where(id => id > 0)
                .ToList();

            var answers = new Dictionary<int, string>();
            try
            {
                if (!string.IsNullOrWhiteSpace(hfAnswersJson.Value))
                {
                    answers = JsonConvert.DeserializeObject<Dictionary<int, string>>(hfAnswersJson.Value)
                              ?? new Dictionary<int, string>();
                }
            }
            catch
            {
                answers = new Dictionary<int, string>();
            }

            int correct = 0;
            int incorrect = 0;
            int unanswered = 0;
            var results = new List<TestAttemptQuestionResult>();

            for (int i = 0; i < ids.Count; i++)
            {
                var q = repo.GetById(ids[i]);
                if (q == null) continue;

                string choice;
                answers.TryGetValue(q.QuestionId, out choice);
                choice = string.IsNullOrWhiteSpace(choice) ? "Unanswered" : choice.Trim().ToUpperInvariant();

                string statusClass;
                if (choice == "Unanswered")
                {
                    unanswered++;
                    statusClass = "unanswered";
                }
                else if (string.Equals(choice, q.CorrectOption, StringComparison.OrdinalIgnoreCase))
                {
                    correct++;
                    statusClass = "correct";
                }
                else
                {
                    incorrect++;
                    statusClass = "incorrect";
                }

                results.Add(new TestAttemptQuestionResult
                {
                    Number = i + 1,
                    QuestionId = q.QuestionId,
                    Topic = q.Topic,
                    Difficulty = q.Difficulty,
                    Prompt = q.Prompt,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    CorrectOption = q.CorrectOption,
                    UserChoice = choice,
                    Explanation = q.Explanation,
                    StatusClass = statusClass
                });
            }

            int total = Math.Max(1, results.Count);
            int attempted = correct + incorrect;
            int scorePct = (int)Math.Round((correct * 100.0) / total);
            int accuracyPct = attempted > 0 ? (int)Math.Round((correct * 100.0) / attempted) : 0;
            int elapsed = int.TryParse(hfElapsedSeconds.Value, out int el) ? Math.Max(1, el) : 60;
            int allowed = int.TryParse(hfTotalSeconds.Value, out int al) ? Math.Max(60, al) : 1200;

            var attempt = new TestAttemptRecord
            {
                AttemptId = "ATT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                Title = hfTestTitle.Value,
                Category = hfTestCategory.Value,
                CompletedAt = DateTime.UtcNow,
                TotalQuestions = results.Count,
                CorrectCount = correct,
                IncorrectCount = incorrect,
                UnansweredCount = unanswered,
                ScorePercent = scorePct,
                AccuracyPercent = accuracyPct,
                TimeTakenSeconds = elapsed,
                TotalAllowedSeconds = allowed,
                Questions = results
            };

            StudentProgressStore.SaveTestAttempt(attempt);
            Response.Redirect("~/Student/TestResults.aspx?attemptId=" + HttpUtility.UrlEncode(attempt.AttemptId), true);
        }
    }
}
