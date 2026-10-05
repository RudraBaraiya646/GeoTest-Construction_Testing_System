using System;
using System.Linq;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class InventoryDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }


        protected void btnAddStock_Click(object sender, EventArgs e)
        {
            Page.Validate("StockIn");

            if (!Page.IsValid)
            {
                stockInModal.Checked = true;
                return;
            }

            string quantity = txtStockInQuantity.Text.Trim();

            // Stock In logic will be connected to the database later.

            Response.Redirect(Request.RawUrl);
        }


        protected void btnRemoveStock_Click(object sender, EventArgs e)
        {
            Page.Validate("StockOut");

            if (!Page.IsValid)
            {
                stockOutModal.Checked = true;
                return;
            }

            string quantity = txtStockOutQuantity.Text.Trim();

            // Stock Out logic will be connected to the database later.

            Response.Redirect(Request.RawUrl);
        }


        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Page.Validate("EditItem");

            if (!Page.IsValid)
            {
                editItemModal.Checked = true;
                return;
            }

            // Edit item values
            string itemName = txtEditItemName.Text.Trim();
            string itemCode = txtEditItemCode.Text.Trim();
            string category = txtEditCategory.Text.Trim();
            string unit = txtEditUnit.Text.Trim();
            string minimumStock = txtEditMinimumStock.Text.Trim();
            string storageLocation = txtEditStorageLocation.Text.Trim();
            string supplier = txtEditSupplier.Text.Trim();
            string notes = txtEditNotes.Text.Trim();

            // Database logic will be added later.

            // Close the Edit modal
            editItemModal.Checked = false;

            // Reload the current page
            Response.Redirect(
                Request.Url.AbsolutePath,
                false
            );

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}