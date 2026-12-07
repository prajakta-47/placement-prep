using System;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string name = Session["StudentFullName"] as string ?? Session["UserName"] as string ?? "Candidate";
                lblStudentName.Text = name;

                var interviews = StudentProgressStore.GetCompletedInterviews();
                var attempts = StudentProgressStore.GetAllTestAttempts();
                string userKey = Session["StudentEmail"] as string ?? "default";
                var solvedCount = StudentProgressStore.GetSolvedProblemIds(userKey).Count;

                int techPct = Math.Min(100, 68 + solvedCount * 5);
                int quantPct = attempts.Count > 0 ? (int)Math.Round(attempts.Average(a => a.ScorePercent)) : 42;
                int softPct = interviews.Count > 0 ? (int)Math.Round(interviews.Average(i => i.OverallScore)) : 85;

                lblTechMastery.Text = techPct + "%";
                barTechMastery.Style["width"] = techPct + "%";

                lblQuantMastery.Text = quantPct + "%";
                barQuantMastery.Style["width"] = quantPct + "%";

                lblSoftMastery.Text = softPct + "%";
                barSoftMastery.Style["width"] = softPct + "%";

                lblWelcomeSubtitle.Text = string.Format(
                    "Completed {0} test attempt(s), {1} AI mock interview(s), and {2} live coding submission(s) this session.",
                    attempts.Count, interviews.Count, StudentProgressStore.GetCodingSubmissions(userKey).Count);
            }
        }
    }
}
