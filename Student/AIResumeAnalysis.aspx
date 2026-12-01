<%@ Page Title="Resume Analysis Report" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="AIResumeAnalysis.aspx.cs"
    Inherits="PlacementPrep.AIResumeAnalysis" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Resume Analysis Report | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-analysis-container">

        <header class="student-analysis-header">
            <div class="student-viewer-title-group">
                <h1>Resume Analysis Report</h1>
                <span class="student-file-tag">
                    <svg viewBox="0 0 24 24" width="13" height="13" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                    <span>Document:</span>
                    <asp:Label ID="lblDocName" runat="server" />
                </span>
                <span class="student-badge-match">Gemini ATS</span>
            </div>

            <div class="student-viewer-actions">
                <asp:DropDownList ID="ddlTargetRole" runat="server" CssClass="stu-btn-outline" style="padding:5px 10px; font-size:11px;">
                    <asp:ListItem Value="Full Stack Software Engineer" Selected="True">Full Stack Software Engineer</asp:ListItem>
                    <asp:ListItem Value="Senior Frontend Developer">Senior Frontend Developer</asp:ListItem>
                    <asp:ListItem Value="Senior Backend Engineer">Senior Backend Engineer</asp:ListItem>
                    <asp:ListItem Value="Data Engineer">Data Engineer</asp:ListItem>
                </asp:DropDownList>
                <asp:LinkButton ID="btnReanalyze" runat="server" CssClass="stu-btn-outline" OnClick="btnReanalyze_Click">
                    <span>Re-Analyze</span>
                </asp:LinkButton>
                <button type="button" class="stu-btn-outline" onclick="window.print();">
                    <span>Export PDF</span>
                </button>
                <asp:HyperLink ID="lnkSkillGap" runat="server" CssClass="stu-btn-primary" NavigateUrl="~/Student/SkillGapAnalysis.aspx">
                    <span>View Skill Gaps &rarr;</span>
                </asp:HyperLink>
            </div>
        </header>

        <asp:Panel ID="pnlNotice" runat="server" Visible="false" CssClass="stu-alert success">
            <asp:Literal ID="litNotice" runat="server" />
        </asp:Panel>

        <div class="student-analysis-metrics-grid">
            <section class="student-score-card">
                <div class="student-score-card-title">
                    <span>ATS Match Score</span>
                </div>

                <div class="student-ring-score">
                    <svg viewBox="0 0 100 100">
                        <circle class="ring-bg" cx="50" cy="50" r="45" />
                        <circle id="ringFill" runat="server" class="ring-fill" cx="50" cy="50" r="45" />
                    </svg>
                    <div class="student-ring-text">
                        <strong><asp:Label ID="lblAtsScore" runat="server" /></strong>
                        <small><asp:Label ID="lblAtsVerdict" runat="server" /></small>
                    </div>
                </div>

                <div class="student-score-role">
                    Target Role: <strong><asp:Label ID="lblTargetRoleDisplay" runat="server" /></strong>
                </div>
            </section>

            <section class="student-skills-breakdown-card">
                <div class="student-extracted-card-header">
                    <h3><span>Extracted &amp; Benchmarked Skills</span></h3>
                    <span class="student-pill-count"><asp:Label ID="lblSkillCountBadge" runat="server" /></span>
                </div>

                <div>
                    <strong style="font-size:10px; color:#475569;">Matched Skills</strong>
                    <div class="student-matched-chips">
                        <asp:Repeater ID="rptMatchedSkills" runat="server">
                            <ItemTemplate><span class="chip-matched">&#10003; <%# HttpUtility.HtmlEncode((string)Eval("Skill")) %></span></ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div>
                    <strong style="font-size:10px; color:#b91c1c;">Missing Key Terms (Target Role)</strong>
                    <div class="student-missing-chips">
                        <asp:Repeater ID="rptMissingKeywords" runat="server">
                            <ItemTemplate><span class="chip-missing">&times; <%# HttpUtility.HtmlEncode((string)Eval("Skill")) %></span></ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div class="student-keyword-tip">
                    <span>Want to improve your resume right away?</span>
                    <a href="<%= ResolveUrl("~/Student/ResumeBuilder.aspx") %>" style="color:var(--stu-teal); font-weight:700;">Open AI Resume Builder &rarr;</a>
                </div>
            </section>
        </div>

        <div class="student-feedback-2col">
            <section class="student-feedback-card strengths">
                <h3 style="color:#059669;"><span>Resume Strengths</span></h3>
                <asp:Repeater ID="rptStrengths" runat="server">
                    <ItemTemplate>
                        <div class="student-feedback-item">
                            <strong>&#10003; Verified Strength</strong>
                            <p><%# HttpUtility.HtmlEncode((string)Eval("Text")) %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>

            <section class="student-feedback-card improvements">
                <h3 style="color:#d97706;"><span>Areas for Improvement</span></h3>
                <asp:Repeater ID="rptImprovements" runat="server">
                    <ItemTemplate>
                        <div class="student-feedback-item">
                            <strong>! Recommended Fix</strong>
                            <p><%# HttpUtility.HtmlEncode((string)Eval("Text")) %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </div>

        <section class="student-action-plan-banner">
            <div class="student-action-plan-header">
                <span>AI Action Plan</span>
            </div>
            <div class="student-action-plan-grid">
                <asp:Repeater ID="rptActionPlan" runat="server">
                    <ItemTemplate>
                        <div class="student-action-plan-box">
                            <h4>Action Item #<%# Eval("Index") %></h4>
                            <p class="plan-suggested" style="margin:0;"><%# HttpUtility.HtmlEncode((string)Eval("Text")) %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>

    </div>
</asp:Content>
