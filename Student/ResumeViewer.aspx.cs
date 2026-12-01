using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class ResumeViewer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var record = ResolveCurrentResume();
                BindResume(record);
            }
        }

        private ParsedResumeRecord ResolveCurrentResume()
        {
            string idParam = Request.QueryString["id"];
            string fileParam = Request.QueryString["file"];
            string lookup = !string.IsNullOrWhiteSpace(idParam) ? idParam : fileParam;

            var record = !string.IsNullOrWhiteSpace(lookup)
                ? StudentProgressStore.GetResume(lookup)
                : (StudentProgressStore.GetResume(Session["LatestResumeId"] as string) ?? StudentProgressStore.GetLatestResume());

            if (record != null) return record;

            return new ParsedResumeRecord
            {
                ResumeId = "SAMPLE",
                FileName = !string.IsNullOrWhiteSpace(fileParam) ? System.IO.Path.GetFileName(fileParam) : "jdoe_resume_v4_final.pdf",
                CandidateName = "Alexander Chen",
                Email = "alex.chen@alum.mit.edu",
                Phone = "(415) 555-0192",
                Location = "San Francisco, CA",
                LinkedIn = "linkedin.com/in/alexanderchen",
                ExperienceYearsLabel = "Verified Candidate",
                Summary = "Results-driven Software Engineer experienced in distributed systems, microservices, and full-stack web development.",
                ParsabilityScore = 94,
                AtsMatchScore = 82,
                Education = new List<ResumeEducationItem>
                {
                    new ResumeEducationItem { Degree = "Master of Science in Computer Science", Institution = "Stanford University", Period = "2019 - 2021" },
                    new ResumeEducationItem { Degree = "Bachelor of Science in Software Engineering", Institution = "UC Berkeley", Period = "2015 - 2019" }
                },
                Experience = new List<ResumeExperienceItem>
                {
                    new ResumeExperienceItem
                    {
                        Role = "Senior Backend Engineer",
                        Company = "TechFlow Systems Inc.",
                        Period = "2021 - Present",
                        Bullets = new List<string>
                        {
                            "Architected scalable microservices using C#, Go, and gRPC serving high-throughput APIs.",
                            "Reduced API latency by 40% through multi-tier Redis caching and query tuning."
                        }
                    }
                },
                Skills = new List<string> { "Python", "Kubernetes", "React.js", "TypeScript", "PostgreSQL", "AWS", "Docker", "C#" }
            };
        }

        private void BindResume(ParsedResumeRecord r)
        {
            lblFileName.Text = r.FileName;
            lblCandidateName.Text = r.CandidateName;
            lblContactLine.Text = string.Join(" • ", new[] { r.Location, r.Phone, r.Email, r.LinkedIn }.Where(x => !string.IsNullOrWhiteSpace(x)));
            lblCandidateBadge.Text = "&#10003; " + HttpUtility.HtmlEncode(string.IsNullOrWhiteSpace(r.ExperienceYearsLabel) ? "Parsed Candidate" : r.ExperienceYearsLabel);
            lblSummary.Text = string.IsNullOrWhiteSpace(r.Summary) ? "No summary extracted." : r.Summary;

            rptSheetExperience.DataSource = r.Experience;
            rptSheetExperience.DataBind();

            rptSheetEducation.DataSource = r.Education;
            rptSheetEducation.DataBind();

            lblSheetSkills.Text = r.Skills != null && r.Skills.Count > 0 ? string.Join(", ", r.Skills) : "None extracted";

            lblEduCount.Text = (r.Education?.Count ?? 0) + " Verified";
            rptExtractedEducation.DataSource = r.Education;
            rptExtractedEducation.DataBind();

            lblExpCount.Text = (r.Experience?.Count ?? 0) + " Roles Found";
            rptExtractedExperience.DataSource = r.Experience.Select(e => new
            {
                e.Role,
                e.Company,
                e.Period,
                SummaryLine = e.Bullets != null && e.Bullets.Count > 0 ? e.Bullets[0] : "Details extracted"
            }).ToList();
            rptExtractedExperience.DataBind();

            lblSkillsCount.Text = (r.Skills?.Count ?? 0) + " Identified";
            rptSkills.DataSource = (r.Skills ?? new List<string>()).Select(s => new { Skill = s }).ToList();
            rptSkills.DataBind();

            lblParsabilityScore.Text = r.ParsabilityScore + " / 100";
            barParsability.Style["width"] = Math.Max(10, Math.Min(100, r.ParsabilityScore)) + "%";

            string query = "?id=" + HttpUtility.UrlEncode(r.ResumeId) + "&file=" + HttpUtility.UrlEncode(r.FileName);
            lnkGapAnalysis.NavigateUrl = "~/Student/SkillGapAnalysis.aspx" + query;
            lnkFinalReport.NavigateUrl = "~/Student/AIResumeAnalysis.aspx" + query;
        }

        protected void btnExportJson_Click(object sender, EventArgs e)
        {
            var r = ResolveCurrentResume();
            string exportFileName = System.IO.Path.GetFileNameWithoutExtension(r.FileName ?? "resume") + "_extracted.json";
            string jsonContent = JsonConvert.SerializeObject(new
            {
                resumeId = r.ResumeId,
                documentName = r.FileName,
                parsedTimestamp = r.UploadedAt == default(DateTime) ? DateTime.UtcNow.ToString("o") : r.UploadedAt.ToString("o"),
                candidate = new
                {
                    name = r.CandidateName,
                    email = r.Email,
                    phone = r.Phone,
                    location = r.Location,
                    parsabilityScore = r.ParsabilityScore,
                    atsMatchScore = r.AtsMatchScore
                },
                summary = r.Summary,
                education = r.Education,
                experience = r.Experience,
                skills = r.Skills
            }, Formatting.Indented);

            Response.Clear();
            Response.ContentType = "application/json";
            Response.AddHeader("Content-Disposition", string.Format("attachment; filename=\"{0}\"", exportFileName));
            Response.ContentEncoding = Encoding.UTF8;
            Response.Write(jsonContent);
            Response.End();
        }
    }
}
