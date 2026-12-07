<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true" CodeBehind="Notifications.aspx.cs"
    Inherits="PlacementPrep.Notifications" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Notifications | Admin Portal</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="users-page">

        <div class="command-label">
            ADMIN NOTIFICATIONS <span>/ System Alerts</span>
        </div>

        <div class="dashboard-heading-row">
            <div class="dashboard-heading">
                <h1>Notifications Center</h1>
                <p>Monitor platform-wide alerts, system health events, security notifications, and administrative actions.</p>
            </div>
            <div class="heading-actions">
                <button type="button" class="action-button" onclick="alert('Notification preferences to be implemented')">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><circle cx="12" cy="12" r="3"></circle><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06-.06a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z"></path></svg>
                    Preferences
                </button>
            </div>
        </div>

        <!-- Filter Chips -->
        <div style="display:flex; flex-wrap:wrap; gap:8px; margin-bottom:16px;">
            <asp:LinkButton ID="chipAll" runat="server" CssClass="admin-chip-btn active" CommandArgument="All" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--admin-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--admin-ink); text-decoration:none;">All Alerts (<asp:Literal ID="litCountAll" runat="server" Text="0" />)</asp:LinkButton>
            <asp:LinkButton ID="chipUnread" runat="server" CssClass="admin-chip-btn" CommandArgument="Unread" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--admin-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--admin-ink); text-decoration:none;">Unread (<asp:Literal ID="litCountUnread" runat="server" Text="0" />)</asp:LinkButton>
            <asp:LinkButton ID="chipSecurity" runat="server" CssClass="admin-chip-btn" CommandArgument="Security" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--admin-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--admin-ink); text-decoration:none;">Security</asp:LinkButton>
            <asp:LinkButton ID="chipSystem" runat="server" CssClass="admin-chip-btn" CommandArgument="System" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--admin-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--admin-ink); text-decoration:none;">System</asp:LinkButton>
            <asp:LinkButton ID="chipPlatform" runat="server" CssClass="admin-chip-btn" CommandArgument="Platform" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--admin-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--admin-ink); text-decoration:none;">Platform</asp:LinkButton>
        </div>

        <!-- Notifications List -->
        <div class="users-table-panel" style="margin-top:0;">
            <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
                <ItemTemplate>
                    <div class='<%# "admin-notification-card " + (Convert.ToBoolean(Eval("IsRead")) ? "is-read" : "is-unread") %>' style="background:#fff; border:1px solid var(--admin-border); border-radius:8px; padding:16px; margin-bottom:12px; display:flex; gap:12px; <%# Convert.ToBoolean(Eval("IsRead")) ? "opacity:0.7;" : "" %>">
                        <div class='<%# "admin-notif-icon notif-icon-" + Eval("CategoryType") %>' style="width:40px; height:40px; border-radius:8px; display:flex; align-items:center; justify-content:center; flex-shrink:0;">
                            <%# Eval("IconHtml") %>
                        </div>
                        
                        <div class="admin-notif-body" style="flex:1; min-width:0;">
                            <div class="admin-notif-title-row" style="display:flex; align-items:center; justify-content:space-between; gap:12px; margin-bottom:4px;">
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <strong class="admin-notif-title" style="font-size:13px; color:var(--admin-ink);"><%# Eval("Title") %></strong>
                                    <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "<span style='font-size:9px; font-weight:700; padding:2px 6px; background:var(--admin-teal); color:#fff; border-radius:4px;'>NEW</span>" %>
                                </div>
                                <span class="admin-notif-time" style="font-size:10px; color:var(--admin-muted);"><%# Eval("TimeAgo") %></span>
                            </div>
                            
                            <p class="admin-notif-message" style="font-size:11px; color:var(--admin-muted); margin:0 0 12px; line-height:1.5;"><%# Eval("Message") %></p>
                            
                            <div class="admin-notif-actions-row" style="display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:8px;">
                                <span class='<%# "admin-notif-category-tag notif-tag-" + Eval("CategoryType") %>' style="font-size:9px; font-weight:700; padding:2px 8px; border-radius:4px;"><%# Eval("Category") %></span>
                                
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <a href='<%# ResolveUrl(Eval("ActionUrl").ToString()) %>' class="action-button primary" style="font-size:10px; padding:4px 10px; text-decoration:none;">
                                        <%# Eval("ActionText") %> &rarr;
                                    </a>
                                    <asp:LinkButton ID="btnToggleRead" runat="server" CommandName="ToggleRead" CommandArgument='<%# Eval("Id") %>' CssClass="admin-notif-dismiss-btn" ToolTip="Toggle read status" style="font-size:10px; color:var(--admin-muted); text-decoration:none;">
                                        <%# Convert.ToBoolean(Eval("IsRead")) ? "Mark Unread" : "Mark Read" %>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Empty State -->
        <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" style="text-align:center; padding:40px 20px; background:#fff; border:1px dashed var(--admin-border); border-radius:12px; color:var(--admin-muted);">
            <svg viewBox="0 0 24 24" width="40" height="40" fill="none" stroke="var(--admin-muted)" stroke-width="1.8" style="margin:0 auto 10px; display:block;"><path d="M18 9a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9"/><path d="M10 21h4"/></svg>
            <strong style="font-size:14px; color:var(--admin-ink); display:block; margin-bottom:4px;">No alerts in this category</strong>
            <p style="font-size:11px; margin:0 0 14px;">All caught up with platform notifications.</p>
            <asp:Button ID="btnResetFilter" runat="server" Text="View All Alerts" OnClick="btnResetFilter_Click" CssClass="action-button" style="font-size:11px;" />
        </asp:Panel>

    </div>
</asp:Content>