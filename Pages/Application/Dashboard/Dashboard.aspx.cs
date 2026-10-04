using System;

namespace GeoTest.Pages.Application.Dashboard
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Dashboard";
        }
    }
}