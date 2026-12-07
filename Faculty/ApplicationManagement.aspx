<%@ Page Title="Application Management" Language="C#" MasterPageFile="~/Faculty.Master"
    AutoEventWireup="true" CodeBehind="ApplicationManagement.aspx.cs"
    Inherits="PlacementPrep.ApplicationManagement" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <title>Application Management | Faculty Portal</title>
    <style>
        .app-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 11px;
            margin-top: 12px;
        }
        .app-table th {
            background: #f7f9fc;
            padding: 8px 12px;
            text-align: left;
            color: var(--fac-muted);
            font-weight: 600;
            border-bottom: 1px solid var(--fac-border);
        }
        .app-table td {
            padding: 10px 12px;
            border-bottom: 1px solid #f0f3f8;
            color: var(--fac-text);
        }
        .app-table tr:hover td {
            background: #fafbfe;
        }
        .badge-applied { background: #fef3c7; color: #d97706; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .badge-shortlisted { background: #e0f2fe; color: #0369a1; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .badge-inprocess { background: #e6f4f1; color: #08796e; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .badge-offered { background: #ecfdf5; color: #059669; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .badge-rejected { background: #fee2e2; color: #b91c1c; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .badge-withdrawn { background: #f1f0f8; color: #4b5569; padding: 2px 8px; border-radius: 4px; font-weight: 600; font-size: 10px; }
        .filter-strip {
            display: flex;
            align-items: center;
            gap: 10px;
            background: #ffffff;
            padding: 10px 14px;
            border-radius: 8px;
            border: 1px solid var(--fac-border);
        }
    </style>
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="faculty-dashboard" style="display:flex; flex-direction:column; gap:16px;">

        <!-- Header -->
        <div class="faculty-dashboard-heading" style="margin-bottom:0; flex-wrap:wrap; gap:12px;">
            <div>
                <h1>Application Management</h1>
                <p>Review and manage student applications for campus placement drives</p>
            </div>
        </div>

        <!-- Stats Cards -->
        <div class="faculty-metric-grid">
            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                    </span>
                    <span class="faculty-tag">TOTAL APPLICATIONS</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblTotalApps" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">All placement drives</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>
                    </span>
                    <span class="faculty-tag">PENDING REVIEW</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblPendingReview" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">Awaiting initial screening</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/></svg>
                    </span>
                    <span class="faculty-tag">SHORTLISTED</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblShortlisted" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">Cleared initial screening</div>
            </article>

            <article class="faculty-metric-card">
                <div class="faculty-metric-top">
                    <span class="faculty-metric-icon">
                        <svg viewBox="0 0 24 24"><rect x="2" y="7" width="20" height="14" rx="2" ry="2"/><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"/></svg>
                    </span>
                    <span class="faculty-tag">OFFERS EXTENDED</span>
                </div>
                <div class="faculty-metric-value"><asp:Label ID="lblOffers" runat="server" Text="0" /></div>
                <div class="faculty-metric-caption">Final offers to candidates</div>
            </article>
        </div>

        <!-- Filter Strip -->
        <div class="filter-strip">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by student name, company, or role..." 
                style="flex:1; padding:7px 10px; font-size:11px; border:1px solid #dde3ea; border-radius:6px;" />
            <asp:DropDownList ID="ddlStatus" runat="server" style="padding:7px 10px; font-size:11px; border:1px solid #dde3ea; border-radius:6px;">
                <asp:ListItem Value="ALL" Text="All Status" Selected="True" />
                <asp:ListItem Value="Applied" Text="Applied" />
                <asp:ListItem Value="Shortlisted" Text="Shortlisted" />
                <asp:ListItem Value="In Process" Text="In Process" />
                <asp:ListItem Value="Offered" Text="Offered" />
                <asp:ListItem Value="Rejected" Text="Rejected" />
                <asp:ListItem Value="Withdrawn" Text="Withdrawn" />
            </asp:DropDownList>
            <asp:DropDownList ID="ddlDrive" runat="server" style="padding:7px 10px; font-size:11px; border:1px solid #dde3ea; border-radius:6px; min-width:200px;">
                <asp:ListItem Value="ALL" Text="All Drives" Selected="True" />
            </asp:DropDownList>
            <asp:Button ID="btnFilter" runat="server" Text="Filter" OnClick="btnFilter_Click" 
                style="background:var(--fac-teal); color:#fff; border:none; padding:7px 14px; border-radius:6px; font-size:11px; font-weight:600; cursor:pointer;" />
        </div>

        <!-- Applications Table -->
        <section class="faculty-panel">
            <div class="faculty-panel-heading">
                <div>
                    <h2>Student Applications</h2>
                    <p>Review and update application statuses</p>
                </div>
            </div>

            <table class="app-table">
                <thead>
                    <tr>
                        <th>Student</th>
                        <th>Placement Drive</th>
                        <th>Status</th>
                        <th>Recruitment Stage</th>
                        <th>Offer CTC</th>
                        <th>Applied Date</th>
                        <th style="width: 120px;">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptApplications" runat="server" OnItemCommand="rptApplications_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div>
                                        <strong><%# Eval("StudentName") %></strong>
                                        <div style="font-size:10px; color:var(--fac-muted);"><%# Eval("StudentRollNo") %></div>
                                    </div>
                                </td>
                                <td>
                                    <div>
                                        <strong><%# Eval("CompanyName") %></strong>
                                        <div style="font-size:10px; color:var(--fac-muted);"><%# Eval("JobRole") %></div>
                                    </div>
                                </td>
                                <td>
                                    <span class='<%# "badge-" + Eval("ApplicationStatus").ToString().ToLower() %>'><%# Eval("ApplicationStatus") %></span>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtRecruitmentStage" runat="server" Text='<%# Eval("RecruitmentStage") %>' 
                                        style="width:100%; padding:4px 8px; font-size:10px; border:1px solid #dde3ea; border-radius:4px;" />
                                </td>
                                <td>
                                    <asp:TextBox ID="txtOfferCTC" runat="server" Text='<%# Eval("OfferPackage") %>' 
                                        placeholder="LPA" style="width:70px; padding:4px 8px; font-size:10px; border:1px solid #dde3ea; border-radius:4px;" />
                                </td>
                                <td><%# Eval("AppliedDate", "{0:MMM dd, yyyy}") %></td>
                                <td>
                                    <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"
                                        style="padding:4px 8px; font-size:10px; border:1px solid #dde3ea; border-radius:4px; min-width:120px;">
                                        <asp:ListItem Value="Applied" Text="Applied" />
                                        <asp:ListItem Value="Shortlisted" Text="Shortlisted" />
                                        <asp:ListItem Value="In Process" Text="In Process" />
                                        <asp:ListItem Value="Offered" Text="Offered" />
                                        <asp:ListItem Value="Rejected" Text="Rejected" />
                                        <asp:ListItem Value="Withdrawn" Text="Withdrawn" />
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="hfApplicationId" runat="server" Value='<%# Eval("ApplicationId") %>' />
                                    <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("ApplicationId") %>' 
                                        CausesValidation="false" style="font-size:10px; color:var(--fac-teal); margin-left:8px;">View</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <asp:Panel ID="pnlEmpty" runat="server" Visible="false" style="text-align:center; padding:40px; color:var(--fac-muted);">
                No applications match the current filters.
            </asp:Panel>

        </section>

    </div>
</asp:Content>