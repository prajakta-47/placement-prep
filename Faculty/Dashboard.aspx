<%@ Page Title="Faculty Dashboard" Language="C#" MasterPageFile="~/Faculty.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="PlacementPrep.FacultyDashboard" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Batch Readiness | Faculty Portal</title>
    <style>
        /* Faculty Dashboard-specific styles */
        .faculty-dashboard {
            padding: 0 20px 24px;
            max-width: 1400px;
            margin: 0 auto;
        }

        .faculty-dashboard-heading {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 16px;
            margin-bottom: 24px;
            padding: 8px 0 4px;
        }
        .faculty-dashboard-heading h1 {
            font-size: 26px;
            font-weight: 800;
            color: var(--fac-text);
            margin: 0 0 4px;
            letter-spacing: -0.8px;
        }
        .faculty-dashboard-heading p {
            font-size: 12px;
            color: var(--fac-muted);
            margin: 0;
        }
        .faculty-export {
            height: 36px;
            padding: 0 16px;
            background: var(--fac-card);
            color: var(--fac-text);
            border: 1px solid var(--fac-border);
            border-radius: 8px;
            font-size: 11px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.15s;
        }
        .faculty-export:hover {
            border-color: var(--fac-teal);
            color: var(--fac-teal);
        }

        .faculty-dashboard-grid {
            display: grid;
            grid-template-columns: minmax(0, 1.8fr) minmax(320px, 0.95fr);
            gap: 24px;
        }

        /* Stat Cards */
        .faculty-metric-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }

        .faculty-metric-card {
            background: var(--fac-card);
            border: 1px solid var(--fac-border);
            border-radius: var(--radius);
            padding: 20px;
            display: flex;
            align-items: flex-start;
            gap: 14px;
            transition: box-shadow 0.2s, border-color 0.2s;
        }
        .faculty-metric-card:hover {
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            border-color: var(--fac-teal);
        }
        .faculty-metric-icon {
            width: 44px;
            height: 44px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }
        .faculty-metric-icon svg { width: 22px; height: 22px; }
        .faculty-metric-icon.teal { background: #e6f9f5; color: var(--fac-teal); }
        .faculty-metric-icon.green { background: #e6f4e6; color: #059669; }
        .faculty-metric-icon.blue { background: #e0f2fe; color: #0369a1; }
        .faculty-metric-icon.amber { background: #fff4e5; color: #d97706; }
        .faculty-metric-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            width: 100%;
            margin-bottom: 8px;
        }
        .faculty-tag {
            font-size: 10px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            color: var(--fac-teal);
        }
        .faculty-metric-value {
            font-size: 28px;
            font-weight: 800;
            color: var(--fac-text);
            line-height: 1.2;
            letter-spacing: -0.5px;
        }
        .faculty-metric-caption {
            font-size: 11px;
            color: var(--fac-muted);
            margin-top: 4px;
        }
        .faculty-metric-change {
            font-size: 10px;
            font-weight: 600;
            color: #059669;
            margin-top: 6px;
        }

        /* Section Cards */
        .faculty-panel {
            background: var(--fac-card);
            border: 1px solid var(--fac-border);
            border-radius: var(--radius);
            padding: 20px;
            margin-bottom: 20px;
        }
        .faculty-panel-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 16px;
            flex-wrap: wrap;
            gap: 12px;
        }
        .faculty-panel-heading h2 {
            font-size: 14px;
            font-weight: 700;
            color: var(--fac-text);
            margin: 0;
        }
        .faculty-panel-heading p {
            font-size: 11px;
            color: var(--fac-muted);
            margin: 2px 0 0;
        }
        .faculty-period,
        .faculty-view-all,
        .faculty-sync-label {
            font-size: 11px;
            font-weight: 600;
            color: var(--fac-teal);
            background: transparent;
            border: none;
            cursor: pointer;
            text-decoration: none;
            padding: 0;
        }
        .faculty-period:hover,
        .faculty-view-all:hover { text-decoration: underline; }

        /* Chart */
        .faculty-chart-box { margin-top: 8px; }
        .faculty-chart-legend {
            display: flex;
            gap: 16px;
            margin-bottom: 12px;
            font-size: 10px;
            color: var(--fac-muted);
        }
        .faculty-legend-item { display: flex; align-items: center; gap: 6px; }
        .faculty-legend-dot {
            width: 8px;
            height: 8px;
            border-radius: 50%;
            background: var(--fac-teal);
        }
        .faculty-legend-dot.benchmark { background: #94a3b8; }
        .faculty-chart {
            display: flex;
            align-items: flex-end;
            gap: 16px;
            height: 180px;
            padding: 0 8px;
        }
        .faculty-chart-column {
            flex: 1;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 8px;
        }
        .faculty-bar {
            width: 100%;
            background: var(--fac-teal);
            border-radius: 4px 4px 0 0;
            transition: height 0.5s ease;
        }
        .faculty-bar.benchmark {
            background: #94a3b8;
        }
        .faculty-chart-label {
            font-size: 10px;
            font-weight: 600;
            color: var(--fac-muted);
            text-align: center;
        }

        /* Timeline */
        .faculty-timeline { display: flex; flex-direction: column; gap: 16px; }
        .faculty-timeline-item {
            display: flex;
            gap: 12px;
            padding: 12px 0;
            border-bottom: 1px solid var(--fac-border);
        }
        .faculty-timeline-item:last-child { border-bottom: none; }
        .faculty-timeline-marker {
            width: 28px;
            height: 28px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            font-size: 12px;
            font-weight: 700;
        }
        .faculty-timeline-marker.complete { background: #ecfdf5; color: #059669; }
        .faculty-timeline-marker.pending { background: #fef3c7; color: #d97706; }
        .faculty-timeline-marker.info { background: #e0f2fe; color: #0369a1; }
        .faculty-activity-content { flex: 1; min-width: 0; }
        .faculty-activity-title {
            display: flex;
            align-items: baseline;
            gap: 8px;
            margin-bottom: 4px;
        }
        .faculty-activity-title strong { font-size: 12px; color: var(--fac-text); }
        .faculty-activity-title small { font-size: 10px; color: var(--fac-muted); }
        .faculty-activity-content p { margin: 0; font-size: 11px; color: var(--fac-muted); line-height: 1.5; }

        /* Readiness Card */
        .faculty-readiness-card {
            background: linear-gradient(135deg, #f0fdfa 0%, #e6f4f1 100%);
            border: 1px solid #a7f3d0;
            border-radius: var(--radius);
            padding: 20px;
            margin-bottom: 20px;
        }
        .faculty-readiness-label {
            font-size: 10px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            color: var(--fac-teal);
            margin-bottom: 8px;
        }
        .faculty-readiness-number {
            font-size: 36px;
            font-weight: 800;
            color: var(--fac-teal);
            line-height: 1.1;
        }
        .faculty-readiness-number span { color: var(--fac-muted); font-weight: 400; }
        .faculty-readiness-caption {
            font-size: 11px;
            color: var(--fac-muted);
            margin: 8px 0 12px;
        }
        .faculty-readiness-track {
            height: 8px;
            background: #a7f3d0;
            border-radius: 4px;
            overflow: hidden;
        }
        .faculty-readiness-fill {
            height: 100%;
            background: var(--fac-teal);
            border-radius: 4px;
            transition: width 0.5s ease;
        }

        /* Quick Actions */
        .faculty-quick-actions {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
            gap: 12px;
        }
        .faculty-quick-action {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 8px;
            padding: 18px 14px;
            background: var(--fac-card);
            border: 1px solid var(--fac-border);
            border-radius: 10px;
            text-decoration: none;
            transition: all 0.15s;
        }
        .faculty-quick-action:hover {
            border-color: var(--fac-teal);
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            transform: translateY(-2px);
        }
        .faculty-quick-icon {
            width: 40px;
            height: 40px;
            border-radius: 10px;
            background: #e6f9f5;
            color: var(--fac-teal);
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .faculty-quick-icon svg { width: 20px; height: 20px; }
        .faculty-quick-action span:last-child {
            font-size: 11px;
            font-weight: 600;
            color: var(--fac-text);
            text-align: center;
            line-height: 1.3;
        }

        /* Schedule List */
        .faculty-schedule-list { display: flex; flex-direction: column; gap: 8px; }
        .faculty-schedule-item {
            display: flex;
            gap: 12px;
            padding: 14px 16px;
            background: #fafafa;
            border: 1px solid var(--fac-border);
            border-radius: 8px;
            transition: all 0.15s;
        }
        .faculty-schedule-item:hover {
            background: #f5f5f5;
            border-color: var(--fac-teal);
        }
        .faculty-date-box {
            display: flex;
            flex-direction: column;
            align-items: center;
            min-width: 52px;
            padding: 8px 10px;
            background: var(--fac-teal);
            color: white;
            border-radius: 8px;
            text-align: center;
        }
        .faculty-date-box small { font-size: 10px; font-weight: 600; opacity: 0.9; }
        .faculty-date-box strong { font-size: 20px; font-weight: 800; line-height: 1; }
        .faculty-schedule-details { flex: 1; min-width: 0; }
        .faculty-schedule-details strong { font-size: 12px; color: var(--fac-text); }
        .faculty-schedule-details small { font-size: 10px; color: var(--fac-muted); }

        /* Empty State */
        .faculty-empty {
            text-align: center;
            padding: 32px 16px;
            color: var(--fac-muted);
        }
        .faculty-empty svg { width: 48px; height: 48px; margin-bottom: 12px; opacity: 0.5; }
        .faculty-empty h3 { font-size: 14px; font-weight: 700; color: var(--fac-text); margin: 0 0 6px; }
        .faculty-empty p { font-size: 11px; margin: 0; }

        /* Header Row with KPI */
        .faculty-header-row {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 16px;
            padding-bottom: 12px;
            border-bottom: 1px solid var(--fac-border);
        }
        .faculty-kpi-badge {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 6px 12px;
            background: #e6f9f5;
            color: var(--fac-teal);
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
        }

        /* Responsive */
        @media (max-width: 1024px) {
            .faculty-dashboard-grid { grid-template-columns: 1fr; }
        }
        @media (max-width: 760px) {
            .faculty-metric-grid { grid-template-columns: repeat(2, 1fr); }
            .faculty-quick-actions { grid-template-columns: repeat(2, 1fr); }
            .faculty-chart { height: 140px; }
        }
        @media (max-width: 480px) {
            .faculty-metric-grid { grid-template-columns: 1fr; }
            .faculty-quick-actions { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="faculty-dashboard">

    <!-- Header -->
    <div class="faculty-dashboard-heading">
        <div>
            <h1>Batch Readiness Overview</h1>
            <p>Current student and application data</p>
        </div>
        <button type="button" class="faculty-export" onclick="window.print()">⇩ Export Report</button>
    </div>

    <!-- KPI Cards -->
    <div class="faculty-metric-grid">
        <article class="faculty-metric-card">
            <div class="faculty-metric-top">
                <span class="faculty-metric-icon teal">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
                </span>
                <span class="faculty-tag">TOTAL STUDENTS</span>
            </div>
            <div class="faculty-metric-value"><asp:Label ID="lblTotalStudents" runat="server" Text="0" /></div>
            <div class="faculty-metric-caption">Enrolled Students</div>
        </article>

        <article class="faculty-metric-card">
            <div class="faculty-metric-top">
                <span class="faculty-metric-icon green">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>
                </span>
                <span class="faculty-tag">ELIGIBLE</span>
            </div>
            <div class="faculty-metric-value"><asp:Label ID="lblEligibleStudents" runat="server" Text="0" /></div>
            <div class="faculty-metric-caption">Eligible for Placement</div>
            <div class="faculty-metric-change">↗ From last assessment</div>
        </article>

        <article class="faculty-metric-card">
            <div class="faculty-metric-top">
                <span class="faculty-metric-icon blue">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="8"/><path d="m8.5 12 2.5 2.5 5-5"/></svg>
                </span>
                <span class="faculty-tag">PLACED</span>
            </div>
            <div class="faculty-metric-value"><asp:Label ID="lblPlacedStudents" runat="server" Text="0" /></div>
            <div class="faculty-metric-caption">Successfully Placed</div>
            <div class="faculty-metric-change">↗ This season</div>
        </article>

        <article class="faculty-metric-card">
            <div class="faculty-metric-top">
                <span class="faculty-metric-icon amber">
                    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/></svg>
                </span>
                <span class="faculty-tag">ACTIVE DRIVES</span>
            </div>
            <div class="faculty-metric-value"><asp:Label ID="lblActiveDrives" runat="server" Text="0" /></div>
            <div class="faculty-metric-caption">Current &amp; Upcoming</div>
        </article>
    </div>

    <div class="faculty-dashboard-grid">

        <!-- LEFT COLUMN -->
        <div class="faculty-left-column" style="display: flex; flex-direction: column; gap: 20px; min-width: 0;">

                <article class="faculty-metric-card">
                    <div class="faculty-metric-top">
                        <span class="faculty-metric-icon">
                            <svg viewBox="0 0 24 24" aria-hidden="true">
                                <circle cx="12" cy="12" r="8"/>
                                <path d="m8.5 12 2.5 2.5 5-5"/>
                            </svg>
                        </span>
                        <span class="faculty-tag">APTITUDE</span>
                    </div>
                    <div class="faculty-metric-value"><asp:Label ID="lblAptitudeAvg" runat="server" Text="78%" /></div>
                    <div class="faculty-metric-caption">Average Clear Rate</div>
                    <div class="faculty-metric-change">↗ Live cohort average</div>
                </article>

                <article class="faculty-metric-card">
                    <div class="faculty-metric-top">
                        <span class="faculty-metric-icon">
                            <svg viewBox="0 0 24 24" aria-hidden="true">
                                <path d="m8 8-4 4 4 4m8-8 4 4-4 4m-3-10-2 12"/>
                            </svg>
                        </span>
                        <span class="faculty-tag">TECHNICAL</span>
                    </div>
                    <div class="faculty-metric-value"><asp:Label ID="lblReadinessAvg" runat="server" Text="62%" /></div>
                    <div class="faculty-metric-caption">DSA Proficiency Level</div>
                    <div class="faculty-metric-change neutral">→ Stable performance</div>
                </article>

            </section>

            <!-- Department performance chart -->
            <section class="faculty-panel">
                <div class="faculty-panel-heading">
                    <div>
                        <h2>Department Performance Trends</h2>
                        <p>Assessment trend data is not stored in the current database.</p>
                    </div>
                </div>

                <div class="faculty-chart-box">
                    <div class="faculty-empty">No assessment trend data available.</div>
                </div>
            </section>

            <!-- Recent Batch Activity -->
            <section class="faculty-panel">
                <div class="faculty-panel-heading">
                    <h2>Application Status Summary</h2>
                    <span class="faculty-sync-label">Current database totals</span>
                </div>

                <div class="faculty-timeline">
                    <asp:Repeater ID="rptRecentLogs" runat="server">
                        <ItemTemplate>
                            <article class="faculty-timeline-item">
                                <span class="faculty-timeline-marker">&#10003;</span>
                                <div class="faculty-activity-content">
                                    <div class="faculty-activity-title">
                                        <strong><%# HttpUtility.HtmlEncode((string)Eval("EventName")) %></strong>
                                        <small><%# Eval("Timestamp", "{0:MMM dd, HH:mm}") %></small>
                                    </div>
                                    <p><%# HttpUtility.HtmlEncode((string)Eval("ActionSynopsis")) %></p>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </section>

        </div>

        <!-- RIGHT COLUMN -->
        <aside class="faculty-right-column" style="display: flex; flex-direction: column; gap: 20px; min-width: 0;">

            <!-- Placement Readiness -->
            <section class="faculty-readiness-card">
                <div class="faculty-readiness-label">READY FOR PLACEMENT</div>
                <div class="faculty-readiness-number"><asp:Label ID="lblReadyCount" runat="server" Text="142" /><span> / <asp:Label ID="lblTotalCohort" runat="server" Text="200" /></span></div>
                <div class="faculty-readiness-caption">Students crossing minimum threshold</div>
                <div class="faculty-readiness-track">
                    <div id="barReadyFill" runat="server" class="faculty-readiness-fill"></div>
                </div>
            </section>

            <!-- Quick Actions -->
            <section class="faculty-panel">
                <div class="faculty-panel-heading">
                    <h2>Quick Actions</h2>
                </div>

                <div class="faculty-quick-actions">
                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/PlacementDrives.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg>
                        </span>
                        <span>Schedule<br />Test</span>
                    </a>

                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/Announcements.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 14V9h4l9-4v13l-9-4z"/><path d="m8 14 2 6h4l-3-7m9-6 2-2m-2 7h3"/></svg>
                        </span>
                        <span>Announcement</span>
                    </a>

                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/Students.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="10" cy="9" r="4"/><path d="M3 20a7 7 0 0 1 12-5m2 2 4 4m-1-6a3 3 0 1 1-6 0 3 3 0 0 1 6 0z"/></svg>
                        </span>
                        <span>Find Student</span>
                    </a>

                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/BatchReports.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="4" y="3" width="16" height="18" rx="2"/><path d="M8 16v-4m4 4V7m4 9v-6"/></svg>
                        </span>
                        <span>Generate<br />Report</span>
                    </a>

                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/ApplicationManagement.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                        </span>
                        <span>Review<br />Applications</span>
                    </a>

                    <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/Notifications.aspx") %>">
                        <span class="faculty-quick-icon">
                            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 0 1-3.46 0"/></svg>
                        </span>
                        <span>Notifications</span>
                    </a>
                </div>
            </section>

            <!-- Upcoming Placement Drives -->
            <section class="faculty-panel">
                <div class="faculty-panel-heading">
                    <h2>Upcoming Placement Drives</h2>
                    <a class="faculty-view-all" href="<%= ResolveUrl("~/Faculty/PlacementDrives.aspx") %>">View All</a>
                </div>

                <div class="faculty-schedule-list">
                    <asp:Repeater ID="rptUpcomingDrives" runat="server">
                        <ItemTemplate>
                            <article class="faculty-schedule-item">
                                <div class="faculty-date-box">
                                    <small>DRIVE</small>
                                    <strong><%# Eval("DriveId") %></strong>
                                </div>
                                <div class="faculty-schedule-details">
                                    <strong><%# HttpUtility.HtmlEncode((string)Eval("CompanyName")) %> - <%# HttpUtility.HtmlEncode((string)Eval("JobTitle")) %></strong>
                                    <small>&#9719; <%# HttpUtility.HtmlEncode((string)Eval("EventDate")) %> &bull; <%# HttpUtility.HtmlEncode((string)Eval("TimeWindow")) %></small>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </section>

        </aside>

    </div>
</div>

</asp:Content>
