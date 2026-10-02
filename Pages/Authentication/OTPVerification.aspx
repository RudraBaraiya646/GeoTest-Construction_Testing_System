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


    <style>

        /* =========================================
           RESET
        ========================================= */

        html,
        body {
            width: 100%;
            height: 100%;
            margin: 0;
            padding: 0;
        }

        * {
            box-sizing: border-box;
        }

        body {
            font-family: Arial, Helvetica, sans-serif;
            background: #ffffff;
        }


        /* =========================================
           MAIN PAGE
        ========================================= */

        .otp-page {
            width: 100%;
            min-height: 100vh;

            display: flex;
            flex-direction: row;

            background: #ffffff;

            margin: 0;
            padding: 0;
        }


        /* =========================================
           LEFT SIDE
        ========================================= */

        .otp-left {
            width: 50.8%;
            min-height: 100vh;

            background: #102f55;

            padding: 15vh 6.6%;

            display: flex;
            flex-direction: column;
        }


        /* =========================================
           BRAND
        ========================================= */

        .brand {
            display: flex;
            align-items: center;

            gap: 13px;
        }

        .brand-icon {
            width: 42px;
            height: 55px;

            object-fit: contain;

            display: block;
        }

        .brand-text {
            display: flex;
            flex-direction: column;

            gap: 2px;
        }

        .brand-name {
            color: #ffffff;

            font-size: 27px;
            line-height: 28px;

            font-weight: 700;
        }

        .brand-subtitle {
            color: #9caec4;

            font-size: 12px;
            line-height: 14px;

            font-weight: 400;
        }


        /* =========================================
           LEFT CONTENT
        ========================================= */

        .otp-left-content {
            margin-top: 15vh;
        }

        .otp-left-content h1 {
            color: #ffffff;

            font-size: 30px;
            line-height: 1.28;

            font-weight: 700;

            margin: 0;
        }

        .otp-left-content p {
            margin-top: 20px;

            color: #aebed1;

            font-size: 12px;
            line-height: 1.5;

            font-weight: 400;
        }


        /* =========================================
           RIGHT SIDE
        ========================================= */

        .otp-right {
            width: 49.2%;
            min-height: 100vh;

            background: #ffffff;

            display: flex;

            align-items: center;
            justify-content: center;

            padding: 5vh 4vw;
        }


        /* =========================================
           OTP CARD
        ========================================= */

        .otp-card {
            width: min(86%, 470px);

            padding: 30px 32px 32px;

            background: #f8f9fb;

            border: 1px solid #dfe3e8;

            border-radius: 9px;

            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.035);

            text-align: center;
        }


        /* =========================================
           SHIELD
        ========================================= */

        .otp-icon {
            width: 48px;
            height: 48px;

            margin: 0 auto 13px;

            display: flex;

            align-items: center;
            justify-content: center;

            border-radius: 50%;

            background: #eaf1ff;

            color: #2453b8;

            font-size: 23px;
        }


        /* =========================================
           MAIN HEADING
        ========================================= */

        .otp-card h2 {
            color: #172033;

            font-size: 21px;

            line-height: 1.3;

            font-weight: 700;

            margin: 0;
        }


        .otp-description {
            color: #7b8493;

            font-size: 11px;

            line-height: 1.5;

            margin-top: 6px;

            margin-bottom: 24px;
        }


        /* =========================================
           VERIFICATION TEXT
        ========================================= */

        .verification-title {
            color: #172033;

            font-size: 16px;

            line-height: 1.3;

            font-weight: 700;

            margin-bottom: 8px;
        }

        .verification-description {
            color: #7b8493;

            font-size: 10px;

            line-height: 1.5;

            margin: 0;
        }

        .verification-instruction {
            color: #7b8493;

            font-size: 10px;

            line-height: 1.5;

            margin-top: 5px;

            margin-bottom: 18px;
        }


        /* =========================================
           OTP BOXES
        ========================================= */

        .otp-inputs {
            display: flex;

            align-items: center;
            justify-content: center;

            gap: 9px;

            margin-bottom: 17px;
        }

        .otp-input {
            width: 43px;
            height: 45px;

            padding: 0;

            border: 1px solid #d7dce3;

            border-radius: 6px;

            background: #ffffff;

            color: #172033;

            text-align: center;

            font-family: Arial, Helvetica, sans-serif;

            font-size: 18px;

            font-weight: 600;

            outline: none;
        }

        .otp-input:focus {
            border-color: #2453b8;

            box-shadow: 0 0 0 2px rgba(36, 83, 184, 0.08);
        }


        /* =========================================
           RESEND
        ========================================= */

        .resend-text {
            color: #7b8493;

            font-size: 10px;

            line-height: 1.4;

            margin-bottom: 18px;
        }

        .resend-text a {
            color: #2453b8;

            text-decoration: none;

            font-weight: 600;
        }


        /* =========================================
           VERIFY BUTTON
        ========================================= */

        .verify-button {
            width: 100%;

            height: 38px;

            padding: 0;

            border: none;

            border-radius: 5px;

            background: #2453b8;

            color: #ffffff;

            font-family: Arial, Helvetica, sans-serif;

            font-size: 11px;

            line-height: 38px;

            font-weight: 600;

            cursor: pointer;
        }


        /* =========================================
           BACK LINK
        ========================================= */

        .back-link {
            display: inline-flex;

            align-items: center;
            justify-content: center;

            gap: 5px;

            margin-top: 18px;

            color: #2453b8;

            text-decoration: none;

            font-size: 10px;

            line-height: 1.4;

            font-weight: 600;
        }

        .back-link i {
            font-size: 10px;
        }


        /* =========================================
           MOBILE
        ========================================= */

        @media (max-width: 700px) {

            .otp-page {
                flex-direction: column;
            }

            .otp-left {
                width: 100%;

                min-height: 330px;

                padding: 40px 35px;
            }

            .otp-right {
                width: 100%;

                min-height: 600px;

                padding: 35px 20px;
            }

            .otp-card {
                width: 100%;

                max-width: 420px;
            }

            .otp-left-content {
                margin-top: 55px;
            }

            .otp-left-content h1 {
                font-size: 22px;
            }

            .otp-left-content p {
                font-size: 10px;
            }

            .otp-inputs {
                gap: 6px;
            }

            .otp-input {
                width: 40px;
                height: 43px;
            }
        }

    </style>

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
                    CssClass="verify-button" />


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