using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    /// <summary>
    /// Skill Gap Analysis code-behind.
    /// Implements C# generic collections (Dictionary<TKey, TValue> and HashSet<T>)
    /// to perform mathematical set algebra (Intersection, Difference, Subset) between
    /// candidate skills and industry placement role requirements.
    /// Aligned with Enterprise Computing Through .NET Framework (CE545).
    /// </summary>
    public partial class SkillGapAnalysis : System.Web.UI.Page
    {
        // 1. Dictionary<string, HashSet<string>> storing required competency skillsets per target placement role.
        private static readonly Dictionary<string, HashSet<string>> RoleCompetencies =
            new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "Senior Frontend Developer",
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "React.js", "TypeScript", "Next.js", "CSS3 / Styling",
                        "State Management", "Web Performance", "REST APIs",
                        "GraphQL APIs", "Micro-Frontends", "System Architecture", "CI / CD"
                    }
                },
                {
                    "Senior Backend Engineer",
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "C#", "ASP.NET Core", "SQL Server", "Entity Framework",
                        "REST APIs", "Microservices Architecture", "Docker", "Redis Caching",
                        "System Architecture", "Unit Testing", "CI / CD"
                    }
                },
                {
                    "Full Stack Engineer",
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "C#", "ASP.NET Core", "JavaScript", "React.js",
                        "SQL Server", "REST APIs", "Git", "System Architecture",
                        "Docker", "State Management", "Web Performance"
                    }
                },
                {
                    "Data Engineer",
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "Python", "SQL Server", "Apache Spark", "Data Pipelines / ETL",
                        "Data Warehousing", "PowerBI", "Pandas", "Kafka",
                        "Docker", "System Architecture", "Cloud Analytics"
                    }
                }
            };

        // 2. Dictionary<string, SkillMetadata> mapping missing skills to remediation learning paths and difficulty.
        private class SkillMetadata
        {
            public string Priority { get; set; } // HARD, MEDIUM, EASY
            public string PriorityColor { get; set; } // #b91c1c, #b45309, #0369a1
            public string Description { get; set; }
            public string ActionText { get; set; }
            public string PrepTime { get; set; }
        }

        private static readonly Dictionary<string, SkillMetadata> SkillCurriculumMap =
            new Dictionary<string, SkillMetadata>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "Micro-Frontends",
                    new SkillMetadata
                    {
                        Priority = "HARD",
                        PriorityColor = "#b91c1c",
                        Description = "Requires experience in Module Federation, independent deployability, and monorepo orchestration.",
                        ActionText = "Micro-Frontends Masterclass",
                        PrepTime = "Est. 12 hours prep"
                    }
                },
                {
                    "System Architecture",
                    new SkillMetadata
                    {
                        Priority = "HARD",
                        PriorityColor = "#b91c1c",
                        Description = "Design large-scale distributed architectures, load balancing, consensus protocols, and CAP theorem trade-offs.",
                        ActionText = "System Design Primer",
                        PrepTime = "Est. 16 hours prep"
                    }
                },
                {
                    "Microservices Architecture",
                    new SkillMetadata
                    {
                        Priority = "HARD",
                        PriorityColor = "#b91c1c",
                        Description = "Event-driven architecture using RabbitMQ/Kafka, API gateway routing, and circuit breaker patterns.",
                        ActionText = "Enterprise Microservices with .NET",
                        PrepTime = "Est. 14 hours prep"
                    }
                },
                {
                    "Web Performance",
                    new SkillMetadata
                    {
                        Priority = "MEDIUM",
                        PriorityColor = "#b45309",
                        Description = "Core Web Vitals tuning (LCP, CLS, INP), memory leak profiling, and bundle optimization.",
                        ActionText = "Web Vitals Profiling Lab",
                        PrepTime = "35-min simulated lab"
                    }
                },
                {
                    "Redis Caching",
                    new SkillMetadata
                    {
                        Priority = "MEDIUM",
                        PriorityColor = "#b45309",
                        Description = "Distributed caching strategies, cache invalidation policies, session stores, and pub-sub messaging.",
                        ActionText = "Redis in .NET Deep Dive",
                        PrepTime = "45-min interactive lab"
                    }
                },
                {
                    "GraphQL APIs",
                    new SkillMetadata
                    {
                        Priority = "EASY",
                        PriorityColor = "#0369a1",
                        Description = "Schema definition, queries, mutations, subscriptions, and resolver performance optimization.",
                        ActionText = "GraphQL vs REST Architecture",
                        PrepTime = "Self-paced reading"
                    }
                },
                {
                    "Docker",
                    new SkillMetadata
                    {
                        Priority = "EASY",
                        PriorityColor = "#0369a1",
                        Description = "Multi-stage Dockerfiles, container networking, environment parity, and Docker Compose orchestration.",
                        ActionText = "Docker Containerization Essentials",
                        PrepTime = "1-hour hands-on lab"
                    }
                },
                {
                    "Apache Spark",
                    new SkillMetadata
                    {
                        Priority = "HARD",
                        PriorityColor = "#b91c1c",
                        Description = "Distributed Resilient Distributed Datasets (RDDs), Spark SQL, memory partitions, and cluster tuning.",
                        ActionText = "Distributed Data Processing with Spark",
                        PrepTime = "Est. 18 hours prep"
                    }
                },
                {
                    "Kafka",
                    new SkillMetadata
                    {
                        Priority = "MEDIUM",
                        PriorityColor = "#b45309",
                        Description = "High-throughput message streaming, topic partition replication, and consumer group offset management.",
                        ActionText = "Event Streaming with Apache Kafka",
                        PrepTime = "Est. 8 hours prep"
                    }
                }
            };

        /// <summary>
        /// Retrieves the candidate's current acquired skills as a HashSet<string> for fast O(1) set operations.
        /// </summary>
        private HashSet<string> GetStudentSkills()
        {
            string fileParam = Request.QueryString["id"] ?? Request.QueryString["file"];
            var resume = StudentProgressStore.GetResume(fileParam) ?? StudentProgressStore.GetLatestResume();
            if (resume != null && resume.Skills != null && resume.Skills.Count > 0)
            {
                return new HashSet<string>(resume.Skills, StringComparer.OrdinalIgnoreCase);
            }

            // Default skills for candidate profile (Aarav Sharma / Demo Candidate)
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "C#",
                "ASP.NET Core",
                "SQL Server",
                "JavaScript",
                "React.js",
                "REST APIs",
                "CSS3 / Styling",
                "Git",
                "CI / CD",
                "Unit Testing"
            };
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RunSkillGapAnalysis(ddlRoleSelector.SelectedValue);
            }
        }

        protected void ddlRoleSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedRole = ddlRoleSelector.SelectedValue;
            RunSkillGapAnalysis(selectedRole);

            pnlActionNotice.Visible = true;
            litActionNotice.Text = string.Format(
                "Benchmarking profile against <strong>{0}</strong> using C# <code>HashSet&lt;string&gt;</code> set algebra. Target competency requirements updated.",
                HttpUtility.HtmlEncode(selectedRole));
        }

        /// <summary>
        /// Executes mathematical set analysis using C# generic collections:
        /// 1. HashSet.IntersectWith -> Matching acquired competencies
        /// 2. HashSet.ExceptWith -> Identified missing skill gaps
        /// 3. HashSet.UnionWith -> Combined technical universe
        /// </summary>
        private void RunSkillGapAnalysis(string roleName)
        {
            lblTargetRole.Text = roleName;

            // Retrieve required skills for target role from Dictionary<string, HashSet<string>>
            HashSet<string> targetRoleSkills;
            if (!RoleCompetencies.TryGetValue(roleName, out targetRoleSkills))
            {
                targetRoleSkills = RoleCompetencies["Senior Frontend Developer"];
            }

            var studentSkills = GetStudentSkills();

            // Run set algebra via PlacementCollectionEngine
            var result = PlacementCollectionEngine.AnalyzeSkillGap(studentSkills, targetRoleSkills);

            // Display dynamic match percentage
            lblOverallMatch.Text = result.MatchPercentage + "%";
            lblGapSummaryCount.Text = result.MissingSkills.Count + " IDENTIFIED GAPS";

            // Render matching skills chips using HashSet<string> elements
            var chipsHtml = new StringBuilder();
            foreach (var skill in result.MatchingSkills.OrderBy(s => s))
            {
                chipsHtml.AppendFormat(
                    "<span style='display:inline-flex; align-items:center; gap:4px; padding:3px 8px; font-size:10px; font-weight:700; background:#dcfce7; color:#15803d; border-radius:12px; border:1px solid #86efac;'>" +
                    "&#10003; {0}</span>",
                    HttpUtility.HtmlEncode(skill));
            }
            litMatchingSkillsChips.Text = chipsHtml.ToString();

            // Render identified skill gaps using HashSet<string> difference result (ExceptWith)
            var gapsHtml = new StringBuilder();
            int gapIndex = 0;
            foreach (var missingSkill in result.MissingSkills.OrderBy(s => s))
            {
                gapIndex++;
                SkillMetadata meta;
                if (!SkillCurriculumMap.TryGetValue(missingSkill, out meta))
                {
                    meta = new SkillMetadata
                    {
                        Priority = "MEDIUM",
                        PriorityColor = "#b45309",
                        Description = string.Format("Target role requires proven proficiency in {0}. Complete the recommended assessment to validate this competence.", missingSkill),
                        ActionText = missingSkill + " Assessment",
                        PrepTime = "Self-paced drill"
                    };
                }

                string priorityBadgeClass = meta.Priority.ToLowerInvariant();

                gapsHtml.AppendFormat(@"
                <div class='student-gap-item'>
                    <div class='student-gap-item-top'>
                        <span class='student-gap-title'>
                            <span style='color:{0};'>&#9679;</span>
                            <span>{1}</span>
                        </span>
                        <span class='student-badge-priority {2}'>{3}</span>
                    </div>
                    <p class='student-gap-desc'>{4}</p>
                    <div class='student-gap-meta'>
                        <a href='javascript:void(0);' class='stu-link-btn' onclick=""alert('Starting module for: {1}');"">{5} &rarr;</a>
                        <span>{6}</span>
                    </div>
                </div>",
                    meta.PriorityColor,
                    HttpUtility.HtmlEncode(missingSkill),
                    priorityBadgeClass,
                    meta.Priority,
                    HttpUtility.HtmlEncode(meta.Description),
                    HttpUtility.HtmlEncode(meta.ActionText),
                    HttpUtility.HtmlEncode(meta.PrepTime));
            }

            litDynamicGaps.Text = gapsHtml.ToString();
        }

        protected void btnStartPlan_Click(object sender, EventArgs e)
        {
            string actionName = "Recommended Module";
            Button btn = sender as Button;
            LinkButton lbtn = sender as LinkButton;

            if (btn != null)
            {
                actionName = btn.CommandArgument;
            }
            else if (lbtn != null)
            {
                actionName = lbtn.CommandArgument;
            }

            pnlActionNotice.Visible = true;
            litActionNotice.Text = string.Format("<strong>Action Initiated:</strong> Preparing learning module <em>{0}</em> for your custom study plan.", HttpUtility.HtmlEncode(actionName));
        }
    }
}
