<%@ Page Title="Employees" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Employees.aspx.cs" Inherits="GeoTest.Pages.Application.Employees.Employees" %>

    <%@ MasterType VirtualPath="~/Site.Master" %>

        <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
            <link href="<%= ResolveUrl("~/Content/GeoTest/employees.css?v=202611304") %>"
            rel="stylesheet"
            type="text/css" />
        </asp:Content>

        <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">
            <div class="employees-page-header">
                <h1>Employees</h1>
                <p>Manage and view employee information and roles.</p>
            </div>
        </asp:Content>

        <asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

            <div class="employees-page">

                <!-- ADD EMPLOYEE -->
                <div class="employees-top-row">
                    <asp:HyperLink ID="lnkAddEmployee" runat="server"
                        NavigateUrl="~/Pages/Application/Employees/AddEmployee.aspx" CssClass="add-employee-button">
                        <i class="bi bi-plus"></i>
                        Add Employees
                    </asp:HyperLink>
                </div>

                <!-- EMPLOYEE STATISTICS -->
                <div class="employee-statistics">

                    <div class="employee-stat-card">
                        <div class="employee-stat-icon employee-stat-icon-purple">
                            <i class="bi bi-people"></i>
                        </div>
                        <div class="employee-stat-content">
                            <span class="employee-stat-title">Total Employees</span>
                            <asp:Label ID="lblTotalEmployees" runat="server" CssClass="employee-stat-number" Text="0" />
                        </div>
                    </div>

                    <div class="employee-stat-card">
                        <div class="employee-stat-icon employee-stat-icon-green">
                            <i class="bi bi-person-check"></i>
                        </div>
                        <div class="employee-stat-content">
                            <span class="employee-stat-title">Active Employees</span>
                            <asp:Label ID="lblActiveEmployees" runat="server"
                                CssClass="employee-stat-number employee-stat-number-green" Text="0" />
                        </div>
                    </div>

                    <div class="employee-stat-card">
                        <div class="employee-stat-icon employee-stat-icon-orange">
                            <i class="bi bi-power"></i>
                        </div>
                        <div class="employee-stat-content">
                            <span class="employee-stat-title">On Leave</span>
                            <asp:Label ID="lblOnLeaveEmployees" runat="server"
                                CssClass="employee-stat-number employee-stat-number-orange" Text="0" />
                        </div>
                    </div>

                    <div class="employee-stat-card">
                        <div class="employee-stat-icon employee-stat-icon-red">
                            <i class="bi bi-person-x"></i>
                        </div>
                        <div class="employee-stat-content">
                            <span class="employee-stat-title">Inactive Employees</span>
                            <asp:Label ID="lblInactiveEmployees" runat="server"
                                CssClass="employee-stat-number employee-stat-number-red" Text="0" />
                        </div>
                    </div>

                </div>

                <!-- FILTER BAR -->
                <div class="employee-filters">

                    <div class="employee-search">
                        <i class="bi bi-search"></i>
                        <asp:TextBox ID="txtSearchEmployee" runat="server" CssClass="employee-search-input"
                            placeholder="Search employee by name, ID, email..." />
                    </div>

                    <asp:DropDownList ID="ddlFilterDepartment" runat="server" CssClass="employee-filter"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="Department" Value="" />
                    </asp:DropDownList>

                    <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="employee-filter">
                        <asp:ListItem Text="Status" Value="" />
                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="On Leave" Value="On Leave" />
                        <asp:ListItem Text="Inactive" Value="Inactive" />
                    </asp:DropDownList>

                    <!-- FILTER & CLEAR FILTERS -->
                    <div class="employee-filter-actions">
                        <asp:Button ID="btnSearchEmployees" runat="server" Text="Filter" CssClass="filter-apply-button"
                            CausesValidation="false" OnClick="btnSearchEmployees_Click" />

                        <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters"
                            CssClass="clear-filters-button" CausesValidation="false" OnClick="btnClearFilters_Click" />
                    </div>

                </div>

                <asp:Panel ID="pnlEmployeeMessage" runat="server" Visible="false" CssClass="employee-message-banner">
                    <asp:Label ID="lblEmployeeMessage" runat="server" EnableViewState="false" />
                </asp:Panel>

                <!-- EMPLOYEE TABLE -->
                <div class="employee-table-container">

                    <table class="employee-table">

                        <thead>
                            <tr>
                                <th>EMPLOYEE ID</th>
                                <th>NAME</th>
                                <th>DEPARTMENT</th>
                                <th>PHONE</th>
                                <th>EMAIL</th>
                                <th>JOINING DATE</th>
                                <th>STATUS</th>
                                <th id="thAction" runat="server">ACTION</th>
                            </tr>
                        </thead>

                        <tbody>

                            <asp:Repeater ID="rptEmployees" runat="server" OnItemCommand="rptEmployees_ItemCommand"
                                OnItemDataBound="rptEmployees_ItemDataBound">

                                <ItemTemplate>
                                    <tr>

                                        <td class="employee-id">
                                            <%#: Eval("EmployeeID") %>
                                        </td>

                                        <td>
                                            <%#: Eval("FullName") %>
                                        </td>

                                        <td>
                                            <%#: Eval("DepartmentName") %>
                                        </td>

                                        <td>
                                            <%#: Eval("Phone") %>
                                        </td>

                                        <td>
                                            <%#: Eval("Email") %>
                                        </td>

                                        <td>
                                            <%#: Eval("JoiningDate", "{0:dd-MM-yyyy}" ) %>
                                        </td>

                                        <td>
                                            <span class='<%# Convert.ToString(Eval("Status")) == "Active"
                                        ? "employee-status employee-status-active"
                                        : (Convert.ToString(Eval("Status")) == "On Leave"
                                            ? "employee-status employee-status-leave"
                                            : "employee-status employee-status-inactive") %>'>
                                                <%#: Eval("Status") %>
                                            </span>
                                        </td>

                                        <td id="tdAction" runat="server">
                                            <div class="employee-actions">

                                                <asp:LinkButton ID="btnEditEmployee" runat="server"
                                                    CssClass="employee-action-button" CommandName="EditEmployee"
                                                    CommandArgument='<%# Eval("EmployeeID") %>' CausesValidation="false"
                                                    ToolTip="Edit Employee">

                                                    <i class="bi bi-pencil"></i>
                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnChangeStatus" runat="server"
                                                    CssClass="employee-action-button employee-action-status" CommandName="ChangeStatus"
                                                    CommandArgument='<%# Eval("EmployeeID") %>' CausesValidation="false"
                                                    ToolTip="Change Employee Status">

                                                    <i class="bi bi-arrow-repeat"></i>
                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnDeleteEmployee" runat="server"
                                                    CssClass="employee-action-button employee-action-delete"
                                                    CommandName="DeleteEmployee"
                                                    CommandArgument='<%# Eval("EmployeeID") %>' CausesValidation="false"
                                                    ToolTip="Delete Employee Permanently">

                                                    <i class="bi bi-trash"></i>
                                                </asp:LinkButton>

                                            </div>
                                        </td>

                                    </tr>
                                </ItemTemplate>

                            </asp:Repeater>

                        </tbody>
                    </table>

                    <!-- EMPTY MESSAGE -->
                    <asp:Panel ID="pnlNoEmployees" runat="server" Visible="false">
                        <div style="text-align:center; padding:30px;">
                            <i class="bi bi-people" style="font-size:32px;"></i>
                            <p>No employees found.</p>
                        </div>
                    </asp:Panel>

                    <!-- CHANGE STATUS MODAL -->
                    <asp:Panel ID="pnlStatusConfirm" runat="server" Visible="false" CssClass="confirm-modal-backdrop">
                        <div class="confirm-modal-card" role="dialog" aria-modal="true" aria-labelledby="confirmStatusHeading">
                            <div class="confirm-modal-header">
                                <div class="confirm-modal-icon confirm-modal-icon-blue">
                                    <i class="bi bi-person-gear"></i>
                                </div>
                                <div>
                                    <h3 id="confirmStatusHeading">Change Employee Status</h3>
                                    <p class="confirm-modal-subtitle">Activate, deactivate, or update availability status.</p>
                                </div>
                            </div>

                            <asp:HiddenField ID="hfStatusEmployeeId" runat="server" />

                            <p class="confirm-modal-body">
                                <asp:Label ID="lblStatusConfirmMessage" runat="server" />
                            </p>

                            <div class="status-modal-field">
                                <label for="ddlModalStatus">New Status</label>
                                <asp:DropDownList ID="ddlModalStatus" runat="server" CssClass="employee-filter status-modal-select">
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                    <asp:ListItem Text="On Leave" Value="On Leave" />
                                </asp:DropDownList>
                            </div>

                            <p class="confirm-modal-note">
                                Setting an employee to Inactive also disables their login account until reactivated.
                            </p>

                            <div class="confirm-modal-actions">
                                <asp:Button ID="btnCancelStatus" runat="server" Text="Cancel"
                                    CssClass="confirm-btn-cancel" CausesValidation="false"
                                    OnClick="btnCancelStatus_Click" />

                                <asp:Button ID="btnConfirmStatus" runat="server" Text="Update Status"
                                    CssClass="confirm-btn-primary" CausesValidation="false"
                                    OnClick="btnConfirmStatus_Click" />
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- DELETE CONFIRMATION MODAL -->
                    <asp:Panel ID="pnlDeleteConfirm" runat="server" Visible="false" CssClass="confirm-modal-backdrop">
                        <div class="confirm-modal-card" role="dialog" aria-modal="true"
                            aria-labelledby="confirmDeleteHeading">
                            <div class="confirm-modal-header">
                                <div class="confirm-modal-icon">
                                    <i class="bi bi-exclamation-triangle-fill"></i>
                                </div>
                                <div>
                                    <h3 id="confirmDeleteHeading">Confirm Permanent Deletion</h3>
                                    <p class="confirm-modal-subtitle">This permanently removes the employee record.</p>
                                </div>
                            </div>

                            <asp:HiddenField ID="hfDeleteEmployeeId" runat="server" />

                            <p class="confirm-modal-body">
                                <asp:Label ID="lblDeleteConfirmMessage" runat="server" />
                            </p>

                            <p class="confirm-modal-note">
                                Warning: Permanent deletion cannot be undone. If the employee has linked user accounts, inventory transactions, or reports, deletion will be blocked to protect database integrity.
                            </p>

                            <div class="confirm-modal-actions">
                                <asp:Button ID="btnCancelDelete" runat="server" Text="Cancel"
                                    CssClass="confirm-btn-cancel" CausesValidation="false"
                                    OnClick="btnCancelDelete_Click" />

                                <asp:Button ID="btnConfirmDelete" runat="server" Text="Delete Permanently"
                                    CssClass="confirm-btn-danger" CausesValidation="false"
                                    OnClick="btnConfirmDelete_Click" />
                            </div>
                        </div>
                    </asp:Panel>

                </div>

            </div>

        </asp:Content>