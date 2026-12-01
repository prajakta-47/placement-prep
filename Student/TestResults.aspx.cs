using System;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class TestResults : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string attemptId = Request.QueryString["attemptId"];
                var attempt = !string.IsNullOrWhiteSpace(attemptId)
                    ? StudentProgressStore.GetTestAttempt(attemptId)
                    : StudentProgressStore.GetLatestTestAttempt();

                if (attempt != null)
                {
                    lblTestTitle.Text = attempt.Title;
                    lblCategoryBreadcrumb.Text = attempt.Category;
                    lblOverallPercent.Text = attempt.ScorePercent + "%";
                    lblAccuracyPercent.Text = attempt.AccuracyPercent + "%";

                    int minsTaken = Math.Max(1, attempt.TimeTakenSeconds / 60);
                    int minsAllowed = Math.Max(1, attempt.TotalAllowedSeconds / 60);
                    lblTimeTaken.Text = minsTaken + "m";
                    lblTimeAllowed.Text = "/ " + minsAllowed + "m";

                    lblPercentile.Text = attempt.ScorePercent >= 85 ? "94th" : (attempt.ScorePercent >= 70 ? "78th" : "56th");
                    lblCorrectCount.Text = attempt.CorrectCount.ToString();
                    lblIncorrectCount.Text = attempt.IncorrectCount.ToString();
                    lblUnansweredCount.Text = attempt.UnansweredCount.ToString();
                    lblTotalQuestions.Text = string.Format("(Total: {0} Questions)", attempt.TotalQuestions);

                    int total = Math.Max(1, attempt.TotalQuestions);
                    barCorrect.Style["width"] = ((attempt.CorrectCount * 100.0) / total).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%";
                    barIncorrect.Style["width"] = ((attempt.IncorrectCount * 100.0) / total).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%";
                    barUnanswered.Style["width"] = ((attempt.UnansweredCount * 100.0) / total).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%";

                    string reviewUrl = "~/Student/TestReview.aspx?attemptId=" + HttpUtility.UrlEncode(attempt.AttemptId);
                    lnkDetailedReview.NavigateUrl = reviewUrl;
                    lnkStartDrill.NavigateUrl = reviewUrl;
                    return;
                }

                string cat = Request.QueryString["cat"];
                if (!string.IsNullOrEmpty(cat))
                {
                    if (cat == "Logical")
                    {
                        lblTestTitle.Text = "Logical Reasoning Assessment - Result";
                        lblCategoryBreadcrumb.Text = "Logical Reasoning";
                    }
                    else if (cat == "Verbal")
                    {
                        lblTestTitle.Text = "Verbal Ability Assessment - Result";
                        lblCategoryBreadcrumb.Text = "Verbal Ability";
                    }
                    else if (cat == "DI")
                    {
                        lblTestTitle.Text = "Data Interpretation Benchmark - Result";
                        lblCategoryBreadcrumb.Text = "Data Interpretation";
                    }
                }
            }
        }
    }
}
