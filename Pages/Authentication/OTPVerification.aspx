<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="OTPVerification.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.OTPVerification" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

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

                <p class="verification-instruction">
                    Enter the code below to continue.
                </p>


                <!-- OTP INPUTS -->

                <div class="otp-inputs">

                    <asp:TextBox
                        ID="txtOTP1"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="txtOTP2"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="txtOTP3"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="txtOTP4"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="txtOTP5"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="txtOTP6"
                        runat="server"
                        MaxLength="1"
                        CssClass="otp-input">
                    </asp:TextBox>

                </div>


                <!-- OTP VALIDATION -->

                <asp:CustomValidator
                    ID="valOTP"
                    runat="server"
                    ValidationGroup="OTPVerification"
                    ErrorMessage="Please enter all 6 digits of the OTP."
                    CssClass="otp-validation-error"
                    Display="Dynamic"
                    OnServerValidate="valOTP_ServerValidate">
                </asp:CustomValidator>


                <!-- RESEND -->

                <div class="resend-text">

                    Didn't receive the code?

                    <a href="#">
                        Resend OTP
                    </a>

                </div>


                <!-- VERIFY -->

                <asp:Button
                    ID="btnVerify"
                    runat="server"
                    Text="Verify &amp; Sign In"
                    CssClass="verify-button"
                    CausesValidation="true"
                    ValidationGroup="OTPVerification"
                    OnClick="btnVerify_Click"
                    PostBackUrl="../Application/Dashboard/Dashboard.aspx" />


                <!-- BACK -->

                <a href="SignUp.aspx"
                   class="back-link">

                    <i class="bi bi-arrow-left"></i>

                    Back to Sign Up

                </a>

            </div>

        </div>

    </div>

</form>

</body>

</html>