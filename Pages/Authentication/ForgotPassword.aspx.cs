using System;

namespace GeoTest.Pages.Authentication
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSendOTP_Click(object sender, EventArgs e)
        {
            Page.Validate("ForgotPassword");

            if (Page.IsValid)
            {
                Response.Redirect("ForgotPassOtp.aspx");
            }
        }
    }
}