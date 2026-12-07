<%@ Page Title="Interview Feedback Report" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="InterviewFeedback.aspx.cs"
    Inherits="PlacementPrep.InterviewFeedback" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Interview Feedback Report | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-report-container">

        <!-- Breadcrumb & Top Bar -->
        <div style="font-size:11px; color:#64748b; margin-bottom:12px; display:flex; justify-content:space-between; align-items:center;">
            <div>
                <a href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>" style="color:#64748b; text-decoration:none;">Interview Prep</a> &rsaquo;
                <span style="color:#64748b;">Evaluation Archive</span> &rsaquo;
                <strong style="color:var(--stu-text);"><asp:Label ID="lblBreadcrumbTitle" runat="server" /></strong>
            </div>
            <div style="display:flex; gap:8px;">
                <button type="button" class="stu-btn-outline" onclick="window.print();" style="font-size:10px; padding:4px 10px;">
                    Download Report
                </button>
                <a href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>" class="stu-btn-primary" style="font-size:10px; padding:4px 12px; text-decoration:none;">
                    Start Next Session &rarr;
                </a>
            </div>
        </div>

        <!-- Session Banner Summary -->
        <section class="student-results-banner">
            <div class="student-results-header">
                <span class="student-badge-correct" style="margin-bottom:6px;">&#10003; Evaluation Completed &bull; Google Gemini AI</span>
                <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; color:var(--stu-text);">
                    <asp:Label ID="lblSessionTitle" runat="server" />
                </h1>
                <p style="margin:0 0 12px; font-size:11.5px; color:#556260; line-height:1.5;">
                    <asp:Label ID="lblExecutiveSummary" runat="server" />
                </p>

                <div style="display:flex; flex-wrap:wrap; gap:12px; font-size:11px; color:#64748b;">
                    <span>Role: <strong style="color:var(--stu-text);"><asp:Label ID="lblRole" runat="server" /></strong></span> &bull;
                    <span>Interviewer: <strong style="color:var(--stu-text);"><asp:Label ID="lblInterviewer" runat="server" /></strong></span> &bull;
                    <span>Duration: <strong style="color:var(--stu-text);"><asp:Label ID="lblDuration" runat="server" /></strong></span> &bull;
                    <span>Date: <strong style="color:var(--stu-text);"><asp:Label ID="lblDate" runat="server" /></strong></span>
                </div>
            </div>

            <div class="student-score-circle-wrap">
                <div class="student-score-circle">
                    <strong><asp:Label ID="lblOverallScore" runat="server" /></strong>
                    <small><asp:Label ID="lblVerdict" runat="server" /></small>
                </div>
            </div>
        </section>

        <!-- Split Grid -->
        <div class="student-results-split" style="margin-top:18px;">

            <!-- Left Column: Communication Rubric & Transcript -->
            <div style="display:flex; flex-direction:column; gap:16px;">

                <div class="rubric-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Communication &amp; Technical Rubric</span></h3>
                        <span class="student-pill-count">Evaluation Breakdown</span>
                    </div>

                    <div class="rubric-meter">
                        <div class="rubric-meter-header">
                            <span>Structured Thinking (STAR)</span>
                            <span style="color:#059669;"><asp:Label ID="lblStarScore" runat="server" /></span>
                        </div>
                        <div class="student-benchmark-bar"><div id="barStar" runat="server" class="student-benchmark-fill" style="width:88%;"></div></div>
                    </div>

                    <div class="rubric-meter">
                        <div class="rubric-meter-header">
                            <span>Technical Precision &amp; Depth</span>
                            <span style="color:#059669;"><asp:Label ID="lblTechScore" runat="server" /></span>
                        </div>
                        <div class="student-benchmark-bar"><div id="barTech" runat="server" class="student-benchmark-fill" style="width:86%;"></div></div>
                    </div>

                    <div class="rubric-meter">
                        <div class="rubric-meter-header">
                            <span>Question Inquiry &amp; Active Listening</span>
                            <span style="color:#059669;"><asp:Label ID="lblListeningScore" runat="server" /></span>
                        </div>
                        <div class="student-benchmark-bar"><div id="barListening" runat="server" class="student-benchmark-fill" style="width:92%;"></div></div>
                    </div>

                    <div class="rubric-meter">
                        <div class="rubric-meter-header">
                            <span>Clarity &amp; Conciseness</span>
                            <span style="color:#059669;"><asp:Label ID="lblClarityScore" runat="server" /></span>
                        </div>
                        <div class="student-benchmark-bar"><div id="barClarity" runat="server" class="student-benchmark-fill" style="width:78%;"></div></div>
                    </div>
                </div>

                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Session Transcript</span></h3>
                        <span class="student-badge-correct">Recorded Q&amp;A</span>
                    </div>
                    <div style="display:flex; flex-direction:column; gap:10px; max-height:360px; overflow-y:auto;">
                        <asp:Repeater ID="rptTranscript" runat="server">
                            <ItemTemplate>
                                <div style="padding:10px 12px; border-radius:8px; background:#f8fafc; border-left:3px solid <%# (string)Eval("Speaker") == "Interviewer" ? "#08796e" : "#3b82f6" %>;">
                                    <div style="font-size:10px; font-weight:700; color:#475569; margin-bottom:3px;">
                                        <%# HttpUtility.HtmlEncode((string)Eval("Speaker")) %> &bull; <%# Eval("Timestamp") %>
                                    </div>
                                    <div style="font-size:11px; color:#1e293b; line-height:1.5;">
                                        <%# HttpUtility.HtmlEncode((string)Eval("Text")) %>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

            </div>

            <!-- Right Column: Metrics, Strengths, Improvements & Drills -->
            <div style="display:flex; flex-direction:column; gap:16px;">

                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Delivery &amp; Coverage Telemetry</span></h3>
                        <span class="ai-engine-badge">Session Stats</span>
                    </div>

                    <div class="vocal-metric-grid">
                        <div class="vocal-card">
                            <small>Speaking Pace</small>
                            <strong style="color:var(--stu-teal);"><asp:Label ID="lblWpm" runat="server" /></strong>
                        </div>
                        <div class="vocal-card">
                            <small>Concepts Matched</small>
                            <strong style="color:#059669;"><asp:Label ID="lblConceptsCount" runat="server" /></strong>
                        </div>
                        <div class="vocal-card">
                            <small>Candidate Turns</small>
                            <strong style="color:var(--stu-teal);"><asp:Label ID="lblTurnCount" runat="server" /></strong>
                        </div>
                    </div>
                </div>

                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Strengths &amp; Focus Areas</span></h3>
                    </div>

                    <div style="margin-bottom:10px;">
                        <strong style="font-size:11px; color:#059669;">&#10003; Demonstrated Strengths</strong>
                        <ul style="margin:6px 0 0; padding-left:18px; font-size:11px; color:#334155; line-height:1.5;">
                            <asp:Repeater ID="rptStrengths" runat="server">
                                <ItemTemplate><li><%# HttpUtility.HtmlEncode((string)Eval("Text")) %></li></ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>

                    <div>
                        <strong style="font-size:11px; color:#d97706;">&#9888; Recommended Improvements</strong>
                        <ul style="margin:6px 0 0; padding-left:18px; font-size:11px; color:#334155; line-height:1.5;">
                            <asp:Repeater ID="rptImprovements" runat="server">
                                <ItemTemplate><li><%# HttpUtility.HtmlEncode((string)Eval("Text")) %></li></ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </div>

                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3><span>Recommended Next Drill</span></h3>
                    </div>
                    <div style="padding:10px 12px; background:#f0fdf9; border:1px solid #8fe3d2; border-radius:6px; font-size:11px;">
                        <strong style="color:var(--stu-teal); display:block; margin-bottom:4px;"><asp:Label ID="lblDrillTitle" runat="server" /></strong>
                        <a href="<%= ResolveUrl("~/Student/CodingProblems.aspx") %>" style="color:var(--stu-teal); font-weight:700; text-decoration:none;">
                            Start Focused Practice Drill &rarr;
                        </a>
                    </div>
                    <div style="margin-top:12px; display:flex; flex-direction:column; gap:8px;">
                        <a href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>" class="stu-btn-primary" style="text-align:center; box-sizing:border-box;">
                            &larr; Return to Interview Studio
                        </a>
                        <a href="<%= ResolveUrl("~/Student/FeedbackHub.aspx") %>" class="stu-btn-outline" style="text-align:center; box-sizing:border-box;">
                            View All Feedback in Hub &rarr;
                        </a>
                    </div>
                </div>

            </div>

        </div>

    </div>
</asp:Content>
