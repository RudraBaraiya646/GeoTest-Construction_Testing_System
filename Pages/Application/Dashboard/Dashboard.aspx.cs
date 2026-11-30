using System;
using System.Data;
using System.Data.SqlClient;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Dashboard
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Dashboard";

            lnkQuickAddEmployee.Visible = AuthHelper.CanManageEmployees;

            if (!IsPostBack)
            {
                AuthenticatedUser user = AuthHelper.CurrentUser;
                lblWelcomeName.Text = Server.HtmlEncode(user == null || string.IsNullOrWhiteSpace(user.FullName) ? "" : user.FullName);
                LoadDashboardData();
            }
        }

        private void LoadDashboardData()
        {
            const string countQuery = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Machines) AS TotalMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE CurrentStatus = 'Active') AS ActiveMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE CurrentStatus = 'Inactive') AS InactiveMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE CurrentStatus = 'Maintenance') AS MaintenanceMachines,
                    (SELECT COUNT(*) FROM dbo.Employees) AS TotalEmployees,
                    (SELECT COUNT(*) FROM dbo.Employees WHERE Status = 'On Leave') AS OnLeaveEmployees;";
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(countQuery, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotalMachines.Text = Convert.ToString(reader["TotalMachines"]);
                            lblActiveMachines.Text = Convert.ToString(reader["ActiveMachines"]);
                            lblInactiveMachines.Text = Convert.ToString(reader["InactiveMachines"]);
                            lblMaintenanceMachines.Text = Convert.ToString(reader["MaintenanceMachines"]);
                            lblTotalEmployees.Text = Convert.ToString(reader["TotalEmployees"]);
                            lblOnLeaveEmployees.Text = Convert.ToString(reader["OnLeaveEmployees"]);
                        }
                    }
                }

                DataTable recentReports = new DataTable();
                const string reportsQuery = @"
                    SELECT TOP 5 ReportName, Category, GeneratedOn
                    FROM dbo.Reports
                    ORDER BY GeneratedOn DESC, ReportsID DESC;";
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(reportsQuery, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(recentReports);
                }
                rptRecentReports.DataSource = recentReports;
                rptRecentReports.DataBind();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Dashboard load error: {0}", ex.Message);
                lblTotalMachines.Text = "0";
                lblActiveMachines.Text = "0";
                lblInactiveMachines.Text = "0";
                lblMaintenanceMachines.Text = "0";
                lblTotalEmployees.Text = "0";
                lblOnLeaveEmployees.Text = "0";
            }
        }
    }
}