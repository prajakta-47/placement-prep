<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="PlacementPrep.StudentDashboard" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Dashboard | Placement Prep</title>
    <style>
        /* Dashboard-specific styles */
        .dashboard-stat-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }

        .stat-card {
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: var(--radius);
            padding: 20px;
            display: flex;
            align-items: flex-start;
            gap: 14px;
            transition: box-shadow 0.2s, border-color 0.2s;
        }
        .stat-card:hover {
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            border-color: var(--stu-teal);
        }
        .stat-icon {
            width: 44px;
            height: 44px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }
        .stat-icon svg { width: 22px; height: 22px; }
        .stat-icon.blue { background: #e8f0fe; color: #1a73e8; }
        .stat-icon.teal { background: #e6f4f1; color: #08796e; }
        .stat-icon.green { background: #e6f4e6; color: #059669; }
        .stat-icon.amber { background: #fff4e5; color: #d97706; }
        .stat-icon.purple { background: #f0e8ff; color: #7c3aed; }
        .stat-icon.pink { background: #ffe8f0; color: #db2777; }
        .stat-content { flex: 1; min-width: 0; }
        .stat-label {
            font-size: 11px;
            font-weight: 600;
            color: var(--stu-muted);
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-bottom: 4px;
        }
        .stat-value {
            font-size: 26px;
            font-weight: 800;
            color: var(--stu-text);
            line-height: 1.2;
            letter-spacing: -0.5px;
        }
        .stat-trend {
            font-size: 10px;
            font-weight: 600;
            margin-top: 4px;
            display: inline-flex;
            align-items: center;
            gap: 3px;
        }
        .stat-trend.positive { color: #059669; }
        .stat-trend.neutral { color: var(--stu-muted); }

        .section-card {
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: var(--radius);
            padding: 20px;
            margin-bottom: 20px;
        }
        .section-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 16px;
            flex-wrap: wrap;
            gap: 12px;
        }
        .section-title {
            font-size: 14px;
            font-weight: 700;
            color: var(--stu-text);
            margin: 0;
        }
        .section-subtitle {
            font-size: 11px;
            color: var(--stu-muted);
            margin: 2px 0 0;
        }
        .section-action {
            font-size: 11px;
            font-weight: 600;
            color: var(--stu-teal);
            text-decoration: none;
        }
        .section-action:hover { text-decoration: underline; }

        /* Applications list */
        .app-list { display: flex; flex-direction: column; gap: 8px; }
        .app-item {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 14px 16px;
            background: #fafafa;
            border: 1px solid var(--stu-border);
            border-radius: 8px;
            transition: background 0.15s, border-color 0.15s;
        }
        .app-item:hover {
            background: #f5f5f5;
            border-color: var(--stu-teal);
        }
        .app-main { display: flex; align-items: center; gap: 12px; flex: 1; min-width: 0; }
        .app-company-badge {
            background: #e6f4f1;
            color: #08796e;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
            white-space: nowrap;
            flex-shrink: 0;
        }
        .app-info { min-width: 0; }
        .app-role {
            font-size: 13px;
            font-weight: 600;
            color: var(--stu-text);
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }
        .app-stage {
            font-size: 11px;
            color: var(--stu-muted);
            display: flex;
            align-items: center;
            gap: 6px;
        }
        .app-badge {
            padding: 2px 7px;
            border-radius: 12px;
            font-size: 9px;
            font-weight: 700;
            text-transform: capitalize;
        }
        .app-badge.applied { background: #fef3c7; color: #d97706; }
        .app-badge.shortlisted { background: #e0f2fe; color: #0369a1; }
        .app-badge.in-process { background: #e6f4f1; color: #08796e; }
        .app-badge.offered { background: #ecfdf5; color: #059669; }
        .app-badge.rejected { background: #fee2e2; color: #b91c1c; }
        .app-date {
            font-size: 10px;
            color: var(--stu-muted);
            white-space: nowrap;
        }

        /* Drive cards */
        .drive-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
            gap: 14px;
        }
        .drive-card {
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: 10px;
            padding: 16px;
            display: flex;
            flex-direction: column;
            gap: 10px;
            transition: box-shadow 0.2s, border-color 0.2s;
        }
        .drive-card:hover {
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            border-color: var(--stu-teal);
        }
        .drive-header {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 10px;
        }
        .drive-company {
            font-size: 13px;
            font-weight: 700;
            color: var(--stu-text);
        }
        .drive-status {
            padding: 3px 8px;
            border-radius: 12px;
            font-size: 9px;
            font-weight: 700;
            white-space: nowrap;
        }
        .drive-status.scheduled { background: #fef3c7; color: #d97706; }
        .drive-status.open { background: #ecfdf5; color: #059669; }
        .drive-status.inprogress { background: #e0f2fe; color: #0369a1; }
        .drive-role { font-size: 12px; color: var(--stu-muted); }
        .drive-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            font-size: 10px;
            color: var(--stu-muted);
        }
        .drive-meta-item { display: flex; align-items: center; gap: 5px; }
        .drive-meta-item svg { width: 12px; height: 12px; stroke: currentColor; fill: none; stroke-width: 1.8; }
        .drive-eligibility {
            display: flex;
            flex-wrap: wrap;
            gap: 6px;
        }
        .eligibility-chip {
            padding: 3px 8px;
            border-radius: 4px;
            background: #f1f5f9;
            border: 1px solid var(--stu-border);
            font-size: 9px;
            font-weight: 600;
            color: #475569;
        }
        .eligibility-chip.cgpa { background: #fef3c7; border-color: #fcd34d; color: #b45309; }
        .eligibility-chip.batch { background: #e0f2fe; border-color: #bae6fd; color: #0369a1; }
        .eligibility-chip.dept { background: #e6f4f1; border-color: #a7f3d0; color: #065f46; }
        .drive-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding-top: 8px;
            border-top: 1px solid var(--stu-border);
            margin-top: auto;
        }
        .drive-link {
            font-size: 11px;
            font-weight: 600;
            color: var(--stu-teal);
            text-decoration: none;
        }
        .drive-link:hover { text-decoration: underline; }

        /* Quick actions */
        .quick-action-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
            gap: 12px;
        }
        .quick-action-btn {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 8px;
            padding: 18px 14px;
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: 10px;
            text-decoration: none;
            transition: all 0.15s;
        }
        .quick-action-btn:hover {
            border-color: var(--stu-teal);
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            transform: translateY(-2px);
        }
        .qa-icon { font-size: 22px; line-height: 1; }
        .quick-action-btn span:last-child {
            font-size: 11px;
            font-weight: 600;
            color: var(--stu-text);
            text-align: center;
        }

        /* Subject mastery */
        .mastery-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
            gap: 14px;
        }
        .mastery-card {
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: 10px;
            padding: 16px;
        }
        .mastery-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 12px;
        }
        .mastery-icon {
            width: 32px;
            height: 32px;
            border-radius: 8px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 16px;
        }
        .mastery-icon.tech { background: #e1faf4; color: var(--stu-teal); }
        .mastery-icon.quant { background: #e0faf6; color: #0369a1; }
        .mastery-icon.soft { background: #fff0f0; color: #db2777; }
        .mastery-card h3 { font-size: 11px; font-weight: 700; color: var(--stu-text); margin: 0; }
        .progress-row {
            display: flex;
            align-items: center;
            justify-content: space-between;
            font-size: 10px;
            font-weight: 600;
            color: var(--stu-muted);
            margin-bottom: 6px;
        }
        .progress-row strong { color: var(--stu-text); }
        .mastery-card:nth-child(2) .progress-row strong { color: #0369a1; }
        .mastery-card:nth-child(3) .progress-row strong { color: #db2777; }
        .progress-track {
            height: 6px;
            background: #e7eafe;
            border-radius: 8px;
            overflow: hidden;
        }
        .progress-fill {
            height: 100%;
            border-radius: 8px;
            transition: width 0.5s ease;
        }
        .mastery-card:nth-child(1) .progress-fill { background: var(--stu-teal); }
        .mastery-card:nth-child(2) .progress-fill { background: #0369a1; }
        .mastery-card:nth-child(3) .progress-fill { background: #db2777; }

        /* Empty states */
        .empty-state {
            text-align: center;
            padding: 40px 20px;
            color: var(--stu-muted);
        }
        .empty-state svg { width: 48px; height: 48px; margin-bottom: 12px; opacity: 0.5; }
        .empty-state h3 { font-size: 14px; font-weight: 700; color: var(--stu-text); margin: 0 0 6px; }
        .empty-state p { font-size: 11px; margin: 0 0 16px; }

        /* Profile completion */
        .profile-completion {
            display: flex;
            align-items: center;
            gap: 16px;
            padding: 16px;
            background: linear-gradient(135deg, #f0fdfa 0%, #e6f4f1 100%);
            border-radius: 10px;
            border: 1px solid #a7f3d0;
        }
        .completion-ring {
            width: 56px;
            height: 56px;
            flex-shrink: 0;
        }
        .completion-ring svg { width: 100%; height: 100%; transform: rotate(-90deg); }
        .completion-ring circle { fill: none; stroke-width: 5; }
        .completion-ring .ring-bg { stroke: #a7f3d0; }
        .completion-ring .ring-progress { stroke: var(--stu-teal); stroke-linecap: round; transition: stroke-dashoffset 0.5s ease; }
        .completion-text { flex: 1; }
        .completion-label { font-size: 11px; font-weight: 600; color: var(--stu-muted); text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 2px; }
        .completion-value { font-size: 22px; font-weight: 800; color: var(--stu-teal); }
        .completion-desc { font-size: 10px; color: var(--stu-muted); margin-top: 2px; }

        /* Resume status */
        .resume-status {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 16px;
            background: var(--stu-white);
            border: 1px solid var(--stu-border);
            border-radius: 10px;
        }
        .resume-info { display: flex; flex-direction: column; gap: 4px; }
        .resume-label { font-size: 11px; font-weight: 600; color: var(--stu-muted); text-transform: uppercase; letter-spacing: 0.5px; }
        .resume-value { font-size: 14px; font-weight: 700; color: var(--stu-text); }
        .resume-score { font-size: 11px; color: #059669; font-weight: 600; }
        .resume-action { font-size: 11px; font-weight: 600; color: var(--stu-teal); text-decoration: none; }
        .resume-action:hover { text-decoration: underline; }

        /* Responsive */
        @media (max-width: 760px) {
            .dashboard-stat-grid { grid-template-columns: repeat(2, 1fr); }
            .drive-grid { grid-template-columns: 1fr; }
            .quick-action-grid { grid-template-columns: repeat(2, 1fr); }
            .mastery-grid { grid-template-columns: 1fr; }
            .section-header { flex-direction: column; align-items: flex-start; }
        }
        @media (max-width: 480px) {
            .dashboard-stat-grid { grid-template-columns: 1fr; }
            .quick-action-grid { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="student-dashboard" style="padding: 0 18px 24px; max-width: 1400px; margin: 0 auto;">

    <section class="student-welcome">
        <h1>Welcome, <asp:Label ID="lblStudentName" runat="server" Text="Candidate" />!</h1>
        <p><asp:Label ID="lblWelcomeSubtitle" runat="server" Text="You have scheduled tests and AI interview modules ready." /></p>
    </section>

    <!-- Stat Cards Row -->
    <div class="dashboard-stat-grid">
        <article class="stat-card">
            <div class="stat-icon teal">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
            </div>
            <div class="stat-content">
                <div class="stat-label">Readiness Score</div>
                <div class="stat-value"><asp:Label ID="lblReadinessScore" runat="server" Text="--" />/100</div>
                <div class="stat-trend positive">Target: 75+</div>
            </div>
        </article>

        <article class="stat-card">
            <div class="stat-icon blue">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
            </div>
            <div class="stat-content">
                <div class="stat-label">Applications</div>
                <div class="stat-value"><asp:Label ID="lblTotalApplications" runat="server" Text="0" /></div>
                <div class="stat-trend neutral"><asp:Label ID="lblAppsTrend" runat="server" Text="0 shortlisted" /></div>
            </div>
        </article>

        <article class="stat-card">
            <div class="stat-icon green">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/></svg>
            </div>
            <div class="stat-content">
                <div class="stat-label">Mock Tests</div>
                <div class="stat-value"><asp:Label ID="lblTestsCompleted" runat="server" Text="0" /> Completed</div>
                <div class="stat-trend neutral">Avg: <asp:Label ID="lblAvgScore" runat="server" Text="0" />%</div>
            </div>
        </article>

        <article class="stat-card">
            <div class="stat-icon amber">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
            </div>
            <div class="stat-content">
                <div class="stat-label">Upcoming Drives</div>
                <div class="stat-value"><asp:Label ID="lblUpcomingDrives" runat="server" Text="0" /></div>
                <div class="stat-trend neutral"><asp:Label ID="lblDriveStatus" runat="server" Text="0 open" /></div>
            </div>
        </article>

        <article class="stat-card">
            <div class="stat-icon purple">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="15" rx="2"/><path d="m8 9-3 3 3 2m4 0 3-5m-9 12h10"/></svg>
            </div>
            <div class="stat-content">
                <div class="stat-label">Assessments</div>
                <div class="stat-value"><asp:Label ID="lblAssessmentsCompleted" runat="server" Text="0" /></div>
                <div class="stat-trend neutral"><asp:Label ID="lblInterviewCount" runat="server" Text="0" /> Interviews</div>
            </div>
        </article>
    </div>

    <div class="student-dashboard-grid" style="display: grid; grid-template-columns: minmax(0, 1.8fr) minmax(320px, 0.95fr); gap: 24px;">

        <!-- LEFT COLUMN -->
        <div class="student-primary-column" style="display: flex; flex-direction: column; gap: 20px; min-width: 0;">

            <!-- Profile Completion + Resume Status -->
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px;">
                <div class="profile-completion">
                    <div class="completion-ring">
                        <svg viewBox="0 0 56 56">
                            <circle class="ring-bg" cx="28" cy="28" r="25.5" />
                            <circle class="ring-progress" id="completionRing" cx="28" cy="28" r="25.5" stroke-dasharray="160" stroke-dashoffset="160" />
                        </svg>
                    </div>
                    <div class="completion-text">
                        <div class="completion-label">Profile Completion</div>
                        <div class="completion-value"><asp:Label ID="lblProfileCompletion" runat="server" Text="0%" /></div>
                        <div class="completion-desc"><asp:Label ID="lblProfileDesc" runat="server" Text="Complete your profile to improve visibility" /></div>
                    </div>
                </div>
                <div class="resume-status">
                    <div class="resume-info">
                        <span class="resume-label">Active Resume</span>
                        <span class="resume-value"><asp:Label ID="lblResumeName" runat="server" Text="Not uploaded" /></span>
                        <span class="resume-score"><asp:Label ID="lblResumeScore" runat="server" Text="ATS Score: --" /></span>
                    </div>
                    <a class="student-module-action" href="<%= ResolveUrl("~/Student/TestRunner.aspx?cat=Quant") %>">
                        Start Practice Test &rarr;
                    </a>
                </div>

                <div class="student-mastery-grid">

                    <article class="student-mastery-card">
                        <div class="student-mastery-title">
                            <span class="student-mastery-icon">&lt;&gt;</span>
                            <span>Technical Core</span>
                        </div>
                        <div class="student-progress-label">
                            <span>Progress</span>
                            <strong><asp:Label ID="lblTechMastery" runat="server" Text="68%" /></strong>
                        </div>
                        <div class="student-progress-track">
                            <div id="barTechMastery" runat="server" class="student-progress-fill" style="width:68%"></div>
                        </div>
                    </article>

                    <article class="student-mastery-card">
                        <div class="student-mastery-title">
                            <span class="student-mastery-icon">▦</span>
                            <span>Quantitative</span>
                        </div>
                        <div class="student-progress-label">
                            <span>Progress</span>
                            <strong><asp:Label ID="lblQuantMastery" runat="server" Text="42%" /></strong>
                        </div>
                        <div class="student-progress-track">
                            <div id="barQuantMastery" runat="server" class="student-progress-fill" style="width:42%"></div>
                        </div>
                    </article>

                    <article class="student-mastery-card">
                        <div class="student-mastery-title">
                            <span class="student-mastery-icon">♙</span>
                            <span>Interview &amp; Soft Skills</span>
                        </div>
                        <div class="student-progress-label">
                            <span>Progress</span>
                            <strong><asp:Label ID="lblSoftMastery" runat="server" Text="85%" /></strong>
                        </div>
                        <div class="student-progress-track">
                            <div id="barSoftMastery" runat="server" class="student-progress-fill" style="width:85%"></div>
                        </div>
                    </asp:Panel>
                </div>
            </section>

            <!-- Technical Skills -->
            <section class="section-card">
                <div class="section-header">
                    <h2 class="section-title">Technical Skills</h2>
                </div>
                <div class="student-skills-chips" style="display: flex; flex-wrap: wrap; gap: 8px;">
                    <asp:Repeater ID="rptSkills" runat="server">
                        <ItemTemplate>
                            <span class="student-skill-chip" style="padding: 5px 12px; border-radius: 20px; background: #e6f4f1; color: #08796e; font-size: 10px; font-weight: 600;"><%# Container.DataItem %></span>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="pnlNoSkills" runat="server" Visible="false">
                    <div class="empty-state" style="padding: 20px;">
                        <p style="margin:0; font-size:11px;">Add skills to your profile to enable personalized recommendations.</p>
                        <a href="<%= ResolveUrl("~/Student/EditProfile.aspx") %>" class="stu-btn-outline" style="margin-top:8px; display:inline-block; font-size:10px; padding:6px 12px;">Edit Profile →</a>
                    </div>
                </asp:Panel>
            </section>

        </div>

        <!-- Right column -->
        <aside class="student-secondary-column">

            <section class="student-resume-card">
                <h2>Build or Analyze Resume</h2>
                <p>Use Google Gemini AI to score your resume or create an ATS PDF.</p>
                <a class="student-resume-button" href="<%= ResolveUrl("~/Student/ResumeBuilder.aspx") %>" style="margin-bottom:8px;">
                    &#9998; &nbsp; Open AI Resume Builder
                </a>
                <a class="student-resume-button" href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>">
                    &#9654; &nbsp; Start AI Mock Interview
                </a>
            </section>

            <section class="student-calendar-card">

            <!-- Upcoming Placement Drives -->
            <section class="section-card">
                <div class="section-header">
                    <div>
                        <h2 class="section-title">Upcoming Placement Drives</h2>
                        <p class="section-subtitle">Apply before deadlines</p>
                    </div>
                    <a href="<%= ResolveUrl("~/Student/PlacementDrives.aspx") %>" class="section-action">View All →</a>
                </div>
                <div class="drive-grid">
                    <asp:Repeater ID="rptPlacementDrives" runat="server">
                        <ItemTemplate>
                            <a href='<%# ResolveUrl("~/Student/PlacementDriveDetails.aspx?id=" + Eval("DriveCode")) %>' class="drive-card" style="text-decoration:none; color:inherit;">
                                <div class="drive-header">
                                    <div>
                                        <div class="drive-company"><%# Eval("CompanyName") %></div>
                                        <div class="drive-role"><%# Eval("JobRole") %></div>
                                    </div>
                                    <span class="drive-status <%# Eval("DriveStatus").ToString().ToLower() %>"><%# Eval("DriveStatus") %></span>
                                </div>
                                <div class="drive-meta">
                                    <div class="drive-meta-item">
                                        <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
                                        <span><%# Eval("TimeWindow") %></span>
                                    </div>
                                    <div class="drive-meta-item">
                                        <svg viewBox="0 0 24 24"><path d="M21 10c0 7-9 13-9 13s9-6 9-13a9 9 0 0 0-9-9Z"/><circle cx="12" cy="10" r="3"/></svg>
                                        <span><%# Eval("Location") %></span>
                                    </div>
                                </div>
                                <div class="drive-eligibility">
                                    <span class="eligibility-chip cgpa">Min CGPA: <%# Eval("MinCgpa", "{0:F2}") %></span>
                                    <span class="eligibility-chip batch">Batch: <%# Eval("GraduationBatch") %></span>
                                    <span class="eligibility-chip dept">Openings: <%# Eval("Openings") %></span>
                                </div>
                                <div class="drive-footer">
                                    <span>CTC: <strong><%# Eval("PackageDisplay") %></strong></span>
                                    <span class="drive-link">View Details →</span>
                                </div>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="pnlNoDrives" runat="server" Visible="false">
                    <div class="empty-state">
                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>
                        <h3>No upcoming drives</h3>
                        <p>Check back later for new placement opportunities.</p>
                    </div>
                </asp:Panel>
            </section>

            <!-- Quick Actions -->
            <section class="section-card">
                <div class="section-header">
                    <h2 class="section-title">Quick Actions</h2>
                </div>
                <div class="quick-action-grid">
                    <a href="<%= ResolveUrl("~/Student/PlacementDrives.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">🏢</span>
                        <span>Browse Drives</span>
                    </a>
                    <a href="<%= ResolveUrl("~/Student/MyApplications.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">📋</span>
                        <span>My Applications</span>
                    </a>
                    <a href="<%= ResolveUrl("~/Student/MockTests.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">📝</span>
                        <span>Take Mock Test</span>
                    </a>
                    <a href="<%= ResolveUrl("~/Student/ResumeAnalyzer.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">📄</span>
                        <span>Analyze Resume</span>
                    </a>
                    <a href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">🎤</span>
                        <span>Interview Prep</span>
                    </a>
                    <a href="<%= ResolveUrl("~/Student/SkillGapAnalysis.aspx") %>" class="quick-action-btn">
                        <span class="qa-icon">📊</span>
                        <span>Skill Gap Analysis</span>
                    </a>
                </div>
            </section>

            <!-- Subject Mastery Progress -->
            <section class="section-card">
                <div class="section-header">
                    <h2 class="section-title">Subject Mastery</h2>
                </div>
                <div class="empty-state" style="padding:20px;">
                    <p style="margin:0; font-size:11px;">Subject mastery data is not available in the current database.</p>
                </div>
            </section>

        </aside>

    </div>

</div>

<script type="text/javascript">
    // Animate completion ring
    document.addEventListener('DOMContentLoaded', function() {
        var ring = document.getElementById('completionRing');
        var pctText = document.querySelector('[id*="lblProfileCompletion"]');
        if (ring && pctText) {
            var pct = parseInt(pctText.textContent) || 0;
            var circumference = 2 * Math.PI * 25.5;
            var offset = circumference - (pct / 100) * circumference;
            ring.style.strokeDashoffset = offset;
        }
    });
</script>

</asp:Content>
