<%@ Page Title="Resume Viewer" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="ResumeViewer.aspx.cs"
    Inherits="PlacementPrep.ResumeViewer" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Resume Viewer | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-viewer-container">

        <header class="student-viewer-header">
            <div class="student-viewer-title-group">
                <h1>Resume Analyzer</h1>
                <span class="student-file-tag">
                    <svg viewBox="0 0 24 24" width="13" height="13" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                    <asp:Label ID="lblFileName" runat="server" />
                </span>
                <span class="student-parsed-time">&bull; Gemini AI Parsed</span>
            </div>

            <div class="student-viewer-actions">
                <a href="<%= ResolveUrl("~/Student/ResumeBuilder.aspx") %>" class="stu-btn-outline" style="text-decoration:none;">
                    Edit in Resume Builder
                </a>
                <asp:LinkButton ID="btnExportJson" runat="server" CssClass="stu-btn-outline" OnClick="btnExportJson_Click">
                    <span>Export JSON</span>
                </asp:LinkButton>
                <asp:HyperLink ID="lnkGapAnalysis" runat="server" CssClass="stu-btn-secondary" NavigateUrl="~/Student/SkillGapAnalysis.aspx">
                    <span>Run Gap Analysis</span>
                </asp:HyperLink>
                <asp:HyperLink ID="lnkFinalReport" runat="server" CssClass="stu-btn-primary" NavigateUrl="~/Student/AIResumeAnalysis.aspx">
                    <span>Final Report &rarr;</span>
                </asp:HyperLink>
            </div>
        </header>

        <div class="student-viewer-grid">

            <!-- Left Column: Document Preview -->
            <div class="student-doc-pane">
                <div class="student-doc-toolbar">
                    <div class="student-doc-zoom">
                        <button type="button" class="student-tool-btn" id="btnZoomOut" aria-label="Zoom out">&minus;</button>
                        <span id="lblZoomLevel">100%</span>
                        <button type="button" class="student-tool-btn" id="btnZoomIn" aria-label="Zoom in">&#43;</button>
                    </div>
                    <div class="student-doc-page-nav">
                        <span>Extracted Document Preview</span>
                    </div>
                    <button type="button" class="student-tool-btn" id="btnFullscreen" aria-label="Toggle full screen">
                        <svg viewBox="0 0 24 24" width="13" height="13" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M8 3H5a2 2 0 0 0-2 2v3m18 0V5a2 2 0 0 0-2-2h-3m0 18h3a2 2 0 0 0 2-2v-3M3 16v3a2 2 0 0 0 2 2h3"/></svg>
                    </button>
                </div>

                <article class="student-resume-sheet" id="resumeSheet">
                    <header class="resume-header">
                        <h2><asp:Label ID="lblCandidateName" runat="server" /></h2>
                        <div class="resume-contact"><asp:Label ID="lblContactLine" runat="server" /></div>
                        <span class="resume-badge-candidate"><asp:Label ID="lblCandidateBadge" runat="server" /></span>
                    </header>

                    <section class="resume-section">
                        <h3 class="resume-section-title">Professional Summary</h3>
                        <p class="resume-text"><asp:Label ID="lblSummary" runat="server" /></p>
                    </section>

                    <section class="resume-section">
                        <h3 class="resume-section-title">Work &amp; Project Experience</h3>
                        <asp:Repeater ID="rptSheetExperience" runat="server">
                            <ItemTemplate>
                                <div class="resume-job">
                                    <div class="resume-job-header">
                                        <span><strong><%# HttpUtility.HtmlEncode((string)Eval("Role")) %></strong> &bull; <span class="resume-job-company"><%# HttpUtility.HtmlEncode((string)Eval("Company")) %></span></span>
                                        <span class="resume-job-date"><%# HttpUtility.HtmlEncode((string)Eval("Period")) %></span>
                                    </div>
                                    <ul class="resume-bullets">
                                        <asp:Repeater ID="rptBullets" runat="server" DataSource='<%# Eval("Bullets") %>'>
                                            <ItemTemplate><li><%# HttpUtility.HtmlEncode(Container.DataItem as string) %></li></ItemTemplate>
                                        </asp:Repeater>
                                    </ul>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </section>

                    <section class="resume-section">
                        <h3 class="resume-section-title">Education</h3>
                        <asp:Repeater ID="rptSheetEducation" runat="server">
                            <ItemTemplate>
                                <div class="resume-job">
                                    <div class="resume-job-header">
                                        <span><strong><%# HttpUtility.HtmlEncode((string)Eval("Degree")) %></strong> &bull; <%# HttpUtility.HtmlEncode((string)Eval("Institution")) %></span>
                                        <span class="resume-job-date"><%# HttpUtility.HtmlEncode((string)Eval("Period")) %></span>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </section>

                    <section class="resume-section" style="margin-bottom:0;">
                        <h3 class="resume-section-title">Technical Skills</h3>
                        <p class="resume-text"><asp:Label ID="lblSheetSkills" runat="server" /></p>
                    </section>
                </article>
            </div>

            <!-- Right Column: Extracted Intelligence Cards -->
            <aside class="student-extracted-pane">
                <div class="student-card-status-bar">
                    <div class="student-status-indicator">
                        <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2.2"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>
                        <div>
                            <strong>Extraction Complete</strong>
                            <div style="font-size:9px; color:#065f46; font-weight:normal;">Structured entities extracted</div>
                        </div>
                    </div>
                    <span class="student-badge-match">Parsed</span>
                </div>

                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Education</span></h3>
                        <span class="student-pill-count"><asp:Label ID="lblEduCount" runat="server" /></span>
                    </div>
                    <asp:Repeater ID="rptExtractedEducation" runat="server">
                        <ItemTemplate>
                            <div class="student-timeline-item">
                                <span class="student-timeline-dot"></span>
                                <div class="student-timeline-content">
                                    <strong><%# HttpUtility.HtmlEncode((string)Eval("Degree")) %></strong>
                                    <small><%# HttpUtility.HtmlEncode((string)Eval("Institution")) %> &bull; <%# HttpUtility.HtmlEncode((string)Eval("Period")) %></small>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </section>

                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Experience</span></h3>
                        <span class="student-pill-count"><asp:Label ID="lblExpCount" runat="server" /></span>
                    </div>
                    <asp:Repeater ID="rptExtractedExperience" runat="server">
                        <ItemTemplate>
                            <div class="student-timeline-item">
                                <span class="student-timeline-dot"></span>
                                <div class="student-timeline-content">
                                    <strong><%# HttpUtility.HtmlEncode((string)Eval("Role")) %></strong>
                                    <small><%# HttpUtility.HtmlEncode((string)Eval("Company")) %> &bull; <%# HttpUtility.HtmlEncode((string)Eval("Period")) %></small>
                                    <p><%# HttpUtility.HtmlEncode((string)Eval("SummaryLine")) %></p>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </section>

                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Technical Skills</span></h3>
                        <span class="student-pill-count"><asp:Label ID="lblSkillsCount" runat="server" /></span>
                    </div>
                    <div class="student-skills-cloud">
                        <asp:Repeater ID="rptSkills" runat="server">
                            <ItemTemplate>
                                <span class="student-skill-chip"><%# HttpUtility.HtmlEncode((string)Eval("Skill")) %></span>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </section>

                <section class="student-benchmark-card">
                    <div class="student-benchmark-header">
                        <span>ATS Parsability Benchmark</span>
                        <span style="color:var(--stu-teal);"><asp:Label ID="lblParsabilityScore" runat="server" /></span>
                    </div>
                    <div class="student-benchmark-bar">
                        <div id="barParsability" runat="server" class="student-benchmark-fill" style="width: 90%;"></div>
                    </div>
                </section>
            </aside>

        </div>
    </div>

    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            var sheet = document.getElementById('resumeSheet');
            var btnZoomIn = document.getElementById('btnZoomIn');
            var btnZoomOut = document.getElementById('btnZoomOut');
            var lblZoom = document.getElementById('lblZoomLevel');
            var btnFullscreen = document.getElementById('btnFullscreen');
            var currentZoom = 100;

            function updateZoom() {
                lblZoom.textContent = currentZoom + '%';
                sheet.style.transformOrigin = 'top center';
                sheet.style.transform = 'scale(' + (currentZoom / 100) + ')';
            }

            if (btnZoomIn) btnZoomIn.addEventListener('click', function () { if (currentZoom < 140) { currentZoom += 10; updateZoom(); } });
            if (btnZoomOut) btnZoomOut.addEventListener('click', function () { if (currentZoom > 70) { currentZoom -= 10; updateZoom(); } });
            if (btnFullscreen) btnFullscreen.addEventListener('click', function () {
                if (!document.fullscreenElement) sheet.parentElement.requestFullscreen().catch(function () { });
                else document.exitFullscreen();
            });
        });
    </script>
</asp:Content>
