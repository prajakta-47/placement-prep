using System;
using System.Collections.Generic;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class FacultyDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFacultyDetails();
            }
        }

        private void LoadFacultyDetails()
        {
            string userIdStr = Request.QueryString["id"];
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                Response.Redirect("~/Admin/ManageUsers.aspx");
                return;
            }

            // For demo, create mock faculty data based on ID
            var faculty = GetMockFaculty(userId);
            if (faculty == null)
            {
                Response.Redirect("~/Admin/ManageUsers.aspx");
                return;
            }

            // Header
            lblFacultyName.Text = faculty["FullName"];
            lblFacultyEmail.Text = faculty["Email"];
            lblFacultyDept.Text = faculty["Department"];

            statusBadge.Attributes["class"] = "status-pill status-" + faculty["Status"].ToString().ToLower();
            lblStatus.Text = faculty["Status"];
            lblCreatedAt.Text = DateTime.Now.AddMonths(-6).ToString("MMM dd, yyyy");

            // Details
            lblDetailName.Text = faculty["FullName"];
            lblDetailEmail.Text = faculty["Email"];
            lblDetailUserId.Text = "FAC-" + userId.ToString("D5");
            lblDetailPhone.Text = faculty["Phone"];
            lblDetailDept.Text = faculty["Department"];
            lblDetailDesignation.Text = faculty["Designation"];
            lblDetailEmployeeId.Text = faculty["EmployeeId"];
            lblDetailStatus.Text = faculty["Status"];
            lblUserId.Text = "FAC-" + userId.ToString("D5");
            lblLastLogin.Text = DateTime.Now.AddDays(-1).ToString("MMM dd, yyyy HH:mm");
            lblPwdChanged.Text = DateTime.Now.AddMonths(-2).ToString("MMM dd, yyyy");

            // Teaching assignments
            var assignments = new List<object>
            {
                new { CourseName = "Data Structures & Algorithms", Batch = "2024", Semester = "Sem 5", StudentCount = 120, AcademicYear = "2024-25" },
                new { CourseName = "Database Management Systems", Batch = "2023", Semester = "Sem 7", StudentCount = 95, AcademicYear = "2024-25" },
                new { CourseName = "System Design", Batch = "2024", Semester = "Sem 6", StudentCount = 60, AcademicYear = "2024-25" }
            };
            rptAssignments.DataSource = assignments;
            rptAssignments.DataBind();

            // Placement activities
            var activities = new List<object>
            {
                new { ActivityName = "Tech Mahindra Drive Coordination", Description = "Coordinated campus drive for 150+ students", Status = "Completed", Date = "Oct 10, 2024" },
                new { ActivityName = "Mock Interview Panel", Description = "Technical interview panel for Batch 2024", Status = "In Progress", Date = "Oct 15, 2024" },
                new { ActivityName = "Resume Review Sessions", Description = "Weekly resume review for placement prep", Status = "Active", Date = "Weekly" },
                new { ActivityName = "Curriculum Update - DP & Graphs", Description = "Updated problem sets for campus readiness", Status = "Completed", Date = "Sep 28, 2024" }
            };
            rptActivities.DataSource = activities;
            rptActivities.DataBind();
        }

        private Dictionary<string, string> GetMockFaculty(int userId)
        {
            // Mock data - in real implementation, query from database
            var facultyMap = new Dictionary<int, Dictionary<string, string>>
            {
                [1] = new Dictionary<string, string>
                {
                    { "FullName", "Prof. R. Sharma" },
                    { "Email", "r.sharma@campus.edu" },
                    { "Phone", "+91 98765 43210" },
                    { "Department", "Computer Science & Engineering" },
                    { "Designation", "Professor & Placement Coordinator" },
                    { "EmployeeId", "EMP-FAC-001" },
                    { "Status", "Active" }
                },
                [2] = new Dictionary<string, string>
                {
                    { "FullName", "Dr. Priya Nair" },
                    { "Email", "p.nair@campus.edu" },
                    { "Phone", "+91 98765 43211" },
                    { "Department", "Information Technology" },
                    { "Designation", "Associate Professor" },
                    { "EmployeeId", "EMP-FAC-002" },
                    { "Status", "Active" }
                },
                [3] = new Dictionary<string, string>
                {
                    { "FullName", "Prof. Amit Kumar" },
                    { "Email", "a.kumar@campus.edu" },
                    { "Phone", "+91 98765 43212" },
                    { "Department", "Electronics & Communication" },
                    { "Designation", "Assistant Professor" },
                    { "EmployeeId", "EMP-FAC-003" },
                    { "Status", "Active" }
                }
            };

            return facultyMap.ContainsKey(userId) ? facultyMap[userId] : facultyMap[1];
        }
    }
}