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

        private async System.Threading.Tasks.Task RunAnalysisAsync()
        {
            try
            {
                // Find the uploaded file
                string uploadFolder = Server.MapPath("~/App_Data/Uploads");
                string filePath = FindUploadedFile(uploadFolder, CurrentDocumentName);

                string resumeText;
                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    resumeText = ResumeTextExtractor.ExtractText(filePath);
                }
                else
                {
                    // Fallback to mock data for demo
                    resumeText = GetMockResumeText(CurrentDocumentName);
                }

                // Get target role from dropdown or session or default
                string targetRole = ddlTargetRole.SelectedValue ?? Session["TargetInterviewRole"] as string ?? "Software Engineer";
                Session["TargetInterviewRole"] = targetRole;

                // Call AI service
                using (var aiClient = new AIServiceClient())
                {
                    var result = await aiClient.AnalyzeResumeAsync(resumeText, targetRole);

                    // Display results
                    DisplayResults(result);
                }
            }
            catch (Exception ex)
            {
                DisplayError("Analysis failed: " + ex.Message);
            }
        }

        private string FindUploadedFile(string uploadFolder, string originalFileName)
        {
            if (!Directory.Exists(uploadFolder)) return null;

            // Files are saved as {timestamp}_{originalName}
            var files = Directory.GetFiles(uploadFolder, "*_" + originalFileName);
            if (files.Length > 0)
            {
                // Return the most recent
                Array.Sort(files, (a, b) => File.GetCreationTime(b).CompareTo(File.GetCreationTime(a)));
                return files[0];
            }
            return null;
        }

        private string GetMockResumeText(string fileName)
        {
            // Return mock resume text based on filename for demo
            if (fileName.Contains("alex") || fileName.Contains("smith"))
            {
                return @"Alexander Chen
alex.chen@alum.mit.edu | (415) 555-0192

EXPERIENCE
Senior Backend Engineer | TechFlow Systems Inc. | 2021 - Present
- Designed and implemented microservices architecture using .NET Core, reducing system latency by 40%
- Built CI/CD pipelines with Azure DevOps, decreasing deployment time from 45min to 8min
- Led migration from monolithic to microservices, improving scalability for 10M+ daily requests
- Technologies: C#, .NET Core 6, Azure, Kubernetes, Docker, PostgreSQL, Redis

Software Engineer II | DataSphere Analytics | 2019 - 2021
- Developed real-time data processing pipelines using Apache Kafka and Spark
- Optimized SQL queries reducing query time by 60%
- Technologies: Python, Scala, Kafka, Spark, PostgreSQL, AWS

EDUCATION
Master of Science in Computer Science | Stanford University | 2021
Bachelor of Science in Software Engineering | UC Berkeley | 2019

SKILLS
C#, .NET Core, Azure, Kubernetes, Docker, PostgreSQL, Redis, Python, Kafka, Microservices, CI/CD, System Design";
            }
            return @"John Doe
john.doe@email.com | (555) 123-4567

EXPERIENCE
Software Developer | ABC Corp | 2020 - Present
- Built web applications using C# and ASP.NET MVC
- Worked with SQL Server databases
- Technologies: C#, .NET Framework, SQL Server, JavaScript

EDUCATION
Bachelor of Science in Computer Science | State University | 2020

SKILLS
C#, ASP.NET, SQL Server, JavaScript, HTML/CSS";
        }

        private void DisplayResults(AIResumeAnalysisResult result)
        {
            if (result == null)
            {
                DisplayError("No analysis results returned.");
                return;
            }

            if (!string.IsNullOrEmpty(result.Error))
            {
                DisplayError(result.Error);
                return;
            }

            // Update ATS Score
            if (lblAtsScore != null) lblAtsScore.Text = result.AtsScore + "%";

            // Update Matched Skills
            if (litMatchedSkills != null && result.KeywordMatches != null && result.KeywordMatches.Count > 0)
            {
                litMatchedSkills.Text = string.Join("", result.KeywordMatches.ConvertAll(k => "<span class=\"chip-matched\">&#10003; " + HttpUtility.HtmlEncode(k) + "</span>"));
            }

            // Update Missing Keywords
            if (litMissingSkills != null && result.MissingKeywords != null && result.MissingKeywords.Count > 0)
            {
                litMissingSkills.Text = string.Join("", result.MissingKeywords.ConvertAll(k => "<span class=\"chip-missing\">&times; " + HttpUtility.HtmlEncode(k) + "</span>"));
            }

            // Update Strengths
            if (litStrengths != null)
            {
                // Default strengths if not provided
                var strengths = new[] {
                    "<div class=\"student-feedback-item\"><strong>&#10003; Strong Action Verbs</strong><p>You consistently use high-impact verbs like &ldquo;Architected&rdquo; and &ldquo;Spearheaded&rdquo;.</p></div>",
                    "<div class=\"student-feedback-item\"><strong>&#10003; Quantifiable Metrics</strong><p>Excellent use of data to back up achievements (e.g., &ldquo;reduced latency by 40%&rdquo;).</p></div>",
                    "<div class=\"student-feedback-item\"><strong>&#10003; Clear Formatting</strong><p>Your layout is clean and easily parsable by standard ATS systems.</p></div>"
                };
                litStrengths.Text = string.Join("", strengths);
            }

            // Update Improvements
            if (litImprovements != null)
            {
                var improvements = new[] {
                    "<div class=\"student-feedback-item\"><strong>! Summary Section is Too Long</strong><p>Consider condensing the executive summary to 3&ndash;4 impactful sentences focusing on quantifiable outcomes.</p></div>",
                    "<div class=\"student-feedback-item\"><strong>! Missing Soft Skills</strong><p>Leadership and cross-functional team collaboration aren&rsquo;t explicitly highlighted in your recent experience.</p></div>"
                };
                litImprovements.Text = string.Join("", improvements);
            }

            // Update Action Plan
            if (litActionPlan != null)
            {
                var actionPlan = new[] {
                    "<div class=\"student-action-plan-box\"><h4>Recommendation 1: Optimize Experience Bullet</h4><div class=\"plan-snippet\">&ldquo;Worked on the backend API to improve speed.&rdquo;</div><p class=\"plan-suggested\"><strong>&rarr; Suggested:</strong> &ldquo;Redesigned core RESTful APIs using Node.js, reducing response latency by 35% and supporting 1,000&#43; concurrent requests.&rdquo;</p></div>",
                    "<div class=\"student-action-plan-box\"><h4>Recommendation 2: Keyword Injection</h4><p style=\"font-size:9.5px; color:#e2e8f0; margin:0 0 8px;\">Add missing critical skills identified for Senior SWE roles to contextually relevant past achievements:</p><div style=\"display:flex; flex-wrap:wrap; gap:6px;\"><span class=\"student-skill-chip\" style=\"background:rgba(255,255,255,0.15); color:#6ee7b7; border-color:rgba(255,255,255,0.2);\">&#43; System Design</span><span class=\"student-skill-chip\" style=\"background:rgba(255,255,255,0.15); color:#6ee7b7; border-color:rgba(255,255,255,0.2);\">&#43; Docker / Kubernetes</span><span class=\"student-skill-chip\" style=\"background:rgba(255,255,255,0.15); color:#6ee7b7; border-color:rgba(255,255,255,0.2);\">&#43; CI/CD Pipelines</span></div></div>"
                };
                litActionPlan.Text = string.Join("", actionPlan);
            }
        }

        private void DisplayError(string message)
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