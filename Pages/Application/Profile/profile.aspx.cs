using System;
using System.Web.UI;

namespace GeoTest.Pages.Application.Profile
{
    public partial class profile : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Page.Validate("ProfileGroup");

            if (!Page.IsValid)
            {
                return;
            }

            // Password update logic can be added here.
        }
    }
}