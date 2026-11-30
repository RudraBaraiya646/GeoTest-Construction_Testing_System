using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using GeoTest.Helpers;

namespace GeoTest.Pages.Authentication
{
    public partial class OTPVerification : System.Web.UI.Page
    {
        private const string PendingUserSessionKey = "GeoTest.PendingVerificationUserId";
        private static readonly DateTime UnusedSentinel = new DateTime(1900, 1, 1);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[PendingUserSessionKey] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            Page.Validate("OTPVerification");

            if (!(Session[PendingUserSessionKey] is int userId))
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string otp = (txtOTP.Text ?? string.Empty).Trim();
            if (!Page.IsValid || !Regex.IsMatch(otp, @"^\d{6}$"))
            {
                lblMessage.Text = "Please enter a valid 6-digit OTP.";
                return;
            }

            try
            {
                AuthenticatedUser user = null;
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        const string otpQuery = @"
                            SELECT TOP 1 OTP_ID, OTPHash, ExpiresAt
                            FROM dbo.Password_Reset_OTPs
                            WHERE UserID = @UserID AND UsedAt = @UnusedSentinel
                            ORDER BY OTP_ID DESC;";

                        int otpId = 0;
                        string otpHash = null;
                        DateTime expiresAt = DateTime.MinValue;

                        using (SqlCommand cmd = new SqlCommand(otpQuery, connection, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmd.Parameters.Add("@UnusedSentinel", SqlDbType.DateTime).Value = UnusedSentinel;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    otpId = Convert.ToInt32(reader["OTP_ID"]);
                                    otpHash = Convert.ToString(reader["OTPHash"]);
                                    expiresAt = Convert.ToDateTime(reader["ExpiresAt"]);
                                }
                            }
                        }

                        if (otpId == 0 || expiresAt <= DateTime.UtcNow || !AuthHelper.VerifyOtpHash(userId, otp, otpHash))
                        {
                            transaction.Rollback();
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
                    }

                    user = AuthHelper.LoadActiveUserById(connection, userId);
                }

                if (user == null)
                {
                    lblMessage.Text = "Account is inactive or unavailable.";
                    return;
                }

                Session.Remove(PendingUserSessionKey);
                AuthHelper.SignIn(Session, user, false);
                Response.Redirect("~/Pages/Application/Dashboard/Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblMessage.Text = "Unable to verify OTP right now. Please try again later.";
            }
        }
    }
}