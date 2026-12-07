<%@ Page Title="Manage Applications" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true" CodeBehind="ManageApplications.aspx.cs"
    Inherits="PlacementPrep.ManageApplications" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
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
        .app-drive-badge {
            background: #e6f4f1;
            color: #08796e;
            padding: 3px 8px;
            border-radius: 12px;
            font-size: 9.5px;
            font-weight: 700;
            white-space: nowrap;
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
        .status-dropdown {
            padding: 6px 10px;
            border: 1px solid #d4d6e4;
            border-radius: 6px;
            font-size: 10px;
            font-weight: 600;
            background: #fff;
            min-width: 140px;
        }
        .status-dropdown:focus {
            border-color: #08796e;
            outline: none;
        }
        .app-actions {
            display: flex;
            gap: 8px;
            margin-top: 12px;
            padding-top: 12px;
            border-top: 1px solid #f1f2f8;
        }
        .application-table {
            width: 100%;
            border-collapse: collapse;
        }
        .application-table th {
            background: #f8fafc;
            padding: 12px 16px;
            color: #475569;
            font-weight: 700;
            font-size: 11px;
            text-align: left;
            border-bottom: 1px solid #e2e8f0;
        }
        .application-table td {
            padding: 14px 16px;
            border-bottom: 1px solid #f1f5f9;
            vertical-align: middle;
        }
        .application-table tr:hover {
            background: #f9fbfb;
        }
        .status-cell {
            display: flex;
            align-items: center;
            gap: 8px;
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfPageIndex" runat="server" Value="1" />

    <div class="users-page-container">

        <div class="users-header">
            <div>
                <div class="users-breadcrumb">
                    <span>ACADEMIC &amp; RECRUITMENT OPERATIONS</span>
                    <span class="users-sep">/</span>
                    <span>Student Applications</span>
                </div>
                <h1 class="users-title">Manage Applications</h1>
                <p class="users-subtitle">Review and manage student applications for campus placement drives.</p>
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="users-alert" role="status">
            <asp:Literal ID="litMessage" runat="server" />
        </asp:Panel>

        <div class="users-kpi-grid">
            <article class="users-kpi-card">
                <div class="users-kpi-top">
                    <span class="users-kpi-label">TOTAL APPLICATIONS</span>
                    <span class="users-kpi-icon users-kpi-icon-blue">
                        <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path>
                            <polyline points="14 2 14 8 20 8"></polyline>
                        </svg>
                    </span>
                </div>
                <div class="users-kpi-value"><asp:Literal ID="litTotalApplications" runat="server" Text="0" /></div>
                <div class="users-kpi-meta">Across all placement drives</div>
            </article>

            <article class="users-kpi-card">
                <div class="users-kpi-top">
                    <span class="users-kpi-label">APPLIED</span>
                    <span class="users-kpi-icon users-kpi-icon-mint">
                        <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path>
                            <polyline points="22 4 12 14.01 9 11.01"></polyline>
                        </svg>
                    </span>
                </div>
                <div class="users-kpi-value"><asp:Literal ID="litAppliedCount" runat="server" Text="0" /></div>
                <div class="users-kpi-meta">Pending initial review</div>
            </article>

            <article class="users-kpi-card">
                <div class="users-kpi-top">
                    <span class="users-kpi-label">SHORTLISTED</span>
                    <span class="users-kpi-icon users-kpi-icon-teal">
                        <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <circle cx="12" cy="12" r="10"></circle>
                            <path d="m9 12 2 2 4-4"></path>
                        </svg>
                    </span>
                </div>
                <div class="users-kpi-value"><asp:Literal ID="litShortlistedCount" runat="server" Text="0" /></div>
                <div class="users-kpi-meta">Cleared initial screening</div>
            </article>

            <article class="users-kpi-card">
                <div class="users-kpi-top">
                    <span class="users-kpi-label">OFFERS EXTENDED</span>
                    <span class="users-kpi-icon users-kpi-icon-teal">
                        <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <rect x="2" y="7" width="20" height="14" rx="2" ry="2"></rect>
                            <path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"></path>
                        </svg>
                    </span>
                </div>
                <div class="users-kpi-value"><asp:Literal ID="litOfferedCount" runat="server" Text="0" /></div>
                <div class="users-kpi-meta">Final offers to candidates</div>
            </article>
        </div>

        <div class="users-filter-bar">
            <div class="users-search-field">
                <span class="users-search-icon" aria-hidden="true">
                    <svg viewBox="0 0 24 24" width="13" height="13" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <circle cx="11" cy="11" r="8"></circle>
                        <line x1="21" y1="21" x2="16.65" y2="16.65"></line>
                    </svg>
                </span>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="users-search-input"
                    placeholder="Search by student name, drive, or company..." />
            </div>
            <asp:DropDownList ID="ddlCompanyFilter" runat="server" CssClass="users-filter-select" style="min-width:180px;">
                <asp:ListItem Text="All Companies" Value="All" />
            </asp:DropDownList>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="users-filter-select" style="min-width:150px;">
                <asp:ListItem Text="All Status" Value="All" />
                <asp:ListItem Text="Applied" Value="Applied" />
                <asp:ListItem Text="Shortlisted" Value="Shortlisted" />
                <asp:ListItem Text="In Process" Value="In Process" />
                <asp:ListItem Text="Offered" Value="Offered" />
                <asp:ListItem Text="Rejected" Value="Rejected" />
                <asp:ListItem Text="Withdrawn" Value="Withdrawn" />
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

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="users-empty">
            No applications match the selected filters.
        </asp:Panel>

        <asp:Repeater ID="rptApplications" runat="server" OnItemCommand="rptApplications_ItemCommand">
            <HeaderTemplate>
                <div class="table-scroll">
                <table class="application-table">
                    <thead>
                        <tr>
                            <th style="width: 220px;">Student</th>
                            <th style="width: 180px;">Placement Drive</th>
                            <th style="width: 120px;">Status</th>
                            <th style="width: 160px;">Recruitment Stage</th>
                            <th style="width: 100px;">Offer CTC</th>
                            <th style="width: 140px;">Applied Date</th>
                            <th style="width: 100px;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <div class="app-student">
                            <span class="app-avatar"><%# Eval("StudentInitials") %></span>
                            <div class="app-student-info">
                                <h4><%# Eval("StudentName") %></h4>
                                <small><%# Eval("StudentEmail") %></small>
                            </div>
                        </div>
                    </td>
                    <td>
                        <span class="app-drive-badge"><%# Eval("CompanyName") %></span>
                        <div style="margin-top:4px; font-size:11px; color:#475569;"><%# Eval("JobTitle") %></div>
                        <small class="text-muted"><%# Eval("DriveCode") %></small>
                    </td>
                    <td>
                        <div class="status-cell">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="status-dropdown"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"
                                CausesValidation="false">
                                <asp:ListItem Text="Applied" Value="Applied" />
                                <asp:ListItem Text="Shortlisted" Value="Shortlisted" />
                                <asp:ListItem Text="In Process" Value="In Process" />
                                <asp:ListItem Text="Offered" Value="Offered" />
                                <asp:ListItem Text="Rejected" Value="Rejected" />
                                <asp:ListItem Text="Withdrawn" Value="Withdrawn" />
                            </asp:DropDownList>
                            <asp:HiddenField ID="hfApplicationId" runat="server" Value='<%# Eval("ApplicationId") %>' />
                        </div>
                    </td>
                    <td>
                        <asp:TextBox ID="txtRecruitmentStage" runat="server" Text='<%# Eval("RecruitmentStage") %>' CssClass="users-search-input" style="width:100%; font-size:10px; padding:4px 8px;" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtOfferPackage" runat="server" Text='<%# Eval("OfferPackageLpa", "{0:0.0}") %>' CssClass="users-search-input" style="width:80px; font-size:10px; padding:4px 8px;" placeholder="LPA" />
                    </td>
                    <td><%# Eval("ApplicationDate", "{0:MMM dd, yyyy}") %></td>
                    <td class="app-actions">
                        <asp:LinkButton ID="btnView" runat="server" CssClass="table-link" CommandName="ViewApplication" CommandArgument='<%# Eval("ApplicationId") %>' CausesValidation="false">View</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlEmptyResults" runat="server" Visible="false" CssClass="users-empty">
            No applications match the selected criteria.
        </asp:Panel>

        <div class="users-pagination">
            <span class="users-page-info">
                <asp:Literal ID="litPageInfo" runat="server" />
            </span>
            <div class="users-page-size">
                <span>Rows per page</span>
                <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged" CssClass="users-filter-select compact">
                    <asp:ListItem Text="10" Value="10" Selected="True" />
                    <asp:ListItem Text="25" Value="25" />
                    <asp:ListItem Text="50" Value="50" />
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