using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class PlacementDrives : System.Web.UI.Page
    {
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _appRepo = new ApplicationRepositoryDb();
        private int _totalPages = 1;

        private int CurrentPageIndex
        {
            get
            {
                int page;
                return int.TryParse(hfPageIndex.Value, out page) && page > 0 ? page : 1;
            }
            set
            {
                hfPageIndex.Value = Math.Max(1, value).ToString(CultureInfo.InvariantCulture);
            }
        }

        private int CurrentPageSize
        {
            get
            {
                int size;
                return int.TryParse(ddlPageSize.SelectedValue, out size) && size > 0 ? size : 6;
            }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (!IsPostBack)
            {
                PopulateCompanyFilter();
                BindPage();
            }
        }

        private void PopulateCompanyFilter()
        {
            ddlCompanyFilter.Items.Clear();
            ddlCompanyFilter.Items.Add(new ListItem("All Companies", "All"));
            
            using (var conn = Models.DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT CompanyName FROM dbo.Companies ORDER BY CompanyName";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string companyName = reader.GetString(0);
                        ddlCompanyFilter.Items.Add(new ListItem(companyName, companyName));
                    }
                }
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            CurrentPageIndex = 1;
            BindPage();
        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlCompanyFilter.SelectedValue = "All";
            ddlStatusFilter.SelectedValue = "All";
            CurrentPageIndex = 1;
            BindPage();
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentPageIndex = 1;
            BindPage();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageIndex > 1)
            {
                CurrentPageIndex--;
                BindPage();
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageIndex < _totalPages)
            {
                CurrentPageIndex++;
                BindPage();
            }
        }

        protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "GoPage") return;

            int page;
            if (int.TryParse(Convert.ToString(e.CommandArgument), out page))
            {
                CurrentPageIndex = page;
                BindPage();
            }
        }

        protected void rptDrives_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string driveId = Convert.ToString(e.CommandArgument);
            if (string.IsNullOrEmpty(driveId)) return;

            try
            {
                switch (e.CommandName)
                {
                    case "ApplyDrive":
                        ApplyForDrive(driveId);
                        break;
                    case "ViewDrive":
                        Response.Redirect(ResolveUrl("~/Student/PlacementDriveDetails.aspx?id=" + driveId), true);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, true);
            }
        }

        private void ApplyForDrive(string driveId)
        {
            // Get student roll number from session
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                ShowMessage("Please log in to apply for drives.", true);
                return;
            }

            // Get student roll number from Users table
            string studentRollNo = GetStudentRollNo(userId);
            if (string.IsNullOrEmpty(studentRollNo))
            {
                ShowMessage("Student profile not found. Please complete your profile first.", true);
                return;
            }

            string error;
            if (_appRepo.ApplyForDrive(studentRollNo, driveId, "Current Resume", out error))
            {
                ShowMessage("Successfully applied for the placement drive!", false);
                BindPage(); // Refresh to show updated status
            }
            else
            {
                ShowMessage(error, true);
            }
        }

        private string GetStudentRollNo(int userId)
        {
            using (var conn = Models.DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT EnrollmentId FROM dbo.Users WHERE UserId = @UserId";
                cmd.Parameters.AddWithValue("@UserId", userId);
                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        private void BindPage()
        {
            var result = _driveRepo.Search(
                txtSearch.Text,
                ddlCompanyFilter.SelectedValue,
                ddlStatusFilter.SelectedValue,
                "",
                CurrentPageIndex,
                CurrentPageSize);

            _totalPages = Math.Max(1, result.TotalPages);
            if (CurrentPageIndex > _totalPages)
            {
                CurrentPageIndex = _totalPages;
                result = _driveRepo.Search(
                    txtSearch.Text,
                    ddlCompanyFilter.SelectedValue,
                    ddlStatusFilter.SelectedValue,
                    "",
                    CurrentPageIndex,
                    CurrentPageSize);
                _totalPages = Math.Max(1, result.TotalPages);
            }

            // Check application status for each drive for current student
            int userId = AuthHelper.GetCurrentUserId(Session);
            string studentRollNo = userId > 0 ? GetStudentRollNo(userId) : null;
            var appliedDriveIds = new HashSet<string>();
            if (!string.IsNullOrEmpty(studentRollNo))
            {
                var apps = _appRepo.GetStudentApplications(studentRollNo);
                foreach (var app in apps)
                {
                    appliedDriveIds.Add(app.DriveId);
                }
            }

            // Add applied status to each item (DriveCode now contains the actual DriveId from database)
            foreach (var drive in result.Items)
            {
                drive.IsApplied = appliedDriveIds.Contains(drive.DriveCode);
            }

            rptDrives.DataSource = result.Items;
            rptDrives.DataBind();

            pnlEmpty.Visible = result.Items.Count == 0;

            var start = result.TotalCount == 0 ? 0 : ((result.PageIndex - 1) * result.PageSize) + 1;
            var end = Math.Min(result.PageIndex * result.PageSize, result.TotalCount);
            litPageInfo.Text = string.Format(
                CultureInfo.InvariantCulture,
                "Showing {0} to {1} of {1} placement drives",
                start, end, result.TotalCount);

            btnPrevPage.Enabled = result.PageIndex > 1;
            btnNextPage.Enabled = result.PageIndex < _totalPages;
            BindPageNumbers(result.PageIndex, _totalPages);
        }

        private void BindPageNumbers(int current, int total)
        {
            var pages = new List<object>();
            var start = Math.Max(1, current - 2);
            var end = Math.Min(total, start + 4);
            start = Math.Max(1, end - 4);

            for (var i = start; i <= end; i++)
            {
                pages.Add(new { PageNumber = i, IsCurrent = i == current });
            }

            rptPages.DataSource = pages;
            rptPages.DataBind();
        }

        private void ShowMessage(string message, bool isError)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = isError ? "stu-alert error" : "stu-alert success";
            litMessage.Text = message;
        }
    }
}