using System;
using System.Collections.Generic;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep.Faculty
{
    public partial class ApplicationDetails : System.Web.UI.Page
    {
        private sealed class TimelineItem
        {
            public string StageName { get; set; }
            public string StageDate { get; set; }
            public string Description { get; set; }
            public bool IsCompleted { get; set; }
            public string Marker { get; set; }
        }

        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            _applicationRepo.ApplicationStatusChanged += LogApplicationStatusChange;
            if (!IsPostBack)
            {
                LoadApplicationDetails();
            }
        }

        private void LogApplicationStatusChange(object sender, ApplicationStatusChangedEventArgs e)
        {
            try
            {
                var actor = Convert.ToString(Session["StudentFullName"] ?? Session["UserName"] ?? "Faculty");
                new AuditLogRepositoryDb().AddLog(actor, "Faculty", "Application Management", "APPLICATION_STATUS_CHANGED",
                    e.ApplicationId.ToString(), "Info", Request.UserHostAddress,
                    "Application " + e.ApplicationId + " status changed to " + e.Status + ".");
            }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("Application status audit write failed: {0}", ex.Message); }
        }

        private void LoadApplicationDetails()
        {
            string idStr = Request.QueryString["id"];
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int appId))
            {
                Response.Redirect("~/Faculty/ApplicationManagement.aspx");
                return;
            }

            // Find application across all students
            var app = _applicationRepo.GetById(appId);
            var student = app == null ? null : _studentRepo.GetByRollNo(app.StudentRollNo);
            var drive = app == null ? null : _driveRepo.GetByCode(app.DriveCode);

            if (app == null || student == null)
            {
                Response.Redirect("~/Faculty/ApplicationManagement.aspx");
                return;
            }

            // Header
            lblStudentName.Text = student.FullName;
            lblCompany.Text = app.CompanyName;
            lblRole.Text = app.JobTitle;

            // Status
            statusBadge.Attributes["class"] = "faculty-badge " + GetStatusClass(app.Status);
            lblStatus.Text = app.Status;
            lblAppliedDate.Text = app.ApplicationDate.ToString("MMM dd, yyyy");

            // Student details
            lblDetailName.Text = student.FullName;
            lblDetailRollNo.Text = student.EnrollmentId;
            lblDetailEmail.Text = student.Email;
            lblDetailPhone.Text = student.Phone ?? "Not provided";
            lblDetailCgpa.Text = student.Cgpa.ToString("F2");
            lblDetailDept.Text = student.Department;
            lblDetailBatch.Text = student.GraduationYear.ToString();
            lblDetailReadiness.Text = student.ReadinessScore + "%";

            // Drive details
            if (drive != null)
            {
                lblDriveCompany.Text = drive.CompanyName;
                lblDriveRole.Text = drive.JobRole;
                lblDriveCode.Text = drive.DriveCode;
                lblDriveDate.Text = drive.DriveDate.ToString("MMM dd, yyyy");
                lblDriveLocation.Text = drive.Location;
                lblDrivePackage.Text = drive.PackageDisplay;
            }
            else
            {
                lblDriveCompany.Text = app.CompanyName;
                lblDriveRole.Text = app.JobTitle;
                lblDriveCode.Text = app.DriveCode;
                lblDriveDate.Text = "TBA";
                lblDriveLocation.Text = "Campus";
                lblDrivePackage.Text = app.OfferPackageDisplay;
            }

            // Timeline
            var timeline = BuildTimeline(app, drive);
            rptTimeline.DataSource = timeline;
            rptTimeline.DataBind();

            // Status dropdown
            if (ddlStatus.Items.FindByValue(app.Status) != null)
                ddlStatus.SelectedValue = app.Status;
            txtRecruitmentStage.Text = app.RecruitmentStage;
            txtOfferPackage.Text = app.OfferPackageLpa.HasValue
                ? app.OfferPackageLpa.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;

            // Competency bars (placeholder)
            barDSA.Style["width"] = "85%";
            lblCompDSA.Text = "85%";
            barSD.Style["width"] = "72%";
            lblCompSD.Text = "72%";
            barDBMS.Style["width"] = "78%";
            lblCompDBMS.Text = "78%";
            barComm.Style["width"] = "82%";
            lblCompComm.Text = "82%";

            // App ID
            lblAppId.Text = "APP-" + app.ApplicationId.ToString("D6");
        }

        private string GetStatusClass(string status)
        {
            if (string.IsNullOrEmpty(status)) return "";
            switch (status.ToLower())
            {
                case "applied": return "badge-applied";
                case "shortlisted": return "badge-shortlisted";
                case "in process": return "badge-inprocess";
                case "offered": return "badge-offered";
                case "rejected": return "badge-rejected";
                case "withdrawn": return "badge-withdrawn";
                default: return "";
            }
        }

        private List<TimelineItem> BuildTimeline(ApplicationItem app, PlacementDriveItem drive)
        {
            var timeline = new List<TimelineItem>();

            timeline.Add(new TimelineItem
            {
                StageName = "Application Submitted",
                StageDate = app.ApplicationDate.ToString("MMM dd, yyyy"),
                Description = "Student submitted application for " + app.JobTitle + " at " + app.CompanyName,
                IsCompleted = true,
                Marker = "✓"
            });

            bool reviewed = app.Status != "Applied";
            timeline.Add(new TimelineItem
            {
                StageName = "Under Review",
                StageDate = reviewed ? "In progress" : "Pending",
                Description = "Faculty reviewing student profile and resume.",
                IsCompleted = reviewed,
                Marker = reviewed ? "✓" : "◷"
            });

            bool shortlisted = app.Status == "Shortlisted" || app.Status == "In Process" || app.Status == "Offered";
            timeline.Add(new TimelineItem
            {
                StageName = "Shortlisted",
                StageDate = shortlisted ? "Completed" : "Pending",
                Description = "Student shortlisted for interview rounds.",
                IsCompleted = shortlisted,
                Marker = shortlisted ? "✓" : "◷"
            });

            if (drive != null && !string.IsNullOrEmpty(drive.RecruitmentStages))
            {
                var stages = drive.RecruitmentStages.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var stage in stages)
                {
                    bool completed = app.Status == "In Process" || app.Status == "Offered";
                    timeline.Add(new TimelineItem
                    {
                        StageName = stage.Trim(),
                        StageDate = completed ? "Scheduled/Completed" : "Pending",
                        Description = "Participate in " + stage.Trim() + " evaluation.",
                        IsCompleted = completed,
                        Marker = completed ? "✓" : "◷"
                    });
                }
            }

            bool offered = app.Status == "Offered";
            timeline.Add(new TimelineItem
            {
                StageName = "Offer Extended",
                StageDate = offered ? "Completed" : "Pending",
                Description = "Final offer with package: " + app.OfferPackageDisplay,
                IsCompleted = offered,
                Marker = offered ? "✓" : "◷"
            });

            return timeline;
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            string idStr = Request.QueryString["id"];
            if (int.TryParse(idStr, out int appId))
            {
                var app = _applicationRepo.GetById(appId);
                if (app == null)
                {
                    Response.Redirect("~/Faculty/ApplicationManagement.aspx");
                    return;
                }

                double packageValue;
                double? package = null;
                if (!string.IsNullOrWhiteSpace(txtOfferPackage.Text))
                {
                    if (!double.TryParse(txtOfferPackage.Text.Trim(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out packageValue) || packageValue < 0)
                    {
                        return;
                    }
                    package = packageValue;
                }

                string error;
                _applicationRepo.UpdateApplicationStatus(appId, ddlStatus.SelectedValue,
                    txtRecruitmentStage.Text.Trim(), package, out error);

                // Reload
                LoadApplicationDetails();
            }
        }
    }
}
