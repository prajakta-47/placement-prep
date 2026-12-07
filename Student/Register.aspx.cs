using System;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class Register : System.Web.UI.Page
    {
        private readonly UserRepositoryDb _userRepo = new UserRepositoryDb();
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Populate graduation years (current year to +4 years)
                int currentYear = DateTime.UtcNow.Year;
                for (int i = 0; i <= 4; i++)
                {
                    int year = currentYear + i;
                    ddlGraduationYear.Items.Add(new System.Web.UI.WebControls.ListItem(year.ToString(), year.ToString()));
                }
            }
        }

        protected void cvTerms_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid = chkTerms.Checked;
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string enrollmentId = txtEnrollmentId.Text.Trim();

            // Check if email already exists
            if (_userRepo.EmailExists(email))
            {
                ShowAlert("An account with this email already exists. Please use the login page or request a password reset.", "alert-error");
                return;
            }

            // Check if enrollment ID already exists
            if (!string.IsNullOrWhiteSpace(enrollmentId))
            {
                // Use StudentRepositoryDb to check
                var existingStudent = _studentRepo.GetByRollNo(enrollmentId);
                if (existingStudent != null)
                {
                    ShowAlert("This enrollment ID is already registered. Please use the login page.", "alert-error");
                    return;
                }
            }

            // Create user account
            try
            {
                var user = new AppUser
                {
                    FullName = txtFullName.Text.Trim(),
                    Email = email,
                    EnrollmentId = enrollmentId,
                    UserRole = "Student",
                    Department = ddlDepartment.SelectedValue,
                    AccountStatus = "Suspended",
                    IsOnboardingCompleted = true
                };

                string passwordHash = PasswordHelper.HashPassword(txtPassword.Text);
                int studentId = 0;
                int userId = _userRepo.CreateStudentUser(user, passwordHash, out studentId);

                if (userId > 0)
                {
                    bool sent = false;
                    try { sent = PasswordResetService.IssueEmailVerification(userId, email, Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/")); }
                    catch (Exception mailError) { System.Diagnostics.Trace.TraceError("Verification email delivery failed: {0}", mailError.Message); }
                    ShowAlert(sent ? "Account created. Check your email to verify the address before signing in." : "Account created but remains pending. Email verification delivery is not configured; contact an administrator.", sent ? "alert-success" : "alert-error");
                }
                else
                {
                    ShowAlert("Registration failed. Please try again.", "alert-error");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Registration failed: " + ex.Message, "alert-error");
            }
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = "stu-alert " + cssClass;
            litAlert.Text = message;
        }
    }
}
