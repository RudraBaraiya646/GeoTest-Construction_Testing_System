<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.ForgotPassword" %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">

        <meta charset="utf-8" />

        <meta name="viewport" content="width=device-width, initial-scale=1.0" />

        <title>Forgot Password - GeoTest</title>

        <link href="<%= ResolveUrl("~/Content/GeoTest/forgot-password.css") %>"
        rel="stylesheet" />

    </head>

    <body>

        <form id="form1" runat="server">

            <div class="forgot-page">

                <!-- =====================================
             LEFT SIDE
        ====================================== -->

                <div class="forgot-left">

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

                    <div class="forgot-left-content">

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

                <div class="forgot-right">

                    <!-- FORGOT PASSWORD CARD -->

                    <div class="forgot-card">

                        <!-- HEADING -->

                        <h2>
                            Forgot Password?
                        </h2>

                        <p class="card-subtitle">
                            Enter your registered email address
                            to reset your password.
                        </p>


                        <!-- EMAIL -->

                        <div class="form-group">

                            <label>
                                Email Address <span class="required-star">*</span>
                            </label>

                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" TextMode="Email"
                                placeholder="Enter your email">
                            </asp:TextBox>

                            <asp:RequiredFieldValidator ID="valEmailRequired" runat="server"
                                ControlToValidate="txtEmail" ValidationGroup="ForgotPassword"
                                ErrorMessage="Email address is required." CssClass="forgot-validation-error"
                                Display="Dynamic">
                            </asp:RequiredFieldValidator>

                            <asp:RegularExpressionValidator ID="valEmailFormat" runat="server"
                                ControlToValidate="txtEmail" ValidationGroup="ForgotPassword"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                ErrorMessage="Please enter a valid email address." CssClass="forgot-validation-error"
                                Display="Dynamic">
                            </asp:RegularExpressionValidator>

                        </div>


                        <!-- SEND OTP -->

                        <asp:Button ID="btnSendOTP" runat="server" Text="Send OTP" CssClass="forgot-button"
                            CausesValidation="true" ValidationGroup="ForgotPassword" OnClick="btnSendOTP_Click" />

                        <asp:Label ID="lblMessage" runat="server" CssClass="forgot-validation-error" />


                        <!-- LOGIN -->

                        <div class="login-link">

                            Remember your password ?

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