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
            string fullName = user.FullName;
            string email = user.Email;
            string phone = user.Phone;
            string departmentName = user.DepartmentName;
            string employeeId = user.EmployeeId ?? string.Empty;
            string accountRole = AuthHelper.NormalizeRole(user.Role);
            string status = string.IsNullOrWhiteSpace(user.EmployeeStatus)
                ? "ACTIVE"
                : user.EmployeeStatus.Trim().ToUpperInvariant();
            string explicitDesignation = string.Empty;
            string location = string.Empty;

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasEmpDesignation = Db.ColumnExists(connection, "Employees", "Designation");
                    bool hasUserDesignation = Db.ColumnExists(connection, "User_Accounts", "Designation");
                    bool hasLocation = Db.ColumnExists(connection, "User_Accounts", "Location");

                    string designationSelect = hasEmpDesignation
                        ? "E.Designation AS ExplicitDesignation"
                        : (hasUserDesignation ? "U.Designation AS ExplicitDesignation" : "CAST(NULL AS varchar(100)) AS ExplicitDesignation");

                    string query = @"
                        SELECT TOP 1
                            U.EmployeeID, U.Email, U.Role,
                            E.FullName, E.Phone, E.Status AS EmployeeStatus,
                            D.DepartmentName, " +
                            designationSelect + ", " +
                            (hasLocation ? "U.Location" : "CAST(NULL AS varchar(200)) AS Location") + @"
                        FROM dbo.User_Accounts U
                        LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                        LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
                        WHERE U.UserID = @UserID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@UserID", SqlDbType.Int).Value = user.UserId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                employeeId = reader["EmployeeID"] == DBNull.Value ? string.Empty : Convert.ToString(reader["EmployeeID"]);
                                email = reader["Email"] == DBNull.Value ? email : Convert.ToString(reader["Email"]);
                                accountRole = AuthHelper.NormalizeRole(Convert.ToString(reader["Role"]));
                                if (reader["FullName"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(reader["FullName"])))
                                {
                                    fullName = Convert.ToString(reader["FullName"]);
                                }
                                if (reader["Phone"] != DBNull.Value)
                                {
                                    phone = Convert.ToString(reader["Phone"]);
                                }
                                if (reader["DepartmentName"] != DBNull.Value)
                                {
                                    departmentName = Convert.ToString(reader["DepartmentName"]);
                                }
                                if (reader["EmployeeStatus"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(reader["EmployeeStatus"])))
                                {
                                    status = Convert.ToString(reader["EmployeeStatus"]).Trim().ToUpperInvariant();
                                }
                                if (reader["ExplicitDesignation"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(reader["ExplicitDesignation"])))
                                {
                                    explicitDesignation = Convert.ToString(reader["ExplicitDesignation"]);
                                }
                                if (reader["Location"] != DBNull.Value)
                                {
                                    location = Convert.ToString(reader["Location"]);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Fall back to authenticated user claims if database lookup fails.
            }

            string designation = AuthHelper.ResolveEmployeeDesignation(explicitDesignation, departmentName);

            txtFullName.Text = fullName;
            txtEmail.Text = email;
            txtPhone.Text = phone;
            txtDepartment.Text = departmentName;
            txtDesignation.Text = designation;
            txtLocation.Text = location;
            txtEmployeeId.Text = string.IsNullOrWhiteSpace(employeeId) ? "Not assigned" : employeeId;
            txtAccountRole.Text = accountRole;

            lblCardInitial.Text = string.IsNullOrWhiteSpace(fullName) ? "?" : Server.HtmlEncode(fullName.Substring(0, 1).ToUpperInvariant());
            lblCardName.Text = Server.HtmlEncode(fullName);
            lblCardDesignation.Text = Server.HtmlEncode(designation);
            lblCardStatus.Text = Server.HtmlEncode(status);
            lblCardEmail.Text = Server.HtmlEncode(email);
            lblCardPhone.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(phone) ? "Not available" : phone);
            lblCardDepartment.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(departmentName) ? "Not available" : departmentName);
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