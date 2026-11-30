
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;

namespace GeoTest.Pages.Application.Reports
{
    public partial class DownloadReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Reports";
            }

            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();
        }

        protected void btnDownloadReport_Click(object sender, EventArgs e)
        {
            int reportId;
            if (!int.TryParse(Request.QueryString["id"], out reportId) || reportId <= 0)
            {
                lblDownloadMessage.Text = "A valid report was not specified.";
                return;
            }

            try
            {
                byte[] pdf = GetReportPdf(reportId);
                if (pdf == null)
                {
                    lblDownloadMessage.Text = "The requested report could not be found.";
                    return;
                }

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=GeoTest-Report-" + reportId + ".pdf");
                Response.AddHeader("Content-Length", pdf.Length.ToString(CultureInfo.InvariantCulture));
                Response.BinaryWrite(pdf);
                Response.Flush();
                Response.SuppressContent = true;
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException)
            {
                lblDownloadMessage.Text = "Unable to load the report.";
            }
        }

        private byte[] GetReportPdf(int reportId)
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                bool hasExtendedCols =
                    Db.ColumnExists(connection, "Reports", "ClientName") &&
                    Db.ColumnExists(connection, "Reports", "ProjectName") &&
                    Db.ColumnExists(connection, "Reports", "MachineType") &&
                    Db.ColumnExists(connection, "Reports", "TestType") &&
                    Db.ColumnExists(connection, "Reports", "SampleDescription") &&
                    Db.ColumnExists(connection, "Reports", "Quantity") &&
                    Db.ColumnExists(connection, "Reports", "TestMethod");

                string query = hasExtendedCols
                    ? @"SELECT ReportName, ReportType, Category, StartDate, EndDate, GeneratedOn, PdfFile,
                               ClientName, ProjectName, SiteAddress, WorkOrderReference, Engineer,
                               MachineType, TestType, SampleDescription, Quantity, TestMethod, Remarks
                        FROM dbo.Reports
                        WHERE ReportsID = @ReportsID;"
                    : @"SELECT ReportName, ReportType, Category, StartDate, EndDate, GeneratedOn, PdfFile
                        FROM dbo.Reports
                        WHERE ReportsID = @ReportsID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        if (reader["PdfFile"] != DBNull.Value) return (byte[])reader["PdfFile"];

                        List<string> lines = new List<string>
                        {
                            "GeoTest - Geo Consultancy Solutions",
                            "Testing Report",
                            "Report ID: " + reportId,
                            "Report Name: " + Convert.ToString(reader["ReportName"]),
                            "Report Type: " + Convert.ToString(reader["ReportType"]),
                            "Category: " + Convert.ToString(reader["Category"]),
                            "Start Date: " + Convert.ToDateTime(reader["StartDate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
                            "End Date: " + Convert.ToDateTime(reader["EndDate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
                            "Generated On: " + Convert.ToDateTime(reader["GeneratedOn"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
                        };

                        if (hasExtendedCols)
                        {
                            AddIfPresent(lines, "Client", reader["ClientName"]);
                            AddIfPresent(lines, "Project", reader["ProjectName"]);
                            AddIfPresent(lines, "Site Address", reader["SiteAddress"]);
                            AddIfPresent(lines, "Work Order", reader["WorkOrderReference"]);
                            AddIfPresent(lines, "Engineer", reader["Engineer"]);
                            AddIfPresent(lines, "Machine Type", reader["MachineType"]);
                            AddIfPresent(lines, "Test Type", reader["TestType"]);
                            AddIfPresent(lines, "Sample Description", reader["SampleDescription"]);
                            AddIfPresent(lines, "Quantity", reader["Quantity"]);
                            AddIfPresent(lines, "Test Method", reader["TestMethod"]);
                            AddIfPresent(lines, "Remarks", reader["Remarks"]);
                        }

                        return BuildPdf(lines);
                    }
                }
            }
        }

        private static void AddIfPresent(List<string> lines, string label, object value)
        {
            if (value == null || value == DBNull.Value) return;
            string text = Convert.ToString(value, CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(text))
            {
                lines.Add(label + ": " + text);
            }
        }

        private static byte[] BuildPdf(IEnumerable<string> lines)
        {
            List<string> safeLines = new List<string>(lines);
            StringBuilder content = new StringBuilder("BT\n/F1 11 Tf\n50 760 Td\n");
            for (int i = 0; i < safeLines.Count; i++)
            {
                if (i > 0) content.Append("0 -20 Td\n");
                content.Append("(").Append(EscapePdfText(safeLines[i])).Append(") Tj\n");
            }
            content.Append("ET");

            List<string> objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 5 0 R >> >> /Contents 4 0 R >>",
                "<< /Length " + Encoding.ASCII.GetByteCount(content.ToString()) + " >>\nstream\n" + content + "\nendstream",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"
            };

            using (MemoryStream stream = new MemoryStream())
            using (StreamWriter writer = new StreamWriter(stream, Encoding.ASCII, 1024, true))
            {
                writer.Write("%PDF-1.4\n");
                writer.Flush();
                List<long> offsets = new List<long> { 0 };
                for (int i = 0; i < objects.Count; i++)
                {
                    offsets.Add(stream.Position);
                    writer.Write((i + 1) + " 0 obj\n" + objects[i] + "\nendobj\n");
                    writer.Flush();
                }
                long xref = stream.Position;
                writer.Write("xref\n0 " + (objects.Count + 1) + "\n0000000000 65535 f \n");
                for (int i = 1; i < offsets.Count; i++) writer.Write(offsets[i].ToString("D10") + " 00000 n \n");
                writer.Write("trailer\n<< /Size " + (objects.Count + 1) + " /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF");
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static string EscapePdfText(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            StringBuilder asciiSafe = new StringBuilder(value.Length);
            foreach (char ch in value)
            {
                if (ch == '\r' || ch == '\n')
                {
                    asciiSafe.Append(' ');
                }
                else if (ch >= 32 && ch <= 126)
                {
                    if (ch == '\\' || ch == '(' || ch == ')')
                    {
                        asciiSafe.Append('\\');
                    }
                    asciiSafe.Append(ch);
                }
                else
                {
                    asciiSafe.Append('?');
                }
            }

            return asciiSafe.ToString();
        }

        protected void btnBackToReports_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reports.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("TestDetails.aspx?id=" + Server.UrlEncode(Request.QueryString["id"] ?? string.Empty), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
