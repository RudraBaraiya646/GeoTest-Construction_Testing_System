using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class Inventory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;

            master.ActiveNavigation = "Inventory";
            pnlInventoryMessage.Visible = false;

            if (!IsPostBack)
            {
                if (Request.QueryString["deleted"] == "1")
                {
                    ShowMessage("Inventory item was permanently deleted.", true);
                }
                LoadItems();
            }
        }

        protected void FilterChanged(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void LoadItems()
        {
            DataTable table = new DataTable();
            const string query = @"
                SELECT ItemID, ItemCode, ItemName, CurrentStock, MinimumStock,
                       CASE WHEN CurrentStock = 0 THEN 'Out Of Stock'
                            WHEN CurrentStock <= MinimumStock THEN 'Low Stock'
                            ELSE 'In Stock' END AS StockStatus,
                       CASE WHEN CurrentStock = 0 THEN 'out-of-stock'
                            WHEN CurrentStock <= MinimumStock THEN 'low-stock'
                            ELSE 'in-stock' END AS StockClass
                FROM dbo.Inventory_Items
                WHERE (@Search = '' OR ItemName LIKE '%' + @Search + '%' OR ItemCode LIKE '%' + @Search + '%')
                  AND (@Filter = 'All' OR (@Filter = 'InStock' AND CurrentStock > MinimumStock)
                       OR (@Filter = 'LowStock' AND CurrentStock > 0 AND CurrentStock <= MinimumStock)
                       OR (@Filter = 'OutOfStock' AND CurrentStock = 0))
                ORDER BY ItemName;";
            try
            {
                string safeSearch = AuthHelper.EscapeLikePattern((txtSearch.Text ?? string.Empty).Trim());
                string filter = ddlStockFilter.SelectedValue ?? "All";
                if (filter != "All" && filter != "InStock" && filter != "LowStock" && filter != "OutOfStock")
                {
                    filter = "All";
                }

                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Search", SqlDbType.VarChar, 50).Value = safeSearch;
                    command.Parameters.Add("@Filter", SqlDbType.VarChar, 20).Value = filter;
                    adapter.Fill(table);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Inventory load error: {0}", ex.Message);
            }

            rptInventory.DataSource = table;
            rptInventory.DataBind();
        }

        protected void rptInventory_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            LinkButton deleteButton = e.Item.FindControl("btnDeleteInventory") as LinkButton;
            if (deleteButton != null)
            {
                deleteButton.Visible = AuthHelper.CanDeleteInventory;
            }
        }

        protected void rptInventory_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteItem")
            {
                return;
            }

            if (!AuthHelper.CanDeleteInventory)
            {
                ShowMessage("Access denied: only administrators can permanently delete inventory items.", false);
                return;
            }

            int itemId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId) || itemId <= 0)
            {
                ShowMessage("Invalid inventory item ID.", false);
                return;
            }

            try
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 1 ItemName, ItemCode FROM dbo.Inventory_Items WHERE ItemID = @ItemID;",
                    connection))
                {
                    command.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemId;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowMessage("Inventory item not found.", false);
                            LoadItems();
                            return;
                        }

                        hfDeleteInventoryId.Value = itemId.ToString(CultureInfo.InvariantCulture);
                        lblDeleteInventoryConfirmMessage.Text = "Are you sure you want to permanently delete <strong>" +
                            Server.HtmlEncode(Convert.ToString(reader["ItemName"])) + " (" +
                            Server.HtmlEncode(Convert.ToString(reader["ItemCode"])) + ")</strong>?";
                        pnlDeleteInventoryConfirm.Visible = true;
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage("Unable to load inventory item details for confirmation right now.", false);
            }
        }

        protected void btnCancelDeleteInventory_Click(object sender, EventArgs e)
        {
            hfDeleteInventoryId.Value = string.Empty;
            lblDeleteInventoryConfirmMessage.Text = string.Empty;
            pnlDeleteInventoryConfirm.Visible = false;
        }

        protected void btnConfirmDeleteInventory_Click(object sender, EventArgs e)
        {
            string rawId = (hfDeleteInventoryId.Value ?? string.Empty).Trim();
            hfDeleteInventoryId.Value = string.Empty;
            lblDeleteInventoryConfirmMessage.Text = string.Empty;
            pnlDeleteInventoryConfirm.Visible = false;

            if (!AuthHelper.CanDeleteInventory)
            {
                ShowMessage("Access denied: only administrators can permanently delete inventory items.", false);
                return;
            }

            int itemId;
            if (!int.TryParse(rawId, out itemId) || itemId <= 0)
            {
                ShowMessage("Invalid inventory item ID.", false);
                return;
            }

            try
            {
                PermanentDeleteResult result = ModuleDeleteHelper.DeleteInventoryItemPermanent(itemId);
                ShowMessage(result.Message, result.Status == PermanentDeleteStatus.Deleted);
                LoadItems();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Delete inventory error: {0}", ex.Message);
                ShowMessage("Unable to delete inventory item right now.", false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            pnlInventoryMessage.CssClass = isSuccess
                ? "inventory-message-banner inventory-message-success"
                : "inventory-message-banner inventory-message-error";
            pnlInventoryMessage.Visible = true;
            lblInventoryMessage.ForeColor = isSuccess ? Color.FromArgb(6, 95, 70) : Color.FromArgb(153, 27, 27);
            lblInventoryMessage.Text = Server.HtmlEncode(message);
        }
    }
}