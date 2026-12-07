<%@ Page Title="Platform Overview" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs"
    Inherits="PlacementPrep.AdminDashboard" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Admin Dashboard-specific styles */
        .dashboard-page {
            padding: 0 24px 24px;
            max-width: 1600px;
            margin: 0 auto;
        }

        .command-label {
            font-size: 10px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: var(--admin-muted);
            margin-bottom: 12px;
        }
        .command-label span { font-weight: 400; color: var(--admin-muted); opacity: 0.7; }

        .dashboard-heading-row {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 16px;
            margin-bottom: 24px;
            padding-bottom: 16px;
            border-bottom: 1px solid var(--admin-border);
        }
        .dashboard-heading h1 {
            font-size: 26px;
            font-weight: 800;
            color: var(--admin-ink);
            margin: 0 0 4px;
            letter-spacing: -0.8px;
        }
        .dashboard-heading p {
            font-size: 12px;
            color: var(--admin-muted);
            margin: 0;
            max-width: 600px;
        }
        .heading-actions { display: flex; gap: 10px; flex-wrap: wrap; }
        .action-button {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 16px;
            border-radius: 8px;
            font-size: 11px;
            font-weight: 600;
            text-decoration: none;
            transition: all 0.15s;
            border: 1px solid var(--admin-border);
            background: var(--admin-card);
            color: var(--admin-ink);
        }
        .action-button:hover {
            border-color: var(--admin-teal);
            color: var(--admin-teal);
        }
        .action-button.primary {
            background: var(--admin-teal);
            border-color: var(--admin-teal);
            color: white;
        }
        .action-button.primary:hover {
            background: var(--admin-teal-dark);
            border-color: var(--admin-teal-dark);
        }

        .dashboard-grid {
            display: grid;
            grid-template-columns: minmax(0, 1.8fr) minmax(340px, 0.95fr);
            gap: 24px;
        }

        /* Metric Cards */
        .metric-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }

        .metric-card {
            background: var(--admin-card);
            border: 1px solid var(--admin-border);
            border-radius: var(--radius);
            padding: 20px;
            display: flex;
            align-items: flex-start;
            gap: 14px;
            transition: box-shadow 0.2s, border-color 0.2s;
        }
        .metric-card:hover {
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            border-color: var(--admin-teal);
        }
        .metric-icon {
            width: 44px;
            height: 44px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }
        .metric-icon svg { width: 22px; height: 22px; }
        .metric-icon.teal { background: #e6f9f5; color: var(--admin-teal); }
        .metric-icon.green { background: #e6f4e6; color: #059669; }
        .metric-icon.blue { background: #e0f2fe; color: #0369a1; }
        .metric-icon.amber { background: #fff4e5; color: #d97706; }
        .metric-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            width: 100%;
            margin-bottom: 8px;
        }
        .metric-label {
            font-size: 10px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            color: var(--admin-teal);
        }
        .metric-value {
            font-size: 28px;
            font-weight: 800;
            color: var(--admin-ink);
            line-height: 1.2;
            letter-spacing: -0.5px;
        }
        .metric-change {
            font-size: 11px;
            color: var(--admin-muted);
            margin-top: 4px;
        }
        .metric-change strong { color: var(--admin-teal); }

        /* Panels */
        .panel {
            background: var(--admin-card);
            border: 1px solid var(--admin-border);
            border-radius: var(--radius);
            padding: 20px;
            margin-bottom: 20px;
        }
        .panel-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 16px;
            flex-wrap: wrap;
            gap: 12px;
        }
        .panel-heading h2 {
            font-size: 14px;
            font-weight: 700;
            color: var(--admin-ink);
            margin: 0;
        }
        .panel-heading p { font-size: 11px; color: var(--admin-muted); margin: 2px 0 0; }
        .table-link {
            font-size: 11px;
            font-weight: 600;
            color: var(--admin-teal);
            text-decoration: none;
        }
        .table-link:hover { text-decoration: underline; }

        /* Chart */
        .chart-legend {
            display: flex;
            gap: 16px;
            margin-bottom: 12px;
            font-size: 10px;
            color: var(--admin-muted);
        }
        .chart-legend span { display: flex; align-items: center; gap: 6px; }
        .legend-dot { width: 8px; height: 8px; border-radius: 50%; background: var(--admin-teal); }
        .legend-dot.mint { background: #42dca8; }
        .year-filter { margin-left: auto; font-size: 10px; color: var(--admin-muted); }
        .chart-area { height: 220px; }
        .chart-stats {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 12px;
            margin-top: 16px;
            padding-top: 16px;
            border-top: 1px solid var(--admin-border);
        }
        .chart-stat {
            text-align: center;
            padding: 12px;
            background: #f8fafc;
            border-radius: 8px;
        }
        .chart-stat span { display: block; font-size: 10px; font-weight: 600; color: var(--admin-muted); text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 4px; }
        .chart-stat strong { font-size: 18px; font-weight: 700; color: var(--admin-ink); }

        /* Drives Table */
        .drives-table { width: 100%; border-collapse: collapse; font-size: 12px; }
        .drives-table th {
            text-align: left;
            padding: 12px 16px;
            background: #f8fafc;
            color: var(--admin-muted);
            font-weight: 600;
            font-size: 10px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border-bottom: 1px solid var(--admin-border);
        }
        .drives-table td {
            padding: 14px 16px;
            border-bottom: 1px solid #f1f5f9;
            vertical-align: middle;
        }
        .drives-table tr:hover { background: #f9fbfb; }
        .drive-logo {
            width: 32px;
            height: 32px;
            border-radius: 8px;
            background: #e6f4f1;
            color: var(--admin-teal);
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-weight: 800;
            font-size: 12px;
            margin-right: 10px;
        }
        .drive-name { font-weight: 700; color: var(--admin-ink); }
        .drive-description { display: block; font-size: 11px; color: var(--admin-muted); margin-top: 2px; }
        .status-badge {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
        }
        .status-badge i { width: 6px; height: 6px; border-radius: 50%; background: currentColor; }
        .status-badge.open { background: #ecfdf5; color: #059669; }
        .status-badge.upcoming { background: #fef3c7; color: #d97706; }
        .status-badge.completed { background: #f1f0f8; color: #4b5569; }
        .status-badge.closed { background: #fee2e2; color: #b91c1c; }
        .status-badge.draft { background: #f1f5f9; color: #64748b; }
        .cgpa-badge {
            display: inline-block;
            padding: 2px 8px;
            border-radius: 12px;
            font-size: 10px;
            font-weight: 700;
            background: #fef3c7;
            color: #b45309;
        }
        .cgpa-badge.cgpa-high { background: #ecfdf5; color: #059669; }
        .qb-usage-count { font-size: 11px; color: var(--admin-muted); font-weight: 600; }
        .qb-code { font-family: monospace; font-size: 11px; color: var(--admin-teal); font-weight: 700; }
        .text-muted { color: var(--admin-muted); }
        .users-actions { display: flex; gap: 12px; }
        .users-actions .table-link { font-size: 11px; }

        /* Right Column Panels */
        .health-list { display: flex; flex-direction: column; gap: 10px; }
        .health-row {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 12px 14px;
            background: #f8fafc;
            border: 1px solid var(--admin-border);
            border-radius: 8px;
        }
        .health-icon {
            width: 36px;
            height: 36px;
            border-radius: 8px;
            background: white;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }
        .health-icon svg { width: 18px; height: 18px; }
        .health-name { flex: 1; font-size: 12px; font-weight: 500; color: var(--admin-ink); }
        .status-badge.good { background: #ecfdf5; color: #059669; }
        .status-badge.info { background: #e0f2fe; color: #0369a1; }
        .provision-box {
            margin-top: 16px;
            padding: 12px 14px;
            background: #f0fdfa;
            border: 1px solid #a7f3d0;
            border-radius: 8px;
            font-size: 11px;
            color: var(--admin-ink);
        }
        .provision-status { color: var(--admin-teal); font-weight: 700; margin-left: 8px; }

        /* Activity List */
        .activity-list { display: flex; flex-direction: column; gap: 12px; }
        .activity-item {
            padding: 12px 14px;
            background: #f8fafc;
            border: 1px solid var(--admin-border);
            border-radius: 8px;
        }
        .activity-title { font-size: 12px; font-weight: 500; color: var(--admin-ink); margin-bottom: 4px; }
        .activity-meta { display: flex; gap: 12px; font-size: 10px; color: var(--admin-muted); }
        .activity-tag {
            padding: 2px 6px;
            border-radius: 4px;
            background: var(--admin-teal);
            color: white;
            font-size: 9px;
            font-weight: 600;
        }
        .audit-button {
            width: 100%;
            margin-top: 12px;
            padding: 10px;
            background: transparent;
            border: 1px solid var(--admin-border);
            border-radius: 8px;
            font-size: 11px;
            font-weight: 600;
            color: var(--admin-teal);
            cursor: pointer;
            transition: all 0.15s;
        }
        .audit-button:hover {
            border-color: var(--admin-teal);
            background: #f0fdfa;
        }

        /* SLA Badge */
        .sla-badge {
            font-size: 10px;
            font-weight: 700;
            padding: 3px 8px;
            background: #ecfdf5;
            color: #059669;
            border-radius: 12px;
        }

        /* No Data */
        .no-data-message { text-align: center; padding: 32px 16px; color: var(--admin-muted); }

        /* Responsive */
        @media (max-width: 1100px) {
            .dashboard-grid { grid-template-columns: 1fr; }
        }
        @media (max-width: 760px) {
            .metric-grid { grid-template-columns: repeat(2, 1fr); }
            .chart-stats { grid-template-columns: 1fr; }
            .heading-actions { width: 100%; }
            .action-button { flex: 1; justify-content: center; }
        }
        @media (max-width: 480px) {
            .metric-grid { grid-template-columns: 1fr; }
            .drives-table { font-size: 11px; }
            .drives-table th, .drives-table td { padding: 10px 8px; }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="dashboard-page">

    <div class="command-label">
        INSTITUTIONAL COMMAND <span>- Real-time Telemetry</span>
    </div>

    <div class="dashboard-heading-row">
        <div class="dashboard-heading">
            <h1>Platform Overview</h1>
            <p>Monitor real-time platform activity, examine student cohort velocity, review assessment loads, and audit system integrity across campus drives.</p>
        </div>
        <div class="heading-actions">
            <a class="action-button" href="<%= ResolveUrl("~/Admin/Reports.aspx") %>">
                <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                    <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path>
                    <polyline points="7 10 12 15 17 10"></polyline>
                    <line x1="12" y1="15" x2="12" y2="3"></line>
                </svg>View Reports
            </a>
            <a class="action-button primary" href="<%= ResolveUrl("~/Admin/ManageDrives.aspx") %>">
                <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                    <line x1="12" y1="5" x2="12" y2="19"></line>
                    <line x1="5" y1="12" x2="19" y2="12"></line>
                </svg>New Placement Drive
            </a>
        </div>
    </div>

    <div class="dashboard-grid">

        <!-- LEFT COLUMN -->
        <div class="dashboard-left" style="display: flex; flex-direction: column; gap: 20px; min-width: 0;">

            <!-- Summary Cards -->
            <div class="metric-grid">
                <div class="metric-card">
                    <div class="metric-top">
                        <span class="metric-label">TOTAL STUDENTS</span>
                        <span class="metric-icon teal">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
                        </span>
                    </div>
                    <div class="metric-value"><asp:Label ID="lblTotalUsers" runat="server" Text="0" /></div>
                    <div class="metric-change"><strong>Live</strong> from database</div>
                </div>

                <div class="metric-card">
                    <div class="metric-top">
                        <span class="metric-label">TOTAL FACULTY</span>
                        <span class="metric-icon green">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M22 10v6M2 10l10-5 10 5-10 5z"></path><path d="M6 12v5c3 3 9 3 12 0v-5"></path></svg>
                        </span>
                    </div>
                    <div class="metric-value"><asp:Label ID="lblActiveStudents" runat="server" Text="0" /></div>
                    <div class="metric-change"><strong>Live</strong> from database</div>
                </div>

                <div class="metric-card">
                    <div class="metric-top">
                        <span class="metric-label">TOTAL COMPANIES</span>
                        <span class="metric-icon blue">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"></path><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"></path></svg>
                        </span>
                    </div>
                    <div class="metric-value"><asp:Label ID="lblTotalQuestions" runat="server" Text="0" /></div>
                    <div class="metric-change"><strong>Live</strong> from database</div>
                </div>

                <div class="metric-card">
                    <div class="metric-top">
                        <span class="metric-label">PLACEMENT DRIVES</span>
                        <span class="metric-icon amber">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="9 11 12 14 22 4"></polyline><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"></path></svg>
                        </span>
                    </div>
                    <div class="metric-value"><asp:Label ID="lblActiveTests" runat="server" Text="0" /></div>
                    <div class="metric-change"><strong>Live</strong> from database</div>
                </div>

                <div class="metric-card">
                    <div class="metric-top">
                        <span class="metric-label">APPLICATIONS</span>
                        <span class="metric-icon amber" aria-hidden="true">↗</span>
                    </div>
                    <div class="metric-value"><asp:Label ID="lblTotalApplications" runat="server" Text="0" /></div>
                    <div class="metric-change"><strong>Live</strong> from database</div>
                </div>
            </div>

            <!-- Activity Chart -->
            <section class="panel">
                <div class="panel-heading">
                    <div>
                        <h2>Platform Activity &amp; Assessment Trends</h2>
                        <p>Trend data is not available in the current database.</p>
                    </div>
                </div>

                <div class="chart-area">
                    <div class="no-data-message">No activity trend records are available.</div>
                </div>
            </section>

            <!-- Placement Drives -->
            <section class="panel">
                <div class="panel-heading">
                    <div>
                        <h2>Recent Placement Drives</h2>
                        <p>Cohorts currently deployed or queued for company intake</p>
                    </div>
                    <a class="table-link" href="<%= ResolveUrl("~/Admin/PlacementDrives.aspx") %>">View All Drives &rarr;</a>
                </div>

                <div class="table-scroll">
                    <table class="drives-table">
                        <thead>
                            <tr>
                                <th>DRIVE NAME &amp; COMPANY</th>
                                <th>BATCH</th>
                                <th>ENROLLED</th>
                                <th>DATE WINDOW</th>
                                <th>STATUS</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptPlacementDrives" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <span class="drive-logo"><%# Eval("CompanyName").ToString().Substring(0, Math.Min(2, Eval("CompanyName").ToString().Length)).ToUpper() %></span>
                                            <span class="drive-name"><%# Eval("JobTitle") %></span>
                                            <span class="drive-description"><%# Eval("CompanyName") %></span>
                                        </td>
                                        <td><%# Eval("GraduationBatch") %></td>
                                        <td><%# Eval("RegisteredStudents", "{0} Students") %></td>
                                        <td><%# Convert.ToDateTime(Eval("EventDate")).ToString("MMM dd") %></td>
                                        <td><span class="status-badge <%# Eval("DriveStatus").ToString().ToLower() %>"><%# Eval("DriveStatus") %></span></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlNoDrives" runat="server" Visible="false" class="no-data-message">
                    No upcoming drives scheduled.
                </asp:Panel>
            </section>

        </div>

        <!-- RIGHT COLUMN -->
        <div class="dashboard-right" style="display: flex; flex-direction: column; gap: 20px; min-width: 0;">

            <section class="panel">
                <div class="panel-heading">
                    <h2>
                        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="2" y="2" width="20" height="8" rx="2" ry="2"></rect><rect x="2" y="14" width="20" height="8" rx="2" ry="2"></rect><line x1="6" y1="6" x2="6.01" y2="6"></line><line x1="6" y1="18" x2="6.01" y2="18"></line></svg>System Health
                    </h2>
                </div>

                <div class="health-list">
                    <div class="health-row">
                        <span class="health-name">Database connection</span>
                        <span class="status-badge good"><asp:Label ID="lblDatabaseStatus" runat="server" Text="Operational" /></span>
                    </div>
                </div>
            </section>

            <section class="panel">
                <div class="panel-heading">
                    <h2>
                        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"></circle><polyline points="12 6 12 12 16 14"></polyline></svg>Recent Admin Activity
                    </h2>
                    <a class="table-link" href="<%= ResolveUrl("~/Admin/SystemLogs.aspx") %>">View Audit Trail</a>
                </div>

                <div class="activity-list">
                    <asp:Repeater ID="rptAdminActivity" runat="server">
                        <ItemTemplate>
                            <div class="activity-item">
                                <div class="activity-title"><%# Server.HtmlEncode(Convert.ToString(Eval("Message"))) %></div>
                                <div class="activity-meta">
                                    <span><%# Eval("Timestamp", "{0:MMM dd, yyyy HH:mm}") %></span>
                                    <span class="activity-tag"><%# Server.HtmlEncode(Convert.ToString(Eval("Module"))) %></span>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoAdminActivity" runat="server" Visible="false" CssClass="no-data-message">
                        No administrative audit events are recorded.
                    </asp:Panel>
                </div>
            </section>

        </div>
    </div>
</div>

</asp:Content>
