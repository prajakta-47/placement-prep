using System;
using System.IO;
using System.Web;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class AIResumeAnalysis : System.Web.UI.Page
    {
        private string _currentDocumentName = "alex_smith_swe_2024.pdf";
        public string CurrentDocumentName
        {
            get { return _currentDocumentName; }
            set { _currentDocumentName = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string fileParam = Request.QueryString["file"];
                if (!string.IsNullOrWhiteSpace(fileParam))
                {
                    CurrentDocumentName = System.IO.Path.GetFileName(fileParam);
                }

                lblDocName.Text = CurrentDocumentName;
                lnkSkillGap.NavigateUrl = string.Format("~/Student/SkillGapAnalysis.aspx?file={0}", HttpUtility.UrlEncode(CurrentDocumentName));

                // Show AI mode status
                using (var aiClient = new AIServiceClient())
                {
                    lblAIMode.Text = aiClient.AIMode;
                    lblAIMode.CssClass = aiClient.AIMode.Contains("Live") ? "ai-mode-badge live" : "ai-mode-badge mock";
                }

                // Auto-run analysis on page load
                RegisterAsyncTask(new PageAsyncTask(RunAnalysisAsync));
            }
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
            // Show error in the notice panel
            pnlNotice.Visible = true;
            pnlNotice.CssClass = "stu-alert error";
            litNotice.Text = "<strong>Error:</strong> " + HttpUtility.HtmlEncode(message);
        }

        protected void btnReanalyze_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(RunAnalysisAsync));
        }
    }
}