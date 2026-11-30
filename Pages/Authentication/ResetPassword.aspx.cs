using System;
using System.Data;
using System.Data.SqlClient;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        private const string ResetEmailSessionKey = "GeoTest.ResetEmail";
        private const string ResetUserIdSessionKey = "GeoTest.ResetVerifiedUserId";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[ResetUserIdSessionKey] == null)
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            Page.Validate("ResetPassword");

            if (!(Session[ResetUserIdSessionKey] is int userId))
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string newPassword = txtNewPassword.Text ?? string.Empty;
            string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

            if (!Page.IsValid ||
                !AuthHelper.IsValidPassword(newPassword) ||
                !string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                lblMessage.Text = "Passwords must match and be at least 8 characters.";
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "UPDATE U SET U.PasswordHash = @PasswordHash FROM dbo.User_Accounts U LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID WHERE U.UserID = @UserID AND U.isActive = 1 AND (E.EmployeeID IS NULL OR UPPER(LTRIM(RTRIM(E.Status))) <> 'INACTIVE');",
                    connection))
                {
                    command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 200).Value = AuthHelper.HashPassword(newPassword);
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                    {
                        lblMessage.Text = "Account could not be updated.";
                        return;
                    }
                }

                Session.Remove(ResetEmailSessionKey);
                Session.Remove(ResetUserIdSessionKey);
                Response.Redirect("Login.aspx?reset=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to reset password right now. Please try again later.";
            }
        }
    }
}