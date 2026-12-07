using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ApplicationDetails : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadApplicationDetails();
            }
        }

        private void LoadApplicationDetails()
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string appIdStr = Request.QueryString["id"];
            if (string.IsNullOrEmpty(appIdStr) || !int.TryParse(appIdStr, out int appId))
            {
                Response.Redirect("~/Student/MyApplications.aspx");
                return;
            }

            var student = _studentRepo.GetById(userId);
            var storedApplication = _applicationRepo.GetById(appId);
            if (student == null || storedApplication == null ||
                !string.Equals(storedApplication.StudentRollNo, student.EnrollmentId, StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Student/MyApplications.aspx");
                return;
            }

            var app = new StudentApplicationRecord
            {
                ApplicationId = storedApplication.ApplicationId,
                CompanyName = storedApplication.CompanyName,
                JobRole = storedApplication.JobTitle,
                ApplicationStatus = storedApplication.Status,
                RecruitmentStage = storedApplication.RecruitmentStage,
                OfferPackageLpa = storedApplication.OfferPackageLpa,
                AppliedDate = storedApplication.ApplicationDate.ToString("MMM dd, yyyy")
            };

            var drive = _driveRepo.GetByCode(storedApplication.DriveId);

            // Set header
            lblJobRole.Text = app.JobRole;
            lblCompanyName.Text = app.CompanyName;
            // lblDriveCode.Text = app.DriveCode; // StudentApplicationRecord doesn't have DriveCode
            statusBadge.Attributes["class"] = "app-status " + app.ApplicationStatus.ToLower();
            lblStatus.Text = app.ApplicationStatus;
            lblAppliedDate.Text = app.AppliedDate; // AppliedDate is already a formatted string

            // Drive details
            lblDetailCompany.Text = app.CompanyName;
            lblDetailJobRole.Text = app.JobRole;
            // lblDetailDriveCode.Text = app.DriveCode; // Not available in StudentApplicationRecord
            lblDetailDriveStatus.Text = drive?.DriveStatus ?? "Unknown";
            lblDetailDriveDate.Text = drive != null ? drive.DriveDate.ToString("MMM dd, yyyy") : "TBA";
            lblDetailLocation.Text = drive?.WorkLocation ?? "Campus";
            lblDetailPackage.Text = drive?.PackageDisplay ?? "Not disclosed";
            lblDetailOpenings.Text = drive != null ? drive.Openings.ToString() : "0";
            lblDetailMinCgpa.Text = drive != null ? drive.MinCgpa.ToString("F2") : "0.00";
            lblDetailBatch.Text = drive != null ? drive.GraduationBatch.ToString() : "2025";
            lblDetailDept.Text = drive?.EligibleDepartments ?? "CSE, IT";

            // Application details
            lblAppId.Text = "APP-" + app.ApplicationId.ToString("D6");
            lblCurrentStage.Text = app.ApplicationStatus;
            lblRecruitmentStage.Text = app.RecruitmentStage;
            lblOfferPackage.Text = app.OfferPackageLpa.HasValue ? app.OfferPackageLpa.Value.ToString("0.0") + " LPA" : "Not applicable";

            // Status badge
            statusBadge2.Attributes["class"] = "student-badge-match " + (app.ApplicationStatus == "Offered" ? "" : "student-badge-priority");
            lblStatus2.Text = app.ApplicationStatus;

            // Show/hide withdraw button
            btnWithdraw.Visible = (app.ApplicationStatus == "Applied" || app.ApplicationStatus == "Shortlisted" || app.ApplicationStatus == "In Process");

            // Next step
            lblNextStep.Text = GetNextStep(app.ApplicationStatus);

            // Timeline
            var timeline = BuildTimeline(app, drive);
            rptTimeline.DataSource = timeline;
            rptTimeline.DataBind();

            // Match score (simplified)
            int matchScore = CalculateMatchScore(student, drive);
            lblMatchScore.Text = matchScore + "%";
            matchBar.Style["width"] = matchScore + "%";

            // Eligibility checks - commented out as controls don't exist in designer
            /*
            bool cgpaMet = student.Cgpa >= (drive?.MinCgpa ?? 0);
            lblCgpaMatch.Text = cgpaMet ? "✓ Met" : "✗ Below cutoff";
            lblCgpaMatch.Attributes["class"] = cgpaMet ? "student-badge-match" : "student-badge-priority hard";

            bool batchMet = student.GraduationYear == (drive?.GraduationBatch ?? "");
            lblBatchMatch.Text = batchMet ? "✓ Met" : "✗ Not eligible";
            lblBatchMatch.Attributes["class"] = batchMet ? "student-badge-match" : "student-badge-priority hard";

            bool deptMet = !string.IsNullOrEmpty(student.Department) && (drive?.EligibleDepartments ?? "").Contains(student.Department);
            lblDeptMatch.Text = deptMet ? "✓ Met" : "✗ Not eligible";
            lblDeptMatch.Attributes["class"] = deptMet ? "student-badge-match" : "student-badge-priority hard";
            */
        }

        private string GetNextStep(string status)
        {
            switch (status)
            {
                case "Applied": return "Application under review by placement team";
                case "Shortlisted": return "Awaiting interview schedule";
                case "In Process": return "Interview rounds in progress";
                case "Offered": return "Review offer letter and respond";
                case "Rejected": return "Application closed";
                case "Withdrawn": return "Application withdrawn";
                default: return "Awaiting update";
            }
        }

        private List<Dictionary<string, object>> BuildTimeline(StudentApplicationRecord app, PlacementDriveItem drive)
        {
            var timeline = new List<Dictionary<string, object>>();

            // Applied
            var stage1 = new Dictionary<string, object>();
            stage1.Add("StageName", "Application Submitted");
            stage1.Add("StageDate", app.AppliedDate);
            stage1.Add("Description", "Your application was submitted successfully.");
            stage1.Add("IsCompleted", true);
            timeline.Add(stage1);

            // Under Review
            bool reviewed = app.ApplicationStatus != "Applied";
            var stage2 = new Dictionary<string, object>();
            stage2.Add("StageName", "Under Review");
            stage2.Add("StageDate", reviewed ? "In progress" : "Pending");
            stage2.Add("Description", "Placement team is reviewing your profile and resume.");
            stage2.Add("IsCompleted", reviewed);
            timeline.Add(stage2);

            // Shortlisted
            bool shortlisted = app.ApplicationStatus == "Shortlisted" || app.ApplicationStatus == "In Process" || app.ApplicationStatus == "Offered";
            var stage3 = new Dictionary<string, object>();
            stage3.Add("StageName", "Shortlisted");
            stage3.Add("StageDate", shortlisted ? "Completed" : "Pending");
            stage3.Add("Description", "You have been shortlisted for the next round.");
            stage3.Add("IsCompleted", shortlisted);
            timeline.Add(stage3);

            // Interview rounds (if drive has stages)
            if (drive != null && !string.IsNullOrEmpty(drive.RecruitmentStages))
            {
                var stages = drive.RecruitmentStages.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var stage in stages)
                {
                    bool completed = app.ApplicationStatus == "In Process" || app.ApplicationStatus == "Offered";
                    var interviewStage = new Dictionary<string, object>();
                    interviewStage.Add("StageName", stage.Trim());
                    interviewStage.Add("StageDate", completed ? "Scheduled/Completed" : "Pending");
                    interviewStage.Add("Description", "Participate in " + stage.Trim() + " evaluation.");
                    interviewStage.Add("IsCompleted", completed);
                    timeline.Add(interviewStage);
                }
            }

            // Offer
            bool offered = app.ApplicationStatus == "Offered";
            var stage4 = new Dictionary<string, object>();
            stage4.Add("StageName", "Offer Extended");
            stage4.Add("StageDate", offered ? "Completed" : "Pending");
            stage4.Add("Description", "Final offer with package details.");
            stage4.Add("IsCompleted", offered);
            timeline.Add(stage4);

            return timeline;
        }

        private int CalculateMatchScore(StudentItem student, PlacementDriveItem drive)
        {
            int score = 50; // Base

            if (drive != null)
            {
                // CGPA factor (0-25 points)
                if (student.Cgpa >= drive.MinCgpa)
                {
                    score += 25;
                }
                else if (student.Cgpa >= drive.MinCgpa - 0.5)
                {
                    score += 15;
                }
                else
                {
                    score += 5;
                }

                // Skills match (0-15 points)
                if (!string.IsNullOrEmpty(student.TechnicalSkills) && !string.IsNullOrEmpty(drive.JobRole))
                {
                    // Simplified: add points for having skills
                    score += 10;
                }

                // Department match (0-10 points)
                if (!string.IsNullOrEmpty(student.Department) && drive.EligibleDepartments.Contains(student.Department))
                {
                    score += 10;
                }
            }

            return Math.Min(100, score);
        }

        protected void btnWithdraw_Click(object sender, EventArgs e)
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId > 0)
            {
                string appIdStr = Request.QueryString["id"];
                if (int.TryParse(appIdStr, out int appId))
                {
                    var student = _studentRepo.GetById(userId);
                    if (student != null && !string.IsNullOrWhiteSpace(student.EnrollmentId))
                    {
                        string error;
                        if (_applicationRepo.WithdrawApplication(appId, student.EnrollmentId, out error))
                        {
                            Response.Redirect("~/Student/MyApplications.aspx");
                        }
                    }
                }
            }
        }
    }
}
