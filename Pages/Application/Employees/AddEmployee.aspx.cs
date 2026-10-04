
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Application.Employees
{
    public partial class AddEmployee : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Do not perform additional actions on initial page load.
        }

        protected void valDateOfJoiningFuture_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            DateTime joiningDate;

            if (DateTime.TryParse(args.Value, out joiningDate))
            {
                args.IsValid = joiningDate.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void valDateOfBirth_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            // Date of birth is optional.
            if (string.IsNullOrWhiteSpace(args.Value))
            {
                args.IsValid = true;
                return;
            }

            DateTime birthDate;

            if (DateTime.TryParse(args.Value, out birthDate))
            {
                args.IsValid = birthDate.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            Page.Validate("AddEmployee");

            if (!Page.IsValid)
            {
                return;
            }

            // Form validation passed.
            // Database insertion can be added here.
            
        }
    }
}