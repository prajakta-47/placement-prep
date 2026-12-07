using System;
using System.Linq;
using System.Text;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class AdminDashboard : Page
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
                var userKpi = new UserRepository().GetKpiSummary();
                var studentKpi = new StudentRepository().GetKpiSummary();
                var questionKpi = new QuestionRepository().GetKpiSummary();
                var testKpi = new TestRepository().GetKpiSummary();

                lblTotalUsers.Text = userKpi.TotalAccounts.ToString("N0");
                lblActiveStudents.Text = studentKpi.TotalStudents.ToString("N0");
                lblQuestionBank.Text = questionKpi.TotalItems.ToString("N0");
                lblActiveTests.Text = testKpi.PublishedTests.ToString("N0");

                var drives = new PlacementDriveRepository().Search(null, "All", "All", "All", 1, 5).Items;
                rptRecentDrives.DataSource = drives.Select(d => new
                {
                    ShortLogo = string.IsNullOrWhiteSpace(d.CompanyName)
                        ? "CO"
                        : d.CompanyName.Substring(0, Math.Min(2, d.CompanyName.Length)).ToUpperInvariant(),
                    d.CompanyName,
                    d.JobRole,
                    d.WorkLocation,
                    d.EligibleDepartments,
                    d.ApplicantCount,
                    DriveDateFormatted = d.DriveDate.ToString("MMM dd, yyyy"),
                    d.DriveStatus
                }).ToList();
                rptRecentDrives.DataBind();

                var logs = new AuditLogRepository().GetRecentPipelineLogs(5);
                rptRecentAudit.DataSource = logs;
                rptRecentAudit.DataBind();
            }
        }

        protected void btnExportData_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Category,Metric,Value");
            var userKpi = new UserRepository().GetKpiSummary();
            var studentKpi = new StudentRepository().GetKpiSummary();
            var questionKpi = new QuestionRepository().GetKpiSummary();
            var testKpi = new TestRepository().GetKpiSummary();

            sb.AppendLine("Users,TotalAccounts," + userKpi.TotalAccounts);
            sb.AppendLine("Students,TotalStudents," + studentKpi.TotalStudents);
            sb.AppendLine("Questions,TotalItems," + questionKpi.TotalItems);
            sb.AppendLine("Tests,PublishedTests," + testKpi.PublishedTests);

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"placement_prep_overview.csv\"");
            Response.ContentEncoding = Encoding.UTF8;
            Response.Write(sb.ToString());
            Response.End();
        }
    }
}
