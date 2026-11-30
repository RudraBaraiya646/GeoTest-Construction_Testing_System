
using System;
using GeoTest.Helpers;

namespace GeoTest.Pages.Guest
{
    public partial class AddMachine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAuthenticated(Response);
            if (AuthHelper.IsAuthenticated)
            {
                Response.Redirect("~/Pages/Application/Machine/AddMachine.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnSaveMachine_Click(object sender, EventArgs e)
        {
            AuthHelper.RequireAuthenticated(Response);
            if (AuthHelper.IsAuthenticated)
            {
                Response.Redirect("~/Pages/Application/Machine/AddMachine.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
