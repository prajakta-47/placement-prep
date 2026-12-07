using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ForgotPassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (string.Equals(Request.QueryString["mode"], "reset", StringComparison.OrdinalIgnoreCase)) ShowResetStep(string.Empty);
                else ShowRequestStep();
            }
        }

        protected void btnSendResetLink_Click(object sender, EventArgs e)
        {
            Page.Validate("RequestGroup");
            if (!Page.IsValid) return;
            string email = txtEmail.Text.Trim();
            using (var sha = SHA256.Create())
            {
                string digest = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(email.ToLowerInvariant()))).Replace("-", "");
                if (!RateLimiter.CheckLimit("pwreset:" + digest + ":" + Request.UserHostAddress, 3, TimeSpan.FromMinutes(15)).Allowed)
                {
                    ShowAlert("If the account is eligible, instructions will be sent. Please wait before trying again.", "alert-info");
                    return;
                }
            }
            try { PasswordResetService.RequestPasswordReset(email, Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/")); }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("Password reset delivery failed: {0}", ex.Message); }

            pnlRequestStep.Visible = false;
            pnlTokenNotice.Visible = true;
            litGenericNotice.Text = "If the address is registered, a reset link will be sent when mail delivery is configured.";
            litBackendNote.Text = PasswordResetService.IsEmailConfigured
                ? "Any delivered reset link expires after 30 minutes and can be used once."
                : "Mail delivery is not configured. No reset token was issued.";
        }

        protected void btnSwitchToToken_Click(object sender, EventArgs e) { ShowResetStep(string.Empty); }
        protected void btnBackToRequest_Click(object sender, EventArgs e) { ShowRequestStep(); }

        protected void btnSubmitNewPassword_Click(object sender, EventArgs e)
        {
            Page.Validate("ResetGroup");
            if (!Page.IsValid) return;
            string token = txtToken.Text.Trim();
            string password = txtNewPassword.Text;
            if (!string.Equals(password, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                ShowAlert("New password and confirmation password do not match.", "alert-error");
                return;
            }
            string error;
            if (!PasswordResetService.ExecutePasswordReset(token, password, out error))
            {
                ShowAlert(string.IsNullOrEmpty(error) ? "This link is invalid, expired or already used." : error, "alert-error");
                return;
            }
            pnlRequestStep.Visible = false;
            pnlTokenNotice.Visible = false;
            pnlResetStep.Visible = false;
            pnlSuccessStep.Visible = true;
            pnlAlert.Visible = false;
        }

        private void ShowRequestStep()
        {
            pnlRequestStep.Visible = true;
            pnlTokenNotice.Visible = false;
            pnlResetStep.Visible = false;
            pnlSuccessStep.Visible = false;
            pnlAlert.Visible = false;
        }

        private void ShowResetStep(string token)
        {
            pnlRequestStep.Visible = false;
            pnlTokenNotice.Visible = false;
            pnlResetStep.Visible = true;
            pnlSuccessStep.Visible = false;
            pnlAlert.Visible = false;
            if (!string.IsNullOrWhiteSpace(token)) txtToken.Text = token.Trim();
        }

        private void ShowAlert(string message, string cssClass)
        {
            pnlAlert.Visible = true;
            pnlAlert.CssClass = "alert-banner " + cssClass;
            litAlert.Text = Server.HtmlEncode(message);
        }
    }
}
