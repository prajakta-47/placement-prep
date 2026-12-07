using System;
using System.Collections.Generic;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep.Faculty
{
    public partial class Notifications : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadNotifications();
            }
        }

        private void LoadNotifications()
        {
            // Sample notifications for faculty
            var notifications = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "Id", 1 },
                    { "Title", "New Placement Drive Scheduled" },
                    { "Message", "Tech Mahindra campus drive scheduled for Oct 15. 45 students eligible. Review candidate list." },
                    { "TimeAgo", "2 hours ago" },
                    { "IsRead", false },
                    { "Category", "Placement Drive" },
                    { "CategoryType", "Drive" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#00685e' stroke-width='2'><path d='M22 10v6M2 10l10-5 10 5-10 5z'/><path d='M6 12v5c3 3 9 3 12 0v-5'/></svg>" },
                    { "ActionUrl", "~/Faculty/PlacementDrives.aspx" },
                    { "ActionText", "View Drive" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 2 },
                    { "Title", "Student Application Submitted" },
                    { "Message", "Arjun Patel (24SOECE1105) applied for Google SDE-1 role. Profile readiness: 92%." },
                    { "TimeAgo", "4 hours ago" },
                    { "IsRead", false },
                    { "Category", "Student Alert" },
                    { "CategoryType", "Student" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#2b4c7e' stroke-width='2'><circle cx='9' cy='8' r='3'/><path d='M3 19a6 6 0 0 1 12 0M16 5a3 3 0 0 1 0 6m2 3a5 5 0 0 1 3 5'/></svg>" },
                    { "ActionUrl", "~/Faculty/ApplicationManagement.aspx" },
                    { "ActionText", "Review Application" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 3 },
                    { "Title", "Mock Test Results Published" },
                    { "Message", "Results for Aptitude Mock Test 4 published. Average score: 72%. 164 students participated." },
                    { "TimeAgo", "Yesterday" },
                    { "IsRead", true },
                    { "Category", "Assessment" },
                    { "CategoryType", "Test" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#0369a1' stroke-width='2'><rect x='4' y='3' width='16' height='18' rx='2'/><path d='M8 7h8M8 11h2m4 0h2M8 15h2m4 0h2'/></svg>" },
                    { "ActionUrl", "~/Faculty/Analytics.aspx" },
                    { "ActionText", "View Analytics" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 4 },
                    { "Title", "Curriculum Update Required" },
                    { "Message", "Dynamic Programming & Graph Theory problem set needs review for Amazon drive alignment." },
                    { "TimeAgo", "2 days ago" },
                    { "IsRead", true },
                    { "Category", "Curriculum" },
                    { "CategoryType", "System" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#6d28d9' stroke-width='2'><path d='M12 3a7 7 0 0 0-4 12.7V19h8v-3.3A7 7 0 0 0 12 3z'/><path d='M9 22h6m-3-15v5m-2-2h4'/></svg>" },
                    { "ActionUrl", "~/Faculty/Curriculum.aspx" },
                    { "ActionText", "Review Curriculum" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 5 },
                    { "Title", "Proctor Flag Detected" },
                    { "Message", "Window focus changed during coding lab for student 24SOECE1105. Review session recording." },
                    { "TimeAgo", "3 days ago" },
                    { "IsRead", true },
                    { "Category", "Proctoring" },
                    { "CategoryType", "System" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#dc2626' stroke-width='2'><circle cx='12' cy='12' r='10'/><line x1='12' y1='8' x2='12' y2='12'/><line x1='12' y1='16' x2='12.01' y2='16'/></svg>" },
                    { "ActionUrl", "~/Faculty/SystemLogs.aspx" },
                    { "ActionText", "Review Logs" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 6 },
                    { "Title", "Batch Report Generated" },
                    { "Message", "Weekly placement readiness report for Batch 2024 is ready. 78% average readiness index." },
                    { "TimeAgo", "5 days ago" },
                    { "IsRead", true },
                    { "Category", "Reports" },
                    { "CategoryType", "System" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='18' height='18' fill='none' stroke='#059669' stroke-width='2'><path d='M4 20h16M6 17V11m6 6V4m6 13V8'/><path d='M4 11h4m2-7h4m2 4h4'/></svg>" },
                    { "ActionUrl", "~/Faculty/BatchReports.aspx" },
                    { "ActionText", "View Report" }
                }
            };

            // Apply filter
            string filter = ViewState["CurrentFilter"] as string ?? "All";
            if (filter != "All")
            {
                notifications = notifications.FindAll(n => n["CategoryType"].ToString() == filter);
            }

            // Update counts
            var allNotifications = GetAllNotifications();
            litCountAll.Text = allNotifications.Count.ToString();
            litCountUnread.Text = allNotifications.FindAll(n => !(bool)n["IsRead"]).Count.ToString();

            if (notifications.Count > 0)
            {
                rptNotifications.DataSource = notifications;
                rptNotifications.DataBind();
                pnlEmptyState.Visible = false;
            }
            else
            {
                rptNotifications.DataSource = null;
                rptNotifications.DataBind();
                pnlEmptyState.Visible = true;
            }

            // Update active chip
            chipAll.CssClass = "faculty-chip-btn" + (filter == "All" ? " active" : "");
            chipUnread.CssClass = "faculty-chip-btn" + (filter == "Unread" ? " active" : "");
            chipDrives.CssClass = "faculty-chip-btn" + (filter == "Drive" ? " active" : "");
            chipStudents.CssClass = "faculty-chip-btn" + (filter == "Student" ? " active" : "");
            chipSystem.CssClass = "faculty-chip-btn" + (filter == "System" ? " active" : "");
        }

        private List<Dictionary<string, object>> GetAllNotifications()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { { "CategoryType", "Drive" }, { "IsRead", false } },
                new Dictionary<string, object> { { "CategoryType", "Student" }, { "IsRead", false } },
                new Dictionary<string, object> { { "CategoryType", "Test" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "System" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "System" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "System" }, { "IsRead", true } }
            };
        }

        protected void Filter_Click(object sender, EventArgs e)
        {
            var btn = (System.Web.UI.WebControls.LinkButton)sender;
            ViewState["CurrentFilter"] = btn.CommandArgument;
            LoadNotifications();
        }

        protected void btnResetFilter_Click(object sender, EventArgs e)
        {
            ViewState["CurrentFilter"] = "All";
            LoadNotifications();
        }

        protected void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            // In real implementation, mark all as read in database
            LoadNotifications();
        }

        protected void rptNotifications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleRead")
            {
                // In real implementation, toggle read status in database
                LoadNotifications();
            }
        }
    }
}