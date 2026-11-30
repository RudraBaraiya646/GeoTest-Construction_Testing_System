using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class InventoryDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Inventory";
            }

            btnDeleteItem.Visible = AuthHelper.CanDeleteInventory;

            if (!IsPostBack)
            {
                LoadItem();
            }
        }

        private int ItemId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) && id > 0 ? id : 0;
            }
        }

        private void LoadItem()
        {
            if (ItemId <= 0)
            {
                ShowActionError("Invalid or missing inventory item ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasCategory = Db.ColumnExists(connection, "Inventory_Items", "Category");
                    bool hasUnit = Db.ColumnExists(connection, "Inventory_Items", "Unit");
                    bool hasLocation = Db.ColumnExists(connection, "Inventory_Items", "StorageLocation");
                    bool hasSupplier = Db.ColumnExists(connection, "Inventory_Items", "Supplier");
                    bool hasPurchaseDate = Db.ColumnExists(connection, "Inventory_Items", "PurchaseDate");
                    bool hasImagePath = Db.ColumnExists(connection, "Inventory_Items", "ImagePath");

                    string query = @"
                        SELECT ItemName, ItemCode, CurrentStock, MinimumStock, " +
                        (hasCategory ? "Category" : "CAST(NULL AS varchar(50)) AS Category") + ", " +
                        (hasUnit ? "Unit" : "CAST(NULL AS varchar(30)) AS Unit") + ", " +
                        (hasLocation ? "StorageLocation" : "CAST(NULL AS varchar(200)) AS StorageLocation") + ", " +
                        (hasSupplier ? "Supplier" : "CAST(NULL AS varchar(100)) AS Supplier") + ", " +
                        (hasPurchaseDate ? "PurchaseDate" : "CAST(NULL AS date) AS PurchaseDate") + ", " +
                        (hasImagePath ? "ImagePath" : "CAST(NULL AS varchar(500)) AS ImagePath") + @"
                        FROM dbo.Inventory_Items
                        WHERE ItemID = @ItemID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = ItemId;
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowActionError("Inventory item not found.");
                                return;
                            }

                            string itemName = Convert.ToString(reader["ItemName"]);
                            string itemCode = Convert.ToString(reader["ItemCode"]);
                            int currentStock = Convert.ToInt32(reader["CurrentStock"]);
                            int minStock = Convert.ToInt32(reader["MinimumStock"]);
                            string category = reader["Category"] == DBNull.Value ? "Not specified" : Convert.ToString(reader["Category"]);
                            string unit = reader["Unit"] == DBNull.Value ? "Unit" : Convert.ToString(reader["Unit"]);
                            string location = reader["StorageLocation"] == DBNull.Value ? "Not specified" : Convert.ToString(reader["StorageLocation"]);
                            string supplier = reader["Supplier"] == DBNull.Value ? "Not specified" : Convert.ToString(reader["Supplier"]);
                            string purchaseDate = reader["PurchaseDate"] == DBNull.Value
                                ? "Not specified"
                                : Convert.ToDateTime(reader["PurchaseDate"]).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                            string imagePath = reader["ImagePath"] == DBNull.Value ? null : Convert.ToString(reader["ImagePath"]);

                            if (!string.IsNullOrWhiteSpace(imagePath))
                            {
                                imgItem.ImageUrl = imagePath;
                            }

                            lblItemName.Text = Server.HtmlEncode(itemName);
                            lblItemCode.Text = Server.HtmlEncode(itemCode);
                            lblUnitSummary.Text = Server.HtmlEncode(unit);
                            lblCurrentStockSummary.Text = currentStock.ToString(CultureInfo.InvariantCulture);

                            lblStockBadge.Text = currentStock == 0 ? "Out Of Stock" : (currentStock <= minStock ? "Low Stock" : "In Stock");
                            lblCategory.Text = Server.HtmlEncode(category);
                            lblUnit.Text = Server.HtmlEncode(unit);
                            lblCurrentStock.Text = Server.HtmlEncode(currentStock + " " + unit);
                            lblMinimumStock.Text = Server.HtmlEncode(minStock + " " + unit);
                            lblStorageLocation.Text = Server.HtmlEncode(location);
                            lblSupplier.Text = Server.HtmlEncode(supplier);
                            lblPurchaseDate.Text = Server.HtmlEncode(purchaseDate);
                            lblNotes.Text = "-";

                            txtEditItemName.Text = itemName;
                            txtEditItemCode.Text = itemCode;
                            txtEditCategory.Text = category == "Not specified" ? string.Empty : category;
                            txtEditUnit.Text = unit;
                            txtEditMinimumStock.Text = minStock.ToString(CultureInfo.InvariantCulture);
                            txtEditStorageLocation.Text = location == "Not specified" ? string.Empty : location;
                            txtEditSupplier.Text = supplier == "Not specified" ? string.Empty : supplier;
                            txtEditNotes.Text = "-";
                        }
                    }
                }
            }
            catch (SqlException)
            {
                ShowActionError("Unable to load inventory item details.");
            }
        }

        protected void btnAddStock_Click(object sender, EventArgs e)
        {
            Page.Validate("StockIn");

            if (!Page.IsValid)
            {
                stockInModal.Checked = true;
                return;
            }

            ApplyStockChange(txtStockInQuantity.Text, "IN");
        }

        protected void btnRemoveStock_Click(object sender, EventArgs e)
        {
            Page.Validate("StockOut");

            if (!Page.IsValid)
            {
                stockOutModal.Checked = true;
                return;
            }

            ApplyStockChange(txtStockOutQuantity.Text, "OUT");
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (ItemId <= 0)
            {
                ShowActionError("Invalid inventory item ID.");
                return;
            }

            Page.Validate("EditItem");

            string itemName = (txtEditItemName.Text ?? string.Empty).Trim();
            string itemCode = (txtEditItemCode.Text ?? string.Empty).Trim();
            int minimumStock;

            if (!Page.IsValid ||
                string.IsNullOrWhiteSpace(itemName) || itemName.Length > 50 ||
                string.IsNullOrWhiteSpace(itemCode) || itemCode.Length > 50 ||
                !int.TryParse((txtEditMinimumStock.Text ?? string.Empty).Trim(), out minimumStock) ||
                minimumStock < 0)
            {
                editItemModal.Checked = true;
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool hasExtendedCols =
                        Db.ColumnExists(connection, "Inventory_Items", "Category") &&
                        Db.ColumnExists(connection, "Inventory_Items", "Unit") &&
                        Db.ColumnExists(connection, "Inventory_Items", "StorageLocation") &&
                        Db.ColumnExists(connection, "Inventory_Items", "Supplier");

                    string query = hasExtendedCols
                        ? "UPDATE dbo.Inventory_Items SET ItemName=@ItemName, ItemCode=@ItemCode, MinimumStock=@MinimumStock, Category=@Category, Unit=@Unit, StorageLocation=@StorageLocation, Supplier=@Supplier WHERE ItemID=@ItemID;"
                        : "UPDATE dbo.Inventory_Items SET ItemName=@ItemName, ItemCode=@ItemCode, MinimumStock=@MinimumStock WHERE ItemID=@ItemID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = itemName;
                        command.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = itemCode;
                        command.Parameters.Add("@MinimumStock", SqlDbType.Int).Value = minimumStock;
                        if (hasExtendedCols)
                        {
                            command.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = (txtEditCategory.Text ?? string.Empty).Trim();
                            command.Parameters.Add("@Unit", SqlDbType.VarChar, 30).Value = (txtEditUnit.Text ?? string.Empty).Trim();
                            command.Parameters.Add("@StorageLocation", SqlDbType.VarChar, 200).Value = (txtEditStorageLocation.Text ?? string.Empty).Trim();
                            command.Parameters.Add("@Supplier", SqlDbType.VarChar, 100).Value = (txtEditSupplier.Text ?? string.Empty).Trim();
                        }
                        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = ItemId;
                        command.ExecuteNonQuery();
                    }
                }

                editItemModal.Checked = false;
                Response.Redirect("InventoryDetails.aspx?id=" + ItemId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                ShowActionError("Unable to update inventory item.");
            }
        }

        private void ApplyStockChange(string text, string type)
        {
            if (ItemId <= 0)
            {
                ShowActionError("Invalid inventory item ID.");
                return;
            }

            int quantity;
            AuthenticatedUser user = AuthHelper.CurrentUser;
            if (user == null)
            {
                AuthHelper.RequireAuthenticated(Response);
                return;
            }

            if (!int.TryParse((text ?? string.Empty).Trim(), out quantity) || quantity <= 0 || quantity > 999999)
            {
                ShowActionError("Quantity must be between 1 and 999999.");
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    bool empIdNullable = Db.IsColumnNullable(connection, "Inventory_Transactions", "EmployeeID");
                    if (string.IsNullOrWhiteSpace(user.EmployeeId) && !empIdNullable)
                    {
                        ShowActionError("Your account is not linked to an employee record; stock transactions require an employee profile.");
                        return;
                    }

                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (SqlCommand updateCommand = new SqlCommand("", connection, transaction))
                        {
                            updateCommand.CommandText = type == "IN"
                                ? "UPDATE dbo.Inventory_Items SET CurrentStock = CurrentStock + @Quantity WHERE ItemID = @ItemID;"
                                : "UPDATE dbo.Inventory_Items SET CurrentStock = CurrentStock - @Quantity WHERE ItemID = @ItemID AND CurrentStock >= @Quantity;";
                            updateCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            updateCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = ItemId;
                            if (updateCommand.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                ShowActionError(type == "OUT"
                                    ? "Insufficient stock for the requested Stock Out quantity."
                                    : "Inventory item could not be updated.");
                                return;
                            }
                        }

                        int nextTransactionId;
                        using (SqlCommand idCommand = new SqlCommand("SELECT ISNULL(MAX(TransactionID), 0) + 1 FROM dbo.Inventory_Transactions;", connection, transaction))
                        {
                            nextTransactionId = Convert.ToInt32(idCommand.ExecuteScalar());
                        }

                        const string txInsert = @"
                            INSERT INTO dbo.Inventory_Transactions (TransactionID, ItemID, EmployeeID, TransactionType, Quantity, TransactionDate)
                            VALUES (@TransactionID, @ItemID, @EmployeeID, @TransactionType, @Quantity, @TransactionDate);";

                        using (SqlCommand txCommand = new SqlCommand(txInsert, connection, transaction))
                        {
                            txCommand.Parameters.Add("@TransactionID", SqlDbType.Int).Value = nextTransactionId;
                            txCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = ItemId;
                            txCommand.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(user.EmployeeId) ? (object)DBNull.Value : user.EmployeeId;
                            txCommand.Parameters.Add("@TransactionType", SqlDbType.VarChar, 50).Value = type;
                            txCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            txCommand.Parameters.Add("@TransactionDate", SqlDbType.Date).Value = DateTime.Today;
                            txCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                Response.Redirect("InventoryDetails.aspx?id=" + ItemId, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                ShowActionError("Unable to record stock transaction right now.");
            }
        }

        protected void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.CanDeleteInventory)
            {
                ShowActionError("Access denied: only administrators can permanently delete inventory items.");
                return;
            }

            if (ItemId <= 0)
            {
                ShowActionError("Invalid inventory item ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 1 ItemName, ItemCode FROM dbo.Inventory_Items WHERE ItemID = @ItemID;",
                    connection))
                {
                    command.Parameters.Add("@ItemID", SqlDbType.Int).Value = ItemId;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowActionError("Inventory item not found.");
                            return;
                        }

                        lblDeleteItemConfirmMessage.Text = "Are you sure you want to permanently delete <strong>" +
                            Server.HtmlEncode(Convert.ToString(reader["ItemName"])) + " (" +
                            Server.HtmlEncode(Convert.ToString(reader["ItemCode"])) + ")</strong>?";
                        pnlDeleteItemConfirm.Visible = true;
                    }
                }
            }
            catch (SqlException)
            {
                ShowActionError("Unable to load inventory item confirmation details right now.");
            }
        }

        protected void btnCancelDeleteItem_Click(object sender, EventArgs e)
        {
            lblDeleteItemConfirmMessage.Text = string.Empty;
            pnlDeleteItemConfirm.Visible = false;
        }

        protected void btnConfirmDeleteItem_Click(object sender, EventArgs e)
        {
            lblDeleteItemConfirmMessage.Text = string.Empty;
            pnlDeleteItemConfirm.Visible = false;

            if (!AuthHelper.CanDeleteInventory)
            {
                ShowActionError("Access denied: only administrators can permanently delete inventory items.");
                return;
            }

            if (ItemId <= 0)
            {
                ShowActionError("Invalid inventory item ID.");
                return;
            }

            try
            {
                PermanentDeleteResult result = ModuleDeleteHelper.DeleteInventoryItemPermanent(ItemId);
                if (result.Status == PermanentDeleteStatus.Deleted)
                {
                    Response.Redirect("Inventory.aspx?deleted=1", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                ShowActionError(result.Message);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Delete inventory details error: {0}", ex.Message);
                ShowActionError("Unable to delete inventory item right now.");
            }
        }

        private void ShowActionError(string message)
        {
            lblActionMessage.ForeColor = Color.Red;
            lblActionMessage.Text = Server.HtmlEncode(message);
        }
    }
}