<%@ Page Title="Employees"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Employees.aspx.cs"
    Inherits="GeoTest.Pages.Application.Employees.Employees" %>

<%@ MasterType VirtualPath="~/Site.Master" %>


<asp:Content
    ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/employees.css") %>"
          rel="stylesheet"
          type="text/css" />

</asp:Content>


<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <div class="employees-page-header">

        <h1>
            Employees
        </h1>

        <p>
            Manage and view employee information and roles.
        </p>

    </div>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="employees-page">


        <!-- =========================================
             ADD EMPLOYEE
        ========================================== -->

        <div class="employees-top-row">

            <a href="AddEmployee.aspx"
               class="add-employee-button">

                <i class="bi bi-plus"></i>

                Add Employees

            </a>

        </div>


        <!-- =========================================
             EMPLOYEE STATISTICS
        ========================================== -->

        <div class="employee-statistics">


            <!-- TOTAL EMPLOYEES -->

            <div class="employee-stat-card">

                <div class="employee-stat-icon employee-stat-icon-purple">

                    <i class="bi bi-people"></i>

                </div>

                <div class="employee-stat-content">

                    <span class="employee-stat-title">
                        Total Employees
                    </span>

                    <span class="employee-stat-number">
                        32
                    </span>

                </div>

            </div>


            <!-- ACTIVE EMPLOYEES -->

            <div class="employee-stat-card">

                <div class="employee-stat-icon employee-stat-icon-green">

                    <i class="bi bi-person-check"></i>

                </div>

                <div class="employee-stat-content">

                    <span class="employee-stat-title">
                        Active Employees
                    </span>

                    <span class="employee-stat-number employee-stat-number-green">
                        28
                    </span>

                </div>

            </div>


            <!-- ON LEAVE -->

            <div class="employee-stat-card">

                <div class="employee-stat-icon employee-stat-icon-orange">

                    <i class="bi bi-power"></i>

                </div>

                <div class="employee-stat-content">

                    <span class="employee-stat-title">
                        On Leave
                    </span>

                    <span class="employee-stat-number employee-stat-number-orange">
                        3
                    </span>

                </div>

            </div>


            <!-- INACTIVE EMPLOYEES -->

            <div class="employee-stat-card">

                <div class="employee-stat-icon employee-stat-icon-red">

                    <i class="bi bi-person-x"></i>

                </div>

                <div class="employee-stat-content">

                    <span class="employee-stat-title">
                        Inactive Employees
                    </span>

                    <span class="employee-stat-number employee-stat-number-red">
                        1
                    </span>

                </div>

            </div>


        </div>


        <!-- =========================================
             FILTER BAR
        ========================================== -->

        <div class="employee-filters">


            <!-- SEARCH -->

            <div class="employee-search">

                <i class="bi bi-search"></i>

                <input
                    type="text"
                    class="employee-search-input"
                    placeholder="Search employee by name, ID, email..." />

            </div>


            <!-- DEPARTMENT -->

            <select class="employee-filter">

                <option value="">
                    Department
                </option>

                <option value="Civil Engineering">
                    Civil Engineering
                </option>

                <option value="Laboratory">
                    Laboratory
                </option>

                <option value="Project Management">
                    Project Management
                </option>

                <option value="Quality Control">
                    Quality Control
                </option>

            </select>


            <!-- DESIGNATION -->

            <select class="employee-filter">

                <option value="">
                    Designation
                </option>

                <option value="Site Engineer">
                    Site Engineer
                </option>

                <option value="Lab Technician">
                    Lab Technician
                </option>

                <option value="Project Manager">
                    Project Manager
                </option>

                <option value="Quality Analyst">
                    Quality Analyst
                </option>

            </select>


            <!-- STATUS -->

            <select class="employee-filter">

                <option value="">
                    Status
                </option>

                <option value="Active">
                    Active
                </option>

                <option value="Inactive">
                    Inactive
                </option>

                <option value="On Leave">
                    On Leave
                </option>

            </select>


            <!-- CLEAR FILTERS -->

            <button
                type="button"
                class="clear-filters-button">

                <i class="bi bi-x"></i>

                Clear Filters

            </button>


        </div>


        <!-- =========================================
             EMPLOYEE TABLE
        ========================================== -->

        <div class="employee-table-container">

            <table class="employee-table">


                <thead>

                    <tr>

                        <th>
                            EMPLOYEE ID
                        </th>

                        <th>
                            NAME
                        </th>

                        <th>
                            DESIGNATION
                        </th>

                        <th>
                            PHONE
                        </th>

                        <th>
                            EMAIL
                        </th>

                        <th>
                            STATUS
                        </th>

                        <th>
                            ACTION
                        </th>

                    </tr>

                </thead>


                <tbody>


                    <!-- EMPLOYEE 001 -->

                    <tr>

                        <td class="employee-id">
                            EMP-001
                        </td>

                        <td>
                            Rahul Sharma
                        </td>

                        <td>
                            Site Engineer
                        </td>

                        <td>
                            9876543210
                        </td>

                        <td>
                            rahul@gmail.com
                        </td>

                        <td>

                            <span class="employee-status employee-status-active">
                                ACTIVE
                            </span>

                        </td>

                        <td>

                            <div class="employee-actions">

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-pencil"></i>

                                </button>

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- EMPLOYEE 002 -->

                    <tr>

                        <td class="employee-id">
                            EMP-002
                        </td>

                        <td>
                            Priya Patel
                        </td>

                        <td>
                            Lab Technician
                        </td>

                        <td>
                            9876543221
                        </td>

                        <td>
                            priya@gmail.com
                        </td>

                        <td>

                            <span class="employee-status employee-status-active">
                                ACTIVE
                            </span>

                        </td>

                        <td>

                            <div class="employee-actions">

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-pencil"></i>

                                </button>

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- EMPLOYEE 003 -->

                    <tr>

                        <td class="employee-id">
                            EMP-003
                        </td>

                        <td>
                            Amit Kumar
                        </td>

                        <td>
                            Project Manager
                        </td>

                        <td>
                            9876543232
                        </td>

                        <td>
                            amit@gmail.com
                        </td>

                        <td>

                            <span class="employee-status employee-status-active">
                                ACTIVE
                            </span>

                        </td>

                        <td>

                            <div class="employee-actions">

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-pencil"></i>

                                </button>

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- EMPLOYEE 004 -->

                    <tr>

                        <td class="employee-id">
                            EMP-004
                        </td>

                        <td>
                            Neha Singh
                        </td>

                        <td>
                            Quality Analyst
                        </td>

                        <td>
                            9876543243
                        </td>

                        <td>
                            neha@gmail.com
                        </td>

                        <td>

                            <span class="employee-status employee-status-active">
                                ACTIVE
                            </span>

                        </td>

                        <td>

                            <div class="employee-actions">

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-pencil"></i>

                                </button>

                                <button
                                    type="button"
                                    class="employee-action-button">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                </tbody>

            </table>

        </div>


    </div>

</asp:Content>