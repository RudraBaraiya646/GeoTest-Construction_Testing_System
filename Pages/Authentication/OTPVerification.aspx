<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OTPVerification.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.OTPVerification" %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">

        <meta charset="utf-8" />

        <meta name="viewport" content="width=device-width, initial-scale=1.0" />

        <title>OTP Verification - GeoTest</title>

        <link rel="stylesheet"
            href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

        <link href="<%= ResolveUrl("~/Content/GeoTest/otp-verification.css") %>"
        rel="stylesheet" />

    </head>

    <body>

        <form id="form1" runat="server">

            <div class="otp-page">

                <!-- =====================================
             LEFT SIDE
        ====================================== -->

                <div class="otp-left">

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


                    <div class="otp-left-content">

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

                <div class="otp-right">

                    <div class="otp-card">

                        <!-- SHIELD -->

                        <div class="otp-icon">

                            <i class="bi bi-shield-check"></i>

                        </div>


                        <!-- HEADING -->

                        <h2>
                            Secure Your Account
                        </h2>

                        <p class="otp-description">
                            Verify your email address<br />
                            to continue using GeoTest.
                        </p>


                        <!-- OTP TITLE -->

                        <div class="verification-title">
                            Enter OTP For Verification!
                        </div>

                        <p class="verification-description">
                            We've sent a 6-digit verification code<br />
                            to your email.
                        </p>

                        <br />
                        </br>



                        <!-- SINGLE OTP INPUT -->

                        <div class="otp-inputs">

                            <asp:TextBox ID="txtOTP" runat="server" MaxLength="6" CssClass="otp-input"
                                placeholder="Enter 6-digit OTP">
                            </asp:TextBox>

                        </div>


                        <!-- OTP REQUIRED VALIDATION -->

                        <asp:RequiredFieldValidator ID="reqOTP" runat="server" ControlToValidate="txtOTP"
                            ValidationGroup="OTPVerification" ErrorMessage="Please enter the OTP."
                            CssClass="otp-validation-error" Display="Dynamic">
                        </asp:RequiredFieldValidator>


                        <!-- OTP FORMAT VALIDATION -->

                        <asp:RegularExpressionValidator ID="regexOTP" runat="server" ControlToValidate="txtOTP"
                            ValidationGroup="OTPVerification" ValidationExpression="^[0-9]{6}$"
                            ErrorMessage="OTP must contain exactly 6 digits." CssClass="otp-validation-error"
                            Display="Dynamic">
                        </asp:RegularExpressionValidator>


                        <!-- RESEND -->

                        <div class="resend-text">

                            Didn't receive the code?

                            <a href="#">
                                Resend OTP
                            </a>

                        </div>


                        <asp:Label ID="lblMessage" runat="server" CssClass="otp-validation-error" />

                        <asp:Button ID="btnVerify" runat="server" Text="Verify &amp; Sign In" CssClass="verify-button"
                            CausesValidation="true" ValidationGroup="OTPVerification" OnClick="btnVerify_Click" />



                        <!-- BACK -->

                        <a href="SignUp.aspx" class="back-link">

                            <i class="bi bi-arrow-left"></i>

                            Back to Sign Up

                        </a>

                    </div>

                </div>

            </div>

        </form>

    </body>

    </html>