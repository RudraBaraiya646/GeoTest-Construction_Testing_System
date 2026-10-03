
using System;

namespace GeoTest.Pages.Application.Reports
{
    public partial class TestDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                txtMachineType.Text = "";
                ddlTestType.SelectedIndex = 0;
                txtSampleDescription.Text = "";
                txtQuantity.Text = "";
                txtTestMethod.Text = "";
                lblFormMessage.Text = "";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("GenerateReport.aspx");
        }

        protected void btnSaveNext_Click(object sender, EventArgs e)
        {
            Page.Validate();

            if (Page.IsValid)
            {
                Response.Redirect("DownloadReport.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }


    }
}
