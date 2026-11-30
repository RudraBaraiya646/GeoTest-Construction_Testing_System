
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Machine
{
    public partial class AddMachine : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Machines";
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadMachineForEdit();
            }
        }

        private void LoadMachineForEdit()
        {
            int machineId;
            if (!int.TryParse(Request.QueryString["id"], out machineId) || machineId <= 0)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Machines", "Manufacturer") &&
                        Db.ColumnExists(connection, "Machines", "Model") &&
                        Db.ColumnExists(connection, "Machines", "Location") &&
                        Db.ColumnExists(connection, "Machines", "OperatingCondition") &&
                        Db.ColumnExists(connection, "Machines", "Remarks") &&
                        Db.ColumnExists(connection, "Machines", "CalibrationDueDate");

                    string query = hasExtendedCols
                        ? "SELECT MachineCode, MachineName, CategoryID, SerialNumber, PurchaseDate, PurchasePrice, CurrentStatus, Manufacturer, Model, Location, OperatingCondition, Remarks, CalibrationDueDate FROM dbo.Machines WHERE MachineID = @MachineID;"
                        : "SELECT MachineCode, MachineName, CategoryID, SerialNumber, PurchaseDate, PurchasePrice, CurrentStatus FROM dbo.Machines WHERE MachineID = @MachineID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@MachineID", SqlDbType.Int).Value = machineId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowMessage("Machine record not found.");
                                return;
                            }

                            txtMachineCode.Text = Convert.ToString(reader["MachineCode"]);
                            txtMachineName.Text = Convert.ToString(reader["MachineName"]);

                            ListItem categoryItem = ddlMachineCategory.Items.FindByValue(Convert.ToString(reader["CategoryID"]));
                            if (categoryItem != null)
                            {
                                ddlMachineCategory.ClearSelection();
                                categoryItem.Selected = true;
                            }

                            txtSerialNumber.Text = Convert.ToString(reader["SerialNumber"]);
                            txtPurchaseDate.Text = Convert.ToDateTime(reader["PurchaseDate"]).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                            txtPurchasePrice.Text = Convert.ToString(reader["PurchasePrice"], CultureInfo.InvariantCulture);

                            ListItem statusItem = ddlCurrentStatus.Items.FindByValue(Convert.ToString(reader["CurrentStatus"]));
                            if (statusItem != null)
                            {
                                ddlCurrentStatus.ClearSelection();
                                statusItem.Selected = true;
                            }

                            if (hasExtendedCols)
                            {
                                txtManufacturer.Text = reader["Manufacturer"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Manufacturer"]);
                                txtModel.Text = reader["Model"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Model"]);
                                txtMachineLocation.Text = reader["Location"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Location"]);
                                txtRemarks.Text = reader["Remarks"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Remarks"]);

                                if (reader["CalibrationDueDate"] != DBNull.Value)
                                {
                                    txtCalibrationDueDate.Text = Convert.ToDateTime(reader["CalibrationDueDate"]).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                                }

                                ListItem condItem = ddlOperatingCondition.Items.FindByValue(Convert.ToString(reader["OperatingCondition"]));
                                if (condItem != null)
                                {
                                    ddlOperatingCondition.ClearSelection();
                                    condItem.Selected = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage("Unable to load machine details.");
            }
        }

        private void LoadCategories()
        {
            DataTable categories = new DataTable();
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    if (!HasExpectedCategoryColumns(connection))
                    {
                        ShowCategoryError("The Machine_Categories table does not contain the required CategoryID, CategoryName, and Description columns.");
                        return;
                    }

                    SeedDefaultCategories(connection);

                    using (SqlCommand command = new SqlCommand("SELECT CategoryID, CategoryName FROM dbo.Machine_Categories ORDER BY CategoryName;", connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(categories);
                    }
                }
            }
            catch (SqlException)
            {
                ShowCategoryError("Machine categories could not be loaded from the database.");
                return;
            }

            ddlMachineCategory.Items.Clear();
            ddlMachineCategory.Items.Add(new ListItem("Select category", ""));

            if (categories.Rows.Count == 0)
            {
                ddlMachineCategory.Items[0].Text = "No categories available";
                ShowMessage("No machine categories are available. Add a category before adding a machine.");
                return;
            }

            ddlMachineCategory.DataSource = categories;
            ddlMachineCategory.DataTextField = "CategoryName";
            ddlMachineCategory.DataValueField = "CategoryID";
            ddlMachineCategory.DataBind();
            ddlMachineCategory.Items.Insert(0, new ListItem("Select category", ""));
        }

        private static bool HasExpectedCategoryColumns(SqlConnection connection)
        {
            const string query = @"
                SELECT COLUMN_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = 'dbo'
                  AND TABLE_NAME = 'Machine_Categories'
                  AND COLUMN_NAME IN ('CategoryID', 'CategoryName', 'Description');";
            HashSet<string> columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    columns.Add(Convert.ToString(reader["COLUMN_NAME"]));
                }
            }

            return columns.Contains("CategoryID") &&
                   columns.Contains("CategoryName") &&
                   columns.Contains("Description");
        }

        private static void SeedDefaultCategories(SqlConnection connection)
        {
            string[] defaultCategories =
            {
                "Testing Equipment",
                "Concrete Testing",
                "Soil Testing",
                "Bitumen Testing",
                "Steel Testing",
                "General Laboratory Equipment"
            };

            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    foreach (string categoryName in defaultCategories)
                    {
                        const string query = @"
                            IF NOT EXISTS (SELECT 1 FROM dbo.Machine_Categories WHERE CategoryName = @CategoryName)
                            BEGIN
                                INSERT INTO dbo.Machine_Categories (CategoryID, CategoryName, Description)
                                VALUES ((SELECT ISNULL(MAX(CategoryID), 0) + 1 FROM dbo.Machine_Categories), @CategoryName, @Description);
                            END;";
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@CategoryName", SqlDbType.VarChar, 100).Value = categoryName;
                            command.Parameters.Add("@Description", SqlDbType.VarChar, 255).Value = categoryName;
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void ShowCategoryError(string message)
        {
            ddlMachineCategory.Items.Clear();
            ddlMachineCategory.Items.Add(new ListItem("Categories unavailable", ""));
            ShowMessage(message);
        }

        protected void btnSaveMachine_Click(object sender, EventArgs e)
        {
            Page.Validate("MachineValidation");

            if (!Page.IsValid)
            {
                return;
            }

            string machineName = (txtMachineName.Text ?? string.Empty).Trim();
            string machineCode = (txtMachineCode.Text ?? string.Empty).Trim();
            string serialNumber = (txtSerialNumber.Text ?? string.Empty).Trim();
            string manufacturer = (txtManufacturer.Text ?? string.Empty).Trim();
            string model = (txtModel.Text ?? string.Empty).Trim();
            string location = (txtMachineLocation.Text ?? string.Empty).Trim();
            string status = ddlCurrentStatus.SelectedValue ?? string.Empty;
            string condition = ddlOperatingCondition.SelectedValue ?? string.Empty;
            string remarks = (txtRemarks.Text ?? string.Empty).Trim();

            if (machineName.Length == 0 || machineName.Length > 50 ||
                machineCode.Length == 0 || machineCode.Length > 50 ||
                serialNumber.Length == 0 || serialNumber.Length > 50)
            {
                ShowMessage("Machine name, code, and serial number are required (max 50 characters each).");
                return;
            }

            if (status != "Active" && status != "Inactive" && status != "Maintenance")
            {
                ShowMessage("Please select a valid machine status.");
                return;
            }

            int categoryId;
            decimal purchasePrice;
            DateTime purchaseDate;
            DateTime calibrationDueDate;
            if (!int.TryParse(ddlMachineCategory.SelectedValue, out categoryId) ||
                !decimal.TryParse((txtPurchasePrice.Text ?? string.Empty).Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out purchasePrice) ||
                purchasePrice < 0 ||
                !DateTime.TryParseExact((txtPurchaseDate.Text ?? string.Empty).Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out purchaseDate) ||
                !DateTime.TryParseExact((txtCalibrationDueDate.Text ?? string.Empty).Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out calibrationDueDate))
            {
                ShowMessage("Enter valid category, non-negative purchase price, and MM/DD/YYYY dates.");
                return;
            }

            if (fuMachineImage.HasFile)
            {
                string imageError;
                if (!AuthHelper.IsValidImageUpload(fuMachineImage.PostedFile, out imageError))
                {
                    ShowMessage(imageError);
                    return;
                }
            }

            int existingMachineId;
            bool isEdit = int.TryParse(Request.QueryString["id"], out existingMachineId) && existingMachineId > 0;

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Machines", "Manufacturer") &&
                        Db.ColumnExists(connection, "Machines", "Model") &&
                        Db.ColumnExists(connection, "Machines", "Location") &&
                        Db.ColumnExists(connection, "Machines", "OperatingCondition") &&
                        Db.ColumnExists(connection, "Machines", "Remarks") &&
                        Db.ColumnExists(connection, "Machines", "ImagePath") &&
                        Db.ColumnExists(connection, "Machines", "CalibrationDueDate");

                    string savedImagePath = null;
                    if (fuMachineImage.HasFile && hasExtendedCols)
                    {
                        string ext = Path.GetExtension(fuMachineImage.FileName).ToLowerInvariant();
                        string uploadsDir = Server.MapPath("~/Uploads/Machines");
                        Directory.CreateDirectory(uploadsDir);
                        string fileName = Guid.NewGuid().ToString("N") + ext;
                        fuMachineImage.SaveAs(Path.Combine(uploadsDir, fileName));
                        savedImagePath = "~/Uploads/Machines/" + fileName;
                    }

                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int machineId = existingMachineId;
                        if (!isEdit)
                        {
                            using (SqlCommand idCmd = new SqlCommand("SELECT ISNULL(MAX(MachineID), 0) + 1 FROM dbo.Machines;", connection, transaction))
                            {
                                machineId = Convert.ToInt32(idCmd.ExecuteScalar());
                            }
                        }

                        string query;
                        if (hasExtendedCols)
                        {
                            query = isEdit
                                ? @"UPDATE dbo.Machines SET CategoryID=@CategoryID, MachineCode=@MachineCode, MachineName=@MachineName, SerialNumber=@SerialNumber, PurchaseDate=@PurchaseDate, PurchasePrice=@PurchasePrice, CurrentStatus=@CurrentStatus,
                                    Manufacturer=@Manufacturer, Model=@Model, Location=@Location, OperatingCondition=@OperatingCondition, Remarks=@Remarks, CalibrationDueDate=@CalibrationDueDate"
                                    + (savedImagePath != null ? ", ImagePath=@ImagePath" : "") + " WHERE MachineID=@MachineID;"
                                : @"INSERT INTO dbo.Machines (MachineID, CategoryID, MachineCode, MachineName, SerialNumber, PurchaseDate, PurchasePrice, CurrentStatus, Manufacturer, Model, Location, OperatingCondition, Remarks, ImagePath, CalibrationDueDate)
                                    VALUES (@MachineID, @CategoryID, @MachineCode, @MachineName, @SerialNumber, @PurchaseDate, @PurchasePrice, @CurrentStatus, @Manufacturer, @Model, @Location, @OperatingCondition, @Remarks, @ImagePath, @CalibrationDueDate);";
                        }
                        else
                        {
                            query = isEdit
                                ? "UPDATE dbo.Machines SET CategoryID=@CategoryID, MachineCode=@MachineCode, MachineName=@MachineName, SerialNumber=@SerialNumber, PurchaseDate=@PurchaseDate, PurchasePrice=@PurchasePrice, CurrentStatus=@CurrentStatus WHERE MachineID=@MachineID;"
                                : "INSERT INTO dbo.Machines (MachineID, CategoryID, MachineCode, MachineName, SerialNumber, PurchaseDate, PurchasePrice, CurrentStatus) VALUES (@MachineID, @CategoryID, @MachineCode, @MachineName, @SerialNumber, @PurchaseDate, @PurchasePrice, @CurrentStatus);";
                        }

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@MachineID", SqlDbType.Int).Value = machineId;
                            command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;
                            command.Parameters.Add("@MachineCode", SqlDbType.VarChar, 50).Value = machineCode;
                            command.Parameters.Add("@MachineName", SqlDbType.VarChar, 50).Value = machineName;
                            command.Parameters.Add("@SerialNumber", SqlDbType.VarChar, 50).Value = serialNumber;
                            command.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = purchaseDate.Date;
                            command.Parameters.Add("@PurchasePrice", SqlDbType.Decimal).Value = purchasePrice;
                            command.Parameters.Add("@CurrentStatus", SqlDbType.VarChar, 50).Value = status;

                            if (hasExtendedCols)
                            {
                                command.Parameters.Add("@Manufacturer", SqlDbType.VarChar, 100).Value = manufacturer;
                                command.Parameters.Add("@Model", SqlDbType.VarChar, 100).Value = model;
                                command.Parameters.Add("@Location", SqlDbType.VarChar, 200).Value = location;
                                command.Parameters.Add("@OperatingCondition", SqlDbType.VarChar, 50).Value = condition;
                                command.Parameters.Add("@Remarks", SqlDbType.VarChar, -1).Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks;
                                command.Parameters.Add("@CalibrationDueDate", SqlDbType.Date).Value = calibrationDueDate.Date;
                                if (!isEdit || savedImagePath != null)
                                {
                                    command.Parameters.Add("@ImagePath", SqlDbType.VarChar, 500).Value = savedImagePath ?? (object)DBNull.Value;
                                }
                            }

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                Response.Redirect("Machines.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                ShowMessage("Machine ID, code, or serial number already exists.");
            }
            catch (SqlException)
            {
                ShowMessage("Unable to save the machine.");
            }
        }

        private void ShowMessage(string message)
        {
            lblMachineMessage.ForeColor = Color.Red;
            lblMachineMessage.Text = Server.HtmlEncode(message);
        }
    }
}
