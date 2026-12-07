using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class PlacementDriveDetails : Page
    {
        private readonly StudentRepositoryDb _students = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _drives = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applications = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindDrive();
        }

        private void BindDrive()
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            var driveCode = Request.QueryString["id"];
            var drive = _drives.GetByCode(driveCode);
            var student = _students.GetById(userId);
            if (drive == null || student == null || string.IsNullOrWhiteSpace(student.EnrollmentId))
            {
                Response.Redirect("~/Student/PlacementDrives.aspx", true);
                return;
            }

            SetText("lblJobRole", drive.JobRole);
            SetText("lblCompanyName", drive.CompanyName);
            SetText("lblDriveCode", drive.DriveCode);
            SetText("lblStatus", drive.DriveStatus);
            SetText("lblApplicationsOpen", drive.ApplicationDeadline >= DateTime.Today ? "Open until " + drive.ApplicationDeadline.ToString("MMM dd, yyyy") : "Closed");
            SetText("lblDescription", string.IsNullOrWhiteSpace(drive.JobDescription) ? "No additional role description is available." : drive.JobDescription);
            SetText("lblDetailCompany", drive.CompanyName);
            SetText("lblDetailJobRole", drive.JobRole);
            SetText("lblDetailDriveCode", drive.DriveCode);
            SetText("lblDetailDriveStatus", drive.DriveStatus);
            SetText("lblDetailDriveDate", drive.DriveDate.ToString("MMM dd, yyyy"));
            SetText("lblDetailDeadline", drive.ApplicationDeadline.ToString("MMM dd, yyyy"));
            SetText("lblDetailTimeWindow", drive.TimeWindow);
            SetText("lblDetailLocation", drive.Location);
            SetText("lblDetailWorkLocations", drive.Location);
            SetText("lblDetailPackage", drive.PackageDisplay);
            SetText("lblDetailOpenings", drive.Openings.ToString());
            SetText("lblDetailMinCgpa", drive.MinCgpa.ToString("F2"));
            SetText("lblDetailBatch", drive.GraduationBatch.ToString());
            SetText("lblDetailDept", drive.EligibleDepartments);
            SetText("lblDetailBond", "Not specified");
            SetText("lblCompanyInitials", GetInitials(drive.CompanyName));
            SetText("lblCompanyOverviewName", drive.CompanyName);
            SetText("lblCompanyIndustry", "Not listed");
            SetText("lblCompanyHQ", "Not listed");
            SetText("lblCompanySize", "Not listed");
            SetText("lblCompanyFounded", "Not listed");

            var departments = (drive.EligibleDepartments ?? string.Empty)
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim()).Where(value => value.Length > 0).Distinct().ToList();
            var departmentRepeater = FindControlRecursive(Page, "rptEligibleDepts") as Repeater;
            if (departmentRepeater != null)
            {
                departmentRepeater.DataSource = departments;
                departmentRepeater.DataBind();
            }

            var stagesRepeater = FindControlRecursive(Page, "rptStages") as Repeater;
            if (stagesRepeater != null)
            {
                stagesRepeater.DataSource = new object[0];
                stagesRepeater.DataBind();
            }

            bool alreadyApplied = _applications.IsStudentApplied(student.EnrollmentId, drive.DriveCode);
            bool eligible = student.Cgpa >= drive.MinCgpa && student.GraduationYear == drive.GraduationBatch;
            bool open = (string.Equals(drive.DriveStatus, "Open", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(drive.DriveStatus, "Scheduled", StringComparison.OrdinalIgnoreCase)) &&
                        drive.ApplicationDeadline.Date >= DateTime.Today;
            SetVisible("btnApply", !alreadyApplied && eligible && open);
            SetVisible("btnQuickApply", !alreadyApplied && eligible && open);
            SetVisible("btnAlreadyApplied", alreadyApplied);
            SetBadge("statusBadge", "drive-status " + (drive.DriveStatus ?? "").ToLowerInvariant());
            SetBadge("cgpaBadge", student.Cgpa >= drive.MinCgpa ? "student-badge-match" : "student-badge-priority hard",
                student.Cgpa >= drive.MinCgpa ? "Met" : "Below cutoff");
            SetBadge("batchBadge", student.GraduationYear == drive.GraduationBatch ? "student-badge-match" : "student-badge-priority hard",
                student.GraduationYear == drive.GraduationBatch ? "Met" : "Not eligible");
            bool deptMatches = string.IsNullOrWhiteSpace(drive.EligibleDepartments) ||
                departments.Any(d => string.Equals(d, student.Department, StringComparison.OrdinalIgnoreCase));
            SetBadge("deptBadge", deptMatches ? "student-badge-match" : "student-badge-priority hard",
                deptMatches ? "Matched" : "Not eligible");
            SetText("lblMatchScore", eligible && deptMatches ? "100%" : "0%");
            var matchBar = FindControlRecursive(Page, "matchBar") as HtmlGenericControl;
            if (matchBar != null) matchBar.Style["width"] = eligible && deptMatches ? "100%" : "0%";
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            var student = userId > 0 ? _students.GetById(userId) : null;
            var drive = _drives.GetByCode(Request.QueryString["id"]);
            if (student == null || drive == null || string.IsNullOrWhiteSpace(student.EnrollmentId))
            {
                Response.Redirect("~/Student/PlacementDrives.aspx", true);
                return;
            }

            string error;
            if (_applications.ApplyForDrive(student.EnrollmentId, drive.DriveCode, null, out error))
            {
                Response.Redirect("~/Student/MyApplications.aspx", true);
                return;
            }

            BindDrive();
            SetText("lblApplicationsOpen", error);
        }

        private static string GetInitials(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "CO";
            var words = value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length > 1 ? (words[0][0].ToString() + words[1][0]).ToUpperInvariant() : value.Substring(0, Math.Min(2, value.Length)).ToUpperInvariant();
        }

        private void SetText(string id, string text)
        {
            var label = FindControlRecursive(Page, id) as Label;
            if (label != null) label.Text = HttpUtility.HtmlEncode(text ?? string.Empty);
        }

        private void SetVisible(string id, bool visible)
        {
            var control = FindControlRecursive(Page, id);
            if (control != null) control.Visible = visible;
        }

        private void SetBadge(string id, string cssClass, string text = null)
        {
            var control = FindControlRecursive(Page, id) as HtmlGenericControl;
            if (control == null) return;
            control.Attributes["class"] = cssClass;
            if (text != null) control.InnerText = text;
        }

        private static Control FindControlRecursive(Control root, string id)
        {
            if (root == null) return null;
            if (string.Equals(root.ID, id, StringComparison.Ordinal)) return root;
            foreach (Control child in root.Controls)
            {
                var found = FindControlRecursive(child, id);
                if (found != null) return found;
            }
            return null;
        }
    }
}
