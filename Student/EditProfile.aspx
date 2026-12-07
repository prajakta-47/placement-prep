<%@ Page Title="Edit Profile" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="EditProfile.aspx.cs"
    Inherits="PlacementPrep.EditProfile" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Edit Profile | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-edit-profile-container">
        
        <!-- Header -->
        <header class="student-aptitude-header">
            <div>
                <div class="student-analyzer-tag" style="margin-bottom:4px;">
                    <span class="tag-dot"></span>
                    <span>STUDENT PROFILE &bull; PERSONAL INFORMATION</span>
                </div>
                <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; letter-spacing:-0.5px;">Edit Profile</h1>
                <p style="margin:0; font-size:11px; color:#64748b;">
                    Update your personal details, contact information, and academic credentials.
                </p>
            </div>
        </header>

        <!-- Feedback Banner -->
        <asp:Panel ID="pnlNotice" runat="server" Visible="false" CssClass="stu-alert success" style="margin-bottom:16px;">
            <asp:Literal ID="litNotice" runat="server" />
        </asp:Panel>

        <!-- Main Form Card -->
        <div class="student-extracted-card" style="max-width: 720px;">
            
            <div class="student-extracted-card-header">
                <h3>
                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"/><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"/></svg>
                    <span>Personal Information</span>
                </h3>
            </div>

            <asp:ValidationSummary ID="valSummary" runat="server"
                ValidationGroup="vgProfile"
                CssClass="stu-val-summary"
                HeaderText="Please correct the following errors:" />

            <!-- Avatar Row -->
            <div class="settings-avatar-row" style="padding: 16px 20px; border-bottom: 1px solid #eeedf5; margin-bottom: 20px;">
                <div class="settings-avatar-circle">
                    <asp:Literal ID="litAvatarInitials" runat="server" Text="VP" />
                    <asp:Image ID="imgAvatar" runat="server" Visible="false" CssClass="settings-avatar-img" AlternateText="Avatar" />
                </div>
                <div style="display:flex; flex-direction:column; gap:6px;">
                    <strong style="font-size:12px; color:var(--stu-text);">Profile Photo</strong>
                    <small style="color:#64748b; font-size:10px;">Recommended size: Square PNG or JPG, max 2MB.</small>
                    <asp:FileUpload ID="fuProfilePhoto" runat="server" CssClass="stu-btn-outline" style="font-size:10px; padding:4px 8px;" />
                </div>
            </div>

            <!-- Personal Inputs Grid -->
            <div class="form-grid-2col" style="padding: 0 20px 20px;">
                
                <div class="form-field-group">
                    <label>Full Name <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="stu-input" />
                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" ErrorMessage="Full name is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="vgProfile" />
                </div>

                <div class="form-field-group">
                    <label>Roll / Enrollment Number</label>
                    <asp:TextBox ID="txtRollNumber" runat="server" CssClass="stu-input" Enabled="false" style="background:#f8fafc;" />
                </div>

                <div class="form-field-group">
                    <label>Email Address <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="stu-input" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="vgProfile" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ErrorMessage="Invalid email address format." CssClass="validator-error" Display="Dynamic" ValidationGroup="vgProfile" />
                </div>

                <div class="form-field-group">
                    <label>Phone Number <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="stu-input" />
                    <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone" ErrorMessage="Phone number is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="vgProfile" />
                </div>

                <div class="form-field-group">
                    <label>College / University</label>
                    <asp:TextBox ID="txtCollege" runat="server" CssClass="stu-input" />
                </div>

                <div class="form-field-group">
                    <label>Degree &amp; Graduation Year</label>
                    <asp:TextBox ID="txtGraduation" runat="server" CssClass="stu-input" />
                </div>

                <div class="form-field-group">
                    <label>Department</label>
                    <asp:TextBox ID="txtDepartment" runat="server" CssClass="stu-input" />
                </div>

                <div class="form-field-group">
                    <label>CGPA</label>
                    <asp:TextBox ID="txtCGPA" runat="server" CssClass="stu-input" placeholder="e.g. 8.75" />
                </div>

                <div class="form-field-group">
                    <label>Target Role</label>
                    <asp:TextBox ID="txtTargetRole" runat="server" CssClass="stu-input" placeholder="e.g. Full Stack Software Engineer" />
                </div>

                <div class="form-field-group">
                    <label>LinkedIn Profile URL</label>
                    <asp:TextBox ID="txtLinkedIn" runat="server" CssClass="stu-input" placeholder="https://linkedin.com/in/yourprofile" />
                </div>

                <div class="form-field-group">
                    <label>GitHub Profile URL</label>
                    <asp:TextBox ID="txtGitHub" runat="server" CssClass="stu-input" placeholder="https://github.com/yourprofile" />
                </div>

                <div class="form-field-group">
                    <label>LeetCode / Codeforces Profile</label>
                    <asp:TextBox ID="txtCodingProfile" runat="server" CssClass="stu-input" placeholder="leetcode.com/yourprofile" />
                </div>

            </div>

            <!-- Technical Skills -->
            <div style="padding: 20px; border-top: 1px solid #eeedf5;">
                <div class="form-field-group" style="margin-bottom: 12px;">
                    <label>Technical Skills (comma separated)</label>
                    <asp:TextBox ID="txtTechnicalSkills" runat="server" CssClass="stu-input" TextMode="MultiLine" Rows="3" placeholder="C#, .NET, SQL, JavaScript, React, AWS, Docker, Kubernetes, System Design, Data Structures" />
                    <small style="color:#64748b; font-size:10px;">Enter skills separated by commas. These will be displayed on your profile and used for skill gap analysis.</small>
                </div>
            </div>

            <!-- Action Buttons -->
            <div style="padding: 16px 20px; border-top: 1px solid #eeedf5; display:flex; gap:10px; justify-content:flex-end;">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="stu-btn-outline" CausesValidation="false" OnClick="btnCancel_Click" style="padding:8px 16px; font-size:10.5px;" />
                <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="stu-btn-primary" OnClick="btnSave_Click" ValidationGroup="vgProfile" style="padding:8px 16px; font-size:10.5px;" />
            </div>

        </div>

    </div>
</asp:Content>