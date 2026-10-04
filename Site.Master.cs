using System;

namespace GeoTest
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        public string ActiveNavigation { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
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