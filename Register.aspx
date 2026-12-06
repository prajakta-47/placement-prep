<%@ Page Language="C#" AutoEventWireup="true" %>
<%@ Import Namespace="PlacementPrep.Helpers" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && !string.IsNullOrEmpty(Session["UserRole"] as string))
        {
            Response.Redirect(AuthHelper.GetDashboardUrl(Session["UserRole"] as string), true);
        }
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string error;
        bool ok = AuthService.Register(
            txtFullName.Text, txtEmail.Text, txtPassword.Text, txtConfirm.Text,
            ddlDepartment.SelectedValue, ddlRole.SelectedValue, out error);

        if (ok)
        {
            Response.Redirect(ddlRole.SelectedValue == "Faculty"
                ? "~/Login.aspx?registered=pending" : "~/Login.aspx?registered=1", true);
            return;
        }

        pnlAlert.Visible = true;
        pnlAlert.CssClass = "alert-banner alert-error";
        litAlert.Text = Server.HtmlEncode(error);
    }
</script>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Placement Prep - Create Account</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        body {
            font-family: 'Plus Jakarta Sans', -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
            background: #ffffff;
            color: #111827;
            min-height: 100vh;
            display: flex;
        }

        .login-layout {
            display: flex;
            width: 100vw;
            min-height: 100vh;
        }

        /* LEFT HERO COLUMN (Docx Page 55 Match) */
        .hero-column {
            flex: 0 0 50%;
            background: #0d766e;
            color: #ffffff;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            padding: 60px 70px 50px 70px;
            position: relative;
            overflow: hidden;
        }

        .hero-top {
            max-width: 460px;
        }

        .hero-title {
            font-size: 32px;
            font-weight: 800;
            letter-spacing: -0.02em;
            color: #ffffff;
            margin-bottom: 12px;
            line-height: 1.2;
        }

        .hero-subtitle {
            font-size: 15px;
            line-height: 1.55;
            color: #ccfbf1;
            font-weight: 400;
        }

        .hero-visual {
            display: flex;
            justify-content: center;
            align-items: center;
            margin: 30px 0;
        }

        .hero-card-img {
            max-width: 440px;
            width: 100%;
            height: auto;
            border-radius: 18px;
            box-shadow: 0 25px 40px -10px rgba(0, 0, 0, 0.25);
            display: block;
        }

        .hero-bottom-badges {
            display: flex;
            align-items: center;
            gap: 24px;
        }

        .hero-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            font-size: 13px;
            font-weight: 600;
            color: #e6fffa;
        }

        .hero-badge svg {
            width: 18px;
            height: 18px;
            stroke-width: 2.2;
            flex-shrink: 0;
        }

        /* RIGHT FORM COLUMN (Docx Page 55 Match) */
        .form-column {
            flex: 1 1 50%;
            background: #fafbfc;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            align-items: center;
            padding: 50px 40px 30px 40px;
            overflow-y: auto;
        }

        .form-wrapper {
            width: 100%;
            max-width: 440px;
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 16px;
            box-shadow: 0 4px 16px -2px rgba(15, 23, 42, 0.04);
            padding: 40px 40px 36px 40px;
            margin: auto 0;
        }

        .form-heading {
            font-size: 26px;
            font-weight: 700;
            color: #111827;
            margin-bottom: 6px;
            letter-spacing: -0.015em;
        }

        .form-subheading {
            font-size: 13.5px;
            color: #6b7280;
            margin-bottom: 24px;
        }

        .alert-banner {
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 18px;
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .alert-success {
            background: #ecfdf5;
            border: 1px solid #a7f3d0;
            color: #065f46;
        }

        .alert-error {
            background: #fef2f2;
            border: 1px solid #fecaca;
            color: #991b1b;
        }

        .demo-creds-box {
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            padding: 12px 14px;
            margin-bottom: 20px;
        }

        .demo-creds-title {
            font-size: 11.5px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #475569;
            margin-bottom: 8px;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }

        .demo-creds-tag {
            font-size: 10px;
            font-weight: 600;
            color: #0d766e;
            background: #ccfbf1;
            padding: 2px 6px;
            border-radius: 4px;
        }

        .demo-creds-list {
            display: flex;
            flex-direction: column;
            gap: 6px;
        }

        .demo-cred-item {
            display: flex;
            align-items: center;
            justify-content: space-between;
            background: #ffffff;
            border: 1px solid #edf2f7;
            border-radius: 6px;
            padding: 6px 10px;
            font-size: 11.5px;
            transition: all 0.15s ease;
        }

        .demo-cred-item:hover {
            border-color: #0d766e;
            background: #f0fdfa;
        }

        .demo-cred-details {
            display: flex;
            align-items: center;
            gap: 8px;
            overflow: hidden;
        }

        .demo-role-badge {
            font-size: 10.5px;
            font-weight: 700;
            padding: 2px 7px;
            border-radius: 4px;
            flex-shrink: 0;
        }

        .badge-admin { background: #f3e8ff; color: #7e22ce; }
        .badge-faculty { background: #e0f2fe; color: #0369a1; }
        .badge-student { background: #dcfce7; color: #15803d; }

        .demo-cred-text {
            display: flex;
            flex-direction: column;
            line-height: 1.25;
        }

        .demo-cred-text strong {
            font-weight: 600;
            color: #1e293b;
            font-size: 11px;
        }

        .demo-cred-text span {
            font-size: 10.5px;
            color: #64748b;
        }

        .demo-cred-text code {
            font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace;
            background: #f1f5f9;
            padding: 1px 4px;
            border-radius: 3px;
            color: #0f172a;
            font-size: 10px;
        }

        .demo-autofill-btn {
            background: #f1f5f9;
            border: 1px solid #cbd5e1;
            color: #334155;
            font-size: 11px;
            font-weight: 600;
            padding: 4px 8px;
            border-radius: 4px;
            cursor: pointer;
            transition: all 0.15s;
            flex-shrink: 0;
        }

        .demo-autofill-btn:hover {
            background: #0d766e;
            border-color: #0d766e;
            color: #ffffff;
        }

        .field-group {
            margin-bottom: 18px;
        }

        .field-label {
            display: block;
            font-size: 12.5px;
            font-weight: 600;
            color: #374151;
            margin-bottom: 7px;
        }

        .field-label-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 7px;
        }

        .forgot-link {
            font-size: 12px;
            font-weight: 600;
            color: #0d766e;
            text-decoration: none;
            transition: color 0.15s;
        }

        .forgot-link:hover {
            color: #0f5c56;
            text-decoration: underline;
        }

        .input-icon-box {
            position: relative;
            display: flex;
            align-items: center;
        }

        .input-icon-left {
            position: absolute;
            left: 13px;
            width: 17px;
            height: 17px;
            color: #9ca3af;
            pointer-events: none;
            stroke: currentColor;
            fill: none;
            stroke-width: 1.9;
        }

        .form-text-input {
            width: 100%;
            height: 42px;
            padding: 0 40px 0 40px;
            background: #f9fafb;
            border: 1px solid #d1d5db;
            border-radius: 8px;
            font-size: 13.5px;
            font-family: inherit;
            color: #111827;
            transition: all 0.15s ease-in-out;
            outline: none;
        }

        .form-text-input:focus {
            background: #ffffff;
            border-color: #0d766e;
            box-shadow: 0 0 0 3px rgba(13, 118, 110, 0.15);
        }

        .toggle-pwd-btn {
            position: absolute;
            right: 12px;
            background: none;
            border: none;
            padding: 0;
            cursor: pointer;
            color: #9ca3af;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: color 0.15s;
        }

        .toggle-pwd-btn:hover {
            color: #4b5563;
        }

        .toggle-pwd-btn svg {
            width: 17px;
            height: 17px;
            stroke: currentColor;
            fill: none;
            stroke-width: 1.9;
        }

        .remember-row {
            display: flex;
            align-items: center;
            gap: 9px;
            margin: 16px 0 20px 0;
        }

        .remember-checkbox {
            width: 16px;
            height: 16px;
            accent-color: #0d766e;
            cursor: pointer;
        }

        .remember-label {
            font-size: 12.5px;
            color: #4b5563;
            cursor: pointer;
            user-select: none;
        }

        .btn-login {
            width: 100%;
            height: 44px;
            background: #0d766e;
            color: #ffffff;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 700;
            font-family: inherit;
            cursor: pointer;
            transition: background 0.15s, transform 0.05s;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .btn-login:hover {
            background: #0f5c56;
        }

        .btn-login:active {
            transform: scale(0.99);
        }

        /* DIVIDER */
        .divider-box {
            position: relative;
            text-align: center;
            margin: 24px 0 20px 0;
        }

        .divider-box::before {
            content: "";
            position: absolute;
            left: 0;
            top: 50%;
            width: 100%;
            height: 1px;
            background: #e5e7eb;
        }

        .divider-text {
            position: relative;
            background: #ffffff;
            padding: 0 14px;
            font-size: 12px;
            color: #6b7280;
            font-weight: 500;
        }

        /* SOCIAL BUTTONS */
        .social-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 12px;
            margin-bottom: 24px;
        }

        .social-btn {
            height: 40px;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            background: #ffffff;
            border: 1px solid #d1d5db;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 600;
            color: #374151;
            cursor: pointer;
            text-decoration: none;
            transition: all 0.15s ease;
        }

        .social-btn:hover {
            background: #f9fafb;
            border-color: #9ca3af;
        }

        .social-btn svg {
            width: 16px;
            height: 16px;
            flex-shrink: 0;
        }

        /* FOOTER REGISTER LINK */
        .register-text {
            text-align: center;
            font-size: 13px;
            color: #4b5563;
        }

        .register-link {
            font-weight: 600;
            color: #0d766e;
            text-decoration: none;
            transition: color 0.15s;
        }

        .register-link:hover {
            color: #0f5c56;
            text-decoration: underline;
        }

        .page-copyright {
            font-size: 12px;
            color: #9ca3af;
            text-align: center;
            margin-top: 20px;
        }

        /* RESPONSIVENESS */
        @media (max-width: 960px) {
            .hero-column {
                display: none;
            }
            .form-column {
                flex: 1 1 100%;
                background: #ffffff;
                padding: 40px 20px;
            }
            .form-wrapper {
                box-shadow: none;
                border: none;
                padding: 10px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="login-layout">

        <!-- LEFT HERO COLUMN (Matching docx Page 55) -->
        <div class="hero-column">
            <div class="hero-top">
                <h1 class="hero-title">Placement Prep</h1>
                <p class="hero-subtitle">Master the curriculum, refine your skills, and secure your career trajectory.</p>
            </div>

            <div class="hero-visual">
                <img src="Resources/images/login-hero.png" alt="Placement Prep Career Preparation" class="hero-card-img" />
            </div>

            <div class="hero-bottom-badges">
                <div class="hero-badge">
                    <svg viewBox="0 0 24 24" fill="none" stroke="#2dd4bf">
                        <circle cx="12" cy="12" r="10" />
                        <path d="m9 12 2 2 4-4" stroke-linecap="round" stroke-linejoin="round" />
                    </svg>
                    <span>Verified Curriculum</span>
                </div>
                <div class="hero-badge">
                    <svg viewBox="0 0 24 24" fill="none" stroke="#2dd4bf">
                        <path d="M18 20V10" stroke-linecap="round" />
                        <path d="M12 20V4" stroke-linecap="round" />
                        <path d="M6 20v-6" stroke-linecap="round" />
                    </svg>
                    <span>Data-Driven Prep</span>
                </div>
            </div>
        </div>

        <!-- RIGHT FORM COLUMN -->
        <div class="form-column">
            <div></div>

            <div class="form-wrapper">
                <h2 class="form-heading">Create your account</h2>
                <p class="form-subheading">Students get access immediately; Faculty accounts need administrator approval.</p>

                <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert-banner">
                    <asp:Literal ID="litAlert" runat="server" />
                </asp:Panel>

                <div class="field-group">
                    <label class="field-label" for="<%= ddlRole.ClientID %>">I am a</label>
                    <div class="input-icon-box">
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-text-input" style="padding-left:14px;">
                            <asp:ListItem Value="Student">Student</asp:ListItem>
                            <asp:ListItem Value="Faculty">Faculty / Placement Coordinator (needs approval)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="field-group">
                    <label class="field-label" for="<%= txtFullName.ClientID %>">Full Name</label>
                    <div class="input-icon-box">
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-text-input" MaxLength="120" placeholder="Aarav Sharma" style="padding-left:14px;" />
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ErrorMessage="Full name is required." Display="Dynamic" ForeColor="#b91c1c" />
                </div>

                <div class="field-group">
                    <label class="field-label" for="<%= txtEmail.ClientID %>">Email Address</label>
                    <div class="input-icon-box">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-text-input" TextMode="Email" MaxLength="256" placeholder="candidate@university.edu" style="padding-left:14px;" />
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required." Display="Dynamic" ForeColor="#b91c1c" />
                </div>

                <div class="field-group">
                    <label class="field-label" for="<%= ddlDepartment.ClientID %>">Department</label>
                    <div class="input-icon-box">
                        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-text-input" style="padding-left:14px;">
                            <asp:ListItem Value="Computer Science">Computer Science</asp:ListItem>
                            <asp:ListItem Value="Information Tech">Information Tech</asp:ListItem>
                            <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                            <asp:ListItem Value="Mechanical">Mechanical</asp:ListItem>
                            <asp:ListItem Value="Other">Other</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="field-group">
                    <label class="field-label" for="<%= txtPassword.ClientID %>">Password</label>
                    <div class="input-icon-box">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-text-input" TextMode="Password" placeholder="At least 8 characters, letters and numbers" style="padding-left:14px;" />
                    </div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required." Display="Dynamic" ForeColor="#b91c1c" />
                </div>

                <div class="field-group">
                    <label class="field-label" for="<%= txtConfirm.ClientID %>">Confirm Password</label>
                    <div class="input-icon-box">
                        <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-text-input" TextMode="Password" placeholder="Repeat password" style="padding-left:14px;" />
                    </div>
                    <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords do not match." Display="Dynamic" ForeColor="#b91c1c" />
                </div>

                <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn-login" OnClick="btnRegister_Click" />

                <div class="register-text">
                    Already have an account? <a href="<%= ResolveUrl("~/Login.aspx") %>" class="register-link">Sign in</a>
                </div>
            </div>

            <div class="page-copyright">
                &copy; 2024 Placement Prep. All rights reserved.
            </div>
        </div>

    </form>
</body>
</html>
