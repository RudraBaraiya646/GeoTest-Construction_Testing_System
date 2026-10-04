
using System;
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
            Page.Validate("AddInventory");

            if (!Page.IsValid)
            {
                return;
            }

            int currentStock = int.Parse(txtCurrentStock.Text.Trim());
            int minimumStock = int.Parse(txtMinimumStock.Text.Trim());

            // Minimum Stock Validation
            if (minimumStock > currentStock)
            {
                pnlValidationErrors.Visible = true;
                blValidationErrors.Items.Clear();

                blValidationErrors.Items.Add(
                    "Minimum stock cannot be greater than current stock.");

                lblFormMessage.Text = "";
                return;
            }

            // Item Image Validation (Optional)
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
                    ShowValidationError(
                        "Image must be JPG, JPEG, PNG, or WEBP.");
                    return;
                }

                if (itemImage.PostedFile.ContentLength == 0)
                {
                    ShowValidationError(
                        "The selected image file is empty.");
                    return;
                }

                if (itemImage.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    ShowValidationError(
                        "Image size cannot exceed 5 MB.");
                    return;
                }
            }

            // Database saving is not implemented yet.

            ClearForm();

            lblFormMessage.Text = "Item added successfully!";
            lblFormMessage.CssClass = "validation-success";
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
