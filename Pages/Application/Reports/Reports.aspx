<%@ Page Title="Reports"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Reports.aspx.cs"
    Inherits="GeoTest.Pages.Application.Reports.Reports" %>

<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content
    ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/reports.css") %>"
        rel="stylesheet"
        type="text/css" />

</asp:Content>

<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <div class="reports-page-header">
        <h1>Reports</h1>

        <p>Manage and track your reports </p>
    </div>

</asp:Content>

<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="reports-page">


        <asp:Button
            ID="btnGenerateReport"
            runat="server"
            Text="+  Generate Report"
            CssClass="generate-report-button"
            PostBackUrl="~/Pages/Application/Reports/GenerateReport.aspx" />

        <!-- FILTERS -->

        <div class="reports-filters">

            <div class="report-filter-group">
                <label for="categoryFilter">CATEGORY</label>

                <select id="categoryFilter"
                    runat="server"
                    class="report-filter">

                    <option value="">All Categories</option>
                    <option value="Machines">All Machines</option>
                    <option value="Employees">All Departments</option>
                    <option value="Inventory">All Items</option>

                </select>
            </div>

            <div class="report-filter-group">
                <label for="typeFilter">REPORT TYPE</label>

                <select id="typeFilter"
                    runat="server"
                    class="report-filter">

                    <option value="">All Types</option>
                    <option value="Calibration">Calibration</option>
                    <option value="Usage">Usage</option>
                    <option value="Employee">Employee</option>
                    <option value="Inventory">Inventory</option>
                    <option value="Maintenance">Maintenance</option>

                </select>
            </div>

            <div class="report-filter-group">
                <label>DATE RANGE</label>

                <div class="report-date-range">

                    <i class="bi bi-calendar-event"></i>

                    <input
                        type="date"
                        id="startDate"
                        runat="server"
                        class="report-date-input"
                        value="2024-05-01"
                        aria-label="Start date" />

                    <span class="date-separator">–</span>

                    <input
                        type="date"
                        id="endDate"
                        runat="server"
                        class="report-date-input"
                        value="2024-05-31"
                        aria-label="End date" />

                </div>
            </div>

            <asp:Button
                ID="btnResetFilters"
                runat="server"
                CssClass="report-reset-button"
                Text="Reset"
                CausesValidation="false"
                OnClick="btnResetFilters_Click" />

        </div>



        <!-- REPORTS LIST -->

        <div class="reports-table-container">



            <div class="reports-table-scroll">

                <table class="reports-table">

                    <thead>
                        <tr>
                            <th>REPORT NAME</th>
                            <th>REPORT TYPE</th>
                            <th>CATEGORY</th>
                            <th>DATE RANGE</th>
                            <th>GENERATED ON</th>
                            <th>ACTIONS</th>
                        </tr>
                    </thead>

                    <tbody>

                        <tr>
                            <td class="report-name" >MACHINE CALIBRATION REPORT </td>
                            <td>Calibration</td>
                            <td>All Machines</td>
                            <td>01-05-2024 – 31-05-2024</td>
                            <td>31-05-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="report-name" >MACHINE USAGE REPORT</td>
                            <td>Usage</td>
                            <td>Concrete Testing</td>
                            <td>01-05-2024 – 31-05-2024</td>
                            <td>31-05-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="report-name" >EMPLOYEE SUMMRY REPORT</td>
                            <td>Employee</td>
                            <td>All Departments</td>
                            <td>01-04-2024 – 30-04-2024</td>
                            <td>30-04-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="report-name">INVENTORY REPORT</td>
                            <td>Inventory</td>
                            <td>All Items</td>
                            <td>01-05-2024 – 31-05-2024</td>
                            <td>30-05-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="report-name">CALIBRATION DUE REPORT</td>
                            <td>Calibration</td>
                            <td>All Machines</td>
                            <td>01-06-2024 – 30-06-2024</td>
                            <td>30-05-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <td class="report-name">MAINTENANCE REPORT</td>
                            <td>Maintenance</td>
                            <td>All Machines</td>
                            <td>01-05-2024 – 31-05-2024</td>
                            <td>29-05-2024</td>
                            <td>
                                <div class="report-actions">
                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="Download report">
                                        <i class="bi bi-download"></i>
                                    </button>

                                    <button type="button"
                                        class="report-action-button"
                                        aria-label="More actions">
                                        <i class="bi bi-three-dots-vertical"></i>
                                    </button>
                                </div>
                            </td>
                        </tr>

                    </tbody>

                </table>

            </div>

        </div>

    </div>

</asp:Content>
