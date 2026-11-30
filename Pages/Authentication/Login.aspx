<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Login - GeoTest</title>

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <link runat="server" href="~/Content/GeoTest/login.css"
          rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

    <div class="login-page">

        <!-- LEFT SIDE -->

        <div class="login-left">

            <!-- BRAND -->

            <div class="brand">

                <img src='<%= ResolveUrl("~/Images/GeoTest - logo.png") %>'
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

            <div class="login-left-content">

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


        <!-- RIGHT SIDE -->

        <div class="login-right">

            <div class="login-card">

                <h2>
                    Welcome To GeoTest!
                </h2>

                <p class="card-subtitle">
                    Sign in to continue
                </p>


                <!-- EMAIL -->

                <div class="form-group">

                    <label>
                        Email Address <span class="required-star">*</span>
                    </label>

                    <asp:TextBox
                        ID="txtUsername"
                        runat="server"
                        CssClass="form-input"
                        placeholder="Enter your email">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="valUsernameRequired"
                        runat="server"
                        ControlToValidate="txtUsername"
                        ValidationGroup="Login"
                        ErrorMessage="Email address is required."
                        CssClass="login-validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="valUsernameFormat"
                        runat="server"
                        ControlToValidate="txtUsername"
                        ValidationGroup="Login"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="Please enter a valid email address."
                        CssClass="login-validation-error"
                        Display="Dynamic">
                    </asp:RegularExpressionValidator>

                </div>


                <!-- PASSWORD -->

                <div class="form-group">

                    <div class="password-label-row">

                        <label>
                            Password <span class="required-star">*</span>
                        </label>

                        <a href="ForgotPassword.aspx"
                           class="forgot-password">
                            Forgot Password?
                        </a>

                    </div>


                    <div class="password-box">

                        <asp:TextBox
                            ID="txtPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-input"
                            placeholder="Enter your password">
                        </asp:TextBox>

                        <i class="bi bi-eye-slash password-icon"></i>

                    </div>

                    <asp:RequiredFieldValidator
                        ID="valPasswordRequired"
                        runat="server"
                        ControlToValidate="txtPassword"
                        ValidationGroup="Login"
                        ErrorMessage="Password is required."
                        CssClass="login-validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="valPasswordLength"
                        runat="server"
                        ControlToValidate="txtPassword"
                        ValidationGroup="Login"
                        ValidationExpression="^.{8,}$"
                        ErrorMessage="Password must be at least 8 characters."
                        CssClass="login-validation-error"
                        Display="Dynamic">
                    </asp:RegularExpressionValidator>


                <!-- REMEMBER ME -->

                <div class="remember-row">

                    <asp:CheckBox
                        ID="chkRemember"
                        runat="server" />

                    <label>
                        Remember me
                    </label>

                </div>


                <!-- SIGN IN -->

                <asp:Button
                    ID="btnLogin"
                    runat="server"
                    Text="Sign In"
                    CssClass="login-button"
                    CausesValidation="true"
                    ValidationGroup="Login"
                    OnClick="btnLogin_Click" />

                <asp:Label ID="lblMessage" runat="server" CssClass="login-validation-error" />


                <!-- SIGN UP -->

                <div class="signup-link">

                    Don't Have An Account ?

                    <a href="SignUp.aspx">
                        Sign Up
                    </a>

                </div>


            </div>

        </div>

    </div>

</form>

</body>

</html>