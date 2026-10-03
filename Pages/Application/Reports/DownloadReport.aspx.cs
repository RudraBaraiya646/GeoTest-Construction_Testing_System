
using System;

namespace GeoTest.Pages.Application.Reports
{
    public partial class DownloadReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            // Redirect to a fresh GET request after the button click.
            Response.Redirect("DownloadReport.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnBackToReports_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reports.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("TestDetails.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
