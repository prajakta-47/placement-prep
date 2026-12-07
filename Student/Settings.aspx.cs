using System;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class StudentSettings : System.Web.UI.Page
    {
        private readonly UserRepositoryDb _userRepo = new UserRepositoryDb();
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlSettingsNotice.Visible = false;
                LoadProfileFromDatabase();
            }
        }

        private void LoadProfileFromDatabase()
        {
            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            var user = _userRepo.GetById(userId);
            if (user != null)
            {
                txtFullName.Text = user.FullName ?? "";
                txtEmail.Text = user.Email ?? "";
                imgAvatar.Visible = false;
                litAvatarInitials.Visible = true;
                if (!string.IsNullOrWhiteSpace(user.ProfilePictureUrl))
                {
                    imgAvatar.ImageUrl = VirtualPathUtility.ToAbsolute(user.ProfilePictureUrl);
                    imgAvatar.Visible = true;
                    litAvatarInitials.Visible = false;
                    Session["StudentAvatarUrl"] = imgAvatar.ImageUrl;
                }
                
                // Load student-specific data
                var student = _studentRepo.GetById(userId);
                if (student != null)
                {
                    txtPhone.Text = ""; // Phone is not part of the active database schema.
                    txtCollege.Text = student.Department ?? ""; // Use department as college placeholder
                    txtGraduation.Text = student.GraduationYear > 0 ? student.GraduationYear.ToString() : "";
                    txtRollNumber.Text = student.EnrollmentId ?? "";
                }

                // Set avatar initials
                if (!string.IsNullOrWhiteSpace(user.FullName))
                {
                    var parts = user.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    litAvatarInitials.Text = parts.Length > 1 
                        ? $"{parts[0][0]}{parts[1][0]}".ToUpper() 
                        : user.FullName.Substring(0, Math.Min(2, user.FullName.Length)).ToUpper();
                }
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Page.Validate("vgProfile");
            if (!Page.IsValid) return;

            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            try
            {
                // Update user profile in database
                var savedUser = _userRepo.GetById(userId);
                if (savedUser == null) throw new InvalidOperationException("Profile was not found.");
                _userRepo.UpdateUserProfile(userId, txtFullName.Text.Trim(), savedUser.Email,
                    txtCollege.Text.Trim(), savedUser.EnrollmentId);

                // Update session
                Session["StudentFullName"] = txtFullName.Text.Trim();
                Session["StudentEmail"] = savedUser.Email;

                // Handle avatar upload using FileUploadHelper
                string photoMsg = string.Empty;
                if (fuProfilePhoto.HasFile)
                {
                    string savedPath, errorMsg;
                    if (FileUploadHelper.SaveFile(fuProfilePhoto.PostedFile, "image", "avatars", out savedPath, out errorMsg))
                    {
                        try { _userRepo.UpdateProfilePicture(userId, savedPath); }
                        catch { FileUploadHelper.DeleteFile(savedPath); throw; }
                        string avatarUrl = VirtualPathUtility.ToAbsolute(savedPath);
                        Session["StudentAvatarUrl"] = avatarUrl;
                        imgAvatar.ImageUrl = avatarUrl;
                        imgAvatar.Visible = true;
                        litAvatarInitials.Visible = false;

                        photoMsg = " Profile photo uploaded and updated successfully.";
                    }
                    else
                    {
                        photoMsg = " <span style='color:#dc2626;'>" + errorMsg + "</span>";
                    }
                }

                ShowNotice("Profile Updated!", "Personal details have been successfully saved to the database." + photoMsg, "success");
            }
            catch (Exception ex)
            {
                ShowNotice("Update Failed", "Error saving profile: " + ex.Message, "error");
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int userId = AuthHelper.GetCurrentUserId(Session);
            if (userId <= 0)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            {
                ShowNotice("Error", "Current password and new password are required.", "error");
                return;
            }
            string complexityError;
            if (!PasswordHelper.MeetsComplexity(newPassword, out complexityError))
            {
                ShowNotice("Error", complexityError, "error");
                return;
            }

            // Verify current password and update
            bool success = _userRepo.ChangePassword(userId, currentPassword, newPassword);

            if (success)
            {
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                ShowNotice("Password Changed!", "Your account password has been updated securely in the database. Please use your new credentials on your next login.", "success");
            }
            else
            {
                ShowNotice("Error", "Current password is incorrect. Please try again.", "error");
            }
        }

        protected void btnCancelProfile_Click(object sender, EventArgs e)
        {
            LoadProfileFromDatabase();
            ShowNotice("Cancelled", "Profile changes were cancelled. Fields reverted to database values.", "info");
        }

        protected void btnCancelPassword_Click(object sender, EventArgs e)
        {
            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            ShowNotice("Cancelled", "Password change was cancelled. No modifications were made.", "info");
        }

        protected void btnSavePreferences_Click(object sender, EventArgs e)
        {
            // Preferences are stored in session for now (no DB table for preferences yet)
            Session["PlacementAlerts"] = chkPlacementAlerts.Checked;
            Session["WeeklyDigest"] = chkWeeklyDigest.Checked;
            Session["InterviewReminders"] = chkInterviewReminders.Checked;
            ShowNotice("Preferences Saved!", "Recruitment drive alerts and weekly diagnostic summaries have been updated.", "success");
        }

        protected void btnCancelPreferences_Click(object sender, EventArgs e)
        {
            chkPlacementAlerts.Checked = (bool)(Session["PlacementAlerts"] ?? true);
            chkWeeklyDigest.Checked = (bool)(Session["WeeklyDigest"] ?? true);
            chkInterviewReminders.Checked = (bool)(Session["InterviewReminders"] ?? true);
            ShowNotice("Cancelled", "Notification preference changes were cancelled.", "info");
        }

        private void ShowNotice(string title, string message, string type)
        {
            pnlSettingsNotice.Visible = true;
            string cssClass = type == "success" ? "alert-success" : (type == "error" ? "alert-error" : "alert-info");
            pnlSettingsNotice.CssClass = "stu-alert " + cssClass;
            litSettingsNotice.Text = "<strong>" + Server.HtmlEncode(title) + "!</strong> " + Server.HtmlEncode(message);
        }
    }
}
