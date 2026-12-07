<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="Register.aspx.cs"
    Inherits="PlacementPrep.Register" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Student Registration | Placement Prep</title>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-register-container">
        
        <!-- Header -->
        <header class="student-aptitude-header">
            <div>
                <div class="student-analyzer-tag" style="margin-bottom:4px;">
                    <span class="tag-dot"></span>
                    <span>STUDENT ONBOARDING &bull; ACCOUNT CREATION</span>
                </div>
                <h1 style="font-size:22px; font-weight:800; margin:0 0 4px; letter-spacing:-0.5px;">Create Your Account</h1>
                <p style="margin:0; font-size:11px; color:#64748b;">
                    Register for Placement Prep to access mock tests, AI resume analysis, interview prep, and campus placement drives.
                </p>
            </div>
        </header>

        <!-- Alert Panel -->
        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="stu-alert error" style="margin-bottom:16px;">
            <asp:Literal ID="litAlert" runat="server" />
        </asp:Panel>

        <!-- Registration Form Card -->
        <div class="student-extracted-card" style="max-width: 520px;">
            
            <div class="student-extracted-card-header">
                <h3>
                    <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="8.5" cy="7" r="4"/><line x1="20" y1="8" x2="20" y2="14"/><line x1="23" y1="11" x2="17" y2="11"/></svg>
                    <span>Personal Information</span>
                </h3>
            </div>

            <asp:ValidationSummary ID="valSummary" runat="server"
                ValidationGroup="RegisterGroup"
                CssClass="stu-val-summary"
                HeaderText="Please correct the following errors:" />

            <!-- Form Fields -->
            <div class="form-grid-2col" style="padding: 0 20px 20px;">

                <div class="form-field-group">
                    <label>Full Name <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="stu-input" />
                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName" 
                        ErrorMessage="Full name is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-field-group">
                    <label>Enrollment / Roll Number <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtEnrollmentId" runat="server" CssClass="stu-input" placeholder="e.g. 22SOECE11001" />
                    <asp:RequiredFieldValidator ID="rfvEnrollmentId" runat="server" ControlToValidate="txtEnrollmentId" 
                        ErrorMessage="Enrollment ID is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-field-group">
                    <label>University Email <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="stu-input" TextMode="Email" placeholder="student@university.edu" />
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                        ErrorMessage="Email is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" 
                        ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" 
                        ErrorMessage="Invalid email format." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-field-group">
                    <label>Phone Number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="stu-input" placeholder="+91 98765 43210" />
                </div>

                <div class="form-field-group">
                    <label>Department <span style="color:#dc2626;">*</span></label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="stu-input" ValidationGroup="RegisterGroup">
                        <asp:ListItem Text="Select Department" Value="" Selected="True" />
                        <asp:ListItem Text="Computer Science & Engineering" Value="Computer Science & Engineering" />
                        <asp:ListItem Text="Information Technology" Value="Information Technology" />
                        <asp:ListItem Text="Electronics & Communication" Value="Electronics & Communication" />
                        <asp:ListItem Text="Mechanical Engineering" Value="Mechanical Engineering" />
                        <asp:ListItem Text="Civil Engineering" Value="Civil Engineering" />
                        <asp:ListItem Text="Electrical Engineering" Value="Electrical Engineering" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="ddlDepartment" 
                        ErrorMessage="Department is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" InitialValue="" />
                </div>

                <div class="form-field-group">
                    <label>Graduation Year <span style="color:#dc2626;">*</span></label>
                    <asp:DropDownList ID="ddlGraduationYear" runat="server" CssClass="stu-input" ValidationGroup="RegisterGroup">
                        <asp:ListItem Text="Select Year" Value="" Selected="True" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvGraduationYear" runat="server" ControlToValidate="ddlGraduationYear" 
                        ErrorMessage="Graduation year is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" InitialValue="" />
                </div>

                <div class="form-field-group">
                    <label>Password <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="stu-input" TextMode="Password" placeholder="Min 8 chars, upper, lower, number, symbol" />
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                        ErrorMessage="Password is required." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                    <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword" 
                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$" 
                        ErrorMessage="Min 8 chars: upper, lower, number, symbol." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                </div>

                <div class="form-field-group">
                    <label>Confirm Password <span style="color:#dc2626;">*</span></label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="stu-input" TextMode="Password" placeholder="Confirm your password" />
                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" 
                        ErrorMessage="Please confirm your password." CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                    <asp:CompareValidator ID="cvPasswords" runat="server" ControlToValidate="txtConfirmPassword" 
                        ControlToCompare="txtPassword" ErrorMessage="Passwords do not match." 
                        CssClass="validator-error" Display="Dynamic" ValidationGroup="RegisterGroup" />
                </div>

            </div>

            <!-- Terms & Conditions -->
            <div style="padding: 0 20px 16px;">
                <label style="display:flex; align-items:flex-start; gap:8px; cursor:pointer; font-size:11px; color:#64748b;">
                    <asp:CheckBox ID="chkTerms" runat="server" ValidationGroup="RegisterGroup" />
                    <span>I agree to the <a href="javascript:void(0);" style="color:var(--stu-teal);">Terms of Service</a> and <a href="javascript:void(0);" style="color:var(--stu-teal);">Privacy Policy</a>.</span>
                </label>
                <asp:CustomValidator ID="cvTerms" runat="server" ControlToValidate="chkTerms" 
                    ValidationGroup="RegisterGroup" Display="Dynamic" CssClass="validator-error" 
                    ErrorMessage="You must accept the Terms of Service and Privacy Policy." 
                    ClientValidationFunction="validateTerms" OnServerValidate="cvTerms_ServerValidate" />
            </div>

            <!-- Action Buttons -->
            <div style="padding: 16px 20px; display:flex; gap:10px; justify-content:flex-end; border-top: 1px solid #eeedf5;">
                <a href="<%= ResolveUrl("~/Login.aspx") %>" class="stu-btn-outline" style="padding:10px 16px; font-size:10.5px; text-decoration:none;">Back to Login</a>
                <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="stu-btn-primary" 
                    OnClick="btnRegister_Click" ValidationGroup="RegisterGroup" style="padding:10px 16px; font-size:10.5px;" />
            </div>

        </div>

    </div>

    <script type="text/javascript">
        function validateTerms(source, args) {
            var checkbox = document.getElementById('<%= chkTerms.ClientID %>');
            args.IsValid = checkbox && checkbox.checked;
        }
    </script>

</asp:Content>