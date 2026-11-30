
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI.WebControls;

namespace GeoTest.Pages.Application.Reports
{
    public partial class TestDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Reports";
            }

            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            int reportId;
            if (!int.TryParse(Request.QueryString["id"], out reportId) || reportId <= 0)
            {
                Response.Redirect("GenerateReport.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                LoadExistingTestDetails(reportId);
            }
        }

        private void LoadExistingTestDetails(int reportId)
        {
            lblFormMessage.Text = "";
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Reports", "MachineType") &&
                        Db.ColumnExists(connection, "Reports", "TestType") &&
                        Db.ColumnExists(connection, "Reports", "SampleDescription") &&
                        Db.ColumnExists(connection, "Reports", "Quantity") &&
                        Db.ColumnExists(connection, "Reports", "TestMethod");

                    string query = hasExtendedCols
                        ? "SELECT ReportType, Category, MachineType, TestType, SampleDescription, Quantity, TestMethod FROM dbo.Reports WHERE ReportsID = @ReportsID;"
                        : "SELECT ReportType, Category FROM dbo.Reports WHERE ReportsID = @ReportsID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Response.Redirect("GenerateReport.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                                return;
                            }

                            if (hasExtendedCols)
                            {
                                txtMachineType.Text = reader["MachineType"] == DBNull.Value ? string.Empty : Convert.ToString(reader["MachineType"]);
                                txtSampleDescription.Text = reader["SampleDescription"] == DBNull.Value ? string.Empty : Convert.ToString(reader["SampleDescription"]);
                                txtQuantity.Text = reader["Quantity"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Quantity"], CultureInfo.InvariantCulture);
                                txtTestMethod.Text = reader["TestMethod"] == DBNull.Value ? string.Empty : Convert.ToString(reader["TestMethod"]);

                                ListItem testItem = ddlTestType.Items.FindByValue(Convert.ToString(reader["TestType"]));
                                if (testItem != null)
                                {
                                    ddlTestType.ClearSelection();
                                    testItem.Selected = true;
                                }
                            }
                            else
                            {
                                string reportType = Convert.ToString(reader["ReportType"]);
                                ListItem testItem = ddlTestType.Items.FindByValue(reportType);
                                if (testItem != null)
                                {
                                    ddlTestType.ClearSelection();
                                    testItem.Selected = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                lblFormMessage.ForeColor = Color.Red;
                lblFormMessage.Text = "Unable to load test details.";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("GenerateReport.aspx?id=" + Server.UrlEncode(Request.QueryString["id"] ?? string.Empty), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSaveNext_Click(object sender, EventArgs e)
        {
            int reportId;
            if (!int.TryParse(Request.QueryString["id"], out reportId) || reportId <= 0)
            {
                Response.Redirect("GenerateReport.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Page.Validate("TestDetails");

            string machineType = (txtMachineType.Text ?? string.Empty).Trim();
            string testType = ddlTestType.SelectedValue ?? string.Empty;
            string sampleDescription = (txtSampleDescription.Text ?? string.Empty).Trim();
            string testMethod = (txtTestMethod.Text ?? string.Empty).Trim();
            decimal quantity;

            if (!Page.IsValid ||
                string.IsNullOrWhiteSpace(machineType) ||
                string.IsNullOrWhiteSpace(testType) ||
                string.IsNullOrWhiteSpace(sampleDescription) ||
                string.IsNullOrWhiteSpace(testMethod) ||
                !decimal.TryParse((txtQuantity.Text ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out quantity) ||
                quantity <= 0)
            {
                lblFormMessage.ForeColor = Color.Red;
                lblFormMessage.Text = "Please fill in all test details with a positive quantity.";
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Reports", "MachineType") &&
                        Db.ColumnExists(connection, "Reports", "TestType") &&
                        Db.ColumnExists(connection, "Reports", "SampleDescription") &&
                        Db.ColumnExists(connection, "Reports", "Quantity") &&
                        Db.ColumnExists(connection, "Reports", "TestMethod");

                    string updateQuery = hasExtendedCols
                        ? @"UPDATE dbo.Reports
                            SET ReportType = @ReportType,
                                Category = @Category,
                                MachineType = @MachineType,
                                TestType = @TestType,
                                SampleDescription = @SampleDescription,
                                Quantity = @Quantity,
                                TestMethod = @TestMethod
                            WHERE ReportsID = @ReportsID;"
                        : @"UPDATE dbo.Reports
                            SET ReportType = @ReportType,
                                Category = @Category
                            WHERE ReportsID = @ReportsID;";

                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.Add("@ReportType", SqlDbType.VarChar, 50).Value = testType.Length > 50 ? testType.Substring(0, 50) : testType;
                        command.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = "Testing";
                        command.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;

                        if (hasExtendedCols)
                        {
                            command.Parameters.Add("@MachineType", SqlDbType.VarChar, 100).Value = machineType;
                            command.Parameters.Add("@TestType", SqlDbType.VarChar, 100).Value = testType;
                            command.Parameters.Add("@SampleDescription", SqlDbType.VarChar, 250).Value = sampleDescription;
                            SqlParameter qtyParam = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
                            qtyParam.Precision = 18;
                            qtyParam.Scale = 3;
                            qtyParam.Value = quantity;
                            command.Parameters.Add("@TestMethod", SqlDbType.VarChar, 150).Value = testMethod;
                        }

                        if (command.ExecuteNonQuery() != 1)
                        {
                            lblFormMessage.ForeColor = Color.Red;
                            lblFormMessage.Text = "Report record not found.";
                            return;
                        }
                    }
                }

                Response.Redirect("DownloadReport.aspx?id=" + reportId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblFormMessage.ForeColor = Color.Red;
                lblFormMessage.Text = "Unable to save test details right now.";
            }
        }
    }
}
