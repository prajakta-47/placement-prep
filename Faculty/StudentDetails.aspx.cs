using System;
using System.Collections.Generic;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep.Faculty
{
    public partial class StudentDetails : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudentDetails();
            }
        }

        private void LoadStudentDetails()
        {
            string rollNo = Request.QueryString["roll"];
            if (string.IsNullOrEmpty(rollNo))
            {
                Response.Redirect("~/Faculty/Students.aspx");
                return;
            }

            var student = _studentRepo.GetByRollNo(rollNo);
            if (student == null)
            {
                Response.Redirect("~/Faculty/Students.aspx");
                return;
            }

            // Header
            lblStudentName.Text = student.FullName;
            lblRollNo.Text = student.EnrollmentId;
            lblDepartment.Text = student.Department;

            // Metrics
            lblReadinessIndex.Text = student.ReadinessScore + "%";
            lblCodingSolved.Text = student.AssessmentsCompleted.ToString();
            lblAtsScore.Text = "88%"; // Would come from resume analysis
            lblTotalApplications.Text = student.Applications?.Count.ToString() ?? "0";

            // Profile details
            lblDetailName.Text = student.FullName;
            lblDetailRollNo.Text = student.EnrollmentId;
            lblDetailEmail.Text = student.Email;
            lblDetailPhone.Text = student.Phone ?? "Not provided";
            lblDetailCgpa.Text = student.Cgpa.ToString("F2");
            lblDetailBatch.Text = student.GraduationYear ?? "2025";
            lblDetailStatus.Text = student.PlacementStatus ?? "Unplaced";
            lblDetailStatus.Attributes["class"] = "faculty-badge " + GetStatusClass(student.PlacementStatus);
            lblDetailTargetRole.Text = student.TargetRole ?? "Not specified";

            // Skills
            if (!string.IsNullOrWhiteSpace(student.TechnicalSkills))
            {
                var skills = student.TechnicalSkills.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                rptSkills.DataSource = skills;
                rptSkills.DataBind();
            }

            // Mock tests (placeholder)
            var tests = new List<object>
            {
                new { TestName = "Aptitude Mock Test 1", Category = "Aptitude", Score = 78.5, Percentile = 85, TestDate = DateTime.Now.AddDays(-10) },
                new { TestName = "Technical Mock Test 1", Category = "Technical", Score = 82.0, Percentile = 90, TestDate = DateTime.Now.AddDays(-5) },
                new { TestName = "Comprehensive Mock 1", Category = "Full", Score = 75.5, Percentile = 80, TestDate = DateTime.Now.AddDays(-1) }
            };
            rptTests.DataSource = tests;
            rptTests.DataBind();

            // Applications
            if (student.Applications != null && student.Applications.Count > 0)
            {
                rptApplications.DataSource = student.Applications;
                rptApplications.DataBind();
            }

            // Competency bars (placeholder values)
            barDSA.Style["width"] = "85%";
            lblCompDSA.Text = "85%";
            barSD.Style["width"] = "72%";
            lblCompSD.Text = "72%";
            barDBMS.Style["width"] = "78%";
            lblCompDBMS.Text = "78%";
            barComm.Style["width"] = "82%";
            lblCompComm.Text = "82%";
        }

        private string GetStatusClass(string status)
        {
            if (string.IsNullOrEmpty(status)) return "";
            switch (status.ToLower())
            {
                case "placed": return "badge-fit";
                case "unplaced": return "badge-review";
                case "in process": return "badge-track";
                default: return "badge-track";
            }
        }
    }
}