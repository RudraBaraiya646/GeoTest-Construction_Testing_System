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


        <!-- LEFT SIDE -->

        <div class="otp-left">

            <img src="<%= ResolveUrl("~/Images/GeoTest - logo.png") %>"
                 alt="GeoTest Logo"
                 class="geotest-logo" />

            <div class="otp-left-content">

                <h1>
                    Secure Your Account
                </h1>

                <p>
                    Verify your email address<br />
                    to continue using GeoTest.
                </p>

            </div>

        </div>


        <!-- RIGHT SIDE -->

        <div class="otp-right">

            <div class="otp-box">


                <div class="otp-icon">

                    <i class="bi bi-shield-check"></i>

                </div>


                <h2>
                    Enter OTP For Verification!
                </h2>


                <p class="otp-description">
                    We've sent a 6-digit verification code<br />
                    to your email.
                </p>


                <p class="otp-description">
                    Enter the code below to continue.
                </p>


                <!-- OTP BOXES -->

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
                    Text="Verify & Sign In"
                    CssClass="verify-button" />


                <!-- BACK -->

                <div class="back-link">

                    <a href="SignUp.aspx">
                        ← Back to Sign Up
                    </a>

                </div>

            </div>

        </div>

    </div>

</form>

</body>

</html>