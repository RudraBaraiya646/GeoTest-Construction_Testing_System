
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using GeoTest.Data;
using GeoTest.Helpers;
using GeoTest.Models;

namespace GeoTest.Pages.Application.Employees
{
    public partial class AddEmployee : System.Web.UI.Page
    {
        private readonly EmployeeRepository employeeRepository =
            new EmployeeRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Master is SiteMaster siteMaster)
            {
                siteMaster.ActiveNavigation = "Employees";
            }

            if (!AuthHelper.RequireAdmin(Response))
            {
                if (AuthHelper.IsAuthenticated)
                {
                    Response.StatusCode = 403;
                    Response.TrySkipIisCustomErrors = true;
                    pnlEmployeeForm.Visible = false;
                    pnlAccessDenied.Visible = true;
                }
                return;
            }

            pnlEmployeeForm.Visible = true;
            pnlAccessDenied.Visible = false;

            if (!IsPostBack)
            {
                LoadDepartments();
                LoadEmployeeForEdit();
            }
        }

        private void LoadDepartments()
        {
            try
            {
                ddlDepartment.DataSource = employeeRepository.GetDepartments();
                ddlDepartment.DataTextField = "DepartmentName";
                ddlDepartment.DataValueField = "DepartmentID";
                ddlDepartment.DataBind();

                ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", ""));
            }
            catch (SqlException)
            {
                ShowMessage("Unable to load departments.", false);
            }
        }

        private void LoadEmployeeForEdit()
        {
            string employeeId = (Request.QueryString["id"] ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(employeeId))
            {
                return;
            }

            try
            {
                Employee employee = employeeRepository.GetById(employeeId);
                if (employee == null)
                {
                    ShowMessage("Employee not found.", false);
                    return;
                }

                txtEmployeeId.Text = employee.EmployeeID;
                txtEmployeeId.ReadOnly = true;
                txtFullName.Text = employee.FullName;
                txtEmail.Text = employee.Email;
                txtPhone.Text = employee.Phone;
                txtDateOfJoining.Text = employee.JoiningDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                ListItem deptItem = ddlDepartment.Items.FindByValue(employee.DepartmentID.ToString(CultureInfo.InvariantCulture));
                if (deptItem != null)
                {
                    ddlDepartment.ClearSelection();
                    deptItem.Selected = true;
                }

                ListItem statusItem = ddlStatus.Items.FindByValue(employee.Status);
                if (statusItem != null)
                {
                    ddlStatus.ClearSelection();
                    statusItem.Selected = true;
                }
            }
            catch (SqlException)
            {
                ShowMessage("Unable to load employee details.", false);
            }
        }

        protected void valDateOfJoiningFuture_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime joiningDate;
            if (DateTime.TryParse(args.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out joiningDate))
            {
                args.IsValid = joiningDate.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void valDateOfBirth_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value))
            {
                args.IsValid = true;
                return;
            }

            DateTime birthDate;
            if (DateTime.TryParse(args.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                args.IsValid = birthDate.Date <= DateTime.Today;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin)
            {
                ShowMessage("Access denied: only administrators can add or edit employees.", false);
                return;
            }

            Page.Validate("AddEmployee");
            if (!Page.IsValid)
            {
                return;
            }

            string editId = (Request.QueryString["id"] ?? string.Empty).Trim();
            bool isEdit = !string.IsNullOrEmpty(editId);
            string employeeId = isEdit ? editId : (txtEmployeeId.Text ?? string.Empty).Trim();
            string fullName = (txtFullName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string rawPhone = (txtPhone.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(employeeId) || employeeId.Length > 50)
            {
                ShowMessage("Employee ID is required and cannot exceed 50 characters.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 50)
            {
                ShowMessage("Full name is required and cannot exceed 50 characters.", false);
                return;
            }

            if (!AuthHelper.IsValidEmail(email, 50))
            {
                ShowMessage("Please enter a valid email address (max 50 characters).", false);
                return;
            }

            string normalizedPhone = Regex.Replace(rawPhone, @"[\s-]+", "");
            if (normalizedPhone.StartsWith("+91") && normalizedPhone.Length == 13)
            {
                normalizedPhone = normalizedPhone.Substring(3);
            }
            else if (normalizedPhone.StartsWith("91") && normalizedPhone.Length == 12)
            {
                normalizedPhone = normalizedPhone.Substring(2);
            }

            if (!Regex.IsMatch(normalizedPhone, @"^[0-9]{10}$"))
            {
                ShowMessage("Please enter a valid 10-digit phone number (database phone column is 10 characters).", false);
                return;
            }

            int departmentId;
            if (!int.TryParse(ddlDepartment.SelectedValue, out departmentId))
            {
                ShowMessage("Please select a department.", false);
                return;
            }

            DateTime joiningDate;
            if (!DateTime.TryParse((txtDateOfJoining.Text ?? string.Empty).Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out joiningDate) ||
                joiningDate.Date > DateTime.Today)
            {
                ShowMessage("Please enter a valid joining date that is not in the future.", false);
                return;
            }

            string status = ddlStatus.SelectedValue ?? string.Empty;
            if (status != "Active" && status != "Inactive" && status != "On Leave")
            {
                ShowMessage("Please select a valid employee status.", false);
                return;
            }

            Employee employee = new Employee
            {
                EmployeeID = employeeId,
                DepartmentID = departmentId,
                FullName = fullName,
                Email = email,
                Phone = normalizedPhone,
                JoiningDate = joiningDate,
                Status = status
            };

            try
            {
                int result = isEdit
                    ? employeeRepository.Update(employee)
                    : employeeRepository.Insert(employee);

                if (result > 0)
                {
                    if (isEdit)
                    {
                        Response.Redirect("Employees.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }

                    ShowMessage("Employee added successfully!", true);
                    ClearForm();
                }
                else
                {
                    ShowMessage("Employee could not be saved.", false);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ShowMessage("Employee ID or Email already exists. Please use unique values.", false);
                }
                else if (ex.Number == 547)
                {
                    ShowMessage("Invalid department selected. Please select an existing department.", false);
                }
                else
                {
                    ShowMessage("Unable to save employee right now.", false);
                }
            }
            catch (Exception)
            {
                ShowMessage("Unable to save employee right now.", false);
            }
        }

        private void ClearForm()
        {
            txtEmployeeId.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAlternativePhone.Text = "";
            txtDateOfJoining.Text = "";
            txtDateOfBirth.Text = "";
            txtAddress.Text = "";
            txtQualification.Text = "";
            txtExperience.Text = "";
            txtSalary.Text = "";
            txtWorkLocation.Text = "";

            ddlDepartment.SelectedIndex = 0;
            ddlDesignation.SelectedIndex = 0;
            ddlEmploymentType.SelectedIndex = 0;
            ddlGender.SelectedIndex = 0;
            ddlBloodGroup.SelectedIndex = 0;
            ddlReportingManager.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblFormMessage.ForeColor = isSuccess ? Color.Green : Color.Red;
            lblFormMessage.Text = Server.HtmlEncode(message);
        }
    }
}
