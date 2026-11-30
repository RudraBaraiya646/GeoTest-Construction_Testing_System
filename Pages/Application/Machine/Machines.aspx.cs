using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Machine
{
    public partial class Machines : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Machines";

            if (!IsPostBack)
            {
                LoadCategoryFilter();
                LoadMachineCounts();
                LoadMachines();
            }
        }

        private void LoadCategoryFilter()
        {
            try
            {
                DataTable categories = new DataTable();
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Machine_Categories ORDER BY CategoryName;", connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(categories);
                }

                ddlTypeFilter.DataSource = categories;
                ddlTypeFilter.DataTextField = "CategoryName";
                ddlTypeFilter.DataValueField = "CategoryID";
                ddlTypeFilter.DataBind();
                ddlTypeFilter.Items.Insert(0, new ListItem("All Types", ""));
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Machines category filter error: {0}", ex.Message);
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            LoadMachineCounts();
            LoadMachines();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearchMachine.Text = string.Empty;
            ddlTypeFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            ddlCalibrationFilter.SelectedIndex = 0;
            LoadMachineCounts();
            LoadMachines();
        }

        protected string GetStatusCssClass(object statusValue)
        {
            string status = Convert.ToString(statusValue);
            if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return "status-badge status-inactive";
            }
            if (string.Equals(status, "Maintenance", StringComparison.OrdinalIgnoreCase))
            {
                return "status-badge status-maintenance";
            }
            return "status-badge status-active";
        }

        private void LoadMachineCounts()
        {
            const string query = @"
                SELECT
                    COUNT(*) AS TotalMachines,
                    SUM(CASE WHEN CurrentStatus = 'Active' THEN 1 ELSE 0 END) AS ActiveMachines,
                    SUM(CASE WHEN CurrentStatus = 'Inactive' THEN 1 ELSE 0 END) AS InactiveMachines,
                    SUM(CASE WHEN CurrentStatus = 'Maintenance' THEN 1 ELSE 0 END) AS MaintenanceMachines
                FROM dbo.Machines;";
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotalMachines.Text = Convert.ToString(reader["TotalMachines"]);
                            lblActiveMachines.Text = Convert.ToString(reader["ActiveMachines"] == DBNull.Value ? 0 : reader["ActiveMachines"]);
                            lblInactiveMachines.Text = Convert.ToString(reader["InactiveMachines"] == DBNull.Value ? 0 : reader["InactiveMachines"]);
                            lblMaintenanceMachines.Text = Convert.ToString(reader["MaintenanceMachines"] == DBNull.Value ? 0 : reader["MaintenanceMachines"]);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Machine counts error: {0}", ex.Message);
                lblTotalMachines.Text = "0";
                lblActiveMachines.Text = "0";
                lblInactiveMachines.Text = "0";
                lblMaintenanceMachines.Text = "0";
            }
        }

        private void LoadMachines()
        {
            const string query = @"
                SELECT M.MachineID, M.MachineCode, M.MachineName, M.CurrentStatus,
                       C.CategoryName, Cal.CalibrationDate, Cal.NextDueDate
                FROM dbo.Machines M
                INNER JOIN dbo.Machine_Categories C ON C.CategoryID = M.CategoryID
                OUTER APPLY (SELECT TOP 1 CalibrationDate, NextDueDate FROM dbo.Calibration WHERE MachineID = M.MachineID ORDER BY CalibrationDate DESC) Cal
                WHERE (@Search = '' OR M.MachineName LIKE '%' + @Search + '%' OR M.MachineCode LIKE '%' + @Search + '%' OR C.CategoryName LIKE '%' + @Search + '%')
                  AND (@CategoryID IS NULL OR M.CategoryID = @CategoryID)
                  AND (@Status = '' OR M.CurrentStatus = @Status)
                  AND (@Calibration = ''
                       OR (@Calibration = 'overdue' AND Cal.NextDueDate IS NOT NULL AND Cal.NextDueDate < @Today)
                       OR (@Calibration = 'due' AND Cal.NextDueDate IS NOT NULL AND Cal.NextDueDate >= @Today AND Cal.NextDueDate <= @DueSoon)
                       OR (@Calibration = 'up-to-date' AND Cal.NextDueDate IS NOT NULL AND Cal.NextDueDate > @DueSoon))
                ORDER BY M.MachineName;";

            DataTable table = new DataTable();
            try
            {
                string safeSearch = AuthHelper.EscapeLikePattern((txtSearchMachine.Text ?? string.Empty).Trim());
                int categoryId;
                bool hasCategory = int.TryParse(ddlTypeFilter.SelectedValue, out categoryId);
                string status = ddlStatusFilter.SelectedValue ?? string.Empty;
                if (status != "" && status != "Active" && status != "Inactive" && status != "Maintenance")
                {
                    status = string.Empty;
                }
                string cal = ddlCalibrationFilter.SelectedValue ?? string.Empty;
                if (cal != "" && cal != "due" && cal != "overdue" && cal != "up-to-date")
                {
                    cal = string.Empty;
                }

                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Search", SqlDbType.VarChar, 50).Value = safeSearch;
                    command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = hasCategory ? (object)categoryId : DBNull.Value;
                    command.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = status;
                    command.Parameters.Add("@Calibration", SqlDbType.VarChar, 20).Value = cal;
                    command.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;
                    command.Parameters.Add("@DueSoon", SqlDbType.Date).Value = DateTime.Today.AddDays(30);
                    adapter.Fill(table);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Load machines error: {0}", ex.Message);
            }

            rptMachines.DataSource = table;
            rptMachines.DataBind();
        }
    }
}