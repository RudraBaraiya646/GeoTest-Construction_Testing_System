using System;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Authentication
{
    public partial class OTPVerification : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void valOTP_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            args.IsValid =
                !string.IsNullOrWhiteSpace(txtOTP1.Text) &&
                !string.IsNullOrWhiteSpace(txtOTP2.Text) &&
                !string.IsNullOrWhiteSpace(txtOTP3.Text) &&
                !string.IsNullOrWhiteSpace(txtOTP4.Text) &&
                !string.IsNullOrWhiteSpace(txtOTP5.Text) &&
                !string.IsNullOrWhiteSpace(txtOTP6.Text);
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            Page.Validate("OTPVerification");

            if (Page.IsValid)
            {
                Response.Redirect("../Application/Dashboard.aspx");
            }
        }

        protected void btnResendOTP_Click(object sender, EventArgs e)
        {
            // OTP resend functionality will be implemented later.
        }
    }
}