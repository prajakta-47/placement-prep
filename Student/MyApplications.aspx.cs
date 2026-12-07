using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class MyApplications : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCompanyFilter();
                LoadApplications();
            }
        }

        private StudentItem GetCurrentStudent()
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            return userId > 0 ? _studentRepo.GetById(userId) : null;
        }

        private void LoadApplications()
        {
            var student = GetCurrentStudent();
            if (student == null || string.IsNullOrWhiteSpace(student.EnrollmentId))
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            var applications = _applicationRepo.GetStudentApplications(student.EnrollmentId);
            lblTotalApps.Text = applications.Count.ToString();
            lblShortlisted.Text = applications.Count(a => string.Equals(a.Status, "Shortlisted", StringComparison.OrdinalIgnoreCase)).ToString();
            lblOffers.Text = applications.Count(a => string.Equals(a.Status, "Offered", StringComparison.OrdinalIgnoreCase)).ToString();

            if (!string.Equals(ddlStatusFilter.SelectedValue, "All", StringComparison.OrdinalIgnoreCase))
                applications = applications.Where(a => string.Equals(a.Status, ddlStatusFilter.SelectedValue, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.Equals(ddlCompanyFilter.SelectedValue, "All", StringComparison.OrdinalIgnoreCase))
                applications = applications.Where(a => string.Equals(a.CompanyName, ddlCompanyFilter.SelectedValue, StringComparison.OrdinalIgnoreCase)).ToList();

            rptApplications.DataSource = applications;
            rptApplications.DataBind();
            pnlEmpty.Visible = applications.Count == 0;
        }

        private void LoadCompanyFilter()
        {
            var student = GetCurrentStudent();
            if (student == null || string.IsNullOrWhiteSpace(student.EnrollmentId)) return;

            foreach (var company in _applicationRepo.GetStudentApplications(student.EnrollmentId)
                .Select(a => a.CompanyName).Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name))
            {
                ddlCompanyFilter.Items.Add(new ListItem(company, company));
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e) { LoadApplications(); }
        protected void ddlCompanyFilter_SelectedIndexChanged(object sender, EventArgs e) { LoadApplications(); }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            ddlStatusFilter.SelectedValue = "All";
            ddlCompanyFilter.SelectedValue = "All";
            LoadApplications();
        }

        protected void rptApplications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "Withdraw", StringComparison.OrdinalIgnoreCase)) return;
            int applicationId;
            var student = GetCurrentStudent();
            if (student == null || !int.TryParse(Convert.ToString(e.CommandArgument), out applicationId)) return;

            string error;
            _applicationRepo.WithdrawApplication(applicationId, student.EnrollmentId, out error);
            LoadApplications();
        }
    }
}
