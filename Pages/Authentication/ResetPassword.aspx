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
                        New Password
                    </label>

                    <div class="password-box">

                        <asp:TextBox
                            ID="txtNewPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-input"
                            placeholder="Enter new password">
                        </asp:TextBox>

                        <span
                            class="password-icon"
                            onclick="togglePassword('txtNewPassword', this)">

                            👁

                        </span>

                    </div>

                </div>


                <!-- CONFIRM PASSWORD -->

                <div class="form-group">

                    <label>
                        Confirm Password
                    </label>

                    <div class="password-box">

                        <asp:TextBox
                            ID="txtConfirmPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-input"
                            placeholder="Confirm new password">
                        </asp:TextBox>

                        <span
                            class="password-icon"
                            onclick="togglePassword('txtConfirmPassword', this)">

                            👁

                        </span>

                    </div>

                </div>


                <!-- RESET BUTTON -->

                <asp:Button
                    ID="btnResetPassword"
                    runat="server"
                    Text="Reset Password"
                    CssClass="reset-button"
                    PostBackUrl="Login.aspx" />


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


    <!-- PASSWORD TOGGLE -->

    <script>

        function togglePassword(inputId, icon) {

            var input = document.getElementById(inputId);

            if (input.type === "password") {

                input.type = "text";

                icon.textContent = "👁";

            } else {

                input.type = "password";

                icon.textContent = "👁";

            }
        }

    </script>

</form>

</body>

</html>