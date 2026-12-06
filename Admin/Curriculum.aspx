<%@ Page Title="Placement Training Curriculum" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true" CodeBehind="Curriculum.aspx.cs"
    Inherits="PlacementPrep.Curriculum" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Placement Training Curriculum &amp; Roadmaps | Placement Prep Admin</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="admin-shell-page">

    <!-- Page Header -->
    <div class="users-header">
        <div>
            <div class="users-breadcrumb">
                <a href="<%= ResolveUrl("~/Admin/AdminDashboard.aspx") %>">Dashboard</a>
                <span>/</span>
                <span>Academic Training</span>
                <span>/</span>
                <span>Curriculum Roadmaps</span>
            </div>
            <h1 class="users-title">Placement Preparation Curriculum &amp; Syllabi</h1>
            <p class="users-subtitle">
                Create, edit and retire preparation tracks and their units, and record how much of each unit has been covered.
            </p>
        </div>
        <div class="users-header-actions">
            <a href="<%= ResolveUrl("~/Admin/QuestionBank.aspx") %>" class="action-button">Question Bank</a>
            <asp:LinkButton ID="btnAddTrack" runat="server" CssClass="action-button primary"
                OnClick="btnAddTrack_Click" CausesValidation="false">+ Add Track</asp:LinkButton>
        </div>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="users-alert" role="status">
        <asp:Literal ID="litMessage" runat="server" />
    </asp:Panel>

    <!-- KPI cards (live from the database) -->
    <div class="users-kpi-grid">
        <div class="users-kpi-card">
            <span class="users-kpi-label">Curriculum Tracks</span>
            <div class="users-kpi-value"><asp:Literal ID="litKpiTracks" runat="server" /></div>
            <span class="users-kpi-sub">Aptitude, technical &amp; soft-skill roadmaps</span>
        </div>
        <div class="users-kpi-card">
            <span class="users-kpi-label">Learning Units</span>
            <div class="users-kpi-value"><asp:Literal ID="litKpiUnits" runat="server" /></div>
            <span class="users-kpi-sub"><asp:Literal ID="litKpiFull" runat="server" /> fully covered</span>
        </div>
        <div class="users-kpi-card">
            <span class="users-kpi-label">Average Coverage</span>
            <div class="users-kpi-value"><asp:Literal ID="litKpiCoverage" runat="server" /></div>
            <span class="users-kpi-sub">Across all units</span>
        </div>
        <div class="users-kpi-card">
            <span class="users-kpi-label">Faculty Mentors</span>
            <div class="users-kpi-value"><asp:Literal ID="litKpiFaculty" runat="server" /></div>
            <span class="users-kpi-sub">Approved faculty accounts</span>
        </div>
    </div>

    <!-- Tracks -->
    <div class="curriculum-grid">
        <asp:Repeater ID="rptTracks" runat="server" OnItemCommand="rptTracks_ItemCommand">
            <ItemTemplate>
                <div class="curriculum-card">
                    <div class="curriculum-card-header">
                        <div class="curriculum-card-icon">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                                <%# IconPath(Container.ItemIndex) %>
                            </svg>
                        </div>
                        <div class="curriculum-card-title">
                            <h3><%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></h3>
                            <p><%# Server.HtmlEncode(Convert.ToString(Eval("Subtitle"))) %></p>
                        </div>
                    </div>
                    <ul class="curriculum-milestones">
                        <asp:Repeater ID="rptUnits" runat="server" DataSource='<%# Eval("Units") %>' OnItemCommand="rptUnits_ItemCommand">
                            <ItemTemplate>
                                <li class="curriculum-milestone-item">
                                    <span><strong>Unit <%# Eval("UnitNumber") %>:</strong> <%# Server.HtmlEncode(Convert.ToString(Eval("Title"))) %></span>
                                    <span>
                                        <span class='<%# Eval("CoverageClass") %>'><i></i><%# Eval("CoveragePercent") %>% Covered</span>
                                        <asp:LinkButton runat="server" CssClass="table-link" CommandName="EditUnit"
                                            CommandArgument='<%# Eval("UnitId") %>' CausesValidation="false">Edit</asp:LinkButton>
                                        <asp:LinkButton runat="server" CssClass="table-link" CommandName="DeleteUnit"
                                            CommandArgument='<%# Eval("UnitId") %>' CausesValidation="false" ForeColor="#b91c1c"
                                            OnClientClick="return confirm('Delete this unit?');">Delete</asp:LinkButton>
                                    </span>
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                    <div class="users-actions" style="padding:8px 16px 14px;">
                        <asp:LinkButton runat="server" CssClass="table-link" CommandName="AddUnit"
                            CommandArgument='<%# Eval("TrackId") %>' CausesValidation="false">+ Add Unit</asp:LinkButton>
                        <asp:LinkButton runat="server" CssClass="table-link" CommandName="EditTrack"
                            CommandArgument='<%# Eval("TrackId") %>' CausesValidation="false">Edit Track</asp:LinkButton>
                        <asp:LinkButton runat="server" CssClass="table-link" CommandName="DeleteTrack"
                            CommandArgument='<%# Eval("TrackId") %>' CausesValidation="false" ForeColor="#b91c1c"
                            OnClientClick="return confirm('Delete this track and all of its units?');">Delete Track</asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Faculty mentors (real approved faculty accounts) -->
    <div class="details-section-card">
        <div class="details-section-header">
            <div>
                <h2>Faculty Mentors</h2>
                <p class="text-muted" style="margin: 3px 0 0; font-size: 11px;">
                    Approved faculty accounts available to oversee cohort readiness. Manage accounts under User Management.
                </p>
            </div>
        </div>
        <div class="table-scroll">
            <table class="users-table">
                <thead>
                    <tr><th>Faculty Mentor</th><th>Department</th><th>Email</th><th style="width:120px;">Status</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptFaculty" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><strong><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></strong></td>
                                <td><%# Server.HtmlEncode(Convert.ToString(Eval("Department"))) %></td>
                                <td><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></td>
                                <td><span class="status-pill status-active"><i></i><%# Eval("AccountStatus") %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Track modal -->
    <asp:Panel ID="pnlTrackModal" runat="server" Visible="false" CssClass="users-modal-backdrop">
        <div class="users-modal" role="dialog" aria-modal="true">
            <div class="users-modal-header">
                <h2><asp:Literal ID="litTrackTitle" runat="server" Text="Add Track" /></h2>
                <asp:LinkButton ID="btnCloseTrack" runat="server" CssClass="users-modal-close"
                    OnClick="btnCloseModal_Click" CausesValidation="false" aria-label="Close">&times;</asp:LinkButton>
            </div>
            <div class="users-modal-body">
                <asp:HiddenField ID="hfTrackId" runat="server" Value="0" />
                <div class="users-form-grid">
                    <div class="users-field users-field-span">
                        <label for="<%= txtTrackTitle.ClientID %>">Track title</label>
                        <asp:TextBox ID="txtTrackTitle" runat="server" MaxLength="200" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTrackTitle" ValidationGroup="TrackForm"
                            ErrorMessage="Title is required." Display="Dynamic" CssClass="field-error" />
                    </div>
                    <div class="users-field users-field-span">
                        <label for="<%= txtTrackSubtitle.ClientID %>">Description</label>
                        <asp:TextBox ID="txtTrackSubtitle" runat="server" MaxLength="300" />
                    </div>
                    <div class="users-field">
                        <label for="<%= txtTrackOrder.ClientID %>">Display order</label>
                        <asp:TextBox ID="txtTrackOrder" runat="server" MaxLength="4" Text="0" />
                        <asp:RangeValidator runat="server" ControlToValidate="txtTrackOrder" ValidationGroup="TrackForm"
                            Type="Integer" MinimumValue="0" MaximumValue="9999" ErrorMessage="Enter a whole number." Display="Dynamic" CssClass="field-error" />
                    </div>
                </div>
            </div>
            <div class="users-modal-footer">
                <asp:LinkButton ID="btnCancelTrack" runat="server" CssClass="action-button"
                    OnClick="btnCloseModal_Click" CausesValidation="false">Cancel</asp:LinkButton>
                <asp:LinkButton ID="btnSaveTrack" runat="server" CssClass="action-button primary"
                    OnClick="btnSaveTrack_Click" ValidationGroup="TrackForm">Save Track</asp:LinkButton>
            </div>
        </div>
    </asp:Panel>

    <!-- Unit modal -->
    <asp:Panel ID="pnlUnitModal" runat="server" Visible="false" CssClass="users-modal-backdrop">
        <div class="users-modal" role="dialog" aria-modal="true">
            <div class="users-modal-header">
                <h2><asp:Literal ID="litUnitTitle" runat="server" Text="Add Unit" /></h2>
                <asp:LinkButton ID="btnCloseUnit" runat="server" CssClass="users-modal-close"
                    OnClick="btnCloseModal_Click" CausesValidation="false" aria-label="Close">&times;</asp:LinkButton>
            </div>
            <div class="users-modal-body">
                <asp:HiddenField ID="hfUnitId" runat="server" Value="0" />
                <asp:HiddenField ID="hfUnitTrackId" runat="server" Value="0" />
                <div class="users-form-grid">
                    <div class="users-field users-field-span">
                        <label for="<%= txtUnitTitle.ClientID %>">Unit title</label>
                        <asp:TextBox ID="txtUnitTitle" runat="server" MaxLength="300" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUnitTitle" ValidationGroup="UnitForm"
                            ErrorMessage="Title is required." Display="Dynamic" CssClass="field-error" />
                    </div>
                    <div class="users-field">
                        <label for="<%= txtUnitNumber.ClientID %>">Unit number</label>
                        <asp:TextBox ID="txtUnitNumber" runat="server" MaxLength="3" />
                        <asp:RangeValidator runat="server" ControlToValidate="txtUnitNumber" ValidationGroup="UnitForm"
                            Type="Integer" MinimumValue="1" MaximumValue="999" ErrorMessage="Enter 1 or more (blank = next number)." Display="Dynamic" CssClass="field-error" />
                    </div>
                    <div class="users-field">
                        <label for="<%= txtCoverage.ClientID %>">Coverage % (0-100)</label>
                        <asp:TextBox ID="txtCoverage" runat="server" MaxLength="3" Text="0" />
                        <asp:RangeValidator runat="server" ControlToValidate="txtCoverage" ValidationGroup="UnitForm"
                            Type="Integer" MinimumValue="0" MaximumValue="100" ErrorMessage="Coverage must be 0 to 100." Display="Dynamic" CssClass="field-error" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCoverage" ValidationGroup="UnitForm"
                            ErrorMessage="Coverage is required." Display="Dynamic" CssClass="field-error" />
                    </div>
                </div>
            </div>
            <div class="users-modal-footer">
                <asp:LinkButton ID="btnCancelUnit" runat="server" CssClass="action-button"
                    OnClick="btnCloseModal_Click" CausesValidation="false">Cancel</asp:LinkButton>
                <asp:LinkButton ID="btnSaveUnit" runat="server" CssClass="action-button primary"
                    OnClick="btnSaveUnit_Click" ValidationGroup="UnitForm">Save Unit</asp:LinkButton>
            </div>
        </div>
    </asp:Panel>

</div>
</asp:Content>
