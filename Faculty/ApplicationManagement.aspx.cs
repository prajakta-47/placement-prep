using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ApplicationManagement : System.Web.UI.Page
    {
        // Control declarations (designer file excluded from project)
        protected global::System.Web.UI.WebControls.Label lblTotalApps;
        protected global::System.Web.UI.WebControls.Label lblPendingReview;
        protected global::System.Web.UI.WebControls.Label lblShortlisted;
        protected global::System.Web.UI.WebControls.Label lblInProcess;
        protected global::System.Web.UI.WebControls.Label lblOffers;
        protected global::System.Web.UI.WebControls.Label lblRejected;
        protected global::System.Web.UI.WebControls.Label lblWithdrawn;
        protected global::System.Web.UI.WebControls.DropDownList ddlDrive;
        protected global::System.Web.UI.WebControls.DropDownList ddlStatus;
        protected global::System.Web.UI.WebControls.TextBox txtSearch;
        protected global::System.Web.UI.WebControls.Button btnFilter;
        protected global::System.Web.UI.WebControls.Repeater rptApplications;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.WebControls.Literal litPageInfo;
        protected global::System.Web.UI.WebControls.DropDownList ddlPageSize;
        protected global::System.Web.UI.WebControls.Repeater rptPages;
        protected global::System.Web.UI.WebControls.LinkButton btnPrevPage;
        protected global::System.Web.UI.WebControls.LinkButton btnNextPage;
        protected global::System.Web.UI.WebControls.DropDownList ddlAction;

        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDrivesFilter();
                LoadApplications();
            }
        }

        private void LoadDrivesFilter()
        {
            var drives = _driveRepo.Search("", "", "Open,Upcoming,Completed", "", 1, 100);
            if (drives.Items != null)
            {
                foreach (var drive in drives.Items)
                {
                    ddlDrive.Items.Add(new ListItem(drive.CompanyName + " - " + drive.JobRole, drive.DriveCode));
                }
            }
        }

        private void LoadApplications()
        {
            // Collect all applications from all students
            var allApps = new List<ApplicationViewModel>();

            var students = _studentRepo.GetAll();
            foreach (var student in students)
            {
                if (student.Applications != null)
                {
                    foreach (var app in student.Applications)
                    {
                        allApps.Add(new ApplicationViewModel
                        {
                            ApplicationId = app.ApplicationId,
                            StudentId = student.StudentId,
                            StudentName = student.FullName,
                            StudentRollNo = student.EnrollmentId,
                            DriveCode = "", // Not available in StudentApplicationRecord
                            CompanyName = app.CompanyName,
                            JobRole = app.JobRole,
                            ApplicationStatus = app.ApplicationStatus,
                            RecruitmentStage = app.RecruitmentStage,
                            OfferPackage = app.OfferPackageLpa.HasValue ? app.OfferPackageLpa.Value.ToString("0.0") + " LPA" : "Not disclosed",
                            AppliedDate = app.AppliedDate
                        });
                    }
                }
            }

            // Apply filters
            if (ddlStatus.SelectedValue != "ALL")
            {
                allApps = allApps.FindAll(a => a.ApplicationStatus == ddlStatus.SelectedValue);
            }

            if (ddlDrive.SelectedValue != "ALL")
            {
                allApps = allApps.FindAll(a => a.DriveCode == ddlDrive.SelectedValue);
            }

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                allApps = allApps.FindAll(a => 
                    a.StudentName.ToLower().Contains(search) ||
                    a.CompanyName.ToLower().Contains(search) ||
                    a.JobRole.ToLower().Contains(search) ||
                    a.StudentRollNo.ToLower().Contains(search));
            }

            // Update stats
            lblTotalApps.Text = allApps.Count.ToString();
            lblPendingReview.Text = allApps.FindAll(a => a.ApplicationStatus == "Applied").Count.ToString();
            lblShortlisted.Text = allApps.FindAll(a => a.ApplicationStatus == "Shortlisted").Count.ToString();
            lblOffers.Text = allApps.FindAll(a => a.ApplicationStatus == "Offered").Count.ToString();

            if (allApps.Count > 0)
            {
                rptApplications.DataSource = allApps;
                rptApplications.DataBind();
                pnlEmpty.Visible = false;
            }
            else
            {
                rptApplications.DataSource = null;
                rptApplications.DataBind();
                pnlEmpty.Visible = true;
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ddl = (DropDownList)sender;
            var item = (RepeaterItem)ddl.NamingContainer;
            var hf = (HiddenField)item.FindControl("hfApplicationId");
            var txtStage = (TextBox)item.FindControl("txtRecruitmentStage");
            var txtOffer = (TextBox)item.FindControl("txtOfferCTC");

            if (hf != null && int.TryParse(hf.Value, out int appId))
            {
                UpdateApplication(appId, ddl.SelectedValue, txtStage?.Text, txtOffer?.Text);
                LoadApplications();
            }
        }

        protected void rptApplications_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "View" && int.TryParse(e.CommandArgument.ToString(), out int appId))
            {
                Response.Redirect("~/Faculty/ApplicationDetails.aspx?id=" + appId);
            }
        }

        private void UpdateApplication(int appId, string newStatus, string stage, string offer)
        {
            var students = _studentRepo.GetAll();
            foreach (var student in students)
            {
                if (student.Applications != null)
                {
                    var app = student.Applications.Find(a => a.ApplicationId == appId);
                    if (app != null)
                    {
                        app.ApplicationStatus = newStatus;
                        if (!string.IsNullOrWhiteSpace(stage))
                            app.RecruitmentStage = stage;
                        if (!string.IsNullOrWhiteSpace(offer))
                        {
                            if (double.TryParse(offer.Replace(" LPA", ""), out double offerVal))
                                app.OfferPackageLpa = offerVal;
                        }
                        _studentRepo.UpdateStudent(student);
                        break;
                    }
                }
            }
        }

        public class ApplicationViewModel
        {
            public int ApplicationId { get; set; }
            public int StudentId { get; set; }
            public string StudentName { get; set; }
            public string StudentRollNo { get; set; }
            public string DriveCode { get; set; }
            public string CompanyName { get; set; }
            public string JobRole { get; set; }
            public string ApplicationStatus { get; set; }
            public string RecruitmentStage { get; set; }
            public string OfferPackage { get; set; }
            public string AppliedDate { get; set; }
        }
    }
}