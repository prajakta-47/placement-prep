using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class InterviewFeedback : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sessionId = Request.QueryString["sessionId"];
                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    sessionId = Session["LatestInterviewId"] as string;
                }

                var session = !string.IsNullOrWhiteSpace(sessionId)
                    ? StudentProgressStore.GetInterview(sessionId)
                    : StudentProgressStore.GetLatestCompletedInterview();

                if (session != null && session.IsEnded)
                {
                    BindRealSession(session);
                }
                else
                {
                    BindDefaultSample();
                }
            }
        }

        private void BindRealSession(InterviewSessionRecord s)
        {
            lblBreadcrumbTitle.Text = s.ModeDisplayName;
            lblSessionTitle.Text = s.ModeDisplayName + " Evaluation";
            lblExecutiveSummary.Text = s.ExecutiveSummary ?? "Evaluation completed by Google Gemini AI.";
            lblRole.Text = s.TargetRole;
            lblInterviewer.Text = s.InterviewerName + " (Gemini AI)";
            lblDuration.Text = Math.Max(1, s.DurationSeconds / 60) + "m " + (s.DurationSeconds % 60) + "s";
            lblDate.Text = (s.EndedAt ?? s.StartedAt).ToLocalTime().ToString("MMM dd, yyyy hh:mm tt");

            lblOverallScore.Text = s.OverallScore + "%";
            lblVerdict.Text = (s.Verdict ?? "EVALUATED").ToUpperInvariant();

            lblStarScore.Text = s.StarScore + "%";
            lblTechScore.Text = s.TechnicalDepthScore + "%";
            lblListeningScore.Text = s.ActiveListeningScore + "%";
            lblClarityScore.Text = s.ClarityScore + "%";

            barStar.Style["width"] = s.StarScore + "%";
            barTech.Style["width"] = s.TechnicalDepthScore + "%";
            barListening.Style["width"] = s.ActiveListeningScore + "%";
            barClarity.Style["width"] = s.ClarityScore + "%";

            lblWpm.Text = (s.PaceWpm > 0 ? s.PaceWpm : 132) + " wpm";
            lblConceptsCount.Text = s.ConceptsMatched + " / " + s.ConceptsTotal;
            lblTurnCount.Text = s.Turns.Count(t => t.Speaker == "Candidate") + " Answers";

            rptTranscript.DataSource = s.Turns;
            rptTranscript.DataBind();

            rptStrengths.DataSource = s.Strengths.Select(x => new { Text = x }).ToList();
            rptStrengths.DataBind();

            rptImprovements.DataSource = s.Improvements.Select(x => new { Text = x }).ToList();
            rptImprovements.DataBind();

            lblDrillTitle.Text = s.DrillRecommendation ?? "Practice targeted coding & system trade-offs";
        }

        private void BindDefaultSample()
        {
            lblBreadcrumbTitle.Text = "Technical Core Mock #4 Evaluation";
            lblSessionTitle.Text = "Technical Core Simulation: Sample Report";
            lblExecutiveSummary.Text = "Sample evaluation report shown because no live Gemini interview has been completed in this session yet. Launch a Live Interview and click End Interview to see your real evaluation.";
            lblRole.Text = "Full Stack Software Engineer";
            lblInterviewer.Text = "Dr. Sarah Chen (AI)";
            lblDuration.Text = "18m 45s";
            lblDate.Text = DateTime.Now.ToString("MMM dd, yyyy");
            lblOverallScore.Text = "84%";
            lblVerdict.Text = "STRONG HIRE";

            lblStarScore.Text = "88%";
            lblTechScore.Text = "86%";
            lblListeningScore.Text = "92%";
            lblClarityScore.Text = "78%";
            barStar.Style["width"] = "88%";
            barTech.Style["width"] = "86%";
            barListening.Style["width"] = "92%";
            barClarity.Style["width"] = "78%";

            lblWpm.Text = "138 wpm";
            lblConceptsCount.Text = "8 / 10";
            lblTurnCount.Text = "2 Answers";

            rptTranscript.DataSource = new List<InterviewTurnRecord>
            {
                new InterviewTurnRecord { Speaker = "Interviewer", Timestamp = "00:15", Text = "How would you detect a cycle in a singly linked list using O(1) auxiliary space?" },
                new InterviewTurnRecord { Speaker = "Candidate", Timestamp = "01:10", Text = "Use Floyd's Cycle Detection with slow (+1) and fast (+2) pointers; they meet inside the cycle in O(N) time and O(1) space." }
            };
            rptTranscript.DataBind();

            rptStrengths.DataSource = new[]
            {
                new { Text = "Accurate derivation of O(N) time and O(1) space complexity." },
                new { Text = "Structured explanation of pointer mechanics." }
            };
            rptStrengths.DataBind();

            rptImprovements.DataSource = new[]
            {
                new { Text = "Elaborate on distributed cache invalidation & Redis Redlock." },
                new { Text = "Pause briefly to outline edge cases before diving into code." }
            };
            rptImprovements.DataBind();

            lblDrillTitle.Text = "Distributed Locking & Sliding Window Problems";
        }
    }
}
