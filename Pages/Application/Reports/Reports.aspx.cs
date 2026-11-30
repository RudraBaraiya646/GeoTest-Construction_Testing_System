using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI;

namespace GeoTest.Pages.Application.Reports
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Reports";

            if (!IsPostBack)
            {
                LoadReports();
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            DateTime parsedStart = DateTime.MinValue;
            DateTime parsedEnd = DateTime.MinValue;
            bool hasStart = !string.IsNullOrWhiteSpace(startDate.Value) &&
                            DateTime.TryParse(startDate.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedStart);
            bool hasEnd = !string.IsNullOrWhiteSpace(endDate.Value) &&
                          DateTime.TryParse(endDate.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedEnd);

            if (hasStart && hasEnd && parsedStart.Date > parsedEnd.Date)
            {
                lblReportsMessage.ForeColor = Color.Red;
                lblReportsMessage.Text = "Start date cannot be after end date.";
                return;
            }

            const string query = @"
                SELECT ReportsID, ReportName, ReportType, Category, StartDate, EndDate, GeneratedOn
                FROM dbo.Reports
                WHERE (@Category = '' OR Category = @Category)
                  AND (@ReportType = '' OR ReportType = @ReportType)
                  AND (@StartDate IS NULL OR StartDate >= @StartDate)
                  AND (@EndDate IS NULL OR EndDate <= @EndDate)
                ORDER BY GeneratedOn DESC, ReportsID DESC;";

            DataTable reports = new DataTable();
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = (categoryFilter.Value ?? string.Empty).Trim();
                    command.Parameters.Add("@ReportType", SqlDbType.VarChar, 50).Value = (typeFilter.Value ?? string.Empty).Trim();
                    command.Parameters.Add("@StartDate", SqlDbType.Date).Value = hasStart ? (object)parsedStart.Date : DBNull.Value;
                    command.Parameters.Add("@EndDate", SqlDbType.Date).Value = hasEnd ? (object)parsedEnd.Date : DBNull.Value;
                    adapter.Fill(reports);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("LoadReports error: {0}", ex.Message);
                lblReportsMessage.ForeColor = Color.Red;
                lblReportsMessage.Text = "Unable to load reports right now.";
            }

            rptReports.DataSource = reports;
            rptReports.DataBind();
        }

        protected void btnResetFilters_Click(object sender, EventArgs e)
        {
            categoryFilter.SelectedIndex = 0;
            typeFilter.SelectedIndex = 0;
            startDate.Value = string.Empty;
            endDate.Value = string.Empty;
            LoadReports();
        }
    }
}