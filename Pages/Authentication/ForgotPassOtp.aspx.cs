using System;

namespace GeoTest.Pages.Authentication
{
    public partial class ForgotPassOtp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            Page.Validate("ForgotPassOTP");

            if (Page.IsValid)
            {
                Response.Redirect("ResetPassword.aspx");
            }
        }

        protected void btnResendOTP_Click(object sender, EventArgs e)
        {
            // OTP resend functionality will be implemented later.
        }
    }
}