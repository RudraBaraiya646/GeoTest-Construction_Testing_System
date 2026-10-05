
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Application.Machine
{
    public partial class AddMachine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // No validation is performed on initial page load.
        }

        protected void btnSaveMachine_Click(object sender, EventArgs e)
        {
            // Validate only the machine form.
            Page.Validate("MachineValidation");

            // Keep entered values if validation fails.
            if (!Page.IsValid)
            {
                return;
            }

            // =========================================
            // MACHINE SAVE LOGIC
            // Database insertion can be added here.
            // =========================================

            // Redirect to a fresh page after valid submission.
            // This clears the form and prevents resubmission
            // of the previous POST when the page is refreshed.
            Response.Redirect(Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
