using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Application.Employees
{
    public partial class AddEmployee : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }


        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            Page.Validate("AddEmployee");

            if (Page.IsValid)
            {
                lblFormMessage.Text = "Employee added successfully!";
                lblFormMessage.CssClass = "employee-form-message employee-success-message";

                // Database saving will be added later.
            }
        }


        protected void valDateOfJoiningFuture_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value))
            {
                args.IsValid = true;
                return;
            }

            DateTime dateOfJoining;

            if (DateTime.TryParseExact(
                args.Value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfJoining))
            {
                args.IsValid = dateOfJoining.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = true;
            }
        }


        protected void valDateOfBirth_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value))
            {
                args.IsValid = true;
                return;
            }

            DateTime dateOfBirth;

            if (DateTime.TryParseExact(
                args.Value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth))
            {
                args.IsValid = dateOfBirth.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = true;
            }
        }
    }
}