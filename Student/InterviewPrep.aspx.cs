using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class InterviewPrep : System.Web.UI.Page
    {
        protected string SelectedRoleEncoded
        {
            get { return HttpUtility.UrlEncode(ddlTargetRole.SelectedValue); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string savedRole = Session["TargetInterviewRole"] as string;
                if (!string.IsNullOrWhiteSpace(savedRole) && ddlTargetRole.Items.FindByValue(savedRole) != null)
                {
                    ddlTargetRole.SelectedValue = savedRole;
                }
                else
                {
                    Session["TargetInterviewRole"] = ddlTargetRole.SelectedValue;
                }

                BindInterviewMetrics();
            }
        }

        protected void ddlTargetRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["TargetInterviewRole"] = ddlTargetRole.SelectedValue;
            BindInterviewMetrics();
        }

        private void BindInterviewMetrics()
        {
            var completed = StudentProgressStore.GetCompletedInterviews();
            int totalSessions = 4 + completed.Count;
            int avgScore = completed.Count > 0
                ? (int)Math.Round(completed.Average(c => c.OverallScore))
                : 82;
            int readiness = completed.Count > 0 ? avgScore : 78;

            lblReadinessScore.Text = readiness + "%";
            lblCompletedCount.Text = totalSessions + " Sessions";
            lblAvgScore.Text = "(Avg: " + avgScore + "%)";

            var latest = completed.FirstOrDefault();
            if (latest != null)
            {
                lnkLatestReport.NavigateUrl = "~/Student/InterviewFeedback.aspx?sessionId=" + HttpUtility.UrlEncode(latest.SessionId);
            }
            else
            {
                lnkLatestReport.NavigateUrl = "~/Student/InterviewFeedback.aspx";
            }

            var recentItems = completed.Select(c => new
            {
                Title = c.ModeDisplayName + " (" + c.TargetRole + ")",
                Meta = (c.EndedAt ?? c.StartedAt).ToLocalTime().ToString("MMM dd, hh:mm tt") + " • " + Math.Max(1, c.DurationSeconds / 60) + " Mins",
                Score = c.OverallScore,
                ReportUrl = ResolveUrl("~/Student/InterviewFeedback.aspx?sessionId=" + HttpUtility.UrlEncode(c.SessionId))
            }).ToList();

            if (recentItems.Count == 0)
            {
                recentItems.Add(new
                {
                    Title = "Technical Core Simulation #4",
                    Meta = "Yesterday at 4:30 PM • 45 Mins",
                    Score = 84,
                    ReportUrl = ResolveUrl("~/Student/InterviewFeedback.aspx")
                });
                recentItems.Add(new
                {
                    Title = "Behavioral & Fit Interview #2",
                    Meta = "3 days ago • 30 Mins",
                    Score = 88,
                    ReportUrl = ResolveUrl("~/Student/InterviewFeedback.aspx")
                });
            }

            rptRecentSessions.DataSource = recentItems.Take(5).ToList();
            rptRecentSessions.DataBind();

            lblAiStatusBadge.Text = GeminiService.IsConfigured()
                ? GeminiService.GetActiveProviderSummary() + " • Live"
                : "AI Provider Pending • Configure in Web.config";
        }
    }
}
