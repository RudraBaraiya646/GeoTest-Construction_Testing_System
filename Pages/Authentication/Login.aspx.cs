using System;
using System.Data.SqlClient;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (AuthHelper.IsAuthenticated)
            {
                Response.Redirect("~/Pages/Application/Dashboard/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["registered"] == "1")
                {
                    lblMessage.CssClass = "login-success-message";
                    lblMessage.Text = "Account created successfully. Your account is active — please sign in.";
                }
                else if (Request.QueryString["reset"] == "1")
                {
                    lblMessage.CssClass = "login-success-message";
                    lblMessage.Text = "Password reset successfully. Please sign in.";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.CssClass = "login-validation-error";
            Page.Validate("Login");

            string email = (txtUsername.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;

            if (!Page.IsValid || !AuthHelper.IsValidEmail(email) || !AuthHelper.IsValidPassword(password))
            {
                if (string.IsNullOrEmpty(lblMessage.Text))
                {
                    lblMessage.Text = "Please enter a valid email address and password (at least 8 characters).";
                }
                return;
            }

            string clientAddress = Request.UserHostAddress ?? string.Empty;
            if (AuthHelper.IsLoginLockedOut(email, clientAddress))
            {
                lblMessage.Text = "Too many failed sign-in attempts. Please wait 5 minutes and try again.";
                return;
            }

            try
            {
                bool isInactiveBlocked;
                AuthenticatedUser user;
                using (SqlConnection connection = Db.GetConnection())
                {
                    user = AuthHelper.Authenticate(connection, email, password, out isInactiveBlocked);
                }

                if (isInactiveBlocked)
                {
                    AuthHelper.ClearFailedLogins(email, clientAddress);
                    lblMessage.Text = "Your employee account is inactive. Please contact an administrator.";
                    return;
                }

                if (user == null)
                {
                    AuthHelper.RecordFailedLogin(email, clientAddress);
                    lblMessage.Text = "Invalid email or password.";
                    return;
                }

                AuthHelper.ClearFailedLogins(email, clientAddress);
                AuthHelper.SignIn(Session, user, chkRemember.Checked);
                Response.Redirect("~/Pages/Application/Dashboard/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to sign in right now. Please try again later.";
            }
        }
    }
}