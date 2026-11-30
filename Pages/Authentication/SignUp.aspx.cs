using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class SignUp : System.Web.UI.Page
    {
        private const string ProcessedTokensSessionKey = "GeoTest.ProcessedSignUpTokens";
        private static readonly Regex FullNameRegex = new Regex(@"^[A-Za-z][A-Za-z\s.'-]{1,49}$", RegexOptions.Compiled);
        private static readonly Regex TenDigitPhoneRegex = new Regex(@"^[0-9]{10}$", RegexOptions.Compiled);
        private static readonly Regex StrongPasswordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,128}$", RegexOptions.Compiled);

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
                hfSubmissionToken.Value = Guid.NewGuid().ToString("N");
                HideStatus();
            }
        }

        protected void btnTogglePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtPassword.Text ?? string.Empty;
            string currentConfirm = txtConfirmPassword.Text ?? string.Empty;

            bool show = txtPassword.TextMode == TextBoxMode.Password;
            txtPassword.TextMode = show ? TextBoxMode.SingleLine : TextBoxMode.Password;
            icoPassword.Attributes["class"] = show ? "bi bi-eye" : "bi bi-eye-slash";

            RestorePasswordField(txtPassword, currentPassword);
            RestorePasswordField(txtConfirmPassword, currentConfirm);
        }

        protected void btnToggleConfirmPassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtPassword.Text ?? string.Empty;
            string currentConfirm = txtConfirmPassword.Text ?? string.Empty;

            bool show = txtConfirmPassword.TextMode == TextBoxMode.Password;
            txtConfirmPassword.TextMode = show ? TextBoxMode.SingleLine : TextBoxMode.Password;
            icoConfirmPassword.Attributes["class"] = show ? "bi bi-eye" : "bi bi-eye-slash";

            RestorePasswordField(txtPassword, currentPassword);
            RestorePasswordField(txtConfirmPassword, currentConfirm);
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            HideStatus();

            string currentPassword = txtPassword.Text ?? string.Empty;
            string currentConfirm = txtConfirmPassword.Text ?? string.Empty;

            string token = hfSubmissionToken.Value;
            if (IsTokenAlreadyProcessed(token))
            {
                ShowError("This registration request was already processed. Please sign in or refresh the page to register a new account.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            Page.Validate("SignUp");

            string fullName = (txtFullName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim().ToLowerInvariant();
            string normalizedPhone = Regex.Replace(txtPhone.Text ?? string.Empty, @"[\s-]+", string.Empty);

            if (!Page.IsValid)
            {
                ShowError("Please correct the highlighted fields and try again.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            if (fullName.Length < 2 || fullName.Length > 50 || !FullNameRegex.IsMatch(fullName))
            {
                ShowError("Please enter a valid full name (2 to 50 characters).");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            if (!AuthHelper.IsValidEmail(email, 50))
            {
                ShowError("Please enter a valid email address (max 50 characters).");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            if (!TenDigitPhoneRegex.IsMatch(normalizedPhone))
            {
                ShowError("Please enter a valid 10-digit phone number.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            if (!AuthHelper.IsValidPassword(currentPassword) || !StrongPasswordRegex.IsMatch(currentPassword))
            {
                ShowError("Password must be 8 to 128 characters and include at least one uppercase letter, lowercase letter, and number.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            if (!string.Equals(currentPassword, currentConfirm, StringComparison.Ordinal))
            {
                ShowError("Passwords do not match.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        if (AccountExistsByEmail(connection, transaction, email))
                        {
                            transaction.Rollback();
                            ShowError("An account with this email already exists. Please sign in instead.");
                            RestorePasswordField(txtPassword, currentPassword);
                            RestorePasswordField(txtConfirmPassword, currentConfirm);
                            return;
                        }

                        string employeeId = FindExistingEmployeeId(connection, transaction, email);
                        if (string.IsNullOrEmpty(employeeId))
                        {
                            int? defaultDepartmentId = ResolveDefaultDepartmentId(connection, transaction);
                            if (!defaultDepartmentId.HasValue)
                            {
                                transaction.Rollback();
                                System.Diagnostics.Trace.TraceError("Self-service signup failed: no records exist in dbo.Departments.");
                                ShowError("Unable to complete registration right now. Please try again later.");
                                RestorePasswordField(txtPassword, currentPassword);
                                RestorePasswordField(txtConfirmPassword, currentConfirm);
                                return;
                            }

                            employeeId = GenerateNextEmployeeId(connection, transaction);

                            const string insertEmployeeQuery = @"
                                INSERT INTO dbo.Employees
                                (
                                    EmployeeID,
                                    DepartmentID,
                                    FullName,
                                    Email,
                                    Phone,
                                    JoiningDate,
                                    Status
                                )
                                VALUES
                                (
                                    @EmployeeID,
                                    @DepartmentID,
                                    @FullName,
                                    @Email,
                                    @Phone,
                                    @JoiningDate,
                                    @Status
                                );";

                            using (SqlCommand employeeCommand = new SqlCommand(insertEmployeeQuery, connection, transaction))
                            {
                                employeeCommand.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                                employeeCommand.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = defaultDepartmentId.Value;
                                employeeCommand.Parameters.Add("@FullName", SqlDbType.VarChar, 50).Value = fullName;
                                employeeCommand.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                                employeeCommand.Parameters.Add("@Phone", SqlDbType.VarChar, 10).Value = normalizedPhone;
                                employeeCommand.Parameters.Add("@JoiningDate", SqlDbType.Date).Value = DateTime.Today;
                                employeeCommand.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = "Active";
                                employeeCommand.ExecuteNonQuery();
                            }
                        }

                        int nextUserId;
                        using (SqlCommand idCommand = new SqlCommand("SELECT ISNULL(MAX(UserID), 0) + 1 FROM dbo.User_Accounts;", connection, transaction))
                        {
                            nextUserId = Convert.ToInt32(idCommand.ExecuteScalar());
                        }

                        string passwordHash = AuthHelper.HashPassword(currentPassword);

                        const string insertAccountQuery = @"
                            INSERT INTO dbo.User_Accounts
                            (
                                UserID,
                                EmployeeID,
                                Email,
                                PasswordHash,
                                Role,
                                isActive
                            )
                            VALUES
                            (
                                @UserID,
                                @EmployeeID,
                                @Email,
                                @PasswordHash,
                                @Role,
                                @IsActive
                            );";

                        using (SqlCommand accountCommand = new SqlCommand(insertAccountQuery, connection, transaction))
                        {
                            accountCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = nextUserId;
                            accountCommand.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                            accountCommand.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                            accountCommand.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 50).Value = passwordHash;
                            accountCommand.Parameters.Add("@Role", SqlDbType.VarChar, 50).Value = "Employee";
                            accountCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = true;
                            accountCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MarkTokenProcessed(token);
                hfSubmissionToken.Value = Guid.NewGuid().ToString("N");

                Response.Redirect("Login.aspx?registered=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                ShowError("An account with this email already exists. Please sign in instead.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Signup database error {0}: {1}", ex.Number, ex.ToString());
                ShowError("Unable to create your account right now. Please try again later.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Unexpected signup error: {0}", ex.ToString());
                ShowError("Unable to create your account right now. Please try again later.");
                RestorePasswordField(txtPassword, currentPassword);
                RestorePasswordField(txtConfirmPassword, currentConfirm);
            }
        }

        private static bool AccountExistsByEmail(SqlConnection connection, SqlTransaction transaction, string email)
        {
            const string query = "SELECT COUNT(1) FROM dbo.User_Accounts WHERE LOWER(LTRIM(RTRIM(Email))) = @Email;";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static string FindExistingEmployeeId(SqlConnection connection, SqlTransaction transaction, string email)
        {
            const string query = "SELECT TOP 1 EmployeeID FROM dbo.Employees WHERE LOWER(LTRIM(RTRIM(Email))) = @Email;";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? null : Convert.ToString(result);
            }
        }

        private static int? ResolveDefaultDepartmentId(SqlConnection connection, SqlTransaction transaction)
        {
            const string query = @"
                SELECT TOP 1 DepartmentID
                FROM dbo.Departments
                ORDER BY CASE WHEN DepartmentName = 'Engineering' THEN 0 ELSE 1 END, DepartmentID;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? (int?)null : Convert.ToInt32(result);
            }
        }

        private static string GenerateNextEmployeeId(SqlConnection connection, SqlTransaction transaction)
        {
            int maxNumber = 0;

            using (SqlCommand command = new SqlCommand("SELECT EmployeeID FROM dbo.Employees WHERE EmployeeID LIKE 'EMP-%';", connection, transaction))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string existingId = Convert.ToString(reader["EmployeeID"]);
                    if (existingId != null && existingId.StartsWith("EMP-", StringComparison.OrdinalIgnoreCase))
                    {
                        int parsed;
                        if (int.TryParse(existingId.Substring(4), out parsed) && parsed > maxNumber)
                        {
                            maxNumber = parsed;
                        }
                    }
                }
            }

            int candidate = maxNumber + 1;
            while (true)
            {
                string candidateId = "EMP-" + candidate.ToString("D3");
                using (SqlCommand checkCommand = new SqlCommand("SELECT COUNT(1) FROM dbo.Employees WHERE EmployeeID = @EmployeeID;", connection, transaction))
                {
                    checkCommand.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = candidateId;
                    if (Convert.ToInt32(checkCommand.ExecuteScalar()) == 0)
                    {
                        return candidateId;
                    }
                }

                candidate++;
            }
        }

        private static void RestorePasswordField(TextBox textBox, string value)
        {
            if (textBox.TextMode == TextBoxMode.Password)
            {
                textBox.Attributes["value"] = value ?? string.Empty;
            }
            else
            {
                textBox.Attributes.Remove("value");
                textBox.Text = value ?? string.Empty;
            }
        }

        private bool IsTokenAlreadyProcessed(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            HashSet<string> processed = Session[ProcessedTokensSessionKey] as HashSet<string>;
            return processed != null && processed.Contains(token);
        }

        private void MarkTokenProcessed(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return;
            }

            HashSet<string> processed = Session[ProcessedTokensSessionKey] as HashSet<string>;
            if (processed == null)
            {
                processed = new HashSet<string>(StringComparer.Ordinal);
                Session[ProcessedTokensSessionKey] = processed;
            }

            if (processed.Count >= 20)
            {
                processed.Clear();
            }

            processed.Add(token);
        }

        private void HideStatus()
        {
            pnlStatus.Visible = false;
            lblMessage.Text = string.Empty;
        }

        private void ShowError(string message)
        {
            pnlStatus.CssClass = "status-banner status-banner-error";
            icoStatus.Attributes["class"] = "bi bi-exclamation-circle-fill";
            lblMessage.Text = Server.HtmlEncode(message);
            pnlStatus.Visible = true;
        }
    }
}