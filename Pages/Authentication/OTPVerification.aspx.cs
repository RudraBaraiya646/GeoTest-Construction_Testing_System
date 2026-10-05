using System;

namespace GeoTest.Pages.Authentication
{
    public partial class OTPVerification : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string otp = txtOTP.Text.Trim();

            // OTP verification logic will be added here later.
        }
    }
}