using System;
using System.Collections.Generic;
using System.Web.UI;

namespace PlacementPrep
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
            // Sample admin notifications
            var notifications = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "Id", 1 },
                    { "Title", "High CPU Usage on AI Evaluation Engine" },
                    { "Message", "AI Evaluation Engine CPU usage exceeded 85% for 15 minutes. Auto-scaling triggered. 3 new nodes provisioned." },
                    { "TimeAgo", "5 minutes ago" },
                    { "IsRead", false },
                    { "Category", "System Health" },
                    { "CategoryType", "System" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#dc2626' stroke-width='2'><circle cx='12' cy='12' r='10'/><line x1='12' y1='8' x2='12' y2='12'/><line x1='12' y1='16' x2='12.01' y2='16'/></svg>" },
                    { "ActionUrl", "~/Admin/SystemLogs.aspx" },
                    { "ActionText", "View Logs" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 2 },
                    { "Title", "New Admin User Created" },
                    { "Message", "Super Admin created new administrator account: dr.sharma@campus.edu. 2FA enforced." },
                    { "TimeAgo", "1 hour ago" },
                    { "IsRead", false },
                    { "Category", "Security" },
                    { "CategoryType", "Security" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#dc2626' stroke-width='2'><rect x='3' y='11' width='18' height='11' rx='2' ry='2'/><path d='M7 11V7a5 5 0 0 1 10 0v4'/></svg>" },
                    { "ActionUrl", "~/Admin/ManageUsers.aspx" },
                    { "ActionText", "Review Users" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 3 },
                    { "Title", "Placement Drive Registration Opened" },
                    { "Message", "Tech Mahindra 2025 drive (TM-2025-SDE) opened for student applications. 120 openings available." },
                    { "TimeAgo", "3 hours ago" },
                    { "IsRead", true },
                    { "Category", "Platform" },
                    { "CategoryType", "Platform" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#08796e' stroke-width='2'><path d='M22 10v6M2 10l10-5 10 5-10 5z'/><path d='M6 12v5c3 3 9 3 12 0v-5'/></svg>" },
                    { "ActionUrl", "~/Admin/ManageDrives.aspx" },
                    { "ActionText", "View Drive" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 4 },
                    { "Title", "Database Backup Completed" },
                    { "Message", "Automated daily backup completed successfully. Backup size: 2.4 GB. Stored in us-east-1 S3." },
                    { "TimeAgo", "6 hours ago" },
                    { "IsRead", true },
                    { "Category", "System" },
                    { "CategoryType", "System" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#059669' stroke-width='2'><ellipse cx='12' cy='5' rx='9' ry='3'/><path d='M21 12c0 1.66-4 3-9 3s-9-1.34-9-3'/><path d='M3 5v14c0 1.66 4 3 9 3s9-1.34 9-3V5'/></svg>" },
                    { "ActionUrl", "~/Admin/SystemLogs.aspx" },
                    { "ActionText", "View Details" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 5 },
                    { "Title", "Question Bank Import Completed" },
                    { "Message", "CSV import of 150 new aptitude questions completed. 142 imported, 8 duplicates skipped." },
                    { "TimeAgo", "Yesterday" },
                    { "IsRead", true },
                    { "Category", "Platform" },
                    { "CategoryType", "Platform" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#08796e' stroke-width='2'><path d='M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4'/><polyline points='17 8 12 3 7 8'/><line x1='12' y1='3' x2='12' y2='15'/></svg>" },
                    { "ActionUrl", "~/Admin/QuestionBank.aspx" },
                    { "ActionText", "View Questions" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 6 },
                    { "Title", "SSL Certificate Renewal Due" },
                    { "Message", "SSL certificate for placementprep.campus.edu expires in 14 days. Auto-renewal scheduled." },
                    { "TimeAgo", "2 days ago" },
                    { "IsRead", true },
                    { "Category", "Security" },
                    { "CategoryType", "Security" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#d97706' stroke-width='2'><path d='M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z'/></svg>" },
                    { "ActionUrl", "~/Admin/Settings.aspx" },
                    { "ActionText", "View Settings" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 7 },
                    { "Title", "Bulk Student Import Completed" },
                    { "Message", "Batch 2025 roster imported: 450 students enrolled across CSE, IT, ECE departments." },
                    { "TimeAgo", "3 days ago" },
                    { "IsRead", true },
                    { "Category", "Platform" },
                    { "CategoryType", "Platform" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#08796e' stroke-width='2'><path d='M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2'/><circle cx='9' cy='7' r='4'/><path d='M23 21v-2a4 4 0 0 0-3-3.87'/><path d='M16 3.13a4 4 0 0 1 0 7.75'/></svg>" },
                    { "ActionUrl", "~/Admin/ManageStudents.aspx" },
                    { "ActionText", "View Students" }
                },
                new Dictionary<string, object>
                {
                    { "Id", 8 },
                    { "Title", "Proctor Integrity Alert" },
                    { "Message", "Multiple window focus violations detected during Mock Test #4. 12 sessions flagged for review." },
                    { "TimeAgo", "4 days ago" },
                    { "IsRead", true },
                    { "Category", "Security" },
                    { "CategoryType", "Security" },
                    { "IconHtml", "<svg viewBox='0 0 24 24' width='20' height='20' fill='none' stroke='#dc2626' stroke-width='2'><path d='M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9'/><path d='M13.73 21a2 2 0 0 1-3.46 0'/></svg>" },
                    { "ActionUrl", "~/Admin/ManageTests.aspx" },
                    { "ActionText", "Review Tests" }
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
            chipAll.CssClass = "admin-chip-btn" + (filter == "All" ? " active" : "");
            chipUnread.CssClass = "admin-chip-btn" + (filter == "Unread" ? " active" : "");
            chipSecurity.CssClass = "admin-chip-btn" + (filter == "Security" ? " active" : "");
            chipSystem.CssClass = "admin-chip-btn" + (filter == "System" ? " active" : "");
            chipPlatform.CssClass = "admin-chip-btn" + (filter == "Platform" ? " active" : "");
        }

        private List<Dictionary<string, object>> GetAllNotifications()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { { "CategoryType", "System" }, { "IsRead", false } },
                new Dictionary<string, object> { { "CategoryType", "Security" }, { "IsRead", false } },
                new Dictionary<string, object> { { "CategoryType", "Platform" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "System" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "Platform" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "Security" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "Platform" }, { "IsRead", true } },
                new Dictionary<string, object> { { "CategoryType", "Security" }, { "IsRead", true } }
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

        protected void rptNotifications_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleRead")
            {
                // In real implementation, toggle read status in database
                LoadNotifications();
            }
        }
    }
}