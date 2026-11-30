
using System;
using System.Data.SqlClient;
using GeoTest.Helpers;

namespace GeoTest
{
    public partial class DatabaseTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!AuthHelper.RequireAdmin(Response))
            {
                if (AuthHelper.IsAuthenticated)
                {
                    Response.StatusCode = 403;
                    Response.TrySkipIisCustomErrors = true;
                    btnTest.Visible = false;
                    lblResult.Text = "Access denied. Administrator privileges are required.";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin)
            {
                lblResult.Text = "Access denied. Administrator privileges are required.";
                lblResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    con.Open();

                    string query = @"
                SELECT
                    TABLE_NAME
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_TYPE = 'BASE TABLE'
                ORDER BY TABLE_NAME";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        System.Text.StringBuilder result =
                            new System.Text.StringBuilder();

                        result.Append("<h3>Connected Successfully!</h3>");
                        result.Append("<h4>Available Database Tables:</h4>");
                        result.Append("<ul>");

                        while (reader.Read())
                        {
                            result.Append("<li>");
                            result.Append(
                                System.Web.HttpUtility.HtmlEncode(
                                    reader["TABLE_NAME"].ToString()
                                )
                            );
                            result.Append("</li>");
                        }

                        result.Append("</ul>");

                        lblResult.Text = result.ToString();
                        lblResult.ForeColor =
                            System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("DatabaseTest error: {0}", ex.ToString());
                lblResult.Text = "Database connection test failed.";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
