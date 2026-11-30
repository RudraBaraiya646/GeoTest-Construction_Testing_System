<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs" Inherits="GeoTest.Pages.Application.Dashboard.Dashboard" %>

    <%@ MasterType VirtualPath="~/Site.Master" %>


        <asp:Content ID="DashboardHeadContent" ContentPlaceHolderID="HeadContent" runat="server">

            <link href="<%= ResolveUrl("~/Content/GeoTest/dashboard.css?v=202611305") %>"
            rel="stylesheet"
            type="text/css" />

        </asp:Content>


        <asp:Content ID="DashboardHeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

            <div class="dashboard-header-content">

                <div class="dashboard-welcome">

                    <div class="welcome-small">
                        Welcome,
                    </div>

                    <div class="welcome-name">
                        <asp:Label ID="lblWelcomeName" runat="server" />
                    </div>

                </div>

            </div>

        </asp:Content>


        <asp:Content ID="DashboardMainContent" ContentPlaceHolderID="MainContent" runat="server">

            <div class="dashboard-main-content">


                <!-- STATISTICS -->

                <div class="dashboard-stat-grid">


                    <!-- TOTAL MACHINES -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-blue">
                            <i class="bi bi-pin-map"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                Total Machines
                            </span>

                            <asp:Label ID="lblTotalMachines" runat="server" CssClass="stat-value stat-blue" />

                        </div>

                    </div>


                    <!-- ACTIVE MACHINES -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-green">
                            <i class="bi bi-shield"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                Active Machines
                            </span>

                            <asp:Label ID="lblActiveMachines" runat="server" CssClass="stat-value stat-green" />

                        </div>

                    </div>


                    <!-- INACTIVE MACHINES -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-orange">
                            <i class="bi bi-power"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                Inactive Machine
                            </span>

                            <asp:Label ID="lblInactiveMachines" runat="server" CssClass="stat-value stat-orange" />

                        </div>

                    </div>


                    <!-- MAINTENANCE -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-red">
                            <i class="bi bi-tools"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                Maintenance
                            </span>

                            <asp:Label ID="lblMaintenanceMachines" runat="server" CssClass="stat-value stat-red" />

                        </div>

                    </div>


                    <!-- TOTAL EMPLOYEES -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-purple">
                            <i class="bi bi-people"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                Total Employees
                            </span>

                            <asp:Label ID="lblTotalEmployees" runat="server" CssClass="stat-value stat-Purple" />

                        </div>

                    </div>


                    <!-- ON LEAVE -->

                    <div class="dashboard-stat-card">

                        <div class="stat-icon stat-icon-yellow">
                            <i class="bi bi-calendar2-event"></i>
                        </div>

                        <div class="stat-card-content">

                            <span class="stat-label">
                                On Leave
                            </span>

                            <asp:Label ID="lblOnLeaveEmployees" runat="server" CssClass="stat-value stat-yellow" />

                        </div>

                    </div>


                </div>


                <!-- QUICK ACTIONS -->

                <section class="quick-actions-section">

                    <h2>
                        Quick Actions
                    </h2>


                    <div class="quick-actions-grid">


                        <!-- NEW REPORT -->

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Reports/GenerateReport.aspx") %>"
                            class="quick-action">

                            <div class="quick-action-icon">
                                <i class="bi bi-file-earmark-text"></i>
                            </div>

                            <span>
                                New Report
                            </span>

                        </a>


                        <!-- ADD MACHINE -->

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Machine/AddMachine.aspx") %>"
                            class="quick-action">

                            <div class="quick-action-icon">
                                <i class="bi bi-plus-lg"></i>
                            </div>

                            <span>
                                Add Machine
                            </span>

                        </a>


                        <!-- ADD ITEM -->

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Inventory/AddInventory.aspx") %>"
                            class="quick-action">

                            <div class="quick-action-icon">
                                <i class="bi bi-box-seam"></i>
                            </div>

                            <span>
                                Add Item
                            </span>

                        </a>


                        <!-- ADD EMPLOYEES -->

                        <asp:HyperLink ID="lnkQuickAddEmployee" runat="server"
                            NavigateUrl="~/Pages/Application/Employees/AddEmployee.aspx" CssClass="quick-action">

                            <div class="quick-action-icon">
                                <i class="bi bi-people"></i>
                            </div>

                            <span>
                                Add Employees
                            </span>

                        </asp:HyperLink>


                        <!-- PROFILE -->

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Profile/profile.aspx") %>"
                            class="quick-action">

                            <div class="quick-action-icon">
                                <i class="bi bi-person"></i>
                            </div>

                            <span>
                                Profile
                            </span>

                        </a>


                    </div>

                </section>


                <!-- RECENT REPORTS -->

                <section class="recent-reports-section">

                    <h2>
                        Recent Reports
                    </h2>


                    <asp:Repeater ID="rptRecentReports" runat="server">
                        <ItemTemplate>
                            <div class="recent-report-card">

                                <div class="report-left">

                                    <strong>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("ReportName"))) %>
                                    </strong>

                                    <span>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("Category"))) %>
                                    </span>

                                </div>


                                <div class="report-right">

                                    <strong class="completed-status">
                                        Completed
                                    </strong>

                                    <span>
                                        <%# Eval("GeneratedOn", "{0:dd MMM yyyy}" ) %>
                                    </span>

                                </div>

                            </div>
                        </ItemTemplate>
                    </asp:Repeater>


                </section>


            </div>

        </asp:Content>


        <asp:Content ID="DashboardFooterContent" ContentPlaceHolderID="FooterContent" runat="server">

            <footer class="dashboard-footer">


                <div class="dashboard-footer-inner">


                    <!-- ABOUT US -->

                    <div class="footer-column">

                        <h3>
                            About Us
                        </h3>

                        <p>
                            GeoConsult provides industry-leading civil
                            engineering, consulting, and testing services.
                            We empower construction projects with
                            accurate data, reliable reporting, and
                            innovative solutions for a safer tomorrow.
                        </p>

                    </div>


                    <!-- QUICK LINKS -->

                    <div class="footer-column">

                        <h3>
                            Quick Links
                        </h3>

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Dashboard/Dashboard.aspx") %>">
                            Dashboard
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Machine/Machines.aspx") %>">
                            Machines
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Employees/Employees.aspx") %>">
                            Employees
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Reports/Reports.aspx") %>">
                            Reports
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Application/Inventory/Inventory.aspx") %>">
                            Inventory
                        </a>

                    </div>


                    <!-- SUPPORT -->

                    <div class="footer-column">

                        <h3>
                            Support
                        </h3>

                        <a href="<%= ResolveUrl(" ~/Pages/Guest/AboutUs.aspx") %>">
                            About Us
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Guest/ContactUs.aspx") %>">
                            Contact Us
                        </a>

                        <a href="<%= ResolveUrl(" ~/Pages/Guest/FAQs.aspx") %>">
                            FAQs
                        </a>

                    </div>

                    <div class="footer-column footer-contact">

                        <h3>
                            Contact Us
                        </h3>

                        <p>
                            <i class="bi bi-envelope"></i>
                            geotest@gmail.com
                        </p>

                        <p>
                            <i class="bi bi-telephone"></i>
                            +91 12345 67890
                        </p>

                        <p>
                            <i class="bi bi-geo-alt"></i>
                            Rajkot, Gujarat - 360020.
                        </p>

                    </div>


                </div>




            </footer>

        </asp:Content>