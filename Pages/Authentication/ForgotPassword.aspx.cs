using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Configuration;
using System.Net.Mail;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        private const string ResetEmailSessionKey = "GeoTest.ResetEmail";
        private static readonly DateTime UnusedSentinel = new DateTime(1900, 1, 1);

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            Page.Validate("ForgotPassword");

            string email = (txtEmail.Text ?? string.Empty).Trim();
            if (!Page.IsValid || !AuthHelper.IsValidEmail(email, 50))
            {
                lblMessage.Text = "Please enter a valid email address.";
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    int? userId = null;
                    using (SqlCommand findCommand = new SqlCommand(
                        "SELECT TOP 1 U.UserID FROM dbo.User_Accounts U LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID WHERE U.Email = @Email AND U.isActive = 1 AND (E.EmployeeID IS NULL OR UPPER(LTRIM(RTRIM(E.Status))) <> 'INACTIVE');",
                        connection))
                    {
                        findCommand.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                        object result = findCommand.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            userId = Convert.ToInt32(result);
                        }
                    }

                    if (userId.HasValue)
                    {
                        string otp = AuthHelper.GenerateNumericOtp();
                        string otpHash = AuthHelper.HashOtp(userId.Value, otp);
                        DateTime expiresAt = DateTime.UtcNow.AddMinutes(10);

                        using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                        {
                            using (SqlCommand invalidateCommand = new SqlCommand(
                                "UPDATE dbo.Password_Reset_OTPs SET UsedAt = @UsedAt WHERE UserID = @UserID AND UsedAt = @UnusedSentinel;",
                                connection,
                                transaction))
                            {
                                invalidateCommand.Parameters.Add("@UsedAt", SqlDbType.DateTime).Value = DateTime.UtcNow;
                                invalidateCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userId.Value;
                                invalidateCommand.Parameters.Add("@UnusedSentinel", SqlDbType.DateTime).Value = UnusedSentinel;
                                invalidateCommand.ExecuteNonQuery();
                            }

                            int nextOtpId;
                            using (SqlCommand idCommand = new SqlCommand("SELECT ISNULL(MAX(OTP_ID), 0) + 1 FROM dbo.Password_Reset_OTPs;", connection, transaction))
                            {
                                nextOtpId = Convert.ToInt32(idCommand.ExecuteScalar());
                            }

                            using (SqlCommand insertCommand = new SqlCommand(
                                "INSERT INTO dbo.Password_Reset_OTPs (OTP_ID, UserID, OTPHash, ExpiresAt, UsedAt) VALUES (@OTP_ID, @UserID, @OTPHash, @ExpiresAt, @UsedAt);",
                                connection,
                                transaction))
                            {
                                insertCommand.Parameters.Add("@OTP_ID", SqlDbType.Int).Value = nextOtpId;
                                insertCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userId.Value;
                                insertCommand.Parameters.Add("@OTPHash", SqlDbType.VarChar, 50).Value = otpHash;
                                insertCommand.Parameters.Add("@ExpiresAt", SqlDbType.DateTime).Value = expiresAt;
                                insertCommand.Parameters.Add("@UsedAt", SqlDbType.DateTime).Value = UnusedSentinel;
                                insertCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }

                        TrySendOtpEmail(email, otp);
                    }
                }

                Session[ResetEmailSessionKey] = email;
                Session.Remove("GeoTest.ResetVerifiedUserId");
                Response.Redirect("ForgotPassOtp.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to process password reset right now. Please try again later.";
            }
        }

        internal static void TrySendOtpEmail(string recipientEmail, string otp)
        {
            SmtpSection smtpSection = ConfigurationManager.GetSection("system.net/mailSettings/smtp") as SmtpSection;
            if (smtpSection == null || smtpSection.Network == null || string.IsNullOrWhiteSpace(smtpSection.Network.Host))
            {
                System.Diagnostics.Trace.TraceWarning("SMTP is not configured; password reset OTP generated for {0} without email delivery.", recipientEmail);
                return;
            }

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.To.Add(recipientEmail);
                    mail.Subject = "GeoTest Password Reset Verification Code";
                    mail.Body = "Your GeoTest verification code is: " + otp + "\nThis code expires in 10 minutes.";
                    using (SmtpClient client = new SmtpClient())
                    {
                        client.Send(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Failed to send OTP email: {0}", ex.Message);
            }
        }
    }
}