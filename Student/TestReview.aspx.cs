using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public class QuestionPaletteItem
    {
        public int Number { get; set; }
        public string StatusClass { get; set; } // correct, incorrect, unanswered
        public bool IsCurrent { get; set; }
        public bool IsBookmarked { get; set; }
    }

    public class ReviewQuestion
    {
        public int Number { get; set; }
        public string Prompt { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectChoice { get; set; } // "A", "B", "C", "D"
        public string UserChoice { get; set; }    // "A", "B", "C", "D", or "Unanswered"
        public string StatusClass { get; set; }   // correct, incorrect, unanswered
        public string Topic { get; set; }
        public string Difficulty { get; set; }    // Easy, Medium, Hard
        public string ExplanationHtml { get; set; }
        public string ShortcutTipHtml { get; set; }
        public string TimeSpent { get; set; }
        public string BenchmarkTime { get; set; }
    }

    /// <summary>
    /// Test Review code-behind.
    /// Demonstrates C# generic collections:
    /// - Dictionary<int, ReviewQuestion>: O(1) random access to question details.
    /// - Stack<int>: LIFO navigation history tracking question visits.
    /// - LinkedList<int>: Bidirectional doubly-linked list for next/prev sequential navigation.
    /// - HashSet<int>: O(1) set membership for bookmarked questions.
    /// </summary>
    public partial class TestReview : System.Web.UI.Page
    {
        // 1. Dictionary<int, ReviewQuestion> for O(1) key-based retrieval of question test data.
        private static readonly Dictionary<int, ReviewQuestion> QuestionBank =
            new Dictionary<int, ReviewQuestion>();

        // 2. LinkedList<int> supporting sequential question traversal.
        private static readonly PlacementCollectionEngine.SequentialQuestionFlow QuestionFlow;

        static TestReview()
        {
            SeedQuestions();
            QuestionFlow = new PlacementCollectionEngine.SequentialQuestionFlow(QuestionBank.Keys.OrderBy(k => k));
        }

        // 3. Stack<int> stored in session for LIFO navigation visit history.
        private Stack<int> NavigationStack
        {
            get
            {
                if (Session["ReviewNavStack"] == null)
                {
                    var stack = new Stack<int>();
                    stack.Push(34); // Starting question
                    Session["ReviewNavStack"] = stack;
                }
                return (Stack<int>)Session["ReviewNavStack"];
            }
            set
            {
                Session["ReviewNavStack"] = value;
            }
        }

        // 4. HashSet<int> stored in session for O(1) bookmarked questions set.
        private HashSet<int> BookmarkedSet
        {
            get
            {
                if (Session["ReviewBookmarkedSet"] == null)
                {
                    Session["ReviewBookmarkedSet"] = new HashSet<int> { 14, 34 };
                }
                return (HashSet<int>)Session["ReviewBookmarkedSet"];
            }
            set
            {
                Session["ReviewBookmarkedSet"] = value;
            }
        }

        protected int CurrentQuestionNumber
        {
            get { return ViewState["CurrentQ"] != null ? (int)ViewState["CurrentQ"] : 34; }
            set { ViewState["CurrentQ"] = value; }
        }

        protected string CurrentFilter
        {
            get { return ViewState["CurrentFilter"] != null ? (string)ViewState["CurrentFilter"] : "All"; }
            set { ViewState["CurrentFilter"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string attemptId = Request.QueryString["attemptId"];
                var attempt = !string.IsNullOrWhiteSpace(attemptId)
                    ? StudentProgressStore.GetTestAttempt(attemptId)
                    : null;

                if (attempt != null && attempt.Questions != null && attempt.Questions.Count > 0)
                {
                    lock (QuestionBank)
                    {
                        foreach (var item in attempt.Questions)
                        {
                            QuestionBank[item.Number] = new ReviewQuestion
                            {
                                Number = item.Number,
                                Prompt = item.Prompt,
                                OptionA = item.OptionA,
                                OptionB = item.OptionB,
                                OptionC = item.OptionC,
                                OptionD = item.OptionD,
                                CorrectChoice = item.CorrectOption,
                                UserChoice = item.UserChoice,
                                StatusClass = item.StatusClass,
                                Topic = item.Topic,
                                Difficulty = item.Difficulty,
                                ExplanationHtml = HttpUtility.HtmlEncode(item.Explanation ?? "Review the formula and step-by-step approach."),
                                ShortcutTipHtml = "Focus on elimination and unit-check verification.",
                                TimeSpent = "45s",
                                BenchmarkTime = "60s"
                            };
                        }
                    }
                    CurrentQuestionNumber = attempt.Questions[0].Number;
                }

                LoadQuestion(CurrentQuestionNumber, recordHistory: false);
                BindPalette();
            }
        }

        /// <summary>
        /// Loads question details from the Dictionary in O(1) time and updates the UI.
        /// </summary>
        private void LoadQuestion(int qNum, bool recordHistory = true)
        {
            if (recordHistory)
            {
                var stack = NavigationStack;
                if (stack.Count == 0 || stack.Peek() != qNum)
                {
                    stack.Push(qNum);
                    NavigationStack = stack;
                }
            }

            CurrentQuestionNumber = qNum;

            ReviewQuestion q;
            if (!QuestionBank.TryGetValue(qNum, out q))
            {
                // Fallback question if index out of range
                q = QuestionBank[34];
            }

            lblQuestionNumber.Text = string.Format("Question {0} of {1}", q.Number, QuestionBank.Count);
            lblTopic.Text = "Topic: " + q.Topic;
            lblDifficulty.Text = q.Difficulty;
            lblDifficulty.CssClass = "difficulty-badge " + q.Difficulty.ToLowerInvariant();

            // Status Badge
            if (q.StatusClass == "correct")
            {
                lblStatusBadge.CssClass = "student-badge-correct";
                lblStatusBadge.Text = string.Format("&#10003; Correct (Your Choice: {0})", q.UserChoice);
            }
            else if (q.StatusClass == "incorrect")
            {
                lblStatusBadge.CssClass = "student-badge-incorrect";
                lblStatusBadge.Text = string.Format("&#10007; Incorrect (Your Choice: {0})", q.UserChoice);
            }
            else
            {
                lblStatusBadge.CssClass = "student-badge-unanswered";
                lblStatusBadge.Text = "&#9675; Unanswered (Skipped)";
            }

            // Bookmark button state
            bool isBookmarked = BookmarkedSet.Contains(qNum);
            btnBookmark.Text = isBookmarked ? "&#9733; Bookmarked (HashSet)" : "&#9734; Bookmark";
            btnBookmark.CssClass = isBookmarked ? "stu-btn-primary" : "stu-btn-outline";

            litQuestionText.Text = HttpUtility.HtmlEncode(q.Prompt);

            // Render Options
            var optsHtml = new StringBuilder("<div class='student-options-list'>");
            string[] letters = { "A", "B", "C", "D" };
            string[] texts = { q.OptionA, q.OptionB, q.OptionC, q.OptionD };

            for (int i = 0; i < 4; i++)
            {
                string letter = letters[i];
                string optText = texts[i];
                bool isUser = string.Equals(q.UserChoice, letter, StringComparison.OrdinalIgnoreCase);
                bool isCorrect = string.Equals(q.CorrectChoice, letter, StringComparison.OrdinalIgnoreCase);

                string boxClass = "student-option-box";
                if (isUser && isCorrect) boxClass += " correct-choice";
                else if (isUser && !isCorrect) boxClass += " your-choice";
                else if (isCorrect) boxClass += " correct-choice";

                optsHtml.AppendFormat("<div class='{0}'>", boxClass);
                optsHtml.AppendFormat("<div class='student-option-label'><span class='student-option-letter'>{0}</span><span>{1}</span></div>",
                    letter, HttpUtility.HtmlEncode(optText));

                if (isUser && isCorrect)
                {
                    optsHtml.Append("<span style='font-size:9.5px; font-weight:800; color:#059669;'>&#10003; YOUR ANSWER (CORRECT)</span>");
                }
                else if (isUser && !isCorrect)
                {
                    optsHtml.Append("<span style='font-size:9.5px; font-weight:800; color:#dc2626;'>YOUR ANSWER</span>");
                }
                else if (isCorrect)
                {
                    optsHtml.Append("<span style='font-size:9.5px; font-weight:800; color:#059669;'>&#10003; CORRECT ANSWER</span>");
                }

                optsHtml.Append("</div>");
            }
            optsHtml.Append("</div>");
            litOptionsList.Text = optsHtml.ToString();

            // Explanation & Shortcut
            litExplanation.Text = q.ExplanationHtml;
            litShortcut.Text = q.ShortcutTipHtml;

            // Times
            lblTimeSpent.Text = q.TimeSpent;
            lblBenchmarkTime.Text = q.BenchmarkTime;

            // Check if can go back on stack
            btnBackVisited.Enabled = NavigationStack.Count > 1;
        }

        private void BindPalette()
        {
            var list = new List<QuestionPaletteItem>();

            foreach (var pair in QuestionBank.OrderBy(k => k.Key))
            {
                int num = pair.Key;
                var q = pair.Value;
                string status = q.StatusClass;

                // Filter logic using C# collection values
                if (CurrentFilter == "Correct" && status != "correct") continue;
                if (CurrentFilter == "Incorrect" && status != "incorrect") continue;
                if (CurrentFilter == "Unanswered" && status != "unanswered") continue;

                list.Add(new QuestionPaletteItem
                {
                    Number = num,
                    StatusClass = status,
                    IsCurrent = (num == CurrentQuestionNumber),
                    IsBookmarked = BookmarkedSet.Contains(num)
                });
            }

            rptQuestionPalette.DataSource = list;
            rptQuestionPalette.DataBind();
        }

        protected void Filter_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            CurrentFilter = btn.CommandArgument;

            btnFilterAll.CssClass = "student-filter-tab" + (CurrentFilter == "All" ? " active" : "");
            btnFilterIncorrect.CssClass = "student-filter-tab" + (CurrentFilter == "Incorrect" ? " active" : "");
            btnFilterCorrect.CssClass = "student-filter-tab" + (CurrentFilter == "Correct" ? " active" : "");
            btnFilterUnanswered.CssClass = "student-filter-tab" + (CurrentFilter == "Unanswered" ? " active" : "");

            BindPalette();
        }

        protected void PaletteItem_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            int qNum;
            if (int.TryParse(btn.CommandArgument, out qNum))
            {
                LoadQuestion(qNum, recordHistory: true);
                BindPalette();
            }
        }

        /// <summary>
        /// Demonstrates LinkedList<int> navigation: retrieves previous question node.
        /// </summary>
        protected void btnPrevQuestion_Click(object sender, EventArgs e)
        {
            int? prevQ = QuestionFlow.GetPreviousQuestion(CurrentQuestionNumber);
            if (prevQ.HasValue)
            {
                LoadQuestion(prevQ.Value, recordHistory: true);
                BindPalette();
            }
        }

        /// <summary>
        /// Demonstrates LinkedList<int> navigation: retrieves next question node.
        /// </summary>
        protected void btnNextQuestion_Click(object sender, EventArgs e)
        {
            int? nextQ = QuestionFlow.GetNextQuestion(CurrentQuestionNumber);
            if (nextQ.HasValue)
            {
                LoadQuestion(nextQ.Value, recordHistory: true);
                BindPalette();
            }
        }

        /// <summary>
        /// Demonstrates Stack<int> LIFO navigation: Pops current question to return to previously visited question.
        /// </summary>
        protected void btnBackVisited_Click(object sender, EventArgs e)
        {
            var stack = NavigationStack;
            if (stack.Count > 1)
            {
                stack.Pop(); // Remove current question
                int previousVisited = stack.Peek(); // Look at previous
                NavigationStack = stack;

                LoadQuestion(previousVisited, recordHistory: false);
                BindPalette();
            }
        }

        /// <summary>
        /// Demonstrates HashSet<int> O(1) set operations: toggles bookmark membership.
        /// </summary>
        protected void btnBookmark_Click(object sender, EventArgs e)
        {
            var set = BookmarkedSet;
            if (set.Contains(CurrentQuestionNumber))
            {
                set.Remove(CurrentQuestionNumber);
            }
            else
            {
                set.Add(CurrentQuestionNumber);
            }
            BookmarkedSet = set;

            LoadQuestion(CurrentQuestionNumber, recordHistory: false);
            BindPalette();
        }

        private static void SeedQuestions()
        {
            // Seed sample comprehensive aptitude questions in Dictionary<int, ReviewQuestion>
            QuestionBank[14] = new ReviewQuestion
            {
                Number = 14,
                Prompt = "A shopkeeper marks an article at 40% above the cost price and allows a discount of 25% on the marked price. Find his net profit or loss percentage.",
                OptionA = "5% Profit",
                OptionB = "10% Profit",
                OptionC = "5% Loss",
                OptionD = "No Profit No Loss",
                CorrectChoice = "A",
                UserChoice = "B",
                StatusClass = "incorrect",
                Topic = "Profit & Loss",
                Difficulty = "Easy",
                ExplanationHtml = "<p>Let Cost Price (CP) = 100.<br/>Marked Price (MP) = 100 + 40% of 100 = 140.<br/>Selling Price (SP) = 140 - 25% of 140 = 140 - 35 = 105.<br/>Net Profit = SP - CP = 105 - 100 = 5%.</p>",
                ShortcutTipHtml = "<strong>&#9889; Successive Formula:</strong> Net% = a + b + (ab/100) = +40 - 25 - (40*25/100) = +15 - 10 = <strong>+5%</strong>.",
                TimeSpent = "2m 10s",
                BenchmarkTime = "45s"
            };

            QuestionBank[18] = new ReviewQuestion
            {
                Number = 18,
                Prompt = "In how many different ways can the letters of the word 'CORPORATION' be arranged so that the vowels always come together?",
                OptionA = "840",
                OptionB = "50400",
                OptionC = "2880",
                OptionD = "43200",
                CorrectChoice = "B",
                UserChoice = "Unanswered",
                StatusClass = "unanswered",
                Topic = "Permutation & Combination",
                Difficulty = "Medium",
                ExplanationHtml = "<p>Word: CORPORATION (Total letters = 11).<br/>Vowels: O, O, A, I, O (5 vowels: 3 O's, 1 A, 1 I).<br/>Consonants: C, R, P, R, T, N (6 consonants: 2 R's).<br/>Treat 5 vowels as 1 single unit: Total units = 6 consonants + 1 = 7 units.<br/>Arrangements of 7 units = 7! / 2! = 2520.<br/>Arrangements of 5 vowels = 5! / 3! = 20.<br/>Total = 2520 * 20 = <strong>50,400</strong>.</p>",
                ShortcutTipHtml = "<strong>&#9889; Grouping Method:</strong> Treat grouped elements as a single item, arrange outer units, then multiply by internal permutations divided by repetitions.",
                TimeSpent = "0m 00s",
                BenchmarkTime = "1m 30s"
            };

            QuestionBank[22] = new ReviewQuestion
            {
                Number = 22,
                Prompt = "A can do a work in 15 days and B in 20 days. If they work together on it for 4 days, then what fraction of the work is left?",
                OptionA = "7/15",
                OptionB = "8/15",
                OptionC = "1/10",
                OptionD = "7/20",
                CorrectChoice = "B",
                UserChoice = "A",
                StatusClass = "incorrect",
                Topic = "Time & Work",
                Difficulty = "Easy",
                ExplanationHtml = "<p>A's 1 day work = 1/15. B's 1 day work = 1/20.<br/>(A + B)'s 1 day work = 1/15 + 1/20 = 7/60.<br/>In 4 days, work completed = 4 * (7/60) = 7/15.<br/>Remaining work = 1 - 7/15 = <strong>8/15</strong>.</p>",
                ShortcutTipHtml = "<strong>&#9889; LCM Units Method:</strong> Total work = LCM(15,20) = 60 units. A does 4 units/day, B does 3 units/day. Together = 7 units/day * 4 days = 28 units done. Remaining = 32/60 = <strong>8/15</strong>.",
                TimeSpent = "1m 45s",
                BenchmarkTime = "50s"
            };

            QuestionBank[34] = new ReviewQuestion
            {
                Number = 34,
                Prompt = "Two trains running in opposite directions cross a man standing on the platform in 27 seconds and 17 seconds respectively and they cross each other in 23 seconds. The ratio of their speeds is:",
                OptionA = "1 : 3",
                OptionB = "2 : 3",
                OptionC = "3 : 2",
                OptionD = "3 : 4",
                CorrectChoice = "C",
                UserChoice = "B",
                StatusClass = "incorrect",
                Topic = "Time, Speed & Distance",
                Difficulty = "Medium",
                ExplanationHtml = "<p>Let speeds of trains be <em>x</em> m/s and <em>y</em> m/s.<br/>Length of Train 1 = 27x, Length of Train 2 = 17y.<br/>Relative speed in opposite directions = x + y.<br/>(27x + 17y) / (x + y) = 23 &rArr; 27x + 17y = 23x + 23y &rArr; 4x = 6y &rArr; x/y = <strong>3/2</strong>.</p>",
                ShortcutTipHtml = "<strong>&#9889; Alligation Rule:</strong> Train 1 (27) vs Train 2 (17) around Mean (23). Difference: (23 - 17) = 6, (27 - 23) = 4 &rArr; Ratio = 6 : 4 = <strong>3 : 2</strong>.",
                TimeSpent = "4m 32s",
                BenchmarkTime = "1m 15s"
            };

            // Seed remaining palette numbers (1 to 25) for full grid
            for (int i = 1; i <= 25; i++)
            {
                if (QuestionBank.ContainsKey(i)) continue;

                string status = "correct";
                string correct = "A";
                string user = "A";

                if (i == 41 || i == 48) { status = "incorrect"; correct = "C"; user = "D"; }
                else if (i == 29 || i == 45) { status = "unanswered"; correct = "B"; user = "Unanswered"; }

                QuestionBank[i] = new ReviewQuestion
                {
                    Number = i,
                    Prompt = string.Format("Diagnostic Quantitative Question #{0}: A sum of money placed at compound interest doubles itself in 5 years. In how many years will it amount to 8 times itself?", i),
                    OptionA = "15 Years",
                    OptionB = "20 Years",
                    OptionC = "25 Years",
                    OptionD = "10 Years",
                    CorrectChoice = correct,
                    UserChoice = user,
                    StatusClass = status,
                    Topic = "Compound Interest & Numerical Ability",
                    Difficulty = (i % 3 == 0) ? "Hard" : (i % 2 == 0 ? "Medium" : "Easy"),
                    ExplanationHtml = "<p>If money becomes 2^1 in 5 years, then it will become 2^3 (8 times) in 5 * 3 = <strong>15 years</strong>.</p>",
                    ShortcutTipHtml = "<strong>&#9889; CI Power Rule:</strong> If P &rarr; 2P in T years, then P &rarr; 2^k * P in k * T years.",
                    TimeSpent = "1m 10s",
                    BenchmarkTime = "1m 00s"
                };
            }
        }
    }
}
