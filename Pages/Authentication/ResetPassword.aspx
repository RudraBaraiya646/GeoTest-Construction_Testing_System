<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="ResetPassword.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.ResetPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Reset Password - GeoTest</title>

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <link href="<%= ResolveUrl("~/Content/GeoTest/reset-password.css") %>"
          rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

    <div class="reset-page">

        <!-- =====================================
             LEFT SIDE
        ====================================== -->

        <div class="reset-left">

            <!-- BRAND -->

            <div class="brand">

                <img src="<%= ResolveUrl("~/Images/GeoTest - logo.png") %>"
                     alt="GeoTest"
                     class="brand-icon" />

                <div class="brand-text">

                    <div class="brand-name">
                        GeoTest
                    </div>

                    <div class="brand-subtitle">
                        Geo Consultancy Solutions
                    </div>

                </div>

            </div>


            <!-- LEFT CONTENT -->

            <div class="reset-left-content">

                <h1>
                    Reliable Testing.<br />
                    Accurate Results.<br />
                    Stronger Foundations.
                </h1>

                <p>
                    End-to-end Geo-Consultancy<br />
                    solutions for a safer tomorrow.
                </p>

            </div>

        </div>


        <!-- =====================================
             RIGHT SIDE
        ====================================== -->

        <div class="reset-right">

            <!-- RESET PASSWORD CARD -->

            <div class="reset-card">

                <!-- HEADING -->

                <h2>
                    Reset Password
                </h2>

                <p class="card-subtitle">
                    Create a new password for your
                    GeoTest account.
                </p>


                <!-- NEW PASSWORD -->

                <div class="form-group">

                    <label>
                        New Password <span class="required-star">*</span>
                    </label>

                    <div class="password-box">

                        <asp:TextBox
                            ID="txtNewPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-input"
                            placeholder="Enter new password">
                        </asp:TextBox>

                        <i class="bi bi-eye-slash password-icon"></i>

                    </div>

                        <asp:RequiredFieldValidator
                            ID="valNewPasswordRequired"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ValidationGroup="ResetPassword"
                            ErrorMessage="New password is required."
                            CssClass="reset-validation-error"
                            Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="valNewPasswordLength"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ValidationGroup="ResetPassword"
                            ValidationExpression="^.{8,}$"
                            ErrorMessage="Password must be at least 8 characters."
                            CssClass="reset-validation-error"
                            Display="Dynamic">
                        </asp:RegularExpressionValidator>

                </div>


                <!-- CONFIRM PASSWORD -->

                <div class="form-group">

                    <label>
                        Confirm Password <span class="required-star">*</span>
                    </label>

                    <div class="password-box">

                        <asp:TextBox
                            ID="txtConfirmPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-input"
                            placeholder="Confirm new password">
                        </asp:TextBox>

                        <i class="bi bi-eye-slash password-icon"></i>

                    </div>

                        <asp:RequiredFieldValidator
                            ID="RequiredFieldValidator1"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ValidationGroup="ResetPassword"
                            ErrorMessage="New password is required."
                            CssClass="reset-validation-error"
                            Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="RegularExpressionValidator1"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ValidationGroup="ResetPassword"
                            ValidationExpression="^.{8,}$"
                            ErrorMessage="Password must be at least 8 characters."
                            CssClass="reset-validation-error"
                            Display="Dynamic">
                        </asp:RegularExpressionValidator>

                    <asp:CompareValidator
                        ID="valPasswordMatch"
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtNewPassword"
                        Operator="Equal"
                        Type="String"
                        ValidationGroup="ResetPassword"
                        ErrorMessage="Passwords do not match."
                        CssClass="reset-validation-error"
                        Display="Dynamic">
                    </asp:CompareValidator>

                </div>


                <!-- RESET BUTTON -->

                <asp:Button
                    ID="btnResetPassword"
                    runat="server"
                    Text="Reset Password"
                    CssClass="reset-button"
                    CausesValidation="true"
                    ValidationGroup="ResetPassword"
                    OnClick="btnResetPassword_Click" />


                <!-- LOGIN -->

                <div class="login-link">

                    Remember your password?

                    <a href="Login.aspx">
                        Login
                    </a>

                </div>

            </div>

        </div>

    </div>

</form>

</body>

</html>