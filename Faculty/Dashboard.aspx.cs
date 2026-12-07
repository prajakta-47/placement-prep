using System;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class FacultyDashboard : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            // Load KPI summary
            var kpi = _studentRepo.GetKpiSummary();
            lblTotalStudents.Text = kpi.TotalStudents.ToString("N0");
            lblEligibleStudents.Text = kpi.EligibleCount.ToString("N0");
            lblPlacedStudents.Text = kpi.PlacedCount.ToString("N0");
            lblReadinessEligibleStudents.Text = kpi.EligibleCount.ToString("N0");
            lblReadinessTotalStudents.Text = kpi.TotalStudents.ToString("N0");
            lblActiveDrives.Text = _driveRepo.GetKpiSummary().OpenDrivesCount.ToString("N0");
            readinessFill.Style["width"] = kpi.TotalStudents == 0
                ? "0%"
                : Math.Round(kpi.EligibleCount * 100.0 / kpi.TotalStudents).ToString() + "%";

            // Load department performance data
            var drives = _driveRepo.Search("", "", "Scheduled,Open,Upcoming", "", 1, 5, upcomingOnly: true);
            if (drives.Items != null && drives.Items.Count > 0)
            {
                rptUpcomingDrives.DataSource = drives.Items;
                rptUpcomingDrives.DataBind();
                pnlNoUpcomingDrives.Visible = false;
            }
            else
            {
                pnlNoUpcomingDrives.Visible = true;
            }

            var applications = _applicationRepo.GetKpiSummary();
            rptRecentActivity.DataSource = new[]
            {
                new { Title = "Applications received", Description = applications.TotalApplications + " total applications", TimeAgo = "Current", MarkerClass = "", Marker = "•" },
                new { Title = "Applications under review", Description = applications.AppliedCount + " applied · " + applications.InProcessCount + " in process", TimeAgo = "Current", MarkerClass = "", Marker = "•" },
                new { Title = "Shortlisted and offered", Description = applications.ShortlistedCount + " shortlisted · " + applications.OfferedCount + " offered", TimeAgo = "Current", MarkerClass = "", Marker = "•" }
            };
            rptRecentActivity.DataBind();
        }
    }
}
