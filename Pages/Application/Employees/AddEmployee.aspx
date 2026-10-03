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

        <h1>
            Add Employee
        </h1>

    </div>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="add-employee-page">


        <div class="employee-form-card">


            <!-- =========================================
                 FORM CARD HEADER
            ========================================== -->

            <div class="employee-form-header">

                <h2>
                    Employee Information
                </h2>

                <p>
                    Enter the details of the employee to add in the system.
                </p>

            </div>


            <!-- =========================================
                 FORM
            ========================================== -->

            <div class="employee-form-body">


                <!-- ROW 1 -->

                <div class="form-row">


                    <!-- FULL NAME -->

                    <div class="form-group">

                        <label>
                            Full Name<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtFullName"
                            runat="server"
                            CssClass="form-input"
                            placeholder="e.g. Rudra Baraiya">
                        </asp:TextBox>

                    </div>


                    <!-- EMPLOYEE ID -->

                    <div class="form-group">

                        <label>
                            Employee ID<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtEmployeeId"
                            runat="server"
                            CssClass="form-input"
                            placeholder="e.g. EMP-001">
                        </asp:TextBox>

                    </div>


                    <!-- DESIGNATION -->

                    <div class="form-group">

                        <label>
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

                    </div>


                </div>


                <!-- ROW 2 -->

                <div class="form-row">


                    <!-- DEPARTMENT -->

                    <div class="form-group">

                        <label>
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

                    </div>


                    <!-- DATE OF JOINING -->

                    <div class="form-group">

                        <label>
                            Date of Joining<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtDateOfJoining"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Date">
                        </asp:TextBox>

                    </div>


                    <!-- EMPLOYMENT TYPE -->

                    <div class="form-group">

                        <label>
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

                        <label>
                            Email Address<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Email"
                            placeholder="rudra@gmail.com">
                        </asp:TextBox>

                    </div>


                    <!-- PHONE -->

                    <div class="form-group">

                        <label>
                            Phone Number<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtPhone"
                            runat="server"
                            CssClass="form-input"
                            placeholder="+91 XXXXXXXXXX">
                        </asp:TextBox>

                    </div>


                    <!-- ALTERNATIVE PHONE -->

                    <div class="form-group">

                        <label>
                            Alternative Phone
                        </label>

                        <asp:TextBox
                            ID="txtAlternativePhone"
                            runat="server"
                            CssClass="form-input"
                            placeholder="Optional">
                        </asp:TextBox>

                    </div>


                </div>


                <!-- ROW 4 -->

                <div class="form-row">


                    <!-- DATE OF BIRTH -->

                    <div class="form-group">

                        <label>
                            Date of Birth
                        </label>

                        <asp:TextBox
                            ID="txtDateOfBirth"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Date">
                        </asp:TextBox>

                    </div>


                    <!-- GENDER -->

                    <div class="form-group">

                        <label>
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

                        <label>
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

                            <asp:ListItem
                                Text="A+"
                                Value="A+">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="A-"
                                Value="A-">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="B+"
                                Value="B+">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="B-"
                                Value="B-">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="AB+"
                                Value="AB+">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="AB-"
                                Value="AB-">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="O+"
                                Value="O+">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="O-"
                                Value="O-">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>


                </div>


                <!-- ROW 5 -->

                <div class="form-row">


                    <!-- ADDRESS -->

                    <div class="form-group form-group-full">

                        <label>
                            Address<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtAddress"
                            runat="server"
                            CssClass="form-input"
                            placeholder="Complete residential address">
                        </asp:TextBox>

                    </div>


                </div>


                <!-- ROW 6 -->

                <div class="form-row">


                    <!-- QUALIFICATION -->

                    <div class="form-group">

                        <label>
                            Qualification<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtQualification"
                            runat="server"
                            CssClass="form-input"
                            placeholder="e.g. M.Sc. Geology">
                        </asp:TextBox>

                    </div>


                    <!-- EXPERIENCE -->

                    <div class="form-group">

                        <label>
                            Experience (Years)<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtExperience"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Number"
                            placeholder="0">
                        </asp:TextBox>

                    </div>


                    <!-- SALARY -->

                    <div class="form-group">

                        <label>
                            Salary (₹)<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtSalary"
                            runat="server"
                            CssClass="form-input"
                            TextMode="Number"
                            placeholder="Annual compensation">
                        </asp:TextBox>

                    </div>


                </div>


                <!-- ROW 7 -->

                <div class="form-row">


                    <!-- REPORTING MANAGER -->

                    <div class="form-group">

                        <label>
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

                    </div>


                    <!-- WORK LOCATION -->

                    <div class="form-group">

                        <label>
                            Work Location<span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtWorkLocation"
                            runat="server"
                            CssClass="form-input"
                            placeholder="Rajkot">
                        </asp:TextBox>

                    </div>


                    <!-- STATUS -->

                    <div class="form-group">

                        <label>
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


            <!-- =========================================
                 FOOTER BUTTONS
            ========================================== -->

            <div class="employee-form-footer">


                <a href="Employees.aspx"
                   class="back-button">

                    Back

                </a>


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
                        postbackurl="Employees.aspx"/>

                </div>


            </div>


        </div>


    </div>

</asp:Content>