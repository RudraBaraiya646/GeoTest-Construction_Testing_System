
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class AddInventory : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ClearForm();
            }
        }

        protected void btnSaveItem_Click(object sender, EventArgs e)
        {
            List<string> errors = new List<string>();

            string itemName = txtItemName.Text.Trim();
            string category = ddlCategory.SelectedValue;
            string unit = ddlUnit.SelectedValue;
            string currentStockText = txtCurrentStock.Text.Trim();
            string minimumStockText = txtMinimumStock.Text.Trim();
            string storageLocation = txtStorageLocation.Text.Trim();
            string supplier = txtSupplier.Text.Trim();
            string purchaseDateText = txtPurchaseDate.Text.Trim();

            int currentStock = 0;
            int minimumStock = 0;
            DateTime purchaseDate;

            // Item Name
            if (string.IsNullOrWhiteSpace(itemName))
            {
                errors.Add("Please enter the item name.");
            }
            else if (itemName.Length > 100)
            {
                errors.Add("Item name cannot exceed 100 characters.");
            }

            // Category
            if (string.IsNullOrWhiteSpace(category))
            {
                errors.Add("Please select a category.");
            }

            // Unit
            if (string.IsNullOrWhiteSpace(unit))
            {
                errors.Add("Please select a unit.");
            }

            // Current Stock
            if (string.IsNullOrWhiteSpace(currentStockText))
            {
                errors.Add("Please enter the current stock.");
            }
            else if (!int.TryParse(currentStockText, out currentStock)
                     || currentStock < 0
                     || currentStock > 10000000)
            {
                errors.Add("Current stock must be a whole number between 0 and 10000000.");
            }

            // Minimum Stock
            if (string.IsNullOrWhiteSpace(minimumStockText))
            {
                errors.Add("Please enter the minimum stock.");
            }
            else if (!int.TryParse(minimumStockText, out minimumStock)
                     || minimumStock < 0
                     || minimumStock > 10000000)
            {
                errors.Add("Minimum stock must be a whole number between 0 and 10000000.");
            }

            // Minimum Stock must not exceed Current Stock
            if (int.TryParse(currentStockText, out currentStock)
                && int.TryParse(minimumStockText, out minimumStock)
                && minimumStock > currentStock)
            {
                errors.Add("Minimum stock cannot be greater than current stock.");
            }

            // Storage Location
            if (string.IsNullOrWhiteSpace(storageLocation))
            {
                errors.Add("Please enter the storage location.");
            }
            else if (storageLocation.Length > 100)
            {
                errors.Add("Storage location cannot exceed 100 characters.");
            }

            // Supplier (Optional)
            if (supplier.Length > 100)
            {
                errors.Add("Supplier name cannot exceed 100 characters.");
            }

            // Purchase Date (Optional)
            if (!string.IsNullOrWhiteSpace(purchaseDateText))
            {
                if (!DateTime.TryParseExact(
                    purchaseDateText,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out purchaseDate))
                {
                    errors.Add("Please enter a valid purchase date.");
                }
                else if (purchaseDate.Date > DateTime.Today)
                {
                    errors.Add("Purchase date cannot be in the future.");
                }
            }

            // Item Image (Optional)
            if (itemImage.HasFile)
            {
                string extension =
                    Path.GetExtension(itemImage.FileName).ToLowerInvariant();

                string[] allowedExtensions =
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    errors.Add("Image must be JPG, JPEG, PNG, or WEBP.");
                }

                if (itemImage.PostedFile.ContentLength == 0)
                {
                    errors.Add("The selected image file is empty.");
                }
                else if (itemImage.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    errors.Add("Image size cannot exceed 5 MB.");
                }
            }

            // Display validation errors
            if (errors.Count > 0)
            {
                pnlValidationErrors.Visible = true;
                blValidationErrors.Items.Clear();

                foreach (string error in errors)
                {
                    blValidationErrors.Items.Add(error);
                }

                lblFormMessage.Text = "";
                return;
            }

            // Validation passed
            // Database saving is not implemented yet.

            ClearForm();

            // Show success message after clearing the fields
            lblFormMessage.Text = "Item added successfully!";
            lblFormMessage.CssClass = "validation-success";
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
