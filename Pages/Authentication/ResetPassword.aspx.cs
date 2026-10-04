using System;

namespace GeoTest.Pages.Authentication
{
    public partial class ResetPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            Page.Validate("ResetPassword");

            if (Page.IsValid)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}