
using System;

namespace GeoTest.Pages.Application.Reports
{
    public partial class GenerateReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reports.aspx");
        }


        protected void btnSaveNext_Click(object sender, EventArgs e)
        {
            Page.Validate("ReportDetails");

            if (Page.IsValid)
            {
                Response.Redirect("TestDetails.aspx");
            }
        }

    }
}
