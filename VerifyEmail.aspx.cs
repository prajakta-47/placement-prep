using System;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class VerifyEmail : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) litStatus.Text = "Select Verify email address to confirm this address.";
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                bool allowed = RateLimiter.CheckLimit("email-verify:" + Request.UserHostAddress, 20, TimeSpan.FromMinutes(10)).Allowed;
                bool verified = allowed && PasswordResetService.VerifyEmailToken(hfToken.Value);
                litStatus.Text = verified ? "Email verified. You can now sign in." : "This verification link is invalid, expired, or already used.";
                btnVerify.Visible = !verified;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Email verification failed: {0}", ex.Message);
                litStatus.Text = "Email verification could not be completed. Please try again later.";
            }
        }
    }
}
