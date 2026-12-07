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
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            // Get current user ID from session
            int userId = AuthHelper.GetCurrentUserId(Session);
            string userName = Session["StudentFullName"] as string ?? "Student";

            // Update welcome message
            lblWelcomeName.Text = userName;

            // Load student-specific data if we have a user ID
            if (userId > 0)
            {
                var student = _studentRepo.GetById(userId);

                if (student != null)
                {
                    userName = student.FullName;
                    lblWelcomeName.Text = userName;
                    // Stat cards
                    lblReadinessScore.Text = student.ReadinessScore.ToString();
                    var applications = _applicationRepo.GetStudentApplications(student.EnrollmentId);
                    lblTotalApplications.Text = applications.Count.ToString("N0");
                    lblAppsTrend.Text = applications.Count > 0
                        ? applications.Count(a => string.Equals(a.Status, "Shortlisted", StringComparison.OrdinalIgnoreCase)) + " shortlisted"
                        : "0 shortlisted";
                    lblTestsCompleted.Text = student.AssessmentsCompleted.ToString();
                    lblAvgScore.Text = student.AverageScore.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
                    lblAssessmentsCompleted.Text = student.AssessmentsCompleted.ToString();
                    lblInterviewCount.Text = "—";

                    // Profile completion
                    int completion = CalculateProfileCompletion(student);
                    lblProfileCompletion.Text = completion + "%";
                    lblProfileDesc.Text = completion >= 80
                        ? "Profile looks great!"
                        : "Complete your profile to improve visibility";

                    // Resume status
                    lblResumeName.Text = "Not recorded";
                    lblResumeScore.Text = "ATS score unavailable";
                    lblResumeAction.Text = "Manage Resume";

                    // Update skills
                    if (!string.IsNullOrWhiteSpace(student.TechnicalSkills))
                    {
                        var skills = student.TechnicalSkills.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                        rptSkills.DataSource = skills;
                        rptSkills.DataBind();
                        pnlNoSkills.Visible = false;
                    }
                    else
                    {
                        pnlNoSkills.Visible = true;
                    }

                    // Bind the logged-in student's persisted applications.
                    if (applications.Count > 0)
                    {
                        rptApplications.DataSource = applications.Select(a => new
                        {
                            a.ApplicationId,
                            a.CompanyName,
                            JobRole = a.JobTitle,
                            ApplicationStatus = a.Status,
                            a.RecruitmentStage,
                            AppliedDate = a.ApplicationDate
                        }).ToList();
                        rptApplications.DataBind();
                        pnlNoApplications.Visible = false;
                    }
                    else
                    {
                        pnlNoApplications.Visible = true;
                    }
                }
            }

            // Load upcoming placement drives
            var drives = _driveRepo.Search("", "", "Scheduled,Open", "", 1, 5, upcomingOnly: true, availableOnly: true);
            var driveKpi = _driveRepo.GetKpiSummary();
            lblUpcomingDrives.Text = (drives.TotalCount).ToString("N0");
            lblDriveStatus.Text = driveKpi.OpenDrivesCount.ToString("N0") + " open";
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

        private int CalculateProfileCompletion(StudentItem student)
        {
            int score = 0;
            if (!string.IsNullOrWhiteSpace(student.EnrollmentId)) score += 15;
            if (!string.IsNullOrWhiteSpace(student.Department)) score += 15;
            if (student.Cgpa > 0) score += 15;
            if (!string.IsNullOrWhiteSpace(student.TechnicalSkills)) score += 20;
            if (!string.IsNullOrWhiteSpace(student.GithubProfile)) score += 10;
            if (!string.IsNullOrWhiteSpace(student.LinkedinProfile)) score += 10;
            if (!string.IsNullOrWhiteSpace(student.PlacementStatus) && student.PlacementStatus != "Unplaced") score += 15;
            return Math.Min(100, score);
        }
    }
}
