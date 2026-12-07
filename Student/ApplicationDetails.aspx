<%@ Page Title="Application Details" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="ApplicationDetails.aspx.cs"
    Inherits="PlacementPrep.ApplicationDetails" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Application Details | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-app-details-container">

        <!-- Header -->
        <header class="student-aptitude-header">
            <div>
                <div class="student-analyzer-tag" style="margin-bottom:4px;">
                    <span class="tag-dot"></span>
                    <span>APPLICATION DETAILS &bull; RECRUITMENT TRACKING</span>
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
                <a href="<%= ResolveUrl("~/Student/MyApplications.aspx") %>" class="stu-btn-outline" style="padding:6px 12px; font-size:10px; text-decoration:none;">&larr; Back to Applications</a>
            </div>
        </header>

        <!-- Status Badge -->
        <div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:20px; padding: 12px 16px; background:#fff; border:1px solid #eeedf5; border-radius:10px;">
            <div style="display:flex; align-items:center; gap:12px;">
                <span class="app-status" id="statusBadge" runat="server">
                    <asp:Label ID="lblStatus" runat="server" Text="Applied" />
                </span>
                <span style="font-size:11px; color:#64748b;">
                    Applied on <strong><asp:Label ID="lblAppliedDate" runat="server" Text="MMM dd, yyyy" /></strong>
                </span>
            </div>
            <div style="display:flex; gap:8px;">
                <asp:LinkButton ID="btnWithdraw" runat="server" CssClass="stu-btn-outline" OnClick="btnWithdraw_Click" OnClientClick="return confirm('Are you sure you want to withdraw this application?');" style="font-size:10px; padding:4px 10px;" Visible="false">Withdraw Application</asp:LinkButton>
                <a href="<%= ResolveUrl("~/Student/PlacementDriveDetails.aspx") %>" class="stu-btn-primary" style="font-size:10px; padding:4px 12px; text-decoration:none;">View Drive Details &rarr;</a>
            </div>
        </div>

        <!-- Main Content Grid -->
        <div class="student-analyzer-grid" style="grid-template-columns: 1fr 340px; gap: 20px;">

            <!-- Left Column -->
            <div class="student-analyzer-main">
                
                <!-- Drive Information Card -->
                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>
                            <span>Placement Drive Information</span>
                        </h3>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-top: 12px;">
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
                            <span class="app-status" style="font-size:10px; padding:3px 8px;"><asp:Label ID="lblDetailDriveStatus" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Date</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailDriveDate" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Location</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailLocation" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Package</label>
                            <strong style="font-size:13px; color:#08796e;"><asp:Label ID="lblDetailPackage" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Openings</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblDetailOpenings" runat="server" /></strong>
                        </div>
                    </div>

                    <div style="margin-top: 16px; padding-top: 16px; border-top: 1px solid #eeedf5;">
                        <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:8px;">Eligibility Criteria</label>
                        <div style="display:flex; flex-wrap:wrap; gap:8px;">
                            <span class="eligibility-chip cgpa">Min CGPA: <asp:Label ID="lblDetailMinCgpa" runat="server" /></span>
                            <span class="eligibility-chip batch">Batch: <asp:Label ID="lblDetailBatch" runat="server" /></span>
                            <span class="eligibility-chip dept">Dept: <asp:Label ID="lblDetailDept" runat="server" /></span>
                        </div>
                    </div>

                </section>

                <!-- Recruitment Timeline -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
                            <span>Recruitment Timeline</span>
                        </h3>
                    </div>

                    <div class="student-timeline" style="margin-top: 8px;">
                        <!-- Timeline items generated from code-behind -->
                        <asp:Repeater ID="rptTimeline" runat="server">
                            <ItemTemplate>
                                <div class="student-timeline-item">
                                    <div class="student-timeline-dot" style='background: <%# Eval("IsCompleted").ToString() == "True" ? "#08796e" : "#cbd5e1" %>'></div>
                                    <div class="student-timeline-content">
                                        <strong><%# Eval("StageName") %></strong>
                                        <small><%# Eval("StageDate") %></small>
                                        <p><%# Eval("Description") %></p>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                </section>

            </div>

            <!-- Right Column -->
            <aside class="student-analyzer-side">

                <!-- Application Status Card -->
                <section class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                            <span>Your Application</span>
                        </h3>
                    </div>

                    <div class="student-card-status-bar" style="margin-top: 8px;">
                        <div class="student-status-indicator">
                            <span class="student-badge-match" id="statusBadge2" runat="server"><asp:Label ID="lblStatus2" runat="server" /></span>
                        </div>
                    </div>

                    <div style="margin-top: 16px; display:flex; flex-direction:column; gap:12px;">
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Application ID</label>
                            <span class="student-pill-count"><asp:Label ID="lblAppId" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Current Stage</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblCurrentStage" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Recruitment Stage</label>
                            <strong style="font-size:13px; color:var(--stu-text);"><asp:Label ID="lblRecruitmentStage" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Offer Package</label>
                            <strong style="font-size:13px; color:#08796e;"><asp:Label ID="lblOfferPackage" runat="server" Text="Not applicable" /></strong>
                        </div>
                    </div>

                    <div style="margin-top: 16px; padding-top: 16px; border-top: 1px solid #eeedf5;">
                        <div class="student-baseline-bar">
                            <span>Next Step: <strong><asp:Label ID="lblNextStep" runat="server" Text="Awaiting review" /></strong></span>
                        </div>
                    </div>

                </section>

                <!-- Your Profile Match Card -->
                <section class="student-extracted-card" style="margin-top: 16px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>
                            <span>Profile Match</span>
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
                        <p style="font-size:10px; color:#64748b; margin:8px 0 0;">Based on CGPA, skills, and eligibility criteria</p>
                    </div>

                    <div style="margin-top: 16px; padding-top: 16px; border-top: 1px solid #eeedf5;">
                        <label style="font-size:10px; color:#64748b; font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:8px;">Your Eligibility</label>
                        <div style="display:flex; flex-direction:column; gap:6px;">
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>CGPA Requirement</span>
                                <span class="student-badge-match"><asp:Label ID="lblCgpaMatch" runat="server" Text="✓ Met" /></span>
                            </div>
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>Batch Eligibility</span>
                                <span class="student-badge-match"><asp:Label ID="lblBatchMatch" runat="server" Text="✓ Met" /></span>
                            </div>
                            <div style="display:flex; align-items:center; justify-content:space-between; font-size:11px;">
                                <span>Department Match</span>
                                <span class="student-badge-match"><asp:Label ID="lblDeptMatch" runat="server" Text="✓ Met" /></span>
                            </div>
                        </div>
                    </div>

                </section>

            </aside>

        </div>

    </div>
</asp:Content>