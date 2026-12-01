using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using Newtonsoft.Json.Linq;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ResumeBuilder : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlApiNotice.Visible = !GeminiService.IsConfigured();
                LoadInitialDraft();
            }
        }

        private void LoadInitialDraft()
        {
            var latest = StudentProgressStore.GetLatestResume();
            if (latest != null)
            {
                txtFullName.Text = latest.CandidateName;
                txtEmail.Text = latest.Email;
                txtPhone.Text = latest.Phone;
                txtLocation.Text = latest.Location;
                txtLinkedIn.Text = latest.LinkedIn;
                txtSummary.Text = latest.Summary;
                txtSkills.Text = latest.Skills != null ? string.Join(", ", latest.Skills) : "";

                if (!string.IsNullOrWhiteSpace(latest.TargetRole) && ddlTargetRole.Items.FindByValue(latest.TargetRole) != null)
                {
                    ddlTargetRole.SelectedValue = latest.TargetRole;
                }

                if (latest.Education != null && latest.Education.Count > 0)
                {
                    txtDegree.Text = latest.Education[0].Degree;
                    txtInstitution.Text = latest.Education[0].Institution;
                    txtGradYear.Text = latest.Education[0].Period;
                    txtCgpa.Text = latest.Education[0].ScoreOrCgpa;
                }

                if (latest.Experience != null && latest.Experience.Count > 0)
                {
                    txtExpRole.Text = latest.Experience[0].Role;
                    txtExpCompany.Text = latest.Experience[0].Company;
                    txtExpPeriod.Text = latest.Experience[0].Period;
                    txtExpBullets.Text = string.Join("\n", latest.Experience[0].Bullets ?? new List<string>());
                }
            }
            else
            {
                txtFullName.Text = Session["StudentFullName"] as string ?? "Aarav Sharma";
                txtEmail.Text = Session["StudentEmail"] as string ?? "aarav.sharma@campus.edu";
                txtPhone.Text = "+91 98765 43210";
                txtLocation.Text = "Bengaluru, India";
                txtLinkedIn.Text = "linkedin.com/in/aaravsharma";
                txtGitHub.Text = "github.com/aaravsharma";
                txtSummary.Text = "Final-year Computer Science student passionate about building scalable web applications in C#, ASP.NET, and React with strong foundations in Data Structures and SQL.";
                txtDegree.Text = "B.Tech in Computer Science & Engineering";
                txtInstitution.Text = "Institute of Engineering & Technology";
                txtGradYear.Text = "2022 - 2026";
                txtCgpa.Text = "8.85 / 10.0";
                txtExpRole.Text = "Software Engineering Intern";
                txtExpCompany.Text = "TechNova Solutions";
                txtExpPeriod.Text = "May 2025 - Jul 2025";
                txtExpBullets.Text = "Developed RESTful backend APIs in C# and SQL Server serving 5,000+ daily active users.\nOptimized database queries with composite indexes, reducing response time by 35%.";
                txtProjectTitle.Text = "Placement Prep AI Platform";
                txtProjectTech.Text = "ASP.NET WebForms, C#, SQL Server, Gemini AI";
                txtProjectBullets.Text = "Built an end-to-end campus placement portal with automated aptitude testing and AI mock interviews.";
                txtSkills.Text = "C#, ASP.NET, SQL Server, JavaScript, React.js, Data Structures, Git, Docker";
                txtCertifications.Text = "Microsoft Certified: Azure Fundamentals • AWS Cloud Practitioner";
            }
        }

        [WebMethod(EnableSession = true)]
        public static object GenerateAiEnhancement(string actionType, string targetRole, string currentText, string skillsCsv)
        {
            string role = string.IsNullOrWhiteSpace(targetRole) ? "Full Stack Software Engineer" : targetRole.Trim();
            string systemPrompt = "You are an expert ATS Resume Writer and Career Coach. Return STRICT JSON only.";
            string userPrompt;

            if (string.Equals(actionType, "summary", StringComparison.OrdinalIgnoreCase))
            {
                userPrompt = string.Format(
                    "Write a crisp, ATS-optimized 3-sentence professional resume summary for a candidate targeting '{0}'.\n" +
                    "Candidate Skills: {1}\nCurrent Draft: {2}\n" +
                    "Return JSON: {{ \"resultText\": \"...\" }}",
                    role, skillsCsv ?? "", currentText ?? "");
            }
            else if (string.Equals(actionType, "bullets", StringComparison.OrdinalIgnoreCase))
            {
                userPrompt = string.Format(
                    "Rewrite the following experience/project bullets using strong action verbs and STAR/XYZ impact metrics for '{0}'. Keep 2-4 concise bullet lines separated by newline (no markdown bullets).\n" +
                    "Input:\n{1}\n" +
                    "Return JSON: {{ \"resultText\": \"line 1\\nline 2\" }}",
                    role, currentText ?? "Built a web application with backend APIs and database.");
            }
            else
            {
                userPrompt = string.Format(
                    "Suggest 8-12 high-impact ATS technical skills (comma-separated) for a '{0}' resume, combining the candidate's current skills with critical missing keywords.\n" +
                    "Current Skills: {1}\n" +
                    "Return JSON: {{ \"resultText\": \"Skill1, Skill2, ...\" }}",
                    role, skillsCsv ?? "");
            }

            var res = GeminiService.GenerateText(systemPrompt, userPrompt, temperature: 0.4, maxTokens: 700, expectJson: true);
            if (!res.Success)
            {
                return new { success = false, isKeyMissing = res.IsKeyMissing, errorMessage = res.ErrorMessage };
            }

            string text = res.Content;
            try
            {
                var obj = JObject.Parse(res.Content);
                text = obj["resultText"]?.ToString() ?? res.Content;
            }
            catch
            {
                // Fallback to raw content
            }

            return new { success = true, resultText = text.Trim() };
        }

        protected void btnSaveAndAnalyze_Click(object sender, EventArgs e)
        {
            var skills = (txtSkills.Text ?? string.Empty)
                .Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var expBullets = (txtExpBullets.Text ?? string.Empty)
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(b => b.Trim().TrimStart('-', '*', '•').Trim())
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .ToList();

            var projBullets = (txtProjectBullets.Text ?? string.Empty)
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(b => b.Trim().TrimStart('-', '*', '•').Trim())
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .ToList();

            var experienceList = new List<ResumeExperienceItem>();
            if (!string.IsNullOrWhiteSpace(txtExpRole.Text))
            {
                experienceList.Add(new ResumeExperienceItem
                {
                    Role = txtExpRole.Text.Trim(),
                    Company = txtExpCompany.Text.Trim(),
                    Period = txtExpPeriod.Text.Trim(),
                    Bullets = expBullets
                });
            }
            if (!string.IsNullOrWhiteSpace(txtProjectTitle.Text))
            {
                experienceList.Add(new ResumeExperienceItem
                {
                    Role = "Project: " + txtProjectTitle.Text.Trim(),
                    Company = txtProjectTech.Text.Trim(),
                    Period = "Academic / Personal",
                    Bullets = projBullets
                });
            }

            var record = new ParsedResumeRecord
            {
                ResumeId = "BLD-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                FileName = (txtFullName.Text.Trim().Replace(" ", "_") + "_Resume.pdf"),
                UploadedAt = DateTime.UtcNow,
                TargetRole = ddlTargetRole.SelectedValue,
                CandidateName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Location = txtLocation.Text.Trim(),
                LinkedIn = txtLinkedIn.Text.Trim(),
                ExperienceYearsLabel = "Resume Builder Draft",
                Summary = txtSummary.Text.Trim(),
                ParsabilityScore = 96,
                AtsMatchScore = 80,
                Education = new List<ResumeEducationItem>
                {
                    new ResumeEducationItem
                    {
                        Degree = txtDegree.Text.Trim(),
                        Institution = txtInstitution.Text.Trim(),
                        Period = txtGradYear.Text.Trim(),
                        ScoreOrCgpa = txtCgpa.Text.Trim()
                    }
                },
                Experience = experienceList,
                Skills = skills,
                MatchedSkills = skills.Take(6).ToList(),
                MissingKeywords = new List<string>(),
                Strengths = new List<string> { "Structured ATS-compliant single-column layout." },
                Improvements = new List<string> { "Run Gemini AI Re-Analyze to score against your target role." },
                ActionPlan = new List<string> { "Tailor project impact bullets with measurable outcomes." }
            };

            string warning;
            record = ResumeAnalysisService.EvaluateTextForRole(record, ddlTargetRole.SelectedValue, out warning);
            Session["LatestResumeId"] = record.ResumeId;
            Response.Redirect("~/Student/AIResumeAnalysis.aspx?id=" + HttpUtility.UrlEncode(record.ResumeId), true);
        }
    }
}
