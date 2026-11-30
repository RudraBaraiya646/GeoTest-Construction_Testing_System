using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Reports
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Reports";

            pnlReportsMessage.Visible = false;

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
                ShowMessage("Start date cannot be after end date.", false);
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
                ShowMessage("Unable to load reports right now.", false);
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

        protected void rptReports_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            LinkButton deleteButton = e.Item.FindControl("btnDeleteReport") as LinkButton;
            if (deleteButton != null)
            {
                deleteButton.Visible = AuthHelper.CanDeleteReports;
            }
        }

        protected void rptReports_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteReport")
            {
                return;
            }

            if (!AuthHelper.CanDeleteReports)
            {
                ShowMessage("Access denied: only administrators can permanently delete reports.", false);
                return;
            }

            int reportId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out reportId) || reportId <= 0)
            {
                ShowMessage("Invalid report ID.", false);
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 1 ReportName FROM dbo.Reports WHERE ReportsID = @ReportsID;",
                    connection))
                {
                    command.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                    connection.Open();
                    object nameObj = command.ExecuteScalar();
                    if (nameObj == null || nameObj == DBNull.Value)
                    {
                        ShowMessage("Report record not found.", false);
                        LoadReports();
                        return;
                    }

                    hfDeleteReportId.Value = reportId.ToString(CultureInfo.InvariantCulture);
                    lblDeleteReportConfirmMessage.Text = "Are you sure you want to permanently delete report <strong>" +
                        Server.HtmlEncode(Convert.ToString(nameObj)) + "</strong>?";
                    pnlDeleteReportConfirm.Visible = true;
                }
            }
            catch (SqlException)
            {
                ShowMessage("Unable to load report details for confirmation right now.", false);
            }
        }

        protected void btnCancelDeleteReport_Click(object sender, EventArgs e)
        {
            hfDeleteReportId.Value = string.Empty;
            lblDeleteReportConfirmMessage.Text = string.Empty;
            pnlDeleteReportConfirm.Visible = false;
        }

        protected void btnConfirmDeleteReport_Click(object sender, EventArgs e)
        {
            string rawId = (hfDeleteReportId.Value ?? string.Empty).Trim();
            hfDeleteReportId.Value = string.Empty;
            lblDeleteReportConfirmMessage.Text = string.Empty;
            pnlDeleteReportConfirm.Visible = false;

            if (!AuthHelper.CanDeleteReports)
            {
                ShowMessage("Access denied: only administrators can permanently delete reports.", false);
                return;
            }

            int reportId;
            if (!int.TryParse(rawId, out reportId) || reportId <= 0)
            {
                ShowMessage("Invalid report ID.", false);
                return;
            }

            try
            {
                PermanentDeleteResult result = ModuleDeleteHelper.DeleteReportPermanent(reportId);
                ShowMessage(result.Message, result.Status == PermanentDeleteStatus.Deleted);
                LoadReports();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Delete report error: {0}", ex.Message);
                ShowMessage("Unable to delete report right now.", false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            pnlReportsMessage.CssClass = isSuccess
                ? "reports-message-banner reports-message-success"
                : "reports-message-banner reports-message-error";
            pnlReportsMessage.Visible = true;
            lblReportsMessage.ForeColor = isSuccess ? Color.FromArgb(6, 95, 70) : Color.FromArgb(153, 27, 27);
            lblReportsMessage.Text = Server.HtmlEncode(message);
        }
    }
}