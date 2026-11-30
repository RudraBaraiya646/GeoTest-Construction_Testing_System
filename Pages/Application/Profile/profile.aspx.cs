using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Profile
{
    public partial class profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Profile";
            }

            if (!IsPostBack && AuthHelper.CurrentUser != null)
            {
                LoadProfileData(AuthHelper.CurrentUser);
            }
        }

        private void LoadProfileData(AuthenticatedUser user)
        {
            string designation = user.Role ?? string.Empty;
            string location = string.Empty;
            string status = "ACTIVE";

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasDesignation = Db.ColumnExists(connection, "User_Accounts", "Designation");
                    bool hasLocation = Db.ColumnExists(connection, "User_Accounts", "Location");
                    bool hasStatus = Db.ColumnExists(connection, "User_Accounts", "AccountStatus");

                    if (hasDesignation || hasLocation || hasStatus)
                    {
                        string query = "SELECT " +
                            (hasDesignation ? "Designation" : "CAST(NULL AS varchar(100)) AS Designation") + ", " +
                            (hasLocation ? "Location" : "CAST(NULL AS varchar(200)) AS Location") + ", " +
                            (hasStatus ? "AccountStatus" : "CAST(NULL AS varchar(30)) AS AccountStatus") +
                            " FROM dbo.User_Accounts WHERE UserID = @UserID;";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.Add("@UserID", SqlDbType.Int).Value = user.UserId;
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    if (reader["Designation"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(reader["Designation"])))
                                        designation = Convert.ToString(reader["Designation"]);
                                    if (reader["Location"] != DBNull.Value)
                                        location = Convert.ToString(reader["Location"]);
                                    if (reader["AccountStatus"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(reader["AccountStatus"])))
                                        status = Convert.ToString(reader["AccountStatus"]).ToUpperInvariant();
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Fall back to session claims if extended profile columns are unavailable.
            }

            txtFullName.Text = user.FullName;
            txtEmail.Text = user.Email;
            txtPhone.Text = user.Phone;
            txtDepartment.Text = user.DepartmentName;
            txtDesignation.Text = designation;
            txtLocation.Text = location;

            lblCardInitial.Text = string.IsNullOrWhiteSpace(user.FullName) ? "?" : Server.HtmlEncode(user.FullName.Substring(0, 1).ToUpperInvariant());
            lblCardName.Text = Server.HtmlEncode(user.FullName);
            lblCardDesignation.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(designation) ? "Role not specified" : designation);
            lblCardStatus.Text = Server.HtmlEncode(status);
            lblCardEmail.Text = Server.HtmlEncode(user.Email);
            lblCardPhone.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(user.Phone) ? "Not available" : user.Phone);
            lblCardDepartment.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(user.DepartmentName) ? "Not available" : user.DepartmentName);
            lblCardLocation.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(location) ? "Not available" : location);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            lblMessage.Text = string.Empty;
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Page.Validate("ProfileGroup");

            string currentPassword = txtCurrentPassword.Text ?? string.Empty;
            string newPassword = txtNewPassword.Text ?? string.Empty;
            string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

            if (!Page.IsValid ||
                string.IsNullOrEmpty(currentPassword) ||
                !AuthHelper.IsValidPassword(newPassword) ||
                !string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Please enter your current password and matching new passwords (at least 8 characters).";
                return;
            }

            AuthenticatedUser user = AuthHelper.CurrentUser;
            if (user == null)
            {
                AuthHelper.RequireAuthenticated(Response);
                return;
            }

            try
            {
                const string selectQuery = "SELECT PasswordHash FROM dbo.User_Accounts WHERE UserID = @UserID AND isActive = 1;";
                string currentHash;
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = user.UserId;
                    connection.Open();
                    object value = command.ExecuteScalar();
                    currentHash = value == null || value == DBNull.Value ? null : Convert.ToString(value);
                }

                if (!AuthHelper.VerifyPassword(currentPassword, currentHash))
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "The current password is incorrect.";
                    return;
                }

                if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "New password must be different from the current password.";
                    return;
                }

                const string updateQuery = "UPDATE dbo.User_Accounts SET PasswordHash = @PasswordHash WHERE UserID = @UserID AND isActive = 1;";
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 200).Value = AuthHelper.HashPassword(newPassword);
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = user.UserId;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Password updated successfully.";
            }
            catch (SqlException)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Unable to update the password right now.";
            }
        }
    }
}