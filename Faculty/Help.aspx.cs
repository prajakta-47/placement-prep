using System;
using System.Web.UI;
using PlacementPrep.Helpers;
using PlacementPrep.Models;

namespace PlacementPrep.Faculty
{
    public partial class Help : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRunDiagnostics_Click(object sender, EventArgs e)
        {
            string geminiStatus = GeminiService.IsConfigured()
                ? GeminiService.GetActiveProviderSummary()
                : "Not configured (check Web.config)";

            litDiagnosticsResult.Text = string.Format(
                "<div style='margin-top:8px; padding:10px; border-radius:6px; background:#f8fafc; border:1px solid #cbd5e1; color:#0f172a; line-height:1.6;'>" +
                "<strong>Diagnostics Report ({0:HH:mm:ss}):</strong><br/>" +
                "&bull; Google Gemini AI: <strong>{1}</strong><br/>" +
                "&bull; Judge0 CE Sandbox: <strong>{2}</strong><br/>" +
                "&bull; Faculty Cohort Store: <strong>{3} students loaded</strong>" +
                "</div>",
                DateTime.Now,
                System.Web.HttpUtility.HtmlEncode(geminiStatus),
                System.Web.HttpUtility.HtmlEncode(Judge0Service.GetBaseUrl()),
                FacultyDataStore.Students.Count);
        }
    }
}
