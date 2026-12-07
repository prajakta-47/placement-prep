<%@ Page Title="Application Details" Language="C#" MasterPageFile="~/Faculty.Master"
    AutoEventWireup="true" CodeBehind="ApplicationDetails.aspx.cs"
    Inherits="PlacementPrep.Faculty.ApplicationDetails" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <title>Application Details | Faculty Portal</title>
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="faculty-dashboard" style="display:flex; flex-direction:column; gap:16px;">

        <!-- Header -->
        <div class="faculty-dashboard-heading" style="margin-bottom:0; flex-wrap:wrap; gap:12px;">
            <div>
                <h1>Application Details</h1>
                <p>
                    <asp:Label ID="lblStudentName" runat="server" Text="Student Name" /> &bull; 
                    <asp:Label ID="lblCompany" runat="server" Text="Company" /> - 
                    <asp:Label ID="lblRole" runat="server" Text="Role" />
                </p>
            </div>
            <div style="display:flex; gap:8px; align-items:center;">
                <a href="<%= ResolveUrl("~/Faculty/ApplicationManagement.aspx") %>" class="btn-teal" style="background:#fff; color:var(--fac-teal); border:1px solid var(--fac-teal); height:34px; padding:0 14px; display:inline-flex; align-items:center; text-decoration:none; font-size:11px; font-weight:600;">&larr; Back to Applications</a>
            </div>
        </div>

        <!-- Status Bar -->
        <div style="display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:12px; padding: 12px 16px; background:#fff; border:1px solid var(--fac-border); border-radius:10px;">
            <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                <span class="faculty-badge" style="font-size:11px; padding:4px 10px; border-radius:4px; font-weight:700;" id="statusBadge" runat="server">
                    <asp:Label ID="lblStatus" runat="server" Text="Applied" />
                </span>
                <span style="font-size:11px; color:var(--fac-muted);">
                    Applied on <strong><asp:Label ID="lblAppliedDate" runat="server" Text="MMM dd, yyyy" /></strong>
                </span>
            </div>
            <div style="display:flex; gap:8px;">
                <asp:Button ID="btnUpdateStatus" runat="server" Text="Update Status" CssClass="btn-teal" OnClick="btnUpdateStatus_Click" style="height:34px; padding:0 14px; font-size:11px;" />
            </div>
        </div>

        <!-- Main Content Grid -->
        <div style="display:grid; grid-template-columns: 1fr 360px; gap: 20px;">

            <!-- Left Column -->
            <div style="display:flex; flex-direction:column; gap:16px;">

                <!-- Student Profile -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Student Profile</h2>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Name</label>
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
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Department</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailDept" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Batch</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDetailBatch" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Readiness</label>
                            <strong style="font-size:14px; color:var(--fac-teal);"><asp:Label ID="lblDetailReadiness" runat="server" /></strong>
                        </div>
                    </div>

                </section>

                <!-- Drive Information -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Placement Drive Details</h2>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Company</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDriveCompany" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Job Role</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDriveRole" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Code</label>
                            <span class="faculty-badge" style="font-size:11px; padding:3px 8px; border-radius:4px; font-weight:600;"><asp:Label ID="lblDriveCode" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Drive Date</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDriveDate" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Location</label>
                            <strong style="font-size:14px; color:var(--fac-text);"><asp:Label ID="lblDriveLocation" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Package</label>
                            <strong style="font-size:14px; color:var(--fac-teal);"><asp:Label ID="lblDrivePackage" runat="server" /></strong>
                        </div>
                    </div>

                </section>

                <!-- Recruitment Timeline -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Recruitment Timeline</h2>
                    </div>

                    <div class="faculty-timeline" style="margin-top: 12px;">
                        <asp:Repeater ID="rptTimeline" runat="server">
                            <ItemTemplate>
                                <article class="faculty-timeline-item">
                                    <span class="faculty-timeline-marker" style='background: <%# Eval("IsCompleted").ToString() == "True" ? "var(--fac-teal)" : "#cbd5e1" %>'><%# Eval("Marker") %></span>
                                    <div class="faculty-activity-content">
                                        <div class="faculty-activity-title">
                                            <strong><%# Eval("StageName") %></strong>
                                            <small><%# Eval("StageDate") %></small>
                                        </div>
                                        <p><%# Eval("Description") %></p>
                                    </div>
                                </article>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                </section>

                <!-- Notes -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Faculty Notes</h2>
                    </div>

                    <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="4" 
                        style="width:100%; padding:10px; font-size:11px; border:1px solid var(--fac-border); border-radius:6px; font-family:inherit; resize:vertical;" 
                        placeholder="Add internal notes about this candidate..." />

                </section>

            </div>

            <!-- Right Column -->
            <aside style="display:flex; flex-direction:column; gap:16px;">

                <!-- Application Status Card -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Application Status</h2>
                    </div>

                    <div style="margin-top: 12px; display:flex; flex-direction:column; gap:12px;">
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Application ID</label>
                            <span class="faculty-badge" style="font-size:12px; padding:4px 10px; border-radius:4px; font-weight:600;"><asp:Label ID="lblAppId" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Current Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server" style="width:100%; padding:8px; font-size:11px; border:1px solid var(--fac-border); border-radius:6px;">
                                <asp:ListItem Value="Applied" Text="Applied" />
                                <asp:ListItem Value="Shortlisted" Text="Shortlisted" />
                                <asp:ListItem Value="In Process" Text="In Process" />
                                <asp:ListItem Value="Offered" Text="Offered" />
                                <asp:ListItem Value="Rejected" Text="Rejected" />
                                <asp:ListItem Value="Withdrawn" Text="Withdrawn" />
                            </asp:DropDownList>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Recruitment Stage</label>
                            <asp:TextBox ID="txtRecruitmentStage" runat="server" style="width:100%; padding:8px; font-size:11px; border:1px solid var(--fac-border); border-radius:6px;" />
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--fac-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Offer Package (LPA)</label>
                            <asp:TextBox ID="txtOfferPackage" runat="server" style="width:100%; padding:8px; font-size:11px; border:1px solid var(--fac-border); border-radius:6px;" placeholder="e.g. 18.5" />
                        </div>
                    </div>

                </section>

                <!-- Student Competencies -->
                <section class="faculty-panel">
                    <div class="faculty-panel-heading">
                        <h2>Competency Assessment</h2>
                    </div>

                    <div style="margin-top: 12px; display:flex; flex-direction:column; gap:12px;">
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>Data Structures &amp; Algorithms</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompDSA" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barDSA" runat="server"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>System Design</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompSD" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barSD" runat="server"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>DBMS &amp; SQL</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompDBMS" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barDBMS" runat="server"></div>
                            </div>
                        </div>
                        <div>
                            <div style="display:flex; justify-content:space-between; font-size:11px; margin-bottom:4px;">
                                <strong>Communication</strong>
                                <span style="color:var(--fac-teal); font-weight:700;"><asp:Label ID="lblCompComm" runat="server" Text="0%" /></span>
                            </div>
                            <div style="height:6px; background:#e2e8f0; border-radius:3px; overflow:hidden;">
                                <div style="height:100%; background:var(--fac-teal); border-radius:3px;" id="barComm" runat="server"></div>
                            </div>
                        </div>
                    </div>
                </section>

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
                        <a class="faculty-quick-action" href="javascript:void(0);" onclick="alert('View student profile')">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><circle cx="10" cy="9" r="4"/><path d="M3 20a7 7 0 0 1 12-5m2 2 4 4m-1-6a3 3 0 1 1-6 0 3 3 0 0 1 6 0z"/></svg></span>
                            <span>View Student<br />Profile</span>
                        </a>
                        <a class="faculty-quick-action" href="javascript:void(0);" onclick="alert('View resume functionality to be implemented')">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg></span>
                            <span>View<br />Resume</span>
                        </a>
                        <a class="faculty-quick-action" href="<%= ResolveUrl("~/Faculty/ApplicationManagement.aspx") %>">
                            <span class="faculty-quick-icon"><svg viewBox="0 0 24 24"><line x1="19" y1="12" x2="5" y2="12"/><polyline points="12 19 5 12 12 5"/></svg></span>
                            <span>Back to<br />Applications</span>
                        </a>
                    </div>
                </section>

            </aside>

        </div>

    </div>
</asp:Content>
