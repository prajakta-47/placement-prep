<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Faculty.Master"
    AutoEventWireup="true" CodeBehind="Notifications.aspx.cs"
    Inherits="PlacementPrep.Faculty.Notifications" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <title>Notifications | Faculty Portal</title>
</asp:Content>

<asp:Content ID="ContentMain" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="faculty-dashboard" style="display:flex; flex-direction:column; gap:16px;">

        <!-- Header -->
        <div class="faculty-dashboard-heading" style="margin-bottom:0; flex-wrap:wrap; gap:12px;">
            <div>
                <h1>Notifications &amp; Alerts</h1>
                <p>Stay updated with campus recruitment announcements, student activities, and system alerts</p>
            </div>
            <div style="display:flex; align-items:center; gap:8px;">
                <asp:Button ID="btnMarkAllRead" runat="server" Text="Mark All as Read" OnClick="btnMarkAllRead_Click" 
                    style="height:34px; padding:0 14px; background:#fff; color:var(--fac-teal); border:1px solid var(--fac-teal); border-radius:6px; font-size:11px; font-weight:600; cursor:pointer;" />
                <a href="<%= ResolveUrl("~/Faculty/Settings.aspx") %>" class="btn-teal" style="background:#fff; color:var(--fac-teal); border:1px solid var(--fac-teal); height:34px; padding:0 14px; display:inline-flex; align-items:center; text-decoration:none; font-size:11px; font-weight:600;">Preferences</a>
            </div>
        </div>

        <!-- Filter Chips -->
        <div style="display:flex; flex-wrap:wrap; gap:8px; margin-bottom:16px;">
            <asp:LinkButton ID="chipAll" runat="server" CssClass="faculty-chip-btn active" CommandArgument="All" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--fac-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--fac-text); text-decoration:none;">All Notifications (<asp:Literal ID="litCountAll" runat="server" Text="0" />)</asp:LinkButton>
            <asp:LinkButton ID="chipUnread" runat="server" CssClass="faculty-chip-btn" CommandArgument="Unread" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--fac-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--fac-text); text-decoration:none;">Unread (<asp:Literal ID="litCountUnread" runat="server" Text="0" />)</asp:LinkButton>
            <asp:LinkButton ID="chipDrives" runat="server" CssClass="faculty-chip-btn" CommandArgument="Drive" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--fac-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--fac-text); text-decoration:none;">Placement Drives</asp:LinkButton>
            <asp:LinkButton ID="chipStudents" runat="server" CssClass="faculty-chip-btn" CommandArgument="Student" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--fac-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--fac-text); text-decoration:none;">Student Alerts</asp:LinkButton>
            <asp:LinkButton ID="chipSystem" runat="server" CssClass="faculty-chip-btn" CommandArgument="System" OnClick="Filter_Click" style="display:inline-flex; align-items:center; gap:6px; padding:6px 12px; background:#fff; border:1px solid var(--fac-border); border-radius:20px; font-size:10px; font-weight:600; color:var(--fac-text); text-decoration:none;">System Alerts</asp:LinkButton>
        </div>

        <!-- Notifications List -->
        <div class="faculty-panel">
            <asp:Repeater ID="rptNotifications" runat="server" OnItemCommand="rptNotifications_ItemCommand">
                <ItemTemplate>
                    <div class='<%# "faculty-notification-card " + (Convert.ToBoolean(Eval("IsRead")) ? "is-read" : "is-unread") %>' style="background:#fff; border:1px solid var(--fac-border); border-radius:8px; padding:16px; margin-bottom:12px; display:flex; gap:12px; <%# Convert.ToBoolean(Eval("IsRead")) ? "opacity:0.7;" : "" %>'>
                        <div class='<%# "faculty-notif-icon notif-icon-" + Eval("CategoryType") %>' style="width:36px; height:36px; border-radius:8px; display:flex; align-items:center; justify-content:center; flex-shrink:0;">
                            <%# Eval("IconHtml") %>
                        </div>
                        
                        <div class="faculty-notif-body" style="flex:1; min-width:0;">
                            <div class="faculty-notif-title-row" style="display:flex; align-items:center; justify-content:space-between; gap:12px; margin-bottom:4px;">
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <strong class="faculty-notif-title" style="font-size:12px; color:var(--fac-text);"><%# Eval("Title") %></strong>
                                    <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "<span style='font-size:9px; font-weight:700; padding:2px 6px; background:var(--fac-teal); color:#fff; border-radius:4px;'>NEW</span>" %>
                                </div>
                                <span class="faculty-notif-time" style="font-size:10px; color:var(--fac-muted);"><%# Eval("TimeAgo") %></span>
                            </div>
                            
                            <p class="faculty-notif-message" style="font-size:11px; color:var(--fac-muted); margin:0 0 12px; line-height:1.5;"><%# Eval("Message") %></p>
                            
                            <div class="faculty-notif-actions-row" style="display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:8px;">
                                <span class='<%# "faculty-notif-category-tag notif-tag-" + Eval("CategoryType") %>' style="font-size:9px; font-weight:700; padding:2px 8px; border-radius:4px;"><%# Eval("Category") %></span>
                                
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <a href='<%# ResolveUrl(Eval("ActionUrl").ToString()) %>' class="btn-teal" style="font-size:10px; padding:4px 10px; text-decoration:none; background:#fff; color:var(--fac-teal); border:1px solid var(--fac-teal); border-radius:4px;">
                                        <%# Eval("ActionText") %> &rarr;
                                    </a>
                                    <asp:LinkButton ID="btnToggleRead" runat="server" CommandName="ToggleRead" CommandArgument='<%# Eval("Id") %>' CssClass="faculty-notif-dismiss-btn" ToolTip="Toggle read status" style="font-size:10px; color:var(--fac-muted); text-decoration:none;">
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
        <asp:Panel ID="pnlEmptyState" runat="server" Visible="false" style="text-align:center; padding:40px 20px; background:#fff; border:1px dashed var(--fac-border); border-radius:12px; color:var(--fac-muted);">
            <svg viewBox="0 0 24 24" width="40" height="40" fill="none" stroke="var(--fac-muted)" stroke-width="1.8" style="margin:0 auto 10px; display:block;"><path d="M18 9a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9"/><path d="M10 21h4"/></svg>
            <strong style="font-size:14px; color:var(--fac-text); display:block; margin-bottom:4px;">No notifications in this category</strong>
            <p style="font-size:11px; margin:0 0 14px;">You are all caught up with your faculty portal alerts.</p>
            <asp:Button ID="btnResetFilter" runat="server" Text="View All Notifications" OnClick="btnResetFilter_Click" style="height:34px; padding:0 14px; background:var(--fac-teal); color:#fff; border:none; border-radius:6px; font-size:11px; font-weight:600; cursor:pointer;" />
        </asp:Panel>

    </div>
</asp:Content>