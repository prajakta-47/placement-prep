using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class AIResumeAnalysis : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var record = ResolveResume();
                if (!string.IsNullOrWhiteSpace(record.TargetRole) && ddlTargetRole.Items.FindByValue(record.TargetRole) != null)
                {
                    ddlTargetRole.SelectedValue = record.TargetRole;
                }
                BindAnalysis(record);
            }
        }

        private ParsedResumeRecord ResolveResume()
        {
            string lookup = Request.QueryString["id"] ?? Request.QueryString["file"];
            var record = !string.IsNullOrWhiteSpace(lookup)
                ? StudentProgressStore.GetResume(lookup)
                : (StudentProgressStore.GetResume(Session["LatestResumeId"] as string) ?? StudentProgressStore.GetLatestResume());

            if (record != null) return record;

            return new ParsedResumeRecord
            {
                ResumeId = "SAMPLE",
                FileName = !string.IsNullOrWhiteSpace(Request.QueryString["file"])
                    ? System.IO.Path.GetFileName(Request.QueryString["file"])
                    : "alex_smith_swe_2024.pdf",
                TargetRole = "Full Stack Software Engineer",
                AtsMatchScore = 78,
                AtsVerdict = "Good Match",
                MatchedSkills = new List<string> { "React.js", "TypeScript", "Node.js", "C#", "SQL Server" },
                MissingKeywords = new List<string> { "Docker", "System Design", "CI/CD" },
                Strengths = new List<string>
                {
                    "Strong action verbs and quantified impact in project bullets.",
                    "Clean single-column ATS-friendly hierarchy."
                },
                Improvements = new List<string>
                {
                    "Add missing target-role keywords such as Docker and CI/CD pipelines.",
                    "Quantify latency, throughput, or test coverage metrics."
                },
                ActionPlan = new List<string>
                {
                    "Rewrite vague project descriptions using the STAR/XYZ formula with concrete metrics.",
                    "Upload your own resume on Resume Analyzer or build one in Resume Builder for personalized Gemini feedback."
                }
            };
        }

        private void BindAnalysis(ParsedResumeRecord r)
        {
            lblDocName.Text = r.FileName;
            lblAtsScore.Text = r.AtsMatchScore + "%";
            lblAtsVerdict.Text = r.AtsVerdict ?? (r.AtsMatchScore >= 80 ? "Strong Match" : "Good Match");
            lblTargetRoleDisplay.Text = r.TargetRole ?? ddlTargetRole.SelectedValue;

            // SVG circle circumference = 2 * pi * 45 ~= 282.74
            double dashOffset = 282.74 * (1.0 - (Math.Max(0, Math.Min(100, r.AtsMatchScore)) / 100.0));
            ringFill.Style["stroke-dasharray"] = "282.74";
            ringFill.Style["stroke-dashoffset"] = dashOffset.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

            int totalSkills = (r.MatchedSkills?.Count ?? 0) + (r.MissingKeywords?.Count ?? 0);
            lblSkillCountBadge.Text = totalSkills + " Evaluated";

            rptMatchedSkills.DataSource = (r.MatchedSkills ?? new List<string>()).Select(s => new { Skill = s }).ToList();
            rptMatchedSkills.DataBind();

            rptMissingKeywords.DataSource = (r.MissingKeywords ?? new List<string>()).Select(s => new { Skill = s }).ToList();
            rptMissingKeywords.DataBind();

            rptStrengths.DataSource = (r.Strengths ?? new List<string>()).Select(s => new { Text = s }).ToList();
            rptStrengths.DataBind();

            rptImprovements.DataSource = (r.Improvements ?? new List<string>()).Select(s => new { Text = s }).ToList();
            rptImprovements.DataBind();

            rptActionPlan.DataSource = (r.ActionPlan ?? new List<string>()).Select((s, idx) => new { Index = idx + 1, Text = s }).ToList();
            rptActionPlan.DataBind();

            lnkSkillGap.NavigateUrl = string.Format("~/Student/SkillGapAnalysis.aspx?id={0}&file={1}",
                HttpUtility.UrlEncode(r.ResumeId),
                HttpUtility.UrlEncode(r.FileName));
        }

        protected void btnReanalyze_Click(object sender, EventArgs e)
        {
            var record = ResolveResume();
            string warning;
            var updated = ResumeAnalysisService.EvaluateTextForRole(record, ddlTargetRole.SelectedValue, out warning);
            BindAnalysis(updated);

            pnlNotice.Visible = true;
            if (string.IsNullOrWhiteSpace(warning))
            {
                pnlNotice.CssClass = "stu-alert success";
                litNotice.Text = string.Format(
                    "<strong>Gemini AI Re-Analysis Complete:</strong> Scanned <em>{0}</em> for <strong>{1}</strong>. Updated ATS Score: <strong>{2}%</strong>.",
                    HttpUtility.HtmlEncode(updated.FileName),
                    HttpUtility.HtmlEncode(updated.TargetRole),
                    updated.AtsMatchScore);
            }
            else
            {
                pnlNotice.CssClass = "stu-alert error";
                litNotice.Text = "<strong>Notice:</strong> " + HttpUtility.HtmlEncode(warning);
            }
        }
    }
}
