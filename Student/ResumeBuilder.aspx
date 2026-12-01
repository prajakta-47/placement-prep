<%@ Page Title="AI Resume Builder" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="ResumeBuilder.aspx.cs"
    Inherits="PlacementPrep.ResumeBuilder" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>AI Resume Builder | Placement Prep</title>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2pdf.js/0.10.1/html2pdf.bundle.min.js" defer></script>
    <style>
        .rb-grid {
            display: grid;
            grid-template-columns: 1.05fr 1fr;
            gap: 18px;
            align-items: start;
        }
        @media (max-width: 1080px) {
            .rb-grid { grid-template-columns: 1fr; }
        }
        .rb-form-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 16px;
            margin-bottom: 12px;
        }
        .rb-form-card-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
        }
        .rb-form-card-header h3 {
            margin: 0;
            font-size: 13px;
            font-weight: 800;
            color: var(--stu-text);
        }
        .rb-field-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
        }
        .rb-field {
            display: flex;
            flex-direction: column;
            gap: 4px;
            margin-bottom: 8px;
        }
        .rb-field label {
            font-size: 10px;
            font-weight: 700;
            color: #475569;
        }
        .rb-input, .rb-textarea {
            width: 100%;
            box-sizing: border-box;
            border: 1px solid #cbd5e1;
            border-radius: 7px;
            padding: 7px 10px;
            font-size: 11.5px;
            font-family: inherit;
            color: #0f172a;
        }
        .rb-input:focus, .rb-textarea:focus {
            outline: none;
            border-color: #08796e;
            box-shadow: 0 0 0 2px rgba(8, 121, 110, 0.12);
        }
        .rb-ai-btn {
            background: #f0fdf9;
            color: #08796e;
            border: 1px solid #8fe3d2;
            border-radius: 6px;
            padding: 4px 10px;
            font-size: 10px;
            font-weight: 700;
            cursor: pointer;
        }
        .rb-ai-btn:hover { background: #ccfbf1; }
        .rb-preview-wrap {
            position: sticky;
            top: 16px;
        }
        .rb-sheet {
            background: #ffffff;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            padding: 28px 32px;
            color: #1e293b;
            font-family: 'Segoe UI', Arial, sans-serif;
            box-shadow: 0 6px 20px rgba(15, 23, 42, 0.06);
        }
        .rb-sheet.tpl-classic .rb-sec-title {
            border-bottom: 1.5px solid #0f172a;
            color: #0f172a;
        }
        .rb-sheet.tpl-modern .rb-name { color: #08796e; }
        .rb-sheet.tpl-modern .rb-sec-title {
            border-bottom: 1.5px solid #08796e;
            color: #08796e;
        }
        .rb-sheet.tpl-minimal { font-family: Georgia, 'Times New Roman', serif; }
        .rb-sheet.tpl-minimal .rb-sec-title {
            border-bottom: 1px solid #94a3b8;
            color: #334155;
        }
        .rb-name {
            font-size: 22px;
            font-weight: 800;
            margin: 0 0 4px;
            text-align: center;
        }
        .rb-contact {
            font-size: 10.5px;
            color: #475569;
            text-align: center;
            margin-bottom: 14px;
        }
        .rb-sec-title {
            font-size: 11px;
            font-weight: 800;
            text-transform: uppercase;
            letter-spacing: 0.6px;
            padding-bottom: 3px;
            margin: 12px 0 6px;
        }
        .rb-p {
            font-size: 11px;
            line-height: 1.48;
            margin: 0 0 6px;
        }
        .rb-row-split {
            display: flex;
            justify-content: space-between;
            font-size: 11px;
            font-weight: 700;
            margin-top: 4px;
        }
        .rb-ul {
            margin: 4px 0 6px;
            padding-left: 16px;
            font-size: 10.8px;
            line-height: 1.45;
        }
    </style>
    <script type="text/javascript">
        function valOf(id) {
            var el = document.getElementById(id);
            return el ? el.value : "";
        }

        function setVal(id, v) {
            var el = document.getElementById(id);
            if (el) el.value = v;
            renderResumePreview();
        }

        function renderResumePreview() {
            var name = valOf("<%= txtFullName.ClientID %>") || "Your Name";
            var email = valOf("<%= txtEmail.ClientID %>");
            var phone = valOf("<%= txtPhone.ClientID %>");
            var loc = valOf("<%= txtLocation.ClientID %>");
            var linkedin = valOf("<%= txtLinkedIn.ClientID %>");
            var github = valOf("<%= txtGitHub.ClientID %>");

            document.getElementById("pv-name").innerText = name;
            var contactParts = [loc, phone, email, linkedin, github].filter(function (x) { return x && x.trim().length > 0; });
            document.getElementById("pv-contact").innerText = contactParts.join(" • ");

            document.getElementById("pv-summary").innerText = valOf("<%= txtSummary.ClientID %>");

            document.getElementById("pv-degree").innerText = valOf("<%= txtDegree.ClientID %>");
            document.getElementById("pv-inst").innerText = valOf("<%= txtInstitution.ClientID %>");
            document.getElementById("pv-grad").innerText = valOf("<%= txtGradYear.ClientID %>");
            var cgpa = valOf("<%= txtCgpa.ClientID %>");
            document.getElementById("pv-cgpa").innerText = cgpa ? ("CGPA / Score: " + cgpa) : "";

            document.getElementById("pv-exp-role").innerText = valOf("<%= txtExpRole.ClientID %>") + (valOf("<%= txtExpCompany.ClientID %>") ? " — " + valOf("<%= txtExpCompany.ClientID %>") : "");
            document.getElementById("pv-exp-period").innerText = valOf("<%= txtExpPeriod.ClientID %>");
            renderBullets("pv-exp-bullets", valOf("<%= txtExpBullets.ClientID %>"));

            document.getElementById("pv-proj-title").innerText = valOf("<%= txtProjectTitle.ClientID %>");
            document.getElementById("pv-proj-tech").innerText = valOf("<%= txtProjectTech.ClientID %>");
            renderBullets("pv-proj-bullets", valOf("<%= txtProjectBullets.ClientID %>"));

            document.getElementById("pv-skills").innerText = valOf("<%= txtSkills.ClientID %>");
            document.getElementById("pv-certs").innerText = valOf("<%= txtCertifications.ClientID %>");
        }

        function renderBullets(targetId, text) {
            var ul = document.getElementById(targetId);
            if (!ul) return;
            ul.innerHTML = "";
            (text || "").split(/\r?\n/).forEach(function (line) {
                var clean = line.replace(/^[\-\*\•]\s*/, "").trim();
                if (clean) {
                    var li = document.createElement("li");
                    li.innerText = clean;
                    ul.appendChild(li);
                }
            });
        }

        function switchTemplate(tpl) {
            var sheet = document.getElementById("resume-builder-sheet");
            if (!sheet) return;
            sheet.classList.remove("tpl-classic", "tpl-modern", "tpl-minimal");
            sheet.classList.add("tpl-" + tpl);
        }

        function runAiAssist(actionType, targetClientId, btnEl) {
            var targetRole = valOf("<%= ddlTargetRole.ClientID %>");
            var currentText = valOf(targetClientId);
            var skillsCsv = valOf("<%= txtSkills.ClientID %>");
            var statusEl = document.getElementById("rb-ai-status");

            var origLabel = btnEl.innerText;
            btnEl.disabled = true;
            btnEl.innerText = "Gemini thinking...";
            if (statusEl) { statusEl.style.display = "none"; }

            fetch("ResumeBuilder.aspx/GenerateAiEnhancement", {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify({
                    actionType: actionType,
                    targetRole: targetRole,
                    currentText: currentText,
                    skillsCsv: skillsCsv
                })
            }).then(function (r) { return r.json(); })
              .then(function (json) {
                  var res = json && json.d ? json.d : json;
                  btnEl.disabled = false;
                  btnEl.innerText = origLabel;
                  if (res && res.success) {
                      setVal(targetClientId, res.resultText);
                  } else if (statusEl) {
                      statusEl.style.display = "block";
                      statusEl.innerText = (res && res.errorMessage) ? res.errorMessage : "AI assist failed.";
                  }
              }).catch(function (err) {
                  btnEl.disabled = false;
                  btnEl.innerText = origLabel;
                  if (statusEl) {
                      statusEl.style.display = "block";
                      statusEl.innerText = "Request error: " + err.message;
                  }
              });
        }

        function downloadPdfResume() {
            var element = document.getElementById("resume-builder-sheet");
            var name = (valOf("<%= txtFullName.ClientID %>") || "Resume").replace(/\s+/g, "_");
            if (typeof html2pdf !== "undefined" && element) {
                html2pdf().set({
                    margin: 0.35,
                    filename: name + "_ATS_Resume.pdf",
                    image: { type: "jpeg", quality: 0.98 },
                    html2canvas: { scale: 2 },
                    jsPDF: { unit: "in", format: "letter", orientation: "portrait" }
                }).from(element).save();
            } else {
                window.print();
            }
        }

        document.addEventListener("DOMContentLoaded", function () {
            document.querySelectorAll(".rb-input, .rb-textarea").forEach(function (el) {
                el.addEventListener("input", renderResumePreview);
            });
            renderResumePreview();
        });
    </script>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-viewer-container">

        <header class="student-viewer-header">
            <div class="student-viewer-title-group">
                <h1>AI Resume Builder</h1>
                <span class="ai-engine-badge">Google Gemini + Free PDF Export</span>
            </div>

            <div class="student-viewer-actions">
                <asp:DropDownList ID="ddlTargetRole" runat="server" CssClass="stu-btn-outline" style="padding:5px 10px; font-size:11px;">
                    <asp:ListItem Value="Full Stack Software Engineer" Selected="True">Full Stack Software Engineer</asp:ListItem>
                    <asp:ListItem Value="Senior Frontend Developer">Senior Frontend Developer</asp:ListItem>
                    <asp:ListItem Value="Senior Backend Engineer">Senior Backend Engineer</asp:ListItem>
                    <asp:ListItem Value="Data Engineer">Data Engineer</asp:ListItem>
                </asp:DropDownList>
                <button type="button" class="stu-btn-outline" onclick="downloadPdfResume();">
                    Download PDF
                </button>
                <asp:LinkButton ID="btnSaveAndAnalyze" runat="server" CssClass="stu-btn-primary" OnClick="btnSaveAndAnalyze_Click">
                    <span>Save &amp; Run ATS Check &rarr;</span>
                </asp:LinkButton>
            </div>
        </header>

        <asp:Panel ID="pnlApiNotice" runat="server" Visible="false" CssClass="stu-alert error" style="margin-bottom:12px;">
            <strong>Note:</strong> Configure <code>GeminiApiKey</code> in <code>Web.config</code> to enable AI Summary, Bullet Rewriting, and Skill Suggestions. You can still build and export your PDF resume right now!
        </asp:Panel>

        <div id="rb-ai-status" class="stu-alert error" style="display:none; margin-bottom:12px;"></div>

        <div class="rb-grid">

            <!-- Left Column: Editor Forms -->
            <div>
                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>1. Contact &amp; Links</h3>
                    </div>
                    <div class="rb-field-grid">
                        <div class="rb-field"><label>Full Name</label><asp:TextBox ID="txtFullName" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Phone</label><asp:TextBox ID="txtPhone" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Location</label><asp:TextBox ID="txtLocation" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>LinkedIn</label><asp:TextBox ID="txtLinkedIn" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>GitHub / Portfolio</label><asp:TextBox ID="txtGitHub" runat="server" CssClass="rb-input" /></div>
                    </div>
                </div>

                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>2. Professional Summary</h3>
                        <button type="button" class="rb-ai-btn" onclick="runAiAssist('summary', '<%= txtSummary.ClientID %>', this);">
                            &#10024; AI Enhance Summary
                        </button>
                    </div>
                    <div class="rb-field">
                        <asp:TextBox ID="txtSummary" runat="server" TextMode="MultiLine" Rows="3" CssClass="rb-textarea" />
                    </div>
                </div>

                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>3. Education</h3>
                    </div>
                    <div class="rb-field-grid">
                        <div class="rb-field"><label>Degree</label><asp:TextBox ID="txtDegree" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Institution</label><asp:TextBox ID="txtInstitution" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Duration / Year</label><asp:TextBox ID="txtGradYear" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>CGPA / Percentage</label><asp:TextBox ID="txtCgpa" runat="server" CssClass="rb-input" /></div>
                    </div>
                </div>

                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>4. Experience / Internship</h3>
                        <button type="button" class="rb-ai-btn" onclick="runAiAssist('bullets', '<%= txtExpBullets.ClientID %>', this);">
                            &#10024; AI Rewrite Bullets
                        </button>
                    </div>
                    <div class="rb-field-grid">
                        <div class="rb-field"><label>Role</label><asp:TextBox ID="txtExpRole" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Company</label><asp:TextBox ID="txtExpCompany" runat="server" CssClass="rb-input" /></div>
                    </div>
                    <div class="rb-field"><label>Duration</label><asp:TextBox ID="txtExpPeriod" runat="server" CssClass="rb-input" /></div>
                    <div class="rb-field"><label>Impact Bullets (one per line)</label><asp:TextBox ID="txtExpBullets" runat="server" TextMode="MultiLine" Rows="3" CssClass="rb-textarea" /></div>
                </div>

                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>5. Key Project</h3>
                        <button type="button" class="rb-ai-btn" onclick="runAiAssist('bullets', '<%= txtProjectBullets.ClientID %>', this);">
                            &#10024; AI Rewrite Project
                        </button>
                    </div>
                    <div class="rb-field-grid">
                        <div class="rb-field"><label>Project Title</label><asp:TextBox ID="txtProjectTitle" runat="server" CssClass="rb-input" /></div>
                        <div class="rb-field"><label>Tech Stack</label><asp:TextBox ID="txtProjectTech" runat="server" CssClass="rb-input" /></div>
                    </div>
                    <div class="rb-field"><label>Project Highlights (one per line)</label><asp:TextBox ID="txtProjectBullets" runat="server" TextMode="MultiLine" Rows="2" CssClass="rb-textarea" /></div>
                </div>

                <div class="rb-form-card">
                    <div class="rb-form-card-header">
                        <h3>6. Skills &amp; Certifications</h3>
                        <button type="button" class="rb-ai-btn" onclick="runAiAssist('skills', '<%= txtSkills.ClientID %>', this);">
                            &#10024; AI Suggest ATS Skills
                        </button>
                    </div>
                    <div class="rb-field"><label>Technical Skills (comma-separated)</label><asp:TextBox ID="txtSkills" runat="server" CssClass="rb-input" /></div>
                    <div class="rb-field"><label>Certifications / Achievements</label><asp:TextBox ID="txtCertifications" runat="server" CssClass="rb-input" /></div>
                </div>
            </div>

            <!-- Right Column: Live ATS Resume Preview -->
            <div class="rb-preview-wrap">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:8px;">
                    <span style="font-size:11px; font-weight:700; color:#475569;">Live ATS Preview</span>
                    <div style="display:flex; gap:6px;">
                        <button type="button" class="stu-btn-outline" style="padding:3px 9px; font-size:10px;" onclick="switchTemplate('modern');">Modern Teal</button>
                        <button type="button" class="stu-btn-outline" style="padding:3px 9px; font-size:10px;" onclick="switchTemplate('classic');">Classic ATS</button>
                        <button type="button" class="stu-btn-outline" style="padding:3px 9px; font-size:10px;" onclick="switchTemplate('minimal');">Minimal Serif</button>
                    </div>
                </div>

                <div id="resume-builder-sheet" class="rb-sheet tpl-modern">
                    <h2 id="pv-name" class="rb-name">Aarav Sharma</h2>
                    <div id="pv-contact" class="rb-contact"></div>

                    <div class="rb-sec-title">Professional Summary</div>
                    <p id="pv-summary" class="rb-p"></p>

                    <div class="rb-sec-title">Technical Skills</div>
                    <p id="pv-skills" class="rb-p"></p>

                    <div class="rb-sec-title">Experience</div>
                    <div class="rb-row-split">
                        <span id="pv-exp-role"></span>
                        <span id="pv-exp-period" style="font-weight:500; color:#475569;"></span>
                    </div>
                    <ul id="pv-exp-bullets" class="rb-ul"></ul>

                    <div class="rb-sec-title">Projects</div>
                    <div class="rb-row-split">
                        <span id="pv-proj-title"></span>
                        <span id="pv-proj-tech" style="font-weight:500; color:#475569;"></span>
                    </div>
                    <ul id="pv-proj-bullets" class="rb-ul"></ul>

                    <div class="rb-sec-title">Education</div>
                    <div class="rb-row-split">
                        <span id="pv-degree"></span>
                        <span id="pv-grad" style="font-weight:500; color:#475569;"></span>
                    </div>
                    <div class="rb-p"><span id="pv-inst"></span> &bull; <span id="pv-cgpa"></span></div>

                    <div class="rb-sec-title">Certifications &amp; Achievements</div>
                    <p id="pv-certs" class="rb-p"></p>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
