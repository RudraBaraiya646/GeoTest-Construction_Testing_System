<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Reports.aspx.cs" Inherits="GeoTest.Pages.Application.Reports.Reports" %>

    <%@ MasterType VirtualPath="~/Site.Master" %>

        <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">

            <link href="<%= ResolveUrl("~/Content/GeoTest/reports.css?v=202611304") %>"
            rel="stylesheet"
            type="text/css" />

        </asp:Content>

        <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

            <div class="reports-page-header">
                <h1>Reports</h1>

                <p>Manage and track your reports </p>
            </div>

        </asp:Content>

        <asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

            <div class="reports-page">


                <asp:Button ID="btnGenerateReport" runat="server" Text="+  Generate Report"
                    CssClass="generate-report-button" PostBackUrl="~/Pages/Application/Reports/GenerateReport.aspx" />

                <!-- FILTERS -->

                <div class="reports-filters">

                    <div class="report-filter-group">
                        <label for="categoryFilter">CATEGORY</label>

                        <select id="categoryFilter" runat="server" class="report-filter">

                            <option value="">All Categories</option>
                            <option value="Testing">Testing</option>
                            <option value="Machines">All Machines</option>
                            <option value="Employees">All Departments</option>
                            <option value="Inventory">All Items</option>

                        </select>
                    </div>

                    <div class="report-filter-group">
                        <label for="typeFilter">REPORT TYPE</label>

                        <select id="typeFilter" runat="server" class="report-filter">

                            <option value="">All Types</option>
                            <option value="CompressiveStrength">Compressive Strength Test</option>
                            <option value="ConcreteCube">Concrete Cube Test</option>
                            <option value="Soil">Soil Test</option>
                            <option value="Aggregate">Aggregate Test</option>
                            <option value="Calibration">Calibration</option>
                            <option value="Usage">Usage</option>
                            <option value="Employee">Employee</option>
                            <option value="Inventory">Inventory</option>
                            <option value="Maintenance">Maintenance</option>
                            <option value="Other">Other</option>

                        </select>
                    </div>

                    <div class="report-filter-group date-range-group">
                        <label>DATE RANGE</label>

                        <div class="report-date-range">

                            <i class="bi bi-calendar-event"></i>

                            <input type="date" id="startDate" runat="server" class="report-date-input" value=""
                                aria-label="Start date" />

                            <span class="date-separator">&ndash;</span>

                            <input type="date" id="endDate" runat="server" class="report-date-input" value=""
                                aria-label="End date" />

                        </div>
                    </div>

                    <div class="report-filter-actions">

                        <asp:Button ID="btnApplyFilters" runat="server" CssClass="report-apply-button" Text="Filter"
                            CausesValidation="false" OnClick="btnApplyFilters_Click" />

                        <asp:Button ID="btnResetFilters" runat="server" CssClass="report-reset-button" Text="Reset"
                            CausesValidation="false" OnClick="btnResetFilters_Click" />

                    </div>

                </div>

                <asp:Panel ID="pnlReportsMessage" runat="server" Visible="false" CssClass="reports-message-banner">
                    <asp:Label ID="lblReportsMessage" runat="server" EnableViewState="false" />
                </asp:Panel>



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
                                <asp:Repeater ID="rptReports" runat="server"
                                    OnItemCommand="rptReports_ItemCommand"
                                    OnItemDataBound="rptReports_ItemDataBound">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="report-name">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("ReportName"))) %>
                                            </td>
                                            <td>
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("ReportType"))) %>
                                            </td>
                                            <td>
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %>
                                            </td>
                                            <td>
                                                <%# Eval("StartDate", "{0:dd-MM-yyyy}" ) %> &ndash; <%#
                                                        Eval("EndDate", "{0:dd-MM-yyyy}" ) %>
                                            </td>
                                            <td>
                                                <%# Eval("GeneratedOn", "{0:dd-MM-yyyy}" ) %>
                                            </td>
                                            <td>
                                                <div class="report-actions">
                                                    <asp:HyperLink ID="lnkDownload" runat="server"
                                                        CssClass="report-action-button"
                                                        NavigateUrl='<%# "DownloadReport.aspx?id=" + Eval("ReportsID") %>'
                                                        ToolTip="Download report">
                                                        <i class="bi bi-download"></i>
                                                    </asp:HyperLink>

                                                    <asp:LinkButton ID="btnDeleteReport" runat="server"
                                                        CssClass="report-action-button report-action-delete"
                                                        CommandName="DeleteReport"
                                                        CommandArgument='<%# Eval("ReportsID") %>'
                                                        CausesValidation="false"
                                                        ToolTip="Delete report permanently">
                                                        <i class="bi bi-trash"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>

                        </table>

                    </div>

                </div>

                <!-- DELETE REPORT CONFIRMATION MODAL -->
                <asp:Panel ID="pnlDeleteReportConfirm" runat="server" Visible="false" CssClass="confirm-modal-backdrop">
                    <div class="confirm-modal-card" role="dialog" aria-modal="true" aria-labelledby="confirmDeleteReportHeading">
                        <div class="confirm-modal-header">
                            <div class="confirm-modal-icon">
                                <i class="bi bi-exclamation-triangle-fill"></i>
                            </div>
                            <div>
                                <h3 id="confirmDeleteReportHeading">Confirm Report Deletion</h3>
                                <p class="confirm-modal-subtitle">This permanently deletes the report and its stored PDF data.</p>
                            </div>
                        </div>

                        <asp:HiddenField ID="hfDeleteReportId" runat="server" />

                        <p class="confirm-modal-body">
                            <asp:Label ID="lblDeleteReportConfirmMessage" runat="server" />
                        </p>

                        <p class="confirm-modal-note">
                            Warning: Permanent report deletion cannot be undone.
                        </p>

                        <div class="confirm-modal-actions">
                            <asp:Button ID="btnCancelDeleteReport" runat="server" Text="Cancel"
                                CssClass="confirm-btn-cancel" CausesValidation="false"
                                OnClick="btnCancelDeleteReport_Click" />

                            <asp:Button ID="btnConfirmDeleteReport" runat="server" Text="Delete Permanently"
                                CssClass="confirm-btn-danger" CausesValidation="false"
                                OnClick="btnConfirmDeleteReport_Click" />
                        </div>
                    </div>
                </asp:Panel>

            </div>

        </asp:Content>