using System;
using System.Drawing;
using System.Text.RegularExpressions;
using GeoTest.Helpers;

namespace GeoTest.Pages.Guest
{
    public partial class ContactUs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Page.Validate("ContactGroup");

            string fullName = (txtFullName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string subject = ddlSubject.SelectedValue ?? string.Empty;
            string message = (txtMessage.Text ?? string.Empty).Trim();

            if (!Page.IsValid ||
                !Regex.IsMatch(fullName, @"^[A-Za-z ]+$") ||
                !AuthHelper.IsValidEmail(email, 100) ||
                string.IsNullOrWhiteSpace(subject) ||
                message.Length < 10)
            {
                lblContactMessage.ForeColor = Color.Red;
                lblContactMessage.Text = "Please fill in all fields with valid details (message at least 10 characters).";
                return;
            }

            System.Diagnostics.Trace.TraceInformation("Contact inquiry received from {0} ({1}), subject: {2}", fullName, email, subject);

            txtFullName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            ddlSubject.SelectedIndex = 0;
            txtMessage.Text = string.Empty;

            lblContactMessage.ForeColor = Color.Green;
            lblContactMessage.Text = "Thank you! Your inquiry has been received.";
        }
    }
}