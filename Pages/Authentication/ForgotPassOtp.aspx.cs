using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class ForgotPassOtp : System.Web.UI.Page
    {
        private const string ResetEmailSessionKey = "GeoTest.ResetEmail";
        private const string ResetUserIdSessionKey = "GeoTest.ResetVerifiedUserId";
        private const string OtpAttemptsSessionKey = "GeoTest.ResetOtpAttempts";
        private const string ResendCooldownSessionKey = "GeoTest.ResetOtpLastSentUtc";
        private static readonly DateTime UnusedSentinel = new DateTime(1900, 1, 1);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[ResetEmailSessionKey] == null)
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            Page.Validate("ForgotPassOTP");

            string email = Session[ResetEmailSessionKey] as string;
            if (string.IsNullOrWhiteSpace(email))
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string otp = (txtOTP.Text ?? string.Empty).Trim();
            if (!Page.IsValid || !Regex.IsMatch(otp, @"^\d{6}$"))
            {
                lblMessage.Text = "Please enter a valid 6-digit OTP.";
                return;
            }

            int attempts = Session[OtpAttemptsSessionKey] == null ? 0 : Convert.ToInt32(Session[OtpAttemptsSessionKey]);
            if (attempts >= 5)
            {
                lblMessage.Text = "Too many invalid OTP attempts. Please request a new OTP.";
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        const string lookupQuery = @"
                            SELECT TOP 1 U.UserID, O.OTP_ID, O.OTPHash, O.ExpiresAt
                            FROM dbo.User_Accounts U
                            LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                            INNER JOIN dbo.Password_Reset_OTPs O ON O.UserID = U.UserID
                            WHERE U.Email = @Email
                              AND U.isActive = 1
                              AND (E.EmployeeID IS NULL OR UPPER(LTRIM(RTRIM(E.Status))) <> 'INACTIVE')
                              AND O.UsedAt = @UnusedSentinel
                            ORDER BY O.OTP_ID DESC;";

                        int userId = 0;
                        int otpId = 0;
                        string otpHash = null;
                        DateTime expiresAt = DateTime.MinValue;

                        using (SqlCommand cmd = new SqlCommand(lookupQuery, connection, transaction))
                        {
                            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                            cmd.Parameters.Add("@UnusedSentinel", SqlDbType.DateTime).Value = UnusedSentinel;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    userId = Convert.ToInt32(reader["UserID"]);
                                    otpId = Convert.ToInt32(reader["OTP_ID"]);
                                    otpHash = Convert.ToString(reader["OTPHash"]);
                                    expiresAt = Convert.ToDateTime(reader["ExpiresAt"]);
                                }
                            }
                        }

                        if (otpId == 0 || expiresAt <= DateTime.UtcNow || !AuthHelper.VerifyOtpHash(userId, otp, otpHash))
                        {
                            transaction.Rollback();
                            Session[OtpAttemptsSessionKey] = attempts + 1;
                            lblMessage.Text = "Invalid or expired OTP.";
                            return;
                        }

                        using (SqlCommand markUsed = new SqlCommand(
                            "UPDATE dbo.Password_Reset_OTPs SET UsedAt = @UsedAt WHERE OTP_ID = @OTP_ID AND UsedAt = @UnusedSentinel;",
                            connection,
                            transaction))
                        {
                            markUsed.Parameters.Add("@UsedAt", SqlDbType.DateTime).Value = DateTime.UtcNow;
                            markUsed.Parameters.Add("@OTP_ID", SqlDbType.Int).Value = otpId;
                            markUsed.Parameters.Add("@UnusedSentinel", SqlDbType.DateTime).Value = UnusedSentinel;
                            if (markUsed.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                lblMessage.Text = "Invalid or expired OTP.";
                                return;
                            }
                        }

                        transaction.Commit();
                        Session.Remove(OtpAttemptsSessionKey);
                        Session[ResetUserIdSessionKey] = userId;
                    }
                }

                Response.Redirect("ResetPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to verify OTP right now. Please try again.";
            }
        }

        protected void btnResendOTP_Click(object sender, EventArgs e)
        {
            string email = Session[ResetEmailSessionKey] as string;
            if (string.IsNullOrWhiteSpace(email))
            {
                Response.Redirect("ForgotPassword.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Session[ResendCooldownSessionKey] is DateTime lastSent &&
                (DateTime.UtcNow - lastSent).TotalSeconds < 30)
            {
                lblMessage.Text = "Please wait 30 seconds before requesting another OTP.";
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    int? userId = null;
                    using (SqlCommand findCmd = new SqlCommand(
                        "SELECT TOP 1 U.UserID FROM dbo.User_Accounts U LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID WHERE U.Email = @Email AND U.isActive = 1 AND (E.EmployeeID IS NULL OR UPPER(LTRIM(RTRIM(E.Status))) <> 'INACTIVE');",
                        connection))
                    {
                        findCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                        object value = findCmd.ExecuteScalar();
                        if (value != null && value != DBNull.Value)
                        {
                            userId = Convert.ToInt32(value);
                        }
                    }

                    if (userId.HasValue)
                    {
                        string otp = AuthHelper.GenerateNumericOtp();
                        string otpHash = AuthHelper.HashOtp(userId.Value, otp);
                        DateTime expiresAt = DateTime.UtcNow.AddMinutes(10);

                        using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                        {
                            using (SqlCommand invalidate = new SqlCommand(
                                "UPDATE dbo.Password_Reset_OTPs SET UsedAt = @UsedAt WHERE UserID = @UserID AND UsedAt = @UnusedSentinel;",
                                connection,
                                transaction))
                            {
                                invalidate.Parameters.Add("@UsedAt", SqlDbType.DateTime).Value = DateTime.UtcNow;
                                invalidate.Parameters.Add("@UserID", SqlDbType.Int).Value = userId.Value;
                                invalidate.Parameters.Add("@UnusedSentinel", SqlDbType.DateTime).Value = UnusedSentinel;
                                invalidate.ExecuteNonQuery();
                            }

                            int nextOtpId;
                            using (SqlCommand idCmd = new SqlCommand("SELECT ISNULL(MAX(OTP_ID), 0) + 1 FROM dbo.Password_Reset_OTPs;", connection, transaction))
                            {
                                nextOtpId = Convert.ToInt32(idCmd.ExecuteScalar());
                            }

                            using (SqlCommand insertCmd = new SqlCommand(
                                "INSERT INTO dbo.Password_Reset_OTPs (OTP_ID, UserID, OTPHash, ExpiresAt, UsedAt) VALUES (@OTP_ID, @UserID, @OTPHash, @ExpiresAt, @UsedAt);",
                                connection,
                                transaction))
                            {
                                insertCmd.Parameters.Add("@OTP_ID", SqlDbType.Int).Value = nextOtpId;
                                insertCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId.Value;
                                insertCmd.Parameters.Add("@OTPHash", SqlDbType.VarChar, 50).Value = otpHash;
                                insertCmd.Parameters.Add("@ExpiresAt", SqlDbType.DateTime).Value = expiresAt;
                                insertCmd.Parameters.Add("@UsedAt", SqlDbType.DateTime).Value = UnusedSentinel;
                                insertCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }

                        ForgotPassword.TrySendOtpEmail(email, otp);
                    }
                }

                Session.Remove(OtpAttemptsSessionKey);
                Session[ResendCooldownSessionKey] = DateTime.UtcNow;
                lblMessage.Text = "If an account exists for this email, a new verification code has been sent.";
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to resend OTP right now.";
            }
        }
    }
}