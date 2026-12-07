<%@ Page Title="Placement Drives" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="PlacementDrives.aspx.cs"
    Inherits="PlacementPrep.PlacementDrives" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Placement Drives | Placement Prep</title>
    <style>
        .drive-card {
            background: #fff;
            border: 1px solid #eeedf5;
            border-radius: 12px;
            padding: 20px;
            display: flex;
            flex-direction: column;
            gap: 14px;
            transition: all 0.2s ease;
        }
        .drive-card:hover {
            box-shadow: 0 4px 14px rgba(0,0,0,0.05);
            border-color: #cbd5e1;
        }
        .drive-header {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 12px;
        }
        .drive-company-badge {
            background: #e6f4f1;
            color: #08796e;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
            white-space: nowrap;
        }
        .drive-status {
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 10px;
            font-weight: 700;
            white-space: nowrap;
        }
        .drive-status.scheduled { background: #fef3c7; color: #d97706; }
        .drive-status.open { background: #ecfdf5; color: #059669; }
        .drive-status.inprogress { background: #e0f2fe; color: #0369a1; }
        .drive-status.completed { background: #f1f0f8; color: #4b5569; }
        .drive-status.closed { background: #fee2e2; color: #b91c1c; }
        .drive-title {
            font-size: 15px;
            font-weight: 800;
            color: var(--stu-text);
            margin: 0 0 4px;
        }
        .drive-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            font-size: 10.5px;
            color: #64748b;
        }
        .drive-meta-item {
            display: flex;
            align-items: center;
            gap: 6px;
        }
        .drive-meta-item svg {
            width: 13px;
            height: 13px;
            stroke: currentColor;
            fill: none;
            stroke-width: 1.8;
        }
        .drive-eligibility {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-top: 8px;
        }
        .eligibility-chip {
            padding: 3px 8px;
            border-radius: 4px;
            background: #f1f5f9;
            border: 1px solid #e2e8f0;
            font-size: 9.5px;
            font-weight: 600;
            color: #475569;
        }
        .eligibility-chip.cgpa { background: #fef3c7; border-color: #fcd34d; color: #b45309; }
        .eligibility-chip.batch { background: #e0f2fe; border-color: #bae6fd; color: #0369a1; }
        .eligibility-chip.dept { background: #e6f4f1; border-color: #a7f3d0; color: #065f46; }
        .drive-package {
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            padding: 10px 12px;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .drive-package-info {
            display: flex;
            flex-direction: column;
            gap: 2px;
        }
        .drive-package-label {
            font-size: 9.5px;
            color: #64748b;
        }
        .drive-package-value {
            font-size: 13px;
            font-weight: 800;
            color: #08796e;
        }
        .drive-actions {
            display: flex;
            gap: 10px;
            padding-top: 10px;
            border-top: 1px solid #f1f2f8;
            margin-top: 6px;
        }
        .btn-applied {
            background: #f1f0f8;
            color: #4b5569;
            border: 1px solid #cbd5e1;
        }
        .student-drives-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(380px, 1fr));
            gap: 16px;
        }
        .applied-overlay {
            position: relative;
        }
        .applied-overlay::before {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(248, 250, 252, 0.9);
            border-radius: 12px;
            z-index: 1;
        }
        .applied-overlay > * {
            position: relative;
            z-index: 2;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfPageIndex" runat="server" Value="1" />

    <!-- Header -->
    <header class="student-aptitude-header">
        <div>
            <div class="student-analyzer-tag" style="margin-bottom:4px;">
                <span class="tag-dot"></span>
                <span>CAMPUS RECRUITMENT &bull; PLACEMENT DRIVES</span>
            </div>
            <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; letter-spacing:-0.5px;">Placement Drives</h1>
            <p style="margin:0; font-size:11px; color:#64748b;">
                Browse and apply for active campus placement drives from partner companies.
            </p>
        </div>
    </header>

    <!-- Alert Message -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="stu-alert success" style="margin-bottom:16px;">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <!-- Filters -->
    <div class="student-review-filter-bar" style="margin-bottom:16px;">
        <div class="users-search-field" style="max-width:300px; margin-bottom:12px;">
            <span class="users-search-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24" width="13" height="13" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <circle cx="11" cy="11" r="8"></circle>
                    <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                </svg>
            </span>
            <asp:TextBox ID="txtSearch" runat="server" CssClass="users-search-input"
                placeholder="Search by company, role, or location..." />
        </div>
        <asp:DropDownList ID="ddlCompanyFilter" runat="server" CssClass="users-filter-select" style="min-width:180px;">
            <asp:ListItem Text="All Companies" Value="All" />
        </asp:DropDownList>
        <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="users-filter-select" style="min-width:150px;">
            <asp:ListItem Text="All Status" Value="All" />
            <asp:ListItem Text="Scheduled" Value="Scheduled" />
            <asp:ListItem Text="Open" Value="Open" />
            <asp:ListItem Text="In Progress" Value="In Progress" />
            <asp:ListItem Text="Completed" Value="Completed" />
        </asp:DropDownList>
        <asp:LinkButton ID="btnApplyFilters" runat="server" CssClass="users-filter-button"
            OnClick="btnApplyFilters_Click" CausesValidation="false" ToolTip="Apply filters">
            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <polygon points="22 3 2 3 10 12.46 10 19 14 21 14 12.46 22 3"></polygon>
            </svg>
        </asp:LinkButton>
        <asp:LinkButton ID="btnResetFilters" runat="server" CssClass="action-button secondary compact-btn"
            OnClick="btnResetFilters_Click" CausesValidation="false" ToolTip="Reset filters">
            Reset
        </asp:LinkButton>
    </div>

    <!-- Drives Grid -->
    <div class="student-drives-grid">
        <asp:Repeater ID="rptDrives" runat="server" OnItemCommand="rptDrives_ItemCommand">
            <ItemTemplate>
                <div class='drive-card <%# Eval("IsApplied").ToString() == "True" ? "applied-overlay" : "" %>'>
                    <div class="drive-header">
                        <div>
                            <span class="drive-company-badge"><%# Eval("CompanyName") %></span>
                            <h3 class="drive-title"><%# Eval("JobRole") %></h3>
                        </div>
                        <span class='drive-status <%# Eval("DriveStatus").ToString().ToLower() %>'><%# Eval("DriveStatus") %></span>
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

                    <div class="drive-package">
                        <div class="drive-package-info">
                            <span class="drive-package-label">CTC Package</span>
                            <span class="drive-package-value"><%# Eval("PackageDisplay") %></span>
                        </div>
                    </div>

                    <div class="drive-actions">
                        <asp:LinkButton ID="btnApply" runat="server" CssClass="stu-btn-primary" CommandName="ApplyDrive" CommandArgument='<%# Eval("DriveCode") %>' CausesValidation="false"
                            style='<%# Eval("IsApplied").ToString() == "True" ? "display:none;" : "" %>'>
                            Apply Now &rarr;
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnView" runat="server" CssClass="stu-btn-outline" CommandName="ViewDrive" CommandArgument='<%# Eval("DriveCode") %>' CausesValidation="false"
                            style="text-decoration:none;">
                            View Details &rarr;
                        </asp:LinkButton>
                        <span class='stu-btn-primary btn-applied' style='<%# Eval("IsApplied").ToString() == "True" ? "" : "display:none;" %>'>
                            ✓ Applied
                        </span>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" style="text-align:center; padding:40px 20px; background:#fff; border:1px dashed #cbd5e1; border-radius:12px; color:#64748b;">
        No placement drives match your criteria.
    </asp:Panel>

    <!-- Pagination -->
    <div class="users-pagination" style="margin-top:24px;">
        <span class="users-page-info">
            <asp:Literal ID="litPageInfo" runat="server" />
        </span>
        <div class="users-page-size">
            <span>Rows per page</span>
            <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true"
                OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged" CssClass="users-filter-select compact">
                <asp:ListItem Text="6" Value="6" Selected="True" />
                <asp:ListItem Text="12" Value="12" />
                <asp:ListItem Text="24" Value="24" />
            </asp:DropDownList>
        </div>
        <div class="users-page-nav">
            <asp:LinkButton ID="btnPrevPage" runat="server" CssClass="users-page-btn"
                OnClick="btnPrevPage_Click" CausesValidation="false">&lsaquo;</asp:LinkButton>
            <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkPage" runat="server"
                        CssClass='<%# (bool)Eval("IsCurrent") ? "users-page-btn active" : "users-page-btn" %>'
                        CommandName="GoPage" CommandArgument='<%# Eval("PageNumber") %>'
                        CausesValidation="false"
                        Text='<%# Eval("PageNumber") %>' />
                </ItemTemplate>
            </asp:Repeater>
            <asp:LinkButton ID="btnNextPage" runat="server" CssClass="users-page-btn"
                OnClick="btnNextPage_Click" CausesValidation="false">&rsaquo;</asp:LinkButton>
        </div>
    </div>
</asp:Content>