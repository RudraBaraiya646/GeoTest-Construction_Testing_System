using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using GeoTest.Helpers;

namespace GeoTest.Pages.Application.Inventory
{
    public partial class Inventory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;

            master.ActiveNavigation = "Inventory";

            if (!IsPostBack)
            {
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
    }
}