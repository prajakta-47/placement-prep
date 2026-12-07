using System;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class EditProfile : System.Web.UI.Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProfileData();
            }
        }

        private void LoadProfileData()
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            var student = _studentRepo.GetById(userId);
            if (student != null)
            {
                txtFullName.Text = student.FullName ?? "";
                txtRollNumber.Text = student.EnrollmentId ?? "";
                txtEmail.Text = student.Email ?? "";
                txtPhone.Text = student.Phone ?? "";
                txtCollege.Text = student.College ?? "";
                txtGraduation.Text = student.GraduationYear > 0 ? student.GraduationYear.ToString() : "";
                txtDepartment.Text = student.Department ?? "";
                txtCGPA.Text = student.Cgpa > 0 ? student.Cgpa.ToString("F2") : "";
                txtTargetRole.Text = student.TargetRole ?? "";
                txtLinkedIn.Text = student.LinkedInUrl ?? "";
                txtGitHub.Text = student.GitHubUrl ?? "";
                txtCodingProfile.Text = student.CodingProfileUrl ?? "";
                txtTechnicalSkills.Text = student.TechnicalSkills ?? "";

                // Set avatar initials
                if (!string.IsNullOrWhiteSpace(student.FullName))
                {
                    var parts = student.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    litAvatarInitials.Text = parts.Length > 1 
                        ? $"{parts[0][0]}{parts[1][0]}".ToUpper() 
                        : student.FullName.Substring(0, Math.Min(2, student.FullName.Length)).ToUpper();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            var student = _studentRepo.GetById(userId);
            if (student != null)
            {
                student.FullName = txtFullName.Text.Trim();
                student.Email = txtEmail.Text.Trim();
                student.Phone = txtPhone.Text.Trim();
                student.College = txtCollege.Text.Trim();
                if (int.TryParse(txtGraduation.Text.Trim(), out int gradYear))
                {
                    student.GraduationYear = gradYear;
                }
                student.Department = txtDepartment.Text.Trim();
                student.TargetRole = txtTargetRole.Text.Trim();
                student.LinkedInUrl = txtLinkedIn.Text.Trim();
                student.GitHubUrl = txtGitHub.Text.Trim();
                student.CodingProfileUrl = txtCodingProfile.Text.Trim();
                student.TechnicalSkills = txtTechnicalSkills.Text.Trim();

                if (decimal.TryParse(txtCGPA.Text.Trim(), out decimal cgpa))
                {
                    student.Cgpa = (double)cgpa;
                }

                // Handle profile photo upload
                if (fuProfilePhoto.HasFile)
                {
                    string savedPath, errorMsg;
                    if (FileUploadHelper.SaveFile(fuProfilePhoto.PostedFile, "image", "avatars", out savedPath, out errorMsg))
                    {
                        // Update avatar in session
                        Session["StudentAvatarUrl"] = VirtualPathUtility.ToAbsolute(savedPath);
                        imgAvatar.ImageUrl = VirtualPathUtility.ToAbsolute(savedPath);
                        imgAvatar.Visible = true;
                        litAvatarInitials.Visible = false;
                    }
                    else
                    {
                        pnlNotice.Visible = true;
                        litNotice.Text = "Profile photo upload failed: " + errorMsg;
                        pnlNotice.CssClass = "stu-alert error";
                        return;
                    }
                }

                _studentRepo.UpdateStudent(student);
                
                // Update session
                Session["StudentFullName"] = student.FullName;

                pnlNotice.Visible = true;
                litNotice.Text = "Profile updated successfully.";
                pnlNotice.CssClass = "stu-alert success";
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Student/Profile.aspx");
        }
    }
}