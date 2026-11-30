
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Reports
{
    public partial class GenerateReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Reports";
            }

            if (!IsPostBack)
            {
                LoadReportForEdit();
            }
        }

        private void LoadReportForEdit()
        {
            int reportId;
            if (!int.TryParse(Request.QueryString["id"], out reportId) || reportId <= 0)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Reports", "ClientName") &&
                        Db.ColumnExists(connection, "Reports", "ProjectName") &&
                        Db.ColumnExists(connection, "Reports", "SiteAddress") &&
                        Db.ColumnExists(connection, "Reports", "WorkOrderReference") &&
                        Db.ColumnExists(connection, "Reports", "Engineer") &&
                        Db.ColumnExists(connection, "Reports", "SiteContactPerson") &&
                        Db.ColumnExists(connection, "Reports", "ContactNumber") &&
                        Db.ColumnExists(connection, "Reports", "Remarks");

                    string query = hasExtendedCols
                        ? "SELECT ReportName, StartDate, EndDate, ClientName, ProjectName, SiteAddress, WorkOrderReference, Engineer, SiteContactPerson, ContactNumber, Remarks FROM dbo.Reports WHERE ReportsID = @ReportsID;"
                        : "SELECT ReportName, StartDate, EndDate FROM dbo.Reports WHERE ReportsID = @ReportsID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read()) return;

                            txtSampleDate.Text = Convert.ToDateTime(reader["StartDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                            txtTestDate.Text = Convert.ToDateTime(reader["EndDate"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                            if (hasExtendedCols)
                            {
                                txtClientName.Text = reader["ClientName"] == DBNull.Value ? string.Empty : Convert.ToString(reader["ClientName"]);
                                txtProjectName.Text = reader["ProjectName"] == DBNull.Value ? Convert.ToString(reader["ReportName"]) : Convert.ToString(reader["ProjectName"]);
                                txtSiteAddress.Text = reader["SiteAddress"] == DBNull.Value ? string.Empty : Convert.ToString(reader["SiteAddress"]);
                                txtWorkOrder.Text = reader["WorkOrderReference"] == DBNull.Value ? string.Empty : Convert.ToString(reader["WorkOrderReference"]);
                                txtEngineer.Text = reader["Engineer"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Engineer"]);
                                txtSiteContact.Text = reader["SiteContactPerson"] == DBNull.Value ? string.Empty : Convert.ToString(reader["SiteContactPerson"]);
                                txtContactNumber.Text = reader["ContactNumber"] == DBNull.Value ? string.Empty : Convert.ToString(reader["ContactNumber"]);
                                txtRemarks.Text = reader["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Remarks"]);
                            }
                            else
                            {
                                txtProjectName.Text = Convert.ToString(reader["ReportName"]);
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowFormError("Unable to load existing report details.");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reports.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSaveNext_Click(object sender, EventArgs e)
        {
            Page.Validate("ReportDetails");

            string clientName = (txtClientName.Text ?? string.Empty).Trim();
            string projectName = (txtProjectName.Text ?? string.Empty).Trim();
            string siteAddress = (txtSiteAddress.Text ?? string.Empty).Trim();
            string workOrder = (txtWorkOrder.Text ?? string.Empty).Trim();
            string engineer = (txtEngineer.Text ?? string.Empty).Trim();
            string siteContact = (txtSiteContact.Text ?? string.Empty).Trim();
            string contactNumber = (txtContactNumber.Text ?? string.Empty).Trim();
            string remarks = (txtRemarks.Text ?? string.Empty).Trim();

            if (!Page.IsValid ||
                string.IsNullOrWhiteSpace(clientName) ||
                string.IsNullOrWhiteSpace(projectName) ||
                string.IsNullOrWhiteSpace(siteAddress) ||
                string.IsNullOrWhiteSpace(workOrder) ||
                string.IsNullOrWhiteSpace(engineer) ||
                string.IsNullOrWhiteSpace(siteContact) ||
                !AuthHelper.IsValidPhone(contactNumber, 15))
            {
                ShowFormError("Please complete all required site and project fields with valid values.");
                return;
            }

            DateTime sampleDate;
            DateTime testDate;
            if (!DateTime.TryParse((txtSampleDate.Text ?? string.Empty).Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out sampleDate) ||
                !DateTime.TryParse((txtTestDate.Text ?? string.Empty).Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out testDate))
            {
                ShowFormError("Please enter valid sample received and test dates.");
                return;
            }

            if (sampleDate.Date > testDate.Date)
            {
                ShowFormError("Sample received date cannot be after the test date.");
                return;
            }

            AuthenticatedUser user = AuthHelper.CurrentUser;
            if (user == null)
            {
                AuthHelper.RequireAuthenticated(Response);
                return;
            }

            string reportName = projectName.Length > 50 ? projectName.Substring(0, 50) : projectName;
            int existingReportId;
            bool isEdit = int.TryParse(Request.QueryString["id"], out existingReportId) && existingReportId > 0;

            try
            {
                int reportId = existingReportId;
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Reports", "ClientName") &&
                        Db.ColumnExists(connection, "Reports", "ProjectName") &&
                        Db.ColumnExists(connection, "Reports", "SiteAddress") &&
                        Db.ColumnExists(connection, "Reports", "WorkOrderReference") &&
                        Db.ColumnExists(connection, "Reports", "SampleReceivedDate") &&
                        Db.ColumnExists(connection, "Reports", "TestDate") &&
                        Db.ColumnExists(connection, "Reports", "Engineer") &&
                        Db.ColumnExists(connection, "Reports", "SiteContactPerson") &&
                        Db.ColumnExists(connection, "Reports", "ContactNumber") &&
                        Db.ColumnExists(connection, "Reports", "Remarks");

                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        if (!isEdit)
                        {
                            using (SqlCommand nextIdCommand = new SqlCommand("SELECT ISNULL(MAX(ReportsID), 0) + 1 FROM dbo.Reports;", connection, transaction))
                            {
                                reportId = Convert.ToInt32(nextIdCommand.ExecuteScalar());
                            }
                        }

                        string query;
                        if (hasExtendedCols)
                        {
                            query = isEdit
                                ? @"UPDATE dbo.Reports SET ReportName=@ReportName, StartDate=@StartDate, EndDate=@EndDate,
                                    ClientName=@ClientName, ProjectName=@ProjectName, SiteAddress=@SiteAddress, WorkOrderReference=@WorkOrderReference,
                                    SampleReceivedDate=@SampleReceivedDate, TestDate=@TestDate, Engineer=@Engineer, SiteContactPerson=@SiteContactPerson,
                                    ContactNumber=@ContactNumber, Remarks=@Remarks WHERE ReportsID=@ReportsID;"
                                : @"INSERT INTO dbo.Reports
                                    (ReportsID, UserID, ReportName, ReportType, Category, StartDate, EndDate, GeneratedOn,
                                     ClientName, ProjectName, SiteAddress, WorkOrderReference, SampleReceivedDate, TestDate, Engineer, SiteContactPerson, ContactNumber, Remarks)
                                    VALUES
                                    (@ReportsID, @UserID, @ReportName, @ReportType, @Category, @StartDate, @EndDate, @GeneratedOn,
                                     @ClientName, @ProjectName, @SiteAddress, @WorkOrderReference, @SampleReceivedDate, @TestDate, @Engineer, @SiteContactPerson, @ContactNumber, @Remarks);";
                        }
                        else
                        {
                            query = isEdit
                                ? "UPDATE dbo.Reports SET ReportName=@ReportName, StartDate=@StartDate, EndDate=@EndDate WHERE ReportsID=@ReportsID;"
                                : "INSERT INTO dbo.Reports (ReportsID, UserID, ReportName, ReportType, Category, StartDate, EndDate, GeneratedOn) VALUES (@ReportsID, @UserID, @ReportName, @ReportType, @Category, @StartDate, @EndDate, @GeneratedOn);";
                        }

                        using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                        {
                            cmd.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                            if (!isEdit)
                            {
                                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = user.UserId;
                                cmd.Parameters.Add("@ReportType", SqlDbType.VarChar, 50).Value = "Pending Test";
                                cmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = "Testing";
                                cmd.Parameters.Add("@GeneratedOn", SqlDbType.DateTime).Value = DateTime.Now;
                            }
                            cmd.Parameters.Add("@ReportName", SqlDbType.VarChar, 50).Value = reportName;
                            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = sampleDate.Date;
                            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = testDate.Date;

                            if (hasExtendedCols)
                            {
                                cmd.Parameters.Add("@ClientName", SqlDbType.VarChar, 150).Value = clientName;
                                cmd.Parameters.Add("@ProjectName", SqlDbType.VarChar, 150).Value = projectName;
                                cmd.Parameters.Add("@SiteAddress", SqlDbType.VarChar, 500).Value = siteAddress;
                                cmd.Parameters.Add("@WorkOrderReference", SqlDbType.VarChar, 100).Value = workOrder;
                                cmd.Parameters.Add("@SampleReceivedDate", SqlDbType.Date).Value = sampleDate.Date;
                                cmd.Parameters.Add("@TestDate", SqlDbType.Date).Value = testDate.Date;
                                cmd.Parameters.Add("@Engineer", SqlDbType.VarChar, 100).Value = engineer;
                                cmd.Parameters.Add("@SiteContactPerson", SqlDbType.VarChar, 100).Value = siteContact;
                                cmd.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = contactNumber;
                                cmd.Parameters.Add("@Remarks", SqlDbType.VarChar, -1).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                            }

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                Response.Redirect("TestDetails.aspx?id=" + reportId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                ShowFormError("Unable to save the report right now.");
            }
        }

        private void ShowFormError(string message)
        {
            lblFormMessage.ForeColor = Color.Red;
            lblFormMessage.Text = Server.HtmlEncode(message);
        }
    }
}
