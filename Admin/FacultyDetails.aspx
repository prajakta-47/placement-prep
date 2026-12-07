<%@ Page Title="Faculty Details" Language="C#" MasterPageFile="~/Admin.Master"
    AutoEventWireup="true" CodeBehind="FacultyDetails.aspx.cs"
    Inherits="PlacementPrep.FacultyDetails" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Faculty Details | Admin Portal</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="users-page">

        <div class="command-label">
            USER MANAGEMENT <span>/ Faculty Profile</span>
        </div>

        <div class="dashboard-heading-row">
            <div class="dashboard-heading">
                <h1>
                    <asp:Label ID="lblFacultyName" runat="server" Text="Faculty Name" />
                </h1>
                <p>
                    <asp:Label ID="lblFacultyEmail" runat="server" Text="faculty@campus.edu" /> &bull; 
                    <asp:Label ID="lblFacultyDept" runat="server" Text="Department" />
                </p>
            </div>
            <div class="heading-actions">
                <a href="<%= ResolveUrl("~/Admin/ManageUsers.aspx") %>" class="action-button">&larr; Back to User Management</a>
            </div>
        </div>

        <!-- Status & Quick Info -->
        <div style="display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:12px; margin-bottom:20px; padding: 12px 16px; background:#fff; border:1px solid var(--admin-border); border-radius:10px;">
            <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                <span class="status-pill status-active" style="font-size:10px; padding:3px 8px; border-radius:20px; font-weight:700;" id="statusBadge" runat="server">
                    <asp:Label ID="lblStatus" runat="server" Text="Active" />
                </span>
                <span style="font-size:11px; color:var(--admin-muted);">
                    Role: <strong>Faculty</strong> &bull; Joined: <strong><asp:Label ID="lblCreatedAt" runat="server" Text="MMM dd, yyyy" /></strong>
                </span>
            </div>
            <div style="display:flex; gap:8px;">
                <a href="<%= ResolveUrl("~/Admin/ManageUsers.aspx") %>" class="action-button">Edit User</a>
            </div>
        </div>

        <!-- Main Content Grid -->
        <div style="display:grid; grid-template-columns: 1fr 340px; gap: 20px;">

            <!-- Left Column -->
            <div style="display:flex; flex-direction:column; gap:16px;">

                <!-- Profile Overview -->
                <section class="panel">
                    <div class="panel-heading">
                        <h2>Profile Overview</h2>
                    </div>

                    <div style="display:grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-top: 12px;">
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Full Name</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailName" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Email</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailEmail" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">User ID</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailUserId" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Phone</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailPhone" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Department</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailDept" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Designation</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailDesignation" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Employee ID</label>
                            <strong style="font-size:14px; color:var(--admin-ink);"><asp:Label ID="lblDetailEmployeeId" runat="server" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Account Status</label>
                            <span class="status-pill status-active" style="font-size:10px; padding:3px 8px; border-radius:20px; font-weight:700;"><asp:Label ID="lblDetailStatus" runat="server" /></span>
                        </div>
                    </div>

                </section>

                <!-- Teaching Assignments -->
                <section class="panel">
                    <div class="panel-heading">
                        <div>
                            <h2>Teaching Assignments</h2>
                            <p>Courses and batches assigned to this faculty member</p>
                        </div>
                    </div>

                    <table class="users-table" style="margin-top:12px;">
                        <thead>
                            <tr>
                                <th>Course</th>
                                <th>Batch</th>
                                <th>Semester</th>
                                <th>Students</th>
                                <th>Academic Year</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptAssignments" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><strong><%# Eval("CourseName") %></strong></td>
                                        <td><%# Eval("Batch") %></td>
                                        <td><%# Eval("Semester") %></td>
                                        <td><%# Eval("StudentCount") %></td>
                                        <td><%# Eval("AcademicYear") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>

                </section>

                <!-- Placement Activities -->
                <section class="panel">
                    <div class="panel-heading">
                        <div>
                            <h2>Placement Activities</h2>
                            <p>Drives coordinated and student mentoring activities</p>
                        </div>
                    </div>

                    <div style="display:flex; flex-direction:column; gap:12px; margin-top:12px;">
                        <asp:Repeater ID="rptActivities" runat="server">
                            <ItemTemplate>
                                <div style="background:#f8fafc; border:1px solid var(--admin-border); border-radius:8px; padding:16px;">
                                    <div style="display:flex; justify-content:space-between; align-items:flex-start; gap:12px;">
                                        <div>
                                            <strong style="font-size:12px; color:var(--admin-ink);"><%# Eval("ActivityName") %></strong>
                                            <div style="font-size:11px; color:var(--admin-muted); margin-top:2px;"><%# Eval("Description") %></div>
                                        </div>
                                        <div style="text-align:right;">
                                            <span class="status-pill status-<%# Eval("Status").ToString().ToLower() %>" style="font-size:10px; padding:2px 8px; border-radius:20px; font-weight:700;"><%# Eval("Status") %></span>
                                            <div style="font-size:10px; color:var(--admin-muted); margin-top:4px;"><%# Eval("Date") %></div>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                </section>

            </div>

            <!-- Right Column -->
            <aside style="display:flex; flex-direction:column; gap:16px;">

                <!-- Account Info Card -->
                <section class="panel">
                    <div class="panel-heading">
                        <h2>Account Information</h2>
                    </div>

                    <div style="margin-top: 12px; display:flex; flex-direction:column; gap:12px;">
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">User ID</label>
                            <span class="users-kpi-value" style="font-size:16px;"><asp:Label ID="lblUserId" runat="server" /></span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Last Login</label>
                            <strong style="font-size:13px; color:var(--admin-ink);"><asp:Label ID="lblLastLogin" runat="server" Text="Never" /></strong>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">2FA Status</label>
                            <span class="status-pill status-active" style="font-size:10px; padding:3px 8px; border-radius:20px; font-weight:700;">Enabled</span>
                        </div>
                        <div>
                            <label style="font-size:10px; color:var(--admin-muted); font-weight:600; text-transform:uppercase; letter-spacing:0.5px; display:block; margin-bottom:4px;">Password Last Changed</label>
                            <strong style="font-size:13px; color:var(--admin-ink);"><asp:Label ID="lblPwdChanged" runat="server" Text="Never" /></strong>
                        </div>
                    </div>

                </section>

                <!-- Permissions -->
                <section class="panel">
                    <div class="panel-heading">
                        <h2>Permissions</h2>
                    </div>

                    <div style="margin-top: 12px; display:flex; flex-direction:column; gap:8px;">
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" checked disabled /> <span><strong>Student Management</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" checked disabled /> <span><strong>Placement Drive Management</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" checked disabled /> <span><strong>Application Review</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" checked disabled /> <span><strong>Curriculum Management</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" /> <span><strong>System Administration</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" /> <span><strong>User Management</strong></span>
                        </label>
                        <label style="display:flex; align-items:center; gap:8px; cursor:pointer; font-size:11px;">
                            <input type="checkbox" /> <span><strong>Reports &amp; Analytics</strong></span>
                        </label>
                    </div>

                </section>

                <!-- Quick Actions -->
                <section class="panel">
                    <div class="panel-heading">
                        <h2>Quick Actions</h2>
                    </div>
                    <div style="display:flex; flex-direction:column; gap:8px; margin-top:12px;">
                        <a href="<%= ResolveUrl("~/Admin/ManageUsers.aspx") %>" class="action-button" style="text-align:center; text-decoration:none;">Edit Faculty Account</a>
                        <a href="javascript:void(0);" class="action-button" style="text-align:center; text-decoration:none; background:#fff; color:var(--admin-teal); border:1px solid var(--admin-teal);" onclick="alert('Reset password functionality to be implemented')">Reset Password</a>
                        <a href="javascript:void(0);" class="action-button" style="text-align:center; text-decoration:none; background:#fff; color:var(--admin-teal); border:1px solid var(--admin-teal);" onclick="alert('Send notification functionality to be implemented')">Send Notification</a>
                        <a href="<%= ResolveUrl("~/Admin/ManageUsers.aspx") %>" class="action-button secondary" style="text-align:center; text-decoration:none;">Back to User Management</a>
                    </div>
                </section>

            </aside>

        </div>

    </div>
</asp:Content>