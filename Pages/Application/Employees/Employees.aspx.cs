using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using GeoTest.Data;
using GeoTest.Helpers;
using GeoTest.Models;

namespace GeoTest.Pages.Application.Employees
{
    public partial class Employees : System.Web.UI.Page
    {
        private readonly EmployeeRepository employeeRepository =
            new EmployeeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            SiteMaster master = (SiteMaster)this.Master;
            master.ActiveNavigation = "Employees";

            pnlEmployeeMessage.Visible = false;
            ApplyRoleVisibility();

            if (!IsPostBack)
            {
                LoadDepartments();
                LoadEmployees();
            }
        }

        private void ApplyRoleVisibility()
        {
            bool isAdmin = AuthHelper.IsAdmin;
            lnkAddEmployee.Visible = isAdmin;
            thAction.Visible = isAdmin;
        }

        private void LoadDepartments()
        {
            try
            {
                ddlFilterDepartment.DataSource = employeeRepository.GetDepartments();
                ddlFilterDepartment.DataTextField = "DepartmentName";
                ddlFilterDepartment.DataValueField = "DepartmentID";
                ddlFilterDepartment.DataBind();

                if (ddlFilterDepartment.Items.FindByValue("") == null)
                {
                    ddlFilterDepartment.Items.Insert(0, new ListItem("Department", ""));
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("LoadDepartments error: {0}", ex.Message);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                DataTable employeesTable = employeeRepository.GetAllWithDepartment();

                lblTotalEmployees.Text = employeesTable.Rows.Count.ToString();
                lblActiveEmployees.Text = employeesTable.Select("Status = 'Active'").Length.ToString();
                lblInactiveEmployees.Text = employeesTable.Select("Status = 'Inactive'").Length.ToString();
                lblOnLeaveEmployees.Text = employeesTable.Select("Status = 'On Leave'").Length.ToString();

                ApplyFilters(employeesTable);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("LoadEmployees error: {0}", ex.Message);
                ShowMessage("Unable to load employees right now.", false);
            }
        }

        protected void btnSearchEmployees_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        protected void FilterEmployees(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void ApplyFilters(DataTable employeesTable)
        {
            DataView view = employeesTable.DefaultView;
            string filter = "";

            string search = (txtSearchEmployee.Text ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                string safeSearch = search
                    .Replace("'", "''")
                    .Replace("[", "[[]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]");

                filter =
                    "(EmployeeID LIKE '%" + safeSearch + "%' OR " +
                    "FullName LIKE '%" + safeSearch + "%' OR " +
                    "Email LIKE '%" + safeSearch + "%')";
            }

            int departmentId;
            if (!string.IsNullOrWhiteSpace(ddlFilterDepartment.SelectedValue) &&
                int.TryParse(ddlFilterDepartment.SelectedValue, out departmentId))
            {
                if (filter != "") filter += " AND ";
                filter += "DepartmentID = " + departmentId;
            }

            string selectedStatus = ddlFilterStatus.SelectedValue ?? string.Empty;
            if (selectedStatus == "Active" || selectedStatus == "Inactive" || selectedStatus == "On Leave")
            {
                if (filter != "") filter += " AND ";
                filter += "Status = '" + selectedStatus.Replace("'", "''") + "'";
            }

            view.RowFilter = filter;
            rptEmployees.DataSource = view;
            rptEmployees.DataBind();
            pnlNoEmployees.Visible = view.Count == 0;
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearchEmployee.Text = "";
            if (ddlFilterDepartment.Items.Count > 0) ddlFilterDepartment.SelectedIndex = 0;
            if (ddlFilterStatus.Items.Count > 0) ddlFilterStatus.SelectedIndex = 0;
            LoadEmployees();
        }

        protected void rptEmployees_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            bool isAdmin = AuthHelper.IsAdmin;
            HtmlTableCell actionCell = e.Item.FindControl("tdAction") as HtmlTableCell;
            if (actionCell != null)
            {
                actionCell.Visible = isAdmin;
            }

            if (!isAdmin)
            {
                return;
            }

            LinkButton deleteButton = e.Item.FindControl("btnDeleteEmployee") as LinkButton;
            if (deleteButton != null)
            {
                string rowEmployeeId = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "EmployeeID"));
                AuthenticatedUser currentUser = AuthHelper.CurrentUser;
                if (currentUser != null &&
                    !string.IsNullOrWhiteSpace(currentUser.EmployeeId) &&
                    string.Equals(rowEmployeeId, currentUser.EmployeeId, StringComparison.OrdinalIgnoreCase))
                {
                    deleteButton.Enabled = false;
                    deleteButton.CssClass = "employee-action-button employee-action-disabled";
                    deleteButton.ToolTip = "You cannot delete your own employee record";
                }
            }
        }

        protected void rptEmployees_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string employeeId = (Convert.ToString(e.CommandArgument) ?? string.Empty).Trim();

            if (e.CommandName == "EditEmployee")
            {
                if (!AuthHelper.IsAdmin)
                {
                    ShowMessage("Access denied: only administrators can edit employees.", false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(employeeId))
                {
                    ShowMessage("Invalid Employee ID.", false);
                    return;
                }

                Response.Redirect("AddEmployee.aspx?id=" + Server.UrlEncode(employeeId), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (e.CommandName == "DeleteEmployee")
            {
                if (!AuthHelper.IsAdmin)
                {
                    ShowMessage("Access denied: only administrators can delete or deactivate employees.", false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(employeeId))
                {
                    ShowMessage("Invalid Employee ID.", false);
                    return;
                }

                AuthenticatedUser currentUser = AuthHelper.CurrentUser;
                if (currentUser != null &&
                    !string.IsNullOrWhiteSpace(currentUser.EmployeeId) &&
                    string.Equals(employeeId, currentUser.EmployeeId, StringComparison.OrdinalIgnoreCase))
                {
                    ShowMessage("You cannot delete or deactivate your own currently logged-in employee record.", false);
                    return;
                }

                try
                {
                    Employee target = employeeRepository.GetById(employeeId);
                    if (target == null)
                    {
                        ShowMessage("Employee not found.", false);
                        LoadEmployees();
                        return;
                    }

                    hfDeleteEmployeeId.Value = target.EmployeeID;
                    lblDeleteConfirmMessage.Text = "Are you sure you want to delete <strong>" +
                        Server.HtmlEncode(target.FullName) + " (" + Server.HtmlEncode(target.EmployeeID) + ")</strong>?";
                    pnlDeleteConfirm.Visible = true;
                }
                catch (SqlException)
                {
                    ShowMessage("Unable to load employee details for confirmation right now.", false);
                }
            }
        }

        protected void btnCancelDelete_Click(object sender, EventArgs e)
        {
            hfDeleteEmployeeId.Value = string.Empty;
            lblDeleteConfirmMessage.Text = string.Empty;
            pnlDeleteConfirm.Visible = false;
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            string employeeId = (hfDeleteEmployeeId.Value ?? string.Empty).Trim();
            hfDeleteEmployeeId.Value = string.Empty;
            lblDeleteConfirmMessage.Text = string.Empty;
            pnlDeleteConfirm.Visible = false;

            if (!AuthHelper.IsAdmin)
            {
                ShowMessage("Access denied: only administrators can delete or deactivate employees.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                ShowMessage("Invalid Employee ID.", false);
                return;
            }

            AuthenticatedUser currentUser = AuthHelper.CurrentUser;
            if (currentUser != null &&
                !string.IsNullOrWhiteSpace(currentUser.EmployeeId) &&
                string.Equals(employeeId, currentUser.EmployeeId, StringComparison.OrdinalIgnoreCase))
            {
                ShowMessage("You cannot delete or deactivate your own currently logged-in employee record.", false);
                return;
            }

            try
            {
                Employee target = employeeRepository.GetById(employeeId);
                string displayLabel = target == null
                    ? employeeId
                    : target.FullName + " (" + target.EmployeeID + ")";

                EmployeeDeleteOutcome outcome = employeeRepository.DeleteOrDeactivate(employeeId);
                switch (outcome)
                {
                    case EmployeeDeleteOutcome.Deleted:
                        ShowMessage("Employee " + displayLabel + " was permanently deleted.", true);
                        break;

                    case EmployeeDeleteOutcome.Deactivated:
                        ShowMessage("Employee " + displayLabel + " has linked user or history records, so their profile and login account were safely deactivated.", true);
                        break;

                    case EmployeeDeleteOutcome.AlreadyInactive:
                        ShowMessage("Employee " + displayLabel + " has linked records and is already inactive.", false);
                        break;

                    default:
                        ShowMessage("Employee record not found.", false);
                        break;
                }

                LoadEmployees();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                System.Diagnostics.Trace.TraceError("Delete employee FK error: {0}", ex.Message);
                ShowMessage("Cannot permanently delete this employee because other system records depend on them.", false);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("Delete employee error: {0}", ex.Message);
                ShowMessage("Unable to delete employee right now.", false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            pnlEmployeeMessage.CssClass = isSuccess
                ? "employee-message-banner employee-message-success"
                : "employee-message-banner employee-message-error";
            pnlEmployeeMessage.Visible = true;
            lblEmployeeMessage.ForeColor = isSuccess ? Color.FromArgb(6, 95, 70) : Color.FromArgb(153, 27, 27);
            lblEmployeeMessage.Text = Server.HtmlEncode(message);
        }
    }
}
