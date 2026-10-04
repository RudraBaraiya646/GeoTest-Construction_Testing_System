using System;

namespace GeoTest.Pages.Authentication
{
    public partial class SignUp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            Page.Validate("SignUp");

            if (Page.IsValid)
            {
                Response.Redirect("OTPVerification.aspx");
            }
        }
    }
}