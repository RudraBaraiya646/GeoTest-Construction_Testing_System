using System;

namespace GeoTest.Pages.Authentication
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Page.Validate("Login");

            if (Page.IsValid)
            {
                Response.Redirect("../Application/Dashboard.aspx");
            }
        }
    }
}