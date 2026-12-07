<%@ Page Title="My Applications" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="MyApplications.aspx.cs"
    Inherits="PlacementPrep.MyApplications" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>My Applications | Placement Prep</title>
    <style>
        .app-card {
            background: #fff;
            border: 1px solid #eeedf5;
            border-radius: 10px;
            padding: 16px;
            margin-bottom: 12px;
            transition: all 0.2s ease;
        }
        .app-card:hover {
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
            border-color: #cbd5e1;
        }
        .app-header {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 12px;
        }
        .app-company-badge {
            background: #e6f4f1;
            color: #08796e;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 9.5px;
            font-weight: 700;
            white-space: nowrap;
        }
        .app-student {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .app-avatar {
            width: 36px;
            height: 36px;
            border-radius: 50%;
            background: #e6f4f1;
            color: #08796e;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            font-size: 11px;
        }
        .app-student-info h4 {
            margin: 0;
            font-size: 13px;
            font-weight: 700;
            color: var(--stu-text);
        }
        .app-student-info small {
            color: #64748b;
            font-size: 10px;
        }
        .app-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            font-size: 10px;
            color: #64748b;
            margin-bottom: 12px;
        }
        .app-meta-item {
            display: flex;
            align-items: center;
            gap: 5px;
        }
        .app-meta-item svg {
            width: 13px;
            height: 13px;
            stroke: currentColor;
            fill: none;
            stroke-width: 1.8;
        }
        .app-status {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
            white-space: nowrap;
        }
        .app-status.applied { background: #fef3c7; color: #d97706; }
        .app-status.shortlisted { background: #e0f2fe; color: #0369a1; }
        .app-status.in-process { background: #e6f4f1; color: #08796e; }
        .app-status.offered { background: #ecfdf5; color: #059669; }
        .app-status.rejected { background: #fee2e2; color: #b91c1c; }
        .app-status.withdrawn { background: #f1f0f8; color: #4b5569; }
        .app-actions {
            display: flex;
            gap: 8px;
            margin-top: 12px;
            padding-top: 12px;
            border-top: 1px solid #f1f2f8;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-myapps-container">

        <!-- Header -->
        <header class="student-aptitude-header">
            <div>
                <div class="student-analyzer-tag" style="margin-bottom:4px;">
                    <span class="tag-dot"></span>
                    <span>PLACEMENT APPLICATIONS &bull; YOUR SUBMISSIONS</span>
                </div>
                <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; letter-spacing:-0.5px;">My Applications</h1>
                <p style="margin:0; font-size:11px; color:#64748b;">
                    Track your placement drive applications, recruitment stages, and offer status.
                </p>
            </div>
        </header>

        <!-- Stats Summary -->
        <div class="student-metric-triplet" style="margin-bottom:20px;">
            <div class="student-metric-card">
                <div class="student-metric-icon">
                    <svg viewBox="0 0 24 24"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                </div>
                <div class="student-metric-data">
                    <small>Total Applications</small>
                    <strong><asp:Label ID="lblTotalApps" runat="server" Text="0" /></strong>
                </div>
            </div>
            <div class="student-metric-card">
                <div class="student-metric-icon">
                    <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/></svg>
                </div>
                <div class="student-metric-data">
                    <small>Shortlisted</small>
                    <strong><asp:Label ID="lblShortlisted" runat="server" Text="0" /></strong>
                </div>
            </div>
            <div class="student-metric-card">
                <div class="student-metric-icon">
                    <svg viewBox="0 0 24 24"><rect x="2" y="7" width="20" height="14" rx="2" ry="2"/><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"/></svg>
                </div>
                <div class="student-metric-data">
                    <small>Offers</small>
                    <strong><asp:Label ID="lblOffers" runat="server" Text="0" /></strong>
                </div>
            </div>
        </div>

        <!-- Filter Bar -->
        <div class="student-review-filter-bar" style="margin-bottom:16px;">
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="users-filter-select" style="min-width:160px;" AutoPostBack="true" OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                <asp:ListItem Text="All Status" Value="All" Selected="True" />
                <asp:ListItem Text="Applied" Value="Applied" />
                <asp:ListItem Text="Shortlisted" Value="Shortlisted" />
                <asp:ListItem Text="In Process" Value="In Process" />
                <asp:ListItem Text="Offered" Value="Offered" />
                <asp:ListItem Text="Rejected" Value="Rejected" />
                <asp:ListItem Text="Withdrawn" Value="Withdrawn" />
            </asp:DropDownList>
            <asp:DropDownList ID="ddlCompanyFilter" runat="server" CssClass="users-filter-select" style="min-width:180px;" AutoPostBack="true" OnSelectedIndexChanged="ddlCompanyFilter_SelectedIndexChanged">
                <asp:ListItem Text="All Companies" Value="All" Selected="True" />
            </asp:DropDownList>
            <asp:LinkButton ID="btnResetFilters" runat="server" CssClass="action-button secondary compact-btn"
                OnClick="btnResetFilters_Click" CausesValidation="false" ToolTip="Reset filters" style="font-size:10px; padding:6px 12px;">
                Reset
            </asp:LinkButton>
        </div>

        <!-- Applications List -->
        <asp:Repeater ID="rptApplications" runat="server" OnItemCommand="rptApplications_ItemCommand">
            <ItemTemplate>
                <div class="app-card">
                    <div class="app-header">
                        <div>
                            <span class="app-company-badge"><%# Eval("CompanyName") %></span>
                            <h3 style="font-size:14px; font-weight:800; margin:4px 0 0; color:var(--stu-text);"><%# Eval("JobRole") %></h3>
                            <small style="color:#64748b;"><%# Eval("DriveCode") %></small>
                        </div>
                        <span class='app-status <%# Eval("ApplicationStatus").ToString().ToLower() %>'><%# Eval("ApplicationStatus") %></span>
                    </div>

                    <div class="app-meta">
                        <div class="app-meta-item">
                            <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
                            <span>Applied: <%# Eval("ApplicationDate", "{0:MMM dd, yyyy}") %></span>
                        </div>
                        <div class="app-meta-item">
                            <svg viewBox="0 0 24 24"><path d="M21 10c0 7-9 13-9 13s9-6 9-13a9 9 0 0 0-9-9Z"/><circle cx="12" cy="10" r="3"/></svg>
                            <span><%# Eval("Location") %></span>
                        </div>
                        <div class="app-meta-item">
                            <svg viewBox="0 0 24 24"><rect x="4" y="3" width="16" height="18" rx="2"/><path d="M8 7h8M8 11h2m4 0h2M8 15h2m4 0h2"/></svg>
                            <span>Stage: <%# Eval("RecruitmentStage") %></span>
                        </div>
                        <div class="app-meta-item">
                            <svg viewBox="0 0 24 24"><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/></svg>
                            <span>Package: <%# Eval("OfferPackageDisplay") %></span>
                        </div>
                    </div>

                    <div class="app-actions">
                        <a href='<%# ResolveUrl("~/Student/ApplicationDetails.aspx?id=" + Eval("ApplicationId")) %>' class="stu-btn-outline" style="font-size:10px; padding:4px 12px; text-decoration:none;">View Details &rarr;</a>
                        <asp:LinkButton ID="btnWithdraw" runat="server" CssClass="stu-btn-outline" CommandName="Withdraw" CommandArgument='<%# Eval("ApplicationId") %>' CausesValidation="false" style="font-size:10px; padding:4px 12px;" OnClientClick="return confirm('Are you sure you want to withdraw this application?');" Visible='<%# Eval("ApplicationStatus").ToString() != "Offered" && Eval("ApplicationStatus").ToString() != "Rejected" && Eval("ApplicationStatus").ToString() != "Withdrawn" %>'>Withdraw</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- Empty State Panel (when no data) -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" style="text-align:center; padding:40px 20px; background:#fff; border:1px dashed #cbd5e1; border-radius:12px; color:#64748b;">
            <svg viewBox="0 0 24 24" width="40" height="40" fill="none" stroke="#94a3b8" stroke-width="1.8" style="margin:0 auto 10px; display:block;"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
            <strong style="font-size:14px; color:var(--stu-text); display:block; margin-bottom:4px;">No applications found</strong>
            <p style="font-size:11px; color:#64748b; margin:0 0 14px;">You haven't applied to any placement drives yet.</p>
            <a href="<%= ResolveUrl("~/Student/PlacementDrives.aspx") %>" class="stu-btn-primary" style="display:inline-flex; align-items:center; gap:6px; padding:8px 16px; font-size:10.5px; text-decoration:none;">Browse Drives &rarr;</a>
        </asp:Panel>

    </div>
</asp:Content>
