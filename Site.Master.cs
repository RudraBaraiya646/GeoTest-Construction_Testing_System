using System;
using GeoTest.Helpers;

namespace GeoTest
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        public string ActiveNavigation { get; set; }

        protected override void OnInit(EventArgs e)
        {
            AuthHelper.RequireAuthenticated(Response);
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireAuthenticated(Response);

            if (!IsPostBack && AuthHelper.CurrentUser != null)
            {
                AuthenticatedUser user = AuthHelper.CurrentUser;
                lblProfileName.Text = Server.HtmlEncode(user.FullName);
                lblProfileEmail.Text = Server.HtmlEncode(user.Email);
                lblProfileInitial.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(user.FullName) ? "?" : user.FullName.Substring(0, 1).ToUpperInvariant());
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthHelper.SignOut(Session, Response);
        }

        protected override void OnPreRender(EventArgs e)
        {
            SetActiveNavigation();
            base.OnPreRender(e);
        }

        private void SetActiveNavigation()
        {
            // Reset all navigation items
            navDashboard.CssClass = "nav-item";
            navMachines.CssClass = "nav-item";
            navEmployees.CssClass = "nav-item";
            navReports.CssClass = "nav-item";
            navInventory.CssClass = "nav-item";
            navProfile.CssClass = "nav-item";

            // Set active navigation
            switch (ActiveNavigation)
            {
                case "Dashboard":
                    navDashboard.CssClass = "nav-item active";
                    break;

                case "Machines":
                    navMachines.CssClass = "nav-item active";
                    break;

                case "Employees":
                    navEmployees.CssClass = "nav-item active";
                    break;

                case "Reports":
                    navReports.CssClass = "nav-item active";
                    break;

                case "Inventory":
                    navInventory.CssClass = "nav-item active";
                    break;

                case "Profile":
                    navProfile.CssClass = "nav-item active";
                    break;
            }
        }
    }
}