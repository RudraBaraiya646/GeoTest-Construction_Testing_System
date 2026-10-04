<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Machines.aspx.cs" Inherits="GeoTest.Pages.Application.Machines" %>
<asp:Content ID="MachinesHeader"
             ContentPlaceHolderID="HeaderContent"
             runat="server">

    <div class="machines-master-header">

        <h1>Machines</h1>

        <p>Manage testing equipment and calibration details.</p>

    </div>

</asp:Content>
<%@ MasterType VirtualPath="~/Site.Master" %>
<asp:Content ID="Content1"
             ContentPlaceHolderID="MainContent"
             runat="server">

    <link rel="stylesheet"
          href="<%= ResolveUrl("~/Content/GeoTest/machines.css") %>" />

    <!-- ================================
         MACHINES PAGE
         ================================ -->

    <div class="machines-page">


        <!-- ================================
             PAGE HEADER
             ================================ -->

        <div class="machines-header">

            <div class="machines-header-right">

                <a href="<%= ResolveUrl("~/Pages/AddMachine.aspx") %>"
   class="add-machine-btn">

    <i class="bi bi-plus"></i>
    <span>Add Machine</span>

</a>

            </div>

        </div>


        <!-- ================================
             MACHINE STATISTICS
             ================================ -->

        <div class="machine-statistics">


            <!-- TOTAL MACHINES -->

            <div class="stat-card">

                <div class="stat-icon stat-icon-blue">

                    <i class="bi bi-tools"></i>

                </div>

                <div class="stat-content">

                    <span class="stat-title">
                        Total Machines
                    </span>

                    <strong class="stat-number">
                        18
                    </strong>

                </div>

            </div>


            <!-- ACTIVE MACHINES -->

            <div class="stat-card">

                <div class="stat-icon stat-icon-green">

                    <i class="bi bi-shield-check"></i>

                </div>

                <div class="stat-content">

                    <span class="stat-title">
                        Active Machines
                    </span>

                    <strong class="stat-number stat-number-green">
                        15
                    </strong>

                </div>

            </div>


            <!-- INACTIVE MACHINES -->

            <div class="stat-card">

                <div class="stat-icon stat-icon-orange">

                    <i class="bi bi-power"></i>

                </div>

                <div class="stat-content">

                    <span class="stat-title">
                        Inactive Machines
                    </span>

                    <strong class="stat-number stat-number-orange">
                        2
                    </strong>

                </div>

            </div>


            <!-- MAINTENANCE -->

            <div class="stat-card">

                <div class="stat-icon stat-icon-red">

                    <i class="bi bi-wrench"></i>

                </div>

                <div class="stat-content">

                    <span class="stat-title">
                        Maintenance
                    </span>

                    <strong class="stat-number stat-number-red">
                        1
                    </strong>

                </div>

            </div>


        </div>


        <!-- ================================
             FILTER BAR
             ================================ -->

        <div class="machine-filters">


            <!-- SEARCH -->

            <div class="machine-search">

                <i class="bi bi-search"></i>

                <input type="text"
                       placeholder="Search machines..."
                       class="machine-search-input" />

            </div>


            <!-- MACHINE TYPE -->

            <select class="machine-filter">

                <option value="">
                    All Types
                </option>

                <option value="concrete">
                    Concrete Testing
                </option>

                <option value="material">
                    Material Testing
                </option>

                <option value="soil">
                    Soil Testing
                </option>

                <option value="general">
                    General Testing
                </option>

            </select>


            <!-- STATUS -->

            <select class="machine-filter">

                <option value="">
                    All Status
                </option>

                <option value="active">
                    Active
                </option>

                <option value="inactive">
                    Inactive
                </option>

                <option value="maintenance">
                    Maintenance
                </option>

            </select>


            <!-- CALIBRATION -->

            <select class="machine-filter">

                <option value="">
                    Calibration: All
                </option>

                <option value="due">
                    Due Soon
                </option>

                <option value="overdue">
                    Overdue
                </option>

                <option value="up-to-date">
                    Up to Date
                </option>

            </select>


            <!-- CLEAR FILTERS -->

            <button type="button"
                    class="clear-filters-btn">

                <i class="bi bi-x"></i>

                <span>Clear Filters</span>

            </button>


        </div>


        <!-- ================================
             MACHINES TABLE
             ================================ -->

        <div class="machines-table-container">

            <table class="machines-table">


                <!-- TABLE HEADER -->

                <thead>

                    <tr>

                        <th>
                            MACHINE<br />
                            ID
                        </th>

                        <th>
                            MACHINE NAME
                        </th>

                        <th>
                            TYPE
                        </th>

                        <th>
                            LAST<br />
                            CALIBRATION
                        </th>

                        <th>
                            NEXT<br />
                            DUE DATE
                        </th>

                        <th>
                            STATUS
                        </th>

                        <th>
                            ACTIONS
                        </th>

                    </tr>

                </thead>


                <!-- TABLE BODY -->

                <tbody>


                    <!-- ==========================
                         MACHINE 1
                         ========================== -->

                    <tr>

                        <td>

                            <span class="machine-id">
                                CTM-001
                            </span>

                        </td>


                        <td>

                            <span class="machine-name">
                                Compression<br />
                                Testing Machine
                            </span>

                        </td>


                        <td>

                            <span class="machine-type">
                                Concrete<br />
                                Testing
                            </span>

                        </td>


                        <td>

                            <span class="calibration-date">
                                15 Apr 2024
                            </span>

                        </td>


                        <td>

                            <span class="due-date">
                                15 Apr<br />
                                2025
                            </span>

                        </td>


                        <td>

                            <span class="status-badge status-active">
                                Active
                            </span>

                        </td>


                        <td>

                            <div class="machine-actions">

                                <button type="button"
                                        class="action-btn"
                                        title="Edit Machine">

                                    <i class="bi bi-pencil"></i>

                                </button>


                                <button type="button"
                                        class="action-btn delete-action"
                                        title="Delete Machine">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- ==========================
                         MACHINE 2
                         ========================== -->

                    <tr>

                        <td>

                            <span class="machine-id">
                                UTM-002
                            </span>

                        </td>


                        <td>

                            <span class="machine-name">
                                Universal Testing<br />
                                Machine
                            </span>

                        </td>


                        <td>

                            <span class="machine-type">
                                Material<br />
                                Testing
                            </span>

                        </td>


                        <td>

                            <span class="calibration-date">
                                10 Mar 2024
                            </span>

                        </td>


                        <td>

                            <span class="due-date">
                                10 Mar<br />
                                2025
                            </span>

                        </td>


                        <td>

                            <span class="status-badge status-active">
                                Active
                            </span>

                        </td>


                        <td>

                            <div class="machine-actions">

                                <button type="button"
                                        class="action-btn"
                                        title="Edit Machine">

                                    <i class="bi bi-pencil"></i>

                                </button>


                                <button type="button"
                                        class="action-btn delete-action"
                                        title="Delete Machine">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- ==========================
                         MACHINE 3
                         ========================== -->

                    <tr>

                        <td>

                            <span class="machine-id">
                                SIV-003
                            </span>

                        </td>


                        <td>

                            <span class="machine-name">
                                Sieve Shaker
                            </span>

                        </td>


                        <td>

                            <span class="machine-type">
                                Soil Testing
                            </span>

                        </td>


                        <td>

                            <span class="calibration-date">
                                05 May 2024
                            </span>

                        </td>


                        <td>

                            <span class="due-date">
                                05 May<br />
                                2025
                            </span>

                        </td>


                        <td>

                            <span class="status-badge status-inactive">
                                Inactive
                            </span>

                        </td>


                        <td>

                            <div class="machine-actions">

                                <button type="button"
                                        class="action-btn"
                                        title="Edit Machine">

                                    <i class="bi bi-pencil"></i>

                                </button>


                                <button type="button"
                                        class="action-btn delete-action"
                                        title="Delete Machine">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- ==========================
                         MACHINE 4
                         ========================== -->

                    <tr>

                        <td>

                            <span class="machine-id">
                                BLB-005
                            </span>

                        </td>


                        <td>

                            <span class="machine-name">
                                Balance
                            </span>

                        </td>


                        <td>

                            <span class="machine-type">
                                General<br />
                                Testing
                            </span>

                        </td>


                        <td>

                            <span class="calibration-date">
                                18 Jan 2024
                            </span>

                        </td>


                        <td>

                            <span class="due-date">
                                18 Jan<br />
                                2025
                            </span>

                        </td>


                        <td>

                            <span class="status-badge status-maintenance">
                                Maintenance
                            </span>

                        </td>


                        <td>

                            <div class="machine-actions">

                                <button type="button"
                                        class="action-btn"
                                        title="Edit Machine">

                                    <i class="bi bi-pencil"></i>

                                </button>


                                <button type="button"
                                        class="action-btn delete-action"
                                        title="Delete Machine">

                                    <i class="bi bi-trash"></i>

                                </button>

                            </div>

                        </td>

                    </tr>


                    <!-- ==========================
                         MACHINE 5
                         ========================== -->

                    <tr>

                        <td>

                            <span class="machine-id">
                                MIX-006
                            </span>

                        </td>


                        <td>

                            <span class="machine-name">
                                Concrete Mixer
                            </span>

                        </td>


                        <td>

                            <span class="machine-type">
                                Concrete<br />
                                Testing
                            </span>

                        </td>


                        <td>

                            <span class="calibration-date">
                                12 Apr 2024
                            </span>

                        </td>


                        <td>

                            <span class="due-date">
                                12 Apr<br />
                                2025
                            </span>

                        </td>


                        <td>

                            <span class="status-badge status-maintenance">
                                Maintenance
                            </span>

                        </td>


                        <td>

                            <div class="machine-actions">

                                <button type="button"
                                        class="action-btn"
                                        title="Edit Machine">

                                    <i class="bi bi-pencil"></i>

                                </button>


                                <button type="button"
                                        class="action-btn delete-action"
                                        title="Delete Machine">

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
