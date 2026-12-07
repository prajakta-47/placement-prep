using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ManageApplications : Page
    {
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
                return int.TryParse(ddlPageSize.SelectedValue, out size) && size > 0 ? size : 10;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindKpis();
                BindFilters();
                BindPage();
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
            ddlStatusFilter.SelectedValue = "All";
            ddlCompanyFilter.SelectedValue = "All";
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

        protected void rptApplications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int applicationId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out applicationId)) return;

            try
            {
                switch (e.CommandName)
                {
                    case "UpdateStatus":
                        UpdateApplicationStatus(applicationId, e);
                        break;
                    case "ViewApplication":
                        Response.Redirect(ResolveUrl("~/Admin/ApplicationDetails.aspx?id=" + applicationId), true);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, true);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ddl = (DropDownList)sender;
            var item = (RepeaterItem)ddl.NamingContainer;
            var hfAppId = (HiddenField)item.FindControl("hfApplicationId");
            var litRecruitmentStage = (Literal)item.FindControl("litRecruitmentStage");

            int applicationId;
            if (!int.TryParse(hfAppId.Value, out applicationId)) return;

            string newStatus = ddl.SelectedValue;
            string recruitmentStage = GetDefaultStage(newStatus);

            string error;
            if (_appRepo.UpdateApplicationStatus(applicationId, newStatus, recruitmentStage, null, out error))
            {
                ShowMessage("Application status updated successfully.", false);
                BindPage();
            }
            else
            {
                ShowMessage(error, true);
                BindPage(); // Refresh to show current status
            }
        }

        private string GetDefaultStage(string status)
        {
            switch (status.ToLowerInvariant())
            {
                case "applied": return "Application Submitted";
                case "shortlisted": return "Online Assessment Cleared";
                case "in process": return "Technical Interview 1";
                case "offered": return "Offer Extended";
                case "rejected": return "Not Selected";
                case "withdrawn": return "Withdrawn by Candidate";
                default: return "Application Submitted";
            }
        }

        private void UpdateApplicationStatus(int applicationId, RepeaterCommandEventArgs e)
        {
            var item = (RepeaterItem)e.Item;
            var ddlStatus = (DropDownList)item.FindControl("ddlStatus");
            var txtRecruitmentStage = (TextBox)item.FindControl("txtRecruitmentStage");
            var txtOfferPackage = (TextBox)item.FindControl("txtOfferPackage");

            string newStatus = ddlStatus?.SelectedValue ?? "";
            string recruitmentStage = txtRecruitmentStage?.Text ?? "";
            double? offerPackage = null;

            if (!string.IsNullOrWhiteSpace(txtOfferPackage?.Text))
            {
                double pkg;
                if (double.TryParse(txtOfferPackage.Text, out pkg))
                {
                    offerPackage = pkg;
                }
            }

            string error;
            if (_appRepo.UpdateApplicationStatus(applicationId, newStatus, recruitmentStage, offerPackage, out error))
            {
                ShowMessage("Application status updated successfully.", false);
                BindPage();
            }
            else
            {
                ShowMessage(error, true);
                BindPage();
            }
        }

        private void BindKpis()
        {
            var kpi = _appRepo.GetKpiSummary();
            litTotalApplications.Text = kpi.TotalApplications.ToString("N0", CultureInfo.InvariantCulture);
            litAppliedCount.Text = kpi.AppliedCount.ToString("N0", CultureInfo.InvariantCulture);
            litShortlistedCount.Text = kpi.ShortlistedCount.ToString("N0", CultureInfo.InvariantCulture);
            litOfferedCount.Text = kpi.OfferedCount.ToString("N0", CultureInfo.InvariantCulture);
        }

        private void BindFilters()
        {
            var selCompany = ddlCompanyFilter.SelectedValue;
            ddlCompanyFilter.Items.Clear();
            ddlCompanyFilter.Items.Add(new ListItem("All Companies", "All"));

            using (var conn = Models.DbHelper.GetOpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT CompanyName FROM dbo.PlacementDrives ORDER BY CompanyName";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string companyName = reader.GetString(0);
                        ddlCompanyFilter.Items.Add(new ListItem(companyName, companyName));
                    }
                }
            }

            if (!string.IsNullOrEmpty(selCompany) && ddlCompanyFilter.Items.FindByValue(selCompany) != null)
                ddlCompanyFilter.SelectedValue = selCompany;
        }

        private void BindPage()
        {
            var result = _appRepo.SearchApplications(
                txtSearch.Text,
                "", // driveId not used for admin search
                ddlCompanyFilter.SelectedValue,
                ddlStatusFilter.SelectedValue,
                CurrentPageIndex,
                CurrentPageSize);

            _totalPages = Math.Max(1, result.TotalPages);
            if (CurrentPageIndex > _totalPages)
            {
                CurrentPageIndex = _totalPages;
                result = _appRepo.SearchApplications(
                    txtSearch.Text,
                    "",
                    ddlCompanyFilter.SelectedValue,
                    ddlStatusFilter.SelectedValue,
                    CurrentPageIndex,
                    CurrentPageSize);
                _totalPages = Math.Max(1, result.TotalPages);
            }

            rptApplications.DataSource = result.Items;
            rptApplications.DataBind();

            pnlEmptyResults.Visible = result.Items.Count == 0;

            var start = result.TotalCount == 0 ? 0 : ((result.PageIndex - 1) * result.PageSize) + 1;
            var end = Math.Min(result.PageIndex * result.PageSize, result.TotalCount);
            litPageInfo.Text = string.Format(
                CultureInfo.InvariantCulture,
                "Showing {0} to {1} of {2} applications",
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
            pnlMessage.CssClass = isError ? "users-alert error" : "users-alert success";
            litMessage.Text = message;
        }
    }
}