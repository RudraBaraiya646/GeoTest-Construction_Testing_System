<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="SignUp.aspx.cs"
    Inherits="GeoTest.Pages.Authentication.SignUp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Sign Up - GeoTest</title>

    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />

    <link href="<%= ResolveUrl("~/Content/GeoTest/signup.css") %>"
          rel="stylesheet"
          type="text/css" />

</head>

<body>

<form id="form1" runat="server">

    <div class="signup-page">

        <!-- =====================================
             LEFT SIDE
        ====================================== -->

        <div class="signup-left">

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

            <div class="signup-left-content">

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

        <div class="signup-right">

            <div class="signup-card">

                <h2>
                    Welcome To GeoTest!
                </h2>

                <p class="card-subtitle">
                    Create your account to continue
                </p>


                <!-- EMAIL -->

                <div class="form-group">

                    <label>
                        Email Address <span class="required-star">*</span>
                    </label>

                    <asp:TextBox
                        ID="txtEmail"
                        runat="server"
                        CssClass="form-input"
                        placeholder="Enter your email">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="valEmailRequired"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ValidationGroup="SignUp"
                        ErrorMessage="Email address is required."
                        CssClass="signup-validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="valEmailFormat"
                        runat="server"
                        ControlToValidate="txtEmail"
                        ValidationGroup="SignUp"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="Please enter a valid email address."
                        CssClass="signup-validation-error"
                        Display="Dynamic">
                    </asp:RegularExpressionValidator>

                </div>


                <!-- PASSWORD -->

                <div class="form-group">

                    <label>
                        Password <span class="required-star">*</span>
                    </label>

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
                        ValidationGroup="SignUp"
                        ErrorMessage="Password is required."
                        CssClass="signup-validation-error"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1"
                        runat="server"
                        ControlToValidate="txtPassword"
                        ValidationGroup="SignUp"
                        ValidationExpression="^.{8,}$"
                        ErrorMessage="Password must be at least 8 characters."
                        CssClass="signup-validation-error"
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
                            placeholder="Enter your password">
                        </asp:TextBox>

                        <i class="bi bi-eye-slash password-icon"></i>

                    </div>
                        <asp:RequiredFieldValidator
                            ID="RequiredFieldValidator1"
                            runat="server"
                            ControlToValidate="txtPassword"
                            ValidationGroup="SignUp"
                            ErrorMessage="Password is required."
                            CssClass="signup-validation-error"
                            Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="valPasswordLength"
                            runat="server"
                            ControlToValidate="txtPassword"
                            ValidationGroup="SignUp"
                            ValidationExpression="^.{8,}$"
                            ErrorMessage="Password must be at least 8 characters."
                            CssClass="signup-validation-error"
                            Display="Dynamic">
                        </asp:RegularExpressionValidator>

                    <asp:CompareValidator
                        ID="valConfirmPasswordMatch"
                        runat="server"
                        ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtPassword"
                        ValidationGroup="SignUp"
                        Operator="Equal"
                        Type="String"
                        ErrorMessage="Passwords do not match."
                        CssClass="signup-validation-error"
                        Display="Dynamic">
                    </asp:CompareValidator>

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


                <!-- SIGN UP -->

                <asp:Button
                    ID="btnSignUp"
                    runat="server"
                    Text="Sign Up"
                    CssClass="signup-button"
                    CausesValidation="true"
                    ValidationGroup="SignUp"
                    OnClick="btnSignUp_Click" />


                <!-- LOGIN -->

                <div class="login-link">

                    Already Have An Account ?

                    <a href="Login.aspx">
                        Log In
                    </a>

                </div>

            </div>

        </div>

    </div>

</form>

</body>

</html>