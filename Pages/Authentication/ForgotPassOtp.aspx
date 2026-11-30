<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassOtp.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.ForgotPassOtp" %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">

        <meta charset="utf-8" />

        <meta name="viewport" content="width=device-width, initial-scale=1.0" />

        <title>Verify OTP - GeoTest</title>

        <link href="<%= ResolveUrl("~/Content/GeoTest/forgot-password-otp.css") %>"
        rel="stylesheet" />

    </head>

    <body>

        <form id="form1" runat="server">

            <div class="forgot-otp-page">

                <!-- LEFT SIDE -->

                <div class="forgot-otp-left">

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

                    <div class="forgot-otp-left-content">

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

                <div class="forgot-otp-right">

                    <div class="forgot-otp-card">

                        <h2>
                            Verify Your Email
                        </h2>

                        <p class="card-subtitle">
                            Enter the verification code sent to
                            your registered email address.
                        </p>


                        <!-- OTP -->

                        <div class="form-group">

                            <label>
                                Verification Code *
                            </label>

                            <asp:TextBox ID="txtOTP" runat="server" CssClass="otp-input" MaxLength="6"
                                placeholder="Enter 6-digit OTP">
                            </asp:TextBox>

                            <asp:RequiredFieldValidator ID="valOTPRequired" runat="server" ControlToValidate="txtOTP"
                                ValidationGroup="ForgotPassOTP" ErrorMessage="Please enter the OTP."
                                CssClass="otp-validation-error" Display="Dynamic">
                            </asp:RequiredFieldValidator>

                            <asp:RegularExpressionValidator ID="valOTPFormat" runat="server" ControlToValidate="txtOTP"
                                ValidationGroup="ForgotPassOTP" ValidationExpression="^\d{6}$"
                                ErrorMessage="OTP must contain exactly 6 digits." CssClass="otp-validation-error"
                                Display="Dynamic">
                            </asp:RegularExpressionValidator>

                        </div>


                        <!-- VERIFY -->

                        <asp:Button ID="btnVerifyOTP" runat="server" Text="Verify OTP" CssClass="otp-button"
                            CausesValidation="true" ValidationGroup="ForgotPassOTP" OnClick="btnVerifyOTP_Click" />


                        <!-- RESEND -->

                        <asp:Label ID="lblMessage" runat="server" CssClass="otp-validation-error" />
                        <div class="resend-link">

                            Didn't receive the code?

                            <asp:LinkButton ID="btnResendOTP" runat="server" CssClass="resend-button"
                                CausesValidation="false" OnClick="btnResendOTP_Click">
                                Resend OTP
                            </asp:LinkButton>

                        </div>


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