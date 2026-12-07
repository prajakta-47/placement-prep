using System;
using System.Web.UI;
using PlacementPrep.Helpers;
using PlacementPrep.Models;

namespace PlacementPrep
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        private readonly UserRepositoryDb _userRepo = new UserRepositoryDb();
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly CompanyRepositoryDb _companyRepo = new CompanyRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();
        private readonly AuditLogRepositoryDb _auditRepo = new AuditLogRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            var userKpi = _userRepo.GetKpiSummary();
            lblTotalUsers.Text = _studentRepo.GetKpiSummary().TotalStudents.ToString("N0");
            lblActiveStudents.Text = _userRepo.SearchUsers("", "Faculty", "All", "All", 1, 1).TotalCount.ToString("N0");
            lblTotalQuestions.Text = _companyRepo.GetKpiSummary().TotalCompanies.ToString("N0");
            lblActiveTests.Text = _driveRepo.GetKpiSummary().TotalDrives.ToString("N0");
            lblTotalApplications.Text = _applicationRepo.GetKpiSummary().TotalApplications.ToString("N0");

            string connectionMessage;
            bool databaseAvailable = DbHelper.TestConnection(out connectionMessage);
            lblDatabaseStatus.Text = databaseAvailable ? "Operational" : "Unavailable";
            lblDatabaseStatus.CssClass = databaseAvailable ? "status-badge good" : "status-badge suspended";

            try
            {
                var activity = _auditRepo.Search("", "All", "All", null, null, 1, 5);
                rptAdminActivity.DataSource = activity.Items;
                rptAdminActivity.DataBind();
                pnlNoAdminActivity.Visible = activity.Items == null || activity.Items.Count == 0;
            }
            catch (Exception)
            {
                rptAdminActivity.DataSource = null;
                rptAdminActivity.DataBind();
                pnlNoAdminActivity.Visible = true;
            }

            // Load upcoming placement drives
            var drives = _driveRepo.Search("", "", "All", "", 1, 5);
            if (drives.Items != null && drives.Items.Count > 0)
            {
                rptPlacementDrives.DataSource = drives.Items;
                rptPlacementDrives.DataBind();
                pnlNoDrives.Visible = false;
            }
            else
            {
                pnlNoDrives.Visible = true;
            }
        }
    }
}
