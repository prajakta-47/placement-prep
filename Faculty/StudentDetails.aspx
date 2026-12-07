<%@ Page Title="Student Details" Language="C#" MasterPageFile="~/Faculty.Master"
    AutoEventWireup="true" CodeBehind="StudentDetails.aspx.cs"
    Inherits="PlacementPrep.Faculty.StudentDetails" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <title>Student Details | Faculty Portal</title>
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="faculty-dashboard" style="display:flex; flex-direction:column; gap:16px;">

        <!-- Header -->
        <div class="faculty-dashboard-heading" style="margin-bottom:0; flex-wrap:wrap; gap:12px;">
            <div>
                <h1>
                    <asp:Label ID="lblStudentName" runat="server" Text="Student Name" />
                </h1>
                <p>
                    <asp:Label ID="lblRollNo" runat="server" Text="Roll No" /> &bull; 
                    <asp:Label ID="lblDepartment" runat="server" Text="Department" />
                </p>
            </div>
            <div style="display:flex; gap:8px; align-items:center;">
                <a href="<%= ResolveUrl("~/Faculty/Students.aspx") %>" class="btn-teal" style="background:#fff; color:var(--fac-teal); border:1px solid var(--fac-teal); height:34px; padding:0 14px; display:inline-flex; align-items:center; text-decoration:none; font-size:11px; font-weight:600;">&larr; Back to Cohort</a>
            </div>
        </div>

        <!-- Metric Cards -->
        <div class="faculty-metric-grid">
            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>
                    </span>
                    <span class="faculty-tag">READINESS INDEX</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblReadinessIndex" runat="server" Text="0%" /></div>
                <div class="faculty-metric-caption">Placement Readiness</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="15" rx="2"/><path d="m8 9-3 3 3 2m4 0 3-5m-9 12h10"/></svg>
                    </span>
                    <span class="faculty-tag">CODING SOLVED</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblCodingSolved" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">Problems Completed</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/></svg>
                    </span>
                    <span class="faculty-tag">ATS SCORE</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblAtsScore" runat="server" Text="0%" /></div>
                <div class="faculty-metric-caption">Resume Match Quality</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>
                    </span>
                    <span class="faculty-tag">APPLICATIONS</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblTotalApplications" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">Placement Drive Applications</div>
            </article>
        </div>

        <!-- Main Content Grid -->
        <div style="display:grid; grid-template-columns: 1fr 340px; gap: 20px;">

            <!-- Left Column -->
            <div style="display:flex; flex-direction:column; gap:16px;">

                <!-- Profile Overview -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Profile Overview</h2>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Full Name</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailName" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Roll Number</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailRollNo" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Email</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailEmail" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Phone</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailPhone" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">CGPA</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailCgpa" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Batch</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailBatch" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Readiness Status</label>
                            <span class="faculty-badge" style="font-size:10px; padding:3px 8px; border-radius:4px; font-weight:700;"><asp:Label ID="lblDetailStatus" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Target Role</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailTargetRole" runat="server" /></strong>
                        </div>
                    </div>

                </section>

                <!-- Technical Skills -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Technical Skills</h2>
                    </div>
                    <div style="margin-top: 12px; display:flex; flex-wrap:wrap; gap:6px;">
                        <asp:Repeater ID="rptSkills" runat="server">
                            <ItemTemplate>
                                <span class="faculty-badge" style="background:#e0f2fe; color:#0369a1; font-size:10px; padding:3px 8px; border-radius:4px; font-weight:600;"><%# Container.DataItem %></span>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </section>

                <!-- Mock Test Performance -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Mock Test Performance</h2>
                    </div>

                    <table class="fac-table" style="margin-top:12px;">
                        <thead>
                            <tr>
                                <th>Test Name</th>
                                <th>Category</th>
                                <th>Score</th>
                                <th>Percentile</th>
                                <th>Date</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptTests" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><strong><%# Eval("TestName") %></strong></td>
                                        <td><span class="faculty-badge" style="background:#e6f9f5; color:#00685e;"><%# Eval("Category") %></span></td>
                                        <td><%# Eval("Score", "{0:F1}") %>%</td>
                                        <td><%# Eval("Percentile") %>th</td>
                                        <td><%# Eval("TestDate", "{0:MMM dd, yyyy}") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>

                </section>

                <!-- Applications -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Placement Applications</h2>
                    </div>

                    <table class="fac-table" style="margin-top:12px;">
                        <thead>
                            <tr>
                                <th>Company</th>
                                <th>Role</th>
                                <th>Status</th>
                                <th>Stage</th>
                                <th>Applied</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptApplications" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><strong><%# Eval("CompanyName") %></strong></td>
                                        <td><%# Eval("JobRole") %></td>
                                        <td>
                                            <span class='<%# "faculty-badge " + Eval("ApplicationStatus").ToString().ToLower() %>' style="font-size:10px; padding:2px 8px; border-radius:4px; font-weight:600;">
                                                <%# Eval("ApplicationStatus") %>
                                            </span>
                                        </td>
                                        <td><%# Eval("RecruitmentStage") %></td>
                                        <td><%# Eval("AppliedDate", "{0:MMM dd, yyyy}") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>

                </section>

            </div>

            <!-- Right Column -->
            <aside style="display:flex; flex-direction:column; gap:16px;">

                <!-- Quick Actions -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Quick Actions</h2>
                    </div>
                    <div class="faculty-quick-actions" style="margin-top:12px;">
                        <a class="faculty-quick-action" href="javascript:void(0);" onclick="alert('Schedule interview functionality to be implemented')">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/></svg></span>
                            <span>Schedule<br />Interview</span>
                        </a>
                        <a class="faculty-quick-action" href="javascript:void(0);" onclick="alert('Send message functionality to be implemented')">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><path d="M4 14V9h4l9-4v13l-9-4z"/><path d="m8 14 2 6h4l-3-7m9-6 2-2m-2 7h3"/></svg></span>
                            <span>Send<br />Message</span>
                        </a>
                        <a class="faculty-quick-action" href="javascript:void(0);" onclick="alert('View resume functionality to be implemented')">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg></span>
                            <span>View<br />Resume</span>
                        </a>
                        <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/Students.aspx") %>">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><circle cx="10" cy="9" r="4"/><path d="M3 20a7 7 0 0 1 12-5m2 2 4 4m-1-6a3 3 0 1 1-6 0 3 3 0 0 1 6 0z"/></svg></span>
                            <span>Back to<br />Cohort</span>
                        </a>
                    </div>
                </section>

                <!-- Progress Indicators -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Competency Breakdown</h2>
                    </div>
                    <div style="margin-top: 12px; display:flex; flex-direction:column; gap:12px;">
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>Data Structures &amp; Algorithms</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompDSA" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barDSA" runat="server" style="width:0%"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>System Design</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompSD" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barSD" runat="server" style="width:0%"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>DBMS &amp; SQL</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompDBMS" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barDBMS" runat="server" style="width:0%"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>Communication</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompComm" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barComm" runat="server" style="width:0%"></div>
                            </div>
                        </div>
                    </div>
                </section>

                <!-- Resume Analysis Link -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>AI Analysis</h2>
                    </div>
                    <div style="margin-top: 12px;">
                        <a href="javascript:void(0);" class="btn-teal" style="width:100%; display:flex; align-items:center; justify-content:center; gap:8px; text-decoration:none;" onclick="alert('AI Resume Analysis for this student to be implemented')">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 3a7 7 0 0 0-4 12.7V19h8v-3.3A7 7 0 0 0 12 3z"/><path d="M9 22h6m-3-15v5m-2-2h4"/></svg>
                            <span>View AI Resume Analysis</span>
                        </a>
                    </div>
                </section>

            </aside>

        </div>

    </div>
</asp:Content>