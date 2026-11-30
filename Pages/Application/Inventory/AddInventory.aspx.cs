
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Web.UI;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class AddInventory : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Inventory";
            }

            if (!IsPostBack)
            {
                ClearForm();
            }
        }

        protected void btnSaveItem_Click(object sender, EventArgs e)
        {
            Page.Validate("AddInventory");

            if (!Page.IsValid)
            {
                return;
            }

            string itemName = (txtItemName.Text ?? string.Empty).Trim();
            string unit = ddlUnit.SelectedValue ?? string.Empty;
            string category = ddlCategory.SelectedValue ?? string.Empty;
            string storageLocation = (txtStorageLocation.Text ?? string.Empty).Trim();
            string supplier = (txtSupplier.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(itemName) || itemName.Length > 50)
            {
                ShowValidationError("Item name is required and must be 50 characters or fewer.");
                return;
            }

            if (string.IsNullOrWhiteSpace(unit) || string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(storageLocation))
            {
                ShowValidationError("Unit, category, and storage location are required.");
                return;
            }

            int currentStock;
            int minimumStock;
            if (!int.TryParse((txtCurrentStock.Text ?? string.Empty).Trim(), out currentStock) ||
                !int.TryParse((txtMinimumStock.Text ?? string.Empty).Trim(), out minimumStock) ||
                currentStock < 0 || minimumStock < 0)
            {
                ShowValidationError("Stock values must be non-negative whole numbers.");
                return;
            }

            DateTime? purchaseDate = null;
            string purchaseDateText = (txtPurchaseDate.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(purchaseDateText))
            {
                DateTime parsedDate;
                if (!DateTime.TryParse(purchaseDateText, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                {
                    ShowValidationError("Enter a valid purchase date.");
                    return;
                }
                purchaseDate = parsedDate.Date;
            }

            string savedImagePath = null;
            if (itemImage.HasFile)
            {
                string imageError;
                if (!AuthHelper.IsValidImageUpload(itemImage.PostedFile, out imageError))
                {
                    ShowValidationError(imageError);
                    return;
                }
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
                        Db.ColumnExists(connection, "Inventory_Items", "PurchaseDate") &&
                        Db.ColumnExists(connection, "Inventory_Items", "Supplier") &&
                        Db.ColumnExists(connection, "Inventory_Items", "ImagePath");

                    if (itemImage.HasFile && hasExtendedCols)
                    {
                        string ext = Path.GetExtension(itemImage.FileName).ToLowerInvariant();
                        string uploadsDir = Server.MapPath("~/Uploads/Inventory");
                        Directory.CreateDirectory(uploadsDir);
                        string fileName = Guid.NewGuid().ToString("N") + ext;
                        itemImage.SaveAs(Path.Combine(uploadsDir, fileName));
                        savedImagePath = "~/Uploads/Inventory/" + fileName;
                    }

                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        int nextItemId;
                        using (SqlCommand idCommand = new SqlCommand("SELECT ISNULL(MAX(ItemID), 0) + 1 FROM dbo.Inventory_Items;", connection, transaction))
                        {
                            nextItemId = Convert.ToInt32(idCommand.ExecuteScalar());
                        }

                        string itemCode = "INV-" + nextItemId.ToString(CultureInfo.InvariantCulture);

                        if (hasExtendedCols)
                        {
                            const string extendedQuery = @"
                                INSERT INTO dbo.Inventory_Items
                                    (ItemID, ItemCode, ItemName, CurrentStock, MinimumStock, Category, Unit, StorageLocation, PurchaseDate, Supplier, ImagePath)
                                VALUES
                                    (@ItemID, @ItemCode, @ItemName, @CurrentStock, @MinimumStock, @Category, @Unit, @StorageLocation, @PurchaseDate, @Supplier, @ImagePath);";

                            using (SqlCommand command = new SqlCommand(extendedQuery, connection, transaction))
                            {
                                command.Parameters.Add("@ItemID", SqlDbType.Int).Value = nextItemId;
                                command.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = itemCode;
                                command.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = itemName;
                                command.Parameters.Add("@CurrentStock", SqlDbType.Int).Value = currentStock;
                                command.Parameters.Add("@MinimumStock", SqlDbType.Int).Value = minimumStock;
                                command.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = category;
                                command.Parameters.Add("@Unit", SqlDbType.VarChar, 30).Value = unit;
                                command.Parameters.Add("@StorageLocation", SqlDbType.VarChar, 200).Value = storageLocation;
                                command.Parameters.Add("@PurchaseDate", SqlDbType.Date).Value = purchaseDate.HasValue ? (object)purchaseDate.Value : DBNull.Value;
                                command.Parameters.Add("@Supplier", SqlDbType.VarChar, 100).Value = string.IsNullOrEmpty(supplier) ? (object)DBNull.Value : supplier;
                                command.Parameters.Add("@ImagePath", SqlDbType.VarChar, 500).Value = string.IsNullOrEmpty(savedImagePath) ? (object)DBNull.Value : savedImagePath;
                                command.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            const string baseQuery = @"
                                INSERT INTO dbo.Inventory_Items (ItemID, ItemCode, ItemName, CurrentStock, MinimumStock)
                                VALUES (@ItemID, @ItemCode, @ItemName, @CurrentStock, @MinimumStock);";

                            using (SqlCommand command = new SqlCommand(baseQuery, connection, transaction))
                            {
                                command.Parameters.Add("@ItemID", SqlDbType.Int).Value = nextItemId;
                                command.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = itemCode;
                                command.Parameters.Add("@ItemName", SqlDbType.VarChar, 50).Value = itemName;
                                command.Parameters.Add("@CurrentStock", SqlDbType.Int).Value = currentStock;
                                command.Parameters.Add("@MinimumStock", SqlDbType.Int).Value = minimumStock;
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (SqlException)
            {
                ShowValidationError("Unable to save the inventory item.");
                return;
            }

            ClearForm();

            lblFormMessage.ForeColor = Color.Green;
            lblFormMessage.Text = "Item added successfully!";
        }

        private void ShowValidationError(string message)
        {
            pnlValidationErrors.Visible = true;
            blValidationErrors.Items.Clear();
            blValidationErrors.Items.Add(message);

            lblFormMessage.Text = "";
        }

        private void ClearForm()
        {
            txtItemName.Text = "";

            ddlCategory.SelectedIndex = 0;
            ddlUnit.SelectedIndex = 0;

            txtCurrentStock.Text = "";
            txtMinimumStock.Text = "";
            txtStorageLocation.Text = "";
            txtSupplier.Text = "";
            txtPurchaseDate.Text = "";

            pnlValidationErrors.Visible = false;
            blValidationErrors.Items.Clear();
        }
    }
}
