<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="GeoTest.Pages.Authentication.SignUp"
    %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">

        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>Create Account - GeoTest</title>

        <link rel="stylesheet"
            href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

        <link runat="server" href="~/Content/GeoTest/signup.css?v=202611302" rel="stylesheet" type="text/css" />

    </head>

    <body>

        <form id="form1" runat="server">

            <div class="signup-page">

                <!-- =====================================
                 LEFT BRAND & PROMOTIONAL PANEL
            ====================================== -->

                <div class="signup-left">

                    <div class="brand">

                        <img src='<%= ResolveUrl("~/Images/GeoTest - logo.png") %>' alt="GeoTest" class="brand-icon" />

                        <div class="brand-text">
                            <div class="brand-name">GeoTest</div>
                            <div class="brand-subtitle">Geo Consultancy Solutions</div>
                        </div>

                    </div>

                    <div class="signup-left-content">

                        <div class="brand-badge">
                            <i class="bi bi-compass"></i>
                            <span>Civil Engineering &amp; Testing Suite</span>
                        </div>

                        <h1>
                            Precision Testing.<br />
                            Verified Data.<br />
                            Stronger Foundations.
                        </h1>

                        <p>
                            Register in seconds for immediate workspace access. Manage laboratory
                            equipment calibrations, material inventory, and engineering reports in one place.
                        </p>

                        <ul class="feature-list">
                            <li>
                                <i class="bi bi-lightning-charge-fill"></i>
                                <span>Instant self-service account activation</span>
                            </li>
                            <li>
                                <i class="bi bi-clipboard2-check-fill"></i>
                                <span>Equipment calibration &amp; test report tracking</span>
                            </li>
                            <li>
                                <i class="bi bi-shield-check"></i>
                                <span>Encrypted credentials &amp; role-based access</span>
                            </li>
                        </ul>

                    </div>

                </div>

                <!-- =====================================
                 RIGHT REGISTRATION FORM CARD
            ====================================== -->

                <div class="signup-right">

                    <div class="signup-card">

                        <div class="signup-card-header">
                            <h2>Create Your Account</h2>
                            <p class="card-subtitle">
                                Enter your details below to get started immediately
                            </p>
                        </div>

                        <!-- STATUS BANNER -->
                        <asp:Panel ID="pnlStatus" runat="server" Visible="false"
                            CssClass="status-banner status-banner-error">
                            <i id="icoStatus" runat="server" class="bi bi-exclamation-circle-fill"></i>
                            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
                        </asp:Panel>

                        <asp:HiddenField ID="hfSubmissionToken" runat="server" />

                        <!-- FULL NAME -->
                        <div class="form-group">
                            <asp:Label ID="lblFullName" runat="server" AssociatedControlID="txtFullName"
                                CssClass="form-label">
                                Full Name <span class="required-star">*</span>
                            </asp:Label>

                            <div class="input-wrapper">
                                <i class="bi bi-person input-icon"></i>
                                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-input form-input-icon"
                                    MaxLength="50" autocomplete="name" placeholder="Enter your full name" />
                            </div>

                            <asp:RequiredFieldValidator ID="valFullNameRequired" runat="server"
                                ControlToValidate="txtFullName" ValidationGroup="SignUp"
                                ErrorMessage="Full name is required." CssClass="signup-validation-error"
                                Display="Dynamic" />

                            <asp:RegularExpressionValidator ID="valFullNameFormat" runat="server"
                                ControlToValidate="txtFullName" ValidationGroup="SignUp"
                                ValidationExpression="^[A-Za-z][A-Za-z\s.'-]{1,49}$"
                                ErrorMessage="Full name must be 2 to 50 characters using letters, spaces, periods, hyphens, or apostrophes."
                                CssClass="signup-validation-error" Display="Dynamic" />
                        </div>

                        <!-- EMAIL -->
                        <div class="form-group">
                            <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail"
                                CssClass="form-label">
                                Email Address <span class="required-star">*</span>
                            </asp:Label>

                            <div class="input-wrapper">
                                <i class="bi bi-envelope input-icon"></i>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input form-input-icon"
                                    MaxLength="50" TextMode="Email" autocomplete="email"
                                    placeholder="name@company.com" />
                            </div>

                            <asp:RequiredFieldValidator ID="valEmailRequired" runat="server"
                                ControlToValidate="txtEmail" ValidationGroup="SignUp"
                                ErrorMessage="Email address is required." CssClass="signup-validation-error"
                                Display="Dynamic" />

                            <asp:RegularExpressionValidator ID="valEmailFormat" runat="server"
                                ControlToValidate="txtEmail" ValidationGroup="SignUp"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                ErrorMessage="Please enter a valid email address." CssClass="signup-validation-error"
                                Display="Dynamic" />
                        </div>

                        <!-- PHONE NUMBER -->
                        <div class="form-group">
                            <asp:Label ID="lblPhone" runat="server" AssociatedControlID="txtPhone"
                                CssClass="form-label">
                                Phone Number <span class="required-star">*</span>
                            </asp:Label>

                            <div class="input-wrapper">
                                <i class="bi bi-telephone input-icon"></i>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input form-input-icon"
                                    MaxLength="15" autocomplete="tel" placeholder="10-digit mobile number" />
                            </div>

                            <asp:RequiredFieldValidator ID="valPhoneRequired" runat="server"
                                ControlToValidate="txtPhone" ValidationGroup="SignUp"
                                ErrorMessage="Phone number is required." CssClass="signup-validation-error"
                                Display="Dynamic" />

                            <asp:RegularExpressionValidator ID="valPhoneFormat" runat="server"
                                ControlToValidate="txtPhone" ValidationGroup="SignUp"
                                ValidationExpression="^(?:[0-9][\s-]?){9}[0-9]$"
                                ErrorMessage="Please enter a valid 10-digit phone number."
                                CssClass="signup-validation-error" Display="Dynamic" />
                        </div>

                        <!-- PASSWORD -->
                        <div class="form-group">
                            <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword"
                                CssClass="form-label">
                                Password <span class="required-star">*</span>
                            </asp:Label>

                            <div class="password-box">
                                <i class="bi bi-lock input-icon"></i>
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"
                                    CssClass="form-input form-input-icon form-input-password" MaxLength="128"
                                    autocomplete="new-password" placeholder="Create a strong password" />

                                <asp:LinkButton ID="btnTogglePassword" runat="server" CssClass="password-toggle-btn"
                                    CausesValidation="false" OnClick="btnTogglePassword_Click"
                                    ToolTip="Show or hide password" aria-label="Show or hide password">
                                    <i id="icoPassword" runat="server" class="bi bi-eye-slash"></i>
                                </asp:LinkButton>
                            </div>

                            <p class="field-hint">
                                At least 8 characters including uppercase, lowercase, and a number.
                            </p>

                            <asp:RequiredFieldValidator ID="valPasswordRequired" runat="server"
                                ControlToValidate="txtPassword" ValidationGroup="SignUp"
                                ErrorMessage="Password is required." CssClass="signup-validation-error"
                                Display="Dynamic" />

                            <asp:RegularExpressionValidator ID="valPasswordStrength" runat="server"
                                ControlToValidate="txtPassword" ValidationGroup="SignUp"
                                ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,128}$"
                                ErrorMessage="Password must be 8+ characters with at least one uppercase letter, lowercase letter, and number."
                                CssClass="signup-validation-error" Display="Dynamic" />
                        </div>

                        <!-- CONFIRM PASSWORD -->
                        <div class="form-group">
                            <asp:Label ID="lblConfirmPassword" runat="server" AssociatedControlID="txtConfirmPassword"
                                CssClass="form-label">
                                Confirm Password <span class="required-star">*</span>
                            </asp:Label>

                            <div class="password-box">
                                <i class="bi bi-shield-lock input-icon"></i>
                                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"
                                    CssClass="form-input form-input-icon form-input-password" MaxLength="128"
                                    autocomplete="new-password" placeholder="Re-enter your password" />

                                <asp:LinkButton ID="btnToggleConfirmPassword" runat="server"
                                    CssClass="password-toggle-btn" CausesValidation="false"
                                    OnClick="btnToggleConfirmPassword_Click" ToolTip="Show or hide confirm password"
                                    aria-label="Show or hide confirm password">
                                    <i id="icoConfirmPassword" runat="server" class="bi bi-eye-slash"></i>
                                </asp:LinkButton>
                            </div>

                            <asp:RequiredFieldValidator ID="valConfirmPasswordRequired" runat="server"
                                ControlToValidate="txtConfirmPassword" ValidationGroup="SignUp"
                                ErrorMessage="Please confirm your password." CssClass="signup-validation-error"
                                Display="Dynamic" />

                            <asp:CompareValidator ID="valConfirmPasswordMatch" runat="server"
                                ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword"
                                ValidationGroup="SignUp" Operator="Equal" Type="String"
                                ErrorMessage="Passwords do not match." CssClass="signup-validation-error"
                                Display="Dynamic" />
                        </div>

                        <!-- SUBMIT BUTTON -->
                        <asp:Button ID="btnSignUp" runat="server" Text="Create Account" CssClass="signup-button"
                            CausesValidation="true" ValidationGroup="SignUp" OnClick="btnSignUp_Click" />

                        <!-- LOGIN LINK -->
                        <div class="login-link">
                            Already have an account?
                            <a href="Login.aspx">Sign In</a>
                        </div>

                    </div>

                </div>

            </div>

        </form>

    </body>

    </html>