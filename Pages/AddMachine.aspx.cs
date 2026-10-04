using System;
using System.Web.UI;

namespace GeoTest.Pages
{
    public partial class AddMachine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Do not validate when the page initially loads.
            // Validation will happen only when Save Machine is clicked.

            if (!IsPostBack)
            {
                // Initial page-load code goes here if needed.
            }
        }

        protected void btnSaveMachine_Click(object sender, EventArgs e)
        {
            // Run ASP.NET validation only when Save Machine is clicked.
            Page.Validate("MachineValidation");

            // Stop if any validation fails.
            if (!Page.IsValid)
            {
                return;
            }

            // =====================================================
            // MACHINE SAVE CODE
            // =====================================================
            // Put your database insert code here later.
        }
    }
}