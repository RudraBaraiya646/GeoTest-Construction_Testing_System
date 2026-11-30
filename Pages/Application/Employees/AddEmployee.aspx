<%@ Page Title="Add Employee"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddEmployee.aspx.cs"
    Inherits="GeoTest.Pages.Application.Employees.AddEmployee" %>

<asp:Content
    ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/add-employee.css") %>"
          rel="stylesheet"
          type="text/css" />

</asp:Content>


<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <div class="add-employee-header">
        <h1>Add Employee</h1>
    </div>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="add-employee-page">

        <asp:Panel ID="pnlAccessDenied" runat="server" Visible="false" CssClass="employee-form-card">
            <div class="employee-form-header">
                <h2>Access Denied</h2>
                <p>Administrator privileges are required to add or edit employees.</p>
            </div>
            <div class="employee-form-footer">
                <div class="employee-footer-actions">
                    <a href="Employees.aspx" class="cancel-button">Back to Employees</a>
                    <a href="../Dashboard/Dashboard.aspx" class="save-employee-button">Go to Dashboard</a>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlEmployeeForm" runat="server" CssClass="employee-form-card">

            <!-- FORM HEADER -->

            <div class="employee-form-header">

                <h2>Employee Information</h2>

                <p>
                    Enter the details of the employee to add in the system.
                </p>

            </div>


            <!-- VALIDATION SUMMARY -->

        <asp:ValidationSummary
            ID="vsAddEmployee"
            runat="server"
            ValidationGroup="AddEmployee"
            CssClass="employee-validation-summary"
            HeaderText="Please correct the following:"
            DisplayMode="BulletList"
            ShowSummary="false"
            ShowMessageBox="false" />


            <!-- FORM MESSAGE -->

            <asp:Label
                ID="lblFormMessage"
                runat="server"
                CssClass="employee-form-message" />


            <!-- FORM BODY -->

            <div class="employee-form-body">


                <!-- ROW 1 -->

                <div class="form-row">

                    <!-- FULL NAME -->

                    <div class="form-group">

                        <label for="txtFullName">
                            Full Name<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtFullName"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="100"
                            placeholder="e.g. Rudra Baraiya">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valFullName"
                            runat="server"
                            ControlToValidate="txtFullName"
                            ErrorMessage="Please enter the full name."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>


                    <!-- EMPLOYEE ID -->

                    <div class="form-group">

                        <label for="txtEmployeeId">
                            Employee ID<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtEmployeeId"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="20"
                            placeholder="e.g. EMP-001">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valEmployeeId"
                            runat="server"
                            ControlToValidate="txtEmployeeId"
                            ErrorMessage="Please enter the employee ID."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>





                    <!-- DESIGNATION -->

                    <div class="form-group">

                        <label for="ddlDesignation">
                            Designation<span>*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlDesignation"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Select designation"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Site Engineer"
                                Value="Site Engineer">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Lab Technician"
                                Value="Lab Technician">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Project Manager"
                                Value="Project Manager">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Quality Analyst"
                                Value="Quality Analyst">
                            </asp:ListItem>

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valDesignation"
                            runat="server"
                            ControlToValidate="ddlDesignation"
                            InitialValue=""
                            ErrorMessage="Please select a designation."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>

                </div>


                <!-- ROW 2 -->

                <div class="form-row">

                    <!-- DEPARTMENT -->

                    <div class="form-group">

                        <label for="ddlDepartment">
                            Department<span>*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlDepartment"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Select department"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Civil Engineering"
                                Value="Civil Engineering">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Laboratory"
                                Value="Laboratory">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Project Management"
                                Value="Project Management">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Quality Control"
                                Value="Quality Control">
                            </asp:ListItem>

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valDepartment"
                            runat="server"
                            ControlToValidate="ddlDepartment"
                            InitialValue=""
                            ErrorMessage="Please select a department."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>


                    <!-- DATE OF JOINING -->

                    <div class="form-group">

                        <label for="txtDateOfJoining">
                            Date of Joining<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtDateOfJoining"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Date">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valDateOfJoining"
                            runat="server"
                            ControlToValidate="txtDateOfJoining"
                            ErrorMessage="Please select the date of joining."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                        <asp:CustomValidator
                            ID="valDateOfJoiningFuture"
                            runat="server"
                            ControlToValidate="txtDateOfJoining"
                            ErrorMessage="Date of joining cannot be in the future."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee"
                            OnServerValidate="valDateOfJoiningFuture_ServerValidate">
                        </asp:CustomValidator>

                    </div>


                    <!-- EMPLOYMENT TYPE -->

                    <div class="form-group">

                        <label for="ddlEmploymentType">
                            Employment Type<span>*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlEmploymentType"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Full-time"
                                Value="Full-time">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Part-time"
                                Value="Part-time">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Contract"
                                Value="Contract">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Intern"
                                Value="Intern">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>

                </div>


                <!-- ROW 3 -->

                <div class="form-row">

                    <!-- EMAIL -->

                    <div class="form-group">

                        <label for="txtEmail">
                            Email Address<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Email"
                            MaxLength="100"
                            placeholder="rudra@gmail.com">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ErrorMessage="Please enter the email address."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="valEmailFormat"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Please enter a valid email address."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RegularExpressionValidator>

                    </div>


                    <!-- PHONE -->

                    <div class="form-group">

                        <label for="txtPhone">
                            Phone Number<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtPhone"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="15"
                            placeholder="+91 XXXXXXXXXX">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valPhone"
                            runat="server"
                            ControlToValidate="txtPhone"
                            ErrorMessage="Please enter the phone number."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="valPhoneFormat"
                            runat="server"
                            ControlToValidate="txtPhone"
                            ValidationExpression="^\+?[0-9\s-]{10,15}$"
                            ErrorMessage="Enter a valid phone number."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RegularExpressionValidator>

                    </div>


                    <!-- ALTERNATIVE PHONE -->

                    <div class="form-group">

                        <label for="txtAlternativePhone">
                            Alternative Phone
                        </label>

                        <asp:TextBox
                            ID="txtAlternativePhone"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="15"
                            placeholder="Optional">
                        </asp:TextBox>

                        <asp:RegularExpressionValidator
                            ID="valAlternativePhoneFormat"
                            runat="server"
                            ControlToValidate="txtAlternativePhone"
                            ValidationExpression="^\+?[0-9\s-]{10,15}$"
                            ErrorMessage="Enter a valid alternative phone number."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RegularExpressionValidator>

                    </div>

                </div>


                <!-- ROW 4 -->

                <div class="form-row">

                    <!-- DATE OF BIRTH -->

                    <div class="form-group">

                        <label for="txtDateOfBirth">
                            Date of Birth
                        </label>

                        <asp:TextBox
                            ID="txtDateOfBirth"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Date">
                        </asp:TextBox>

                        <asp:CustomValidator
                            ID="valDateOfBirth"
                            runat="server"
                            ControlToValidate="txtDateOfBirth"
                            ErrorMessage="Date of birth cannot be in the future."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee"
                            OnServerValidate="valDateOfBirth_ServerValidate">
                        </asp:CustomValidator>

                    </div>


                    <!-- GENDER -->

                    <div class="form-group">

                        <label for="ddlGender">
                            Gender
                        </label>

                        <asp:DropDownList
                            ID="ddlGender"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Select gender"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Male"
                                Value="Male">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Female"
                                Value="Female">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Other"
                                Value="Other">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>


                    <!-- BLOOD GROUP -->

                    <div class="form-group">

                        <label for="ddlBloodGroup">
                            Blood Group
                        </label>

                        <asp:DropDownList
                            ID="ddlBloodGroup"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Select blood group"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem Text="A+" Value="A+" />
                            <asp:ListItem Text="A-" Value="A-" />
                            <asp:ListItem Text="B+" Value="B+" />
                            <asp:ListItem Text="B-" Value="B-" />
                            <asp:ListItem Text="AB+" Value="AB+" />
                            <asp:ListItem Text="AB-" Value="AB-" />
                            <asp:ListItem Text="O+" Value="O+" />
                            <asp:ListItem Text="O-" Value="O-" />

                        </asp:DropDownList>

                    </div>

                </div>


                <!-- ROW 5 -->

                <div class="form-row">

                    <!-- ADDRESS -->

                    <div class="form-group form-group-full">

                        <label for="txtAddress">
                            Address<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtAddress"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="250"
                            placeholder="Complete residential address">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valAddress"
                            runat="server"
                            ControlToValidate="txtAddress"
                            ErrorMessage="Please enter the address."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>

                </div>


                <!-- ROW 6 -->

                <div class="form-row">

                    <!-- QUALIFICATION -->

                    <div class="form-group">

                        <label for="txtQualification">
                            Qualification<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtQualification"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="100"
                            placeholder="e.g. M.Sc. Geology">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valQualification"
                            runat="server"
                            ControlToValidate="txtQualification"
                            ErrorMessage="Please enter the qualification."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>


                    <!-- EXPERIENCE -->

                    <div class="form-group">

                        <label for="txtExperience">
                            Experience (Years)<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtExperience"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Number"
                            min="0"
                            step="1"
                            MaxLength="3"
                            placeholder="0">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valExperience"
                            runat="server"
                            ControlToValidate="txtExperience"
                            ErrorMessage="Please enter the experience."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                        <asp:RangeValidator
                            ID="valExperienceRange"
                            runat="server"
                            ControlToValidate="txtExperience"
                            MinimumValue="0"
                            MaximumValue="100"
                            Type="Integer"
                            ErrorMessage="Experience must be between 0 and 100 years."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RangeValidator>

                    </div>


                    <!-- SALARY -->

                    <div class="form-group">

                        <label for="txtSalary">
                            Salary (₹)<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtSalary"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Number"
                            min="0"
                            step="1"
                            MaxLength="10"
                            placeholder="Annual compensation">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valSalary"
                            runat="server"
                            ControlToValidate="txtSalary"
                            ErrorMessage="Please enter the salary."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                        <asp:RangeValidator
                            ID="valSalaryRange"
                            runat="server"
                            ControlToValidate="txtSalary"
                            MinimumValue="0"
                            MaximumValue="100000000"
                            Type="Double"
                            ErrorMessage="Salary must be between ₹0 and ₹100000000."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RangeValidator>

                    </div>

                </div>


                <!-- ROW 7 -->

                <div class="form-row">

                    <!-- REPORTING MANAGER -->

                    <div class="form-group">

                        <label for="ddlReportingManager">
                            Reporting Manager<span>*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlReportingManager"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Select manager"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Garvi Jagani"
                                Value="Garvi Jagani">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Rahul Sharma"
                                Value="Rahul Sharma">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Priya Patel"
                                Value="Priya Patel">
                            </asp:ListItem>

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valReportingManager"
                            runat="server"
                            ControlToValidate="ddlReportingManager"
                            InitialValue=""
                            ErrorMessage="Please select a reporting manager."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>


                    <!-- WORK LOCATION -->

                    <div class="form-group">

                        <label for="txtWorkLocation">
                            Work Location<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtWorkLocation"
                            runat="server"
                            CssClass="form-input"
                            MaxLength="100"
                            placeholder="Rajkot">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="valWorkLocation"
                            runat="server"
                            ControlToValidate="txtWorkLocation"
                            ErrorMessage="Please enter the work location."
                            CssClass="form-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddEmployee">
                        </asp:RequiredFieldValidator>

                    </div>


                    <!-- STATUS -->

                    <div class="form-group">

                        <label for="ddlStatus">
                            Status<span>*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlStatus"
                            runat="server"
                            CssClass="form-input form-select">

                            <asp:ListItem
                                Text="Active"
                                Value="Active">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Inactive"
                                Value="Inactive">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="On Leave"
                                Value="On Leave">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>

                </div>


            </div>


            <!-- FORM FOOTER -->

            <div class="employee-form-footer">

                


                <div class="employee-footer-actions">

                    <a href="Employees.aspx"
                       class="cancel-button">
                        Cancel
                    </a>


                    <asp:Button
                        ID="btnSaveEmployee"
                        runat="server"
                        Text="Save Employee"
                        CssClass="save-employee-button"
                        CausesValidation="true"
                        ValidationGroup="AddEmployee"
                        OnClick="btnSaveEmployee_Click" />

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>