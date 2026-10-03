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

    <link href="<%= ResolveUrl("~/Content/GeoTest/login.css") %>"
          rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

    <div class="login-page">


        <!-- =====================================
             LEFT SIDE
        ====================================== -->

        <div class="login-left">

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


        <!-- =====================================
             RIGHT SIDE
        ====================================== -->

        <div class="login-right">

            <!-- LOGIN CARD -->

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
                        Email Address
                    </label>

                    <asp:TextBox
                        ID="txtUsername"
                        runat="server"
                        CssClass="form-input"
                        placeholder="Enter your email">
                    </asp:TextBox>

                </div>


                <!-- PASSWORD -->

                <div class="form-group">

                    <div class="password-label-row">

                        <label>
                            Password
                        </label>

                        <!-- FORGOT PASSWORD -->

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

                </div>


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
                    PostBackUrl="../Application/Dashboard.aspx" />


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