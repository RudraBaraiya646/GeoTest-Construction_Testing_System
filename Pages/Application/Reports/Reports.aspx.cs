using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Application.Reports
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Reports";

        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            categoryFilter.SelectedIndex = 0;
            typeFilter.SelectedIndex = 0;
            startDate.Value = "2024-05-01";
            endDate.Value = "2024-05-31";
        }
    }
}