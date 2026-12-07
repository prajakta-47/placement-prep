<%@ Page Title="Placement Drive Details" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="PlacementDriveDetails.aspx.cs"
    Inherits="PlacementPrep.PlacementDriveDetails" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Placement Drive Details | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-drive-details-container">

        <!-- Header -->
        <header class="student-aptitude-header">
            <div>
                <div class="student-analyzer-tag" style="margin-bottom:4px;">
                    <span class="tag-dot"></span>
                    <span>PLACEMENT DRIVE &bull; DETAILED VIEW</span>
                </div>
                <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; letter-spacing:-0.5px;">
                    <asp:Label ID="lblJobRole" runat="server" Text="Job Role" />
                </h1>
                <p style="margin:0; font-size:11px; color:#64748b;">
                    <asp:Label ID="lblCompanyName" runat="server" Text="Company Name" /> &bull; 
                    <asp:Label ID="lblDriveCode" runat="server" Text="DRIVE-000" />
                </p>
            </div>
            <div style="display:flex; align-items:center; gap:8px;">
                <a href="<%= ResolveUrl("~/Student/PlacementDrives.aspx") %>" class="stu-btn-outline" style="padding:6px 12px; font-size:10px; text-decoration:none;">&larr; Back to Drives</a>
                <asp:LinkButton ID="btnApply" runat="server" CssClass="stu-btn-primary" OnClick="btnApply_Click" style="padding:6px 12px; font-size:10px; text-decoration:none;" Visible="false">Apply Now &rarr;</asp:LinkButton>
            </div>
        </header>

        <!-- Status & Quick Info -->
        <div style="display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:12px; margin-bottom:20px; padding: 12px 16px; background:#fff; border:1px solid #eeedf5; border-radius:10px;">
            <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                <span class="drive-status" id="statusBadge" runat="server">
                    <asp:Label ID="lblStatus" runat="server" Text="Open" />
                </span>
                <span style="font-size:11px; color:#64748b;">
                    Applications: <strong><asp:Label ID="lblApplicationsOpen" runat="server" Text="Open" /></strong>
                </span>
            </div>
            <div style="display:flex; gap:8px; flex-wrap:wrap;">
                <a href="<%= ResolveUrl("~/Student/MyApplications.aspx") %>" class="stu-btn-outline" style="font-size:10px; padding:4px 10px; text-decoration:none;">My Applications</a>
            </div>
        </div>

        <!-- Main Content Grid -->
        <div class="student-analyzer-grid" style="grid-template-columns: 1fr 360px; gap: 20px;">

            <!-- Left Column -->
            <div class="student-analyzer-main">
                
                <!-- About the Drive -->
                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="10"/><path d="M12 16v-4"/><path d="M12 8h.01"/></svg>
                            <span>About This Drive</span>
                        </h3>
                    </div>

                    <div style="margin-top: 12px;">
                        <p style="font-size:11px; color:#475569; line-height:1.6;"><asp:Label ID="lblDescription" runat="server" Text="Detailed job description and role responsibilities will be displayed here." /></p>
                    </div>

                </section>

                <!-- Key Details Grid -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"/><line x1="9" y1="9" x2="15" y2="15"/><line x1="15" y1="9" x2="9" y2="15"/></svg>
                            <span>Key Details</span>
                        </h3>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Company</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailCompany" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Job Role</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailJobRole" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Code</label>
                            <span class="student-pill-count"><asp:Label ID="lblDetailDriveCode" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Status</label>
                            <span class="drive-status" style="font-size:10px; padding:3px 8px;"><asp:Label ID="lblDetailDriveStatus" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Date</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailDriveDate" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Application Deadline</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailDeadline" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Time Window</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailTimeWindow" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Location</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailLocation" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Work Locations</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailWorkLocations" runat="server" /></strong>
                        </div>
                    </div>

                </section>

                <!-- Eligibility Criteria -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>
                            <span>Eligibility Criteria</span>
                        </h3>
                    </div>

                    <div style="margin-top: 12px;">
                        <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 12px;">
                            <div class="eligibility-chip cgpa">Min CGPA: <asp:Label ID="lblDetailMinCgpa" runat="server" /></div>
                            <div class="eligibility-chip batch">Batch: <asp:Label ID="lblDetailBatch" runat="server" /></div>
                            <div class="eligibility-chip dept">Dept: <asp:Label ID="lblDetailDept" runat="server" /></div>
                        </div>
                        <div style="margin-top: 12px; padding-top: 12px; border-top: 1px solid #eeedf5;">
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:8px;">Eligible Departments</label>
                            <div style="display:flex; flex-wrap:wrap; gap:6px;">
                                <asp:Repeater ID="rptEligibleDepts" runat="server">
                                    <ItemTemplate>
                                        <span class="student-pill-count"><%# Container.DataItem %></span>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>

                </section>

                <!-- Recruitment Process -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/></svg>
                            <span>Recruitment Process</span>
                        </h3>
                    </div>

                    <div style="margin-top: 12px;">
                        <div class="student-timeline">
                            <asp:Repeater ID="rptStages" runat="server">
                                <ItemTemplate>
                                    <div class="student-timeline-item">
                                        <div class="student-timeline-dot" style='background: <%# Eval("IsCompleted").ToString() == "True" ? "#08796e" : "#cbd5e1" %>'></div>
                                        <div class="student-timeline-content">
                                            <strong><%# Eval("StageName") %></strong>
                                            <small><%# Eval("StageOrder") %></small>
                                            <p><%# Eval("Description") %></p>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                </section>

                <!-- Compensation & Benefits -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/></svg>
                            <span>Compensation &amp; Benefits</span>
                        </h3>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">CTC Package</label>
                            <strong style="font-size:18px; font-weight:800; color:#08796e;"><asp:Label ID="lblDetailPackage" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Openings</label>
                            <strong style="font-size:18px; font-weight:800; color:var(--stu-text);"><asp:Label ID="lblDetailOpenings" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Bond Details</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailBond" runat="server" Text="No service bond" /></strong>
                        </div>
                    </div>

                </section>

            </div>

            <!-- Right Column -->
            <aside class="student-analyzer-side">

                <!-- Quick Apply Card -->
                <section class="student-extracted-card" style="background: linear-gradient(135deg, #08796e 0%, #00574f 100%); color: white;">
                    <div style="padding: 20px;">
                        <h3 style="margin:0 0 8px; font-size:16px; font-weight:800;">Ready to Apply?</h3>
                        <p style="margin:0 0 16px; font-size:11px; opacity:0.9;">Submit your application for this placement drive.</p>
                        <asp:LinkButton ID="btnQuickApply" runat="server" CssClass="stu-btn-primary" OnClick="btnApply_Click" style="width:100%; display:flex; align-items:center; justify-content:center; gap:8px; padding:12px; font-size:11px; text-decoration:none; background:#16b5a3; color:#004e47 !important;" Visible="false">Apply Now &rarr;</asp:LinkButton>
                        <asp:LinkButton ID="btnAlreadyApplied" runat="server" CssClass="stu-btn-outline" style="width:100%; display:flex; align-items:center; justify-content:center; gap:8px; padding:12px; font-size:11px; text-decoration:none; background:rgba(255,255,255,0.2); color:white; border-color:rgba(255,255,255,0.3);" Visible="false">✓ Already Applied</asp:LinkButton>
                    </div>
                </section>

                <!-- Your Eligibility Match -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>
                            <span>Your Eligibility Match</span>
                        </h3>
                    </div>

                    <div style="margin-top: 8px;">
                        <div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:8px;">
                            <strong style="font-size:13px; color:var(--stu-text);">Match Score</strong>
                            <span style="font-size:20px; font-weight:800; color:#08796e;"><asp:Label ID="lblMatchScore" runat="server" Text="78%" /></span>
                        </div>
                        <div class="student-benchmark-bar">
                            <div class="student-benchmark-fill" id="matchBar" runat="server" style="width:78%"></div>
                        </div>
                        <p style="font-size:10px; color:#64748b; margin:8px 0 0;">Based on your profile vs. drive requirements</p>
                    </div>

                    <div style="margin-top: 16px; padding-top: 16px; border-top: 1px solid #eeedf5;">
                        <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:8px;">Requirement Check</label>
                        <div style="display:flex; flex-direction:column; gap:6px;">
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>CGPA Requirement</span>
                                <span class="student-badge-match" id="cgpaBadge" runat="server">✓ Met</span>
                            </div>
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>Batch Eligibility</span>
                                <span class="student-badge-match" id="batchBadge" runat="server">✓ Met</span>
                            </div>
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>Department Match</span>
                                <span class="student-badge-match" id="deptBadge" runat="server">✓ Met</span>
                            </div>
                        </div>
                    </div>

                </section>

                <!-- Company Info Card -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><rect x="4" y="4" width="16" height="16" rx="1"/><path d="M8 8h2m4 0h2M8 12h2m4 0h2M8 16h2m4 0h2M11 20v-4h2v4"/></svg>
                            <span>Company Overview</span>
                        </h3>
                    </div>

                    <div style="margin-top: 8px; text-align:center;">
                        <div class="drive-logo" style="width:60px; height:60px; margin:0 auto 12px; border-radius:12px; background:#e6f4f1; display:flex; align-items:center; justify-content:center; color:#08796e; font-weight:800; font-size:20px;">
                            <asp:Label ID="lblCompanyInitials" runat="server" Text="CO" />
                        </div>
                        <strong style="font-size:14px; color:var(--stu-text); display:block; margin-bottom:4px;"><asp:Label ID="lblCompanyOverviewName" runat="server" /></strong>
                        <p style="font-size:10px; color:#64748b; margin:0 0 12px;"><asp:Label ID="lblCompanyIndustry" runat="server" Text="Technology / Software Services" /></p>
                        <div style="display:flex; flex-direction:column; gap:6px; font-size:10px; color:#64748b;">
                            <div style="display:flex; justify-content:space-between;">
                                <span>Headquarters</span>
                                <strong><asp:Label ID="lblCompanyHQ" runat="server" Text="Bangalore, India" /></strong>
                            </div>
                            <div style="display:flex; justify-content:space-between;">
                                <span>Employee Count</span>
                                <strong><asp:Label ID="lblCompanySize" runat="server" Text="5,000+" /></strong>
                            </div>
                            <div style="display:flex; justify-content:space-between;">
                                <span>Founded</span>
                                <strong><asp:Label ID="lblCompanyFounded" runat="server" Text="2010" /></strong>
                            </div>
                        </div>
                    </div>

                </section>

            </aside>

        </div>

    </div>
</asp:Content>