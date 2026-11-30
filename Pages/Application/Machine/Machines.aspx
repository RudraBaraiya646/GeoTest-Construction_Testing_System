<%@ Page Title="Machines" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Machines.aspx.cs" Inherits="GeoTest.Pages.Application.Machine.Machines" %>

    <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
        <link rel="stylesheet" href="<%= ResolveUrl("~/Content/GeoTest/machines.css?v=202611304") %>" type="text/css" />
    </asp:Content>

    <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

        <div class="page-header">
            <h1>Machines</h1>

            <p>
                Manage testing equipment and calibration details.
            </p>
        </div>

    </asp:Content>


    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <!-- ================================
         MACHINES PAGE
         ================================ -->

        <div class="machines-page">


            <!-- ================================
             PAGE HEADER
             ================================ -->

            <div class="machines-header">

                <div class="machines-header-left">
                </div>


                <div class="machines-header-right">

                    <asp:Button ID="btnAddMachine" runat="server" Text="+ Add Machine" CssClass="add-machine-btn"
                        PostBackUrl="~/Pages/Application/Machine/AddMachine.aspx" CausesValidation="false" />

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

                        <span class="stat-title">Total Machines
                        </span>

                        <asp:Label ID="lblTotalMachines" runat="server" CssClass="stat-number" />

                    </div>

                </div>


                <!-- ACTIVE MACHINES -->

                <div class="stat-card">

                    <div class="stat-icon stat-icon-green">

                        <i class="bi bi-shield-check"></i>

                    </div>

                    <div class="stat-content">

                        <span class="stat-title">Active Machines
                        </span>

                        <asp:Label ID="lblActiveMachines" runat="server" CssClass="stat-number stat-number-green" />

                    </div>

                </div>


                <!-- INACTIVE MACHINES -->

                <div class="stat-card">

                    <div class="stat-icon stat-icon-orange">

                        <i class="bi bi-power"></i>

                    </div>

                    <div class="stat-content">

                        <span class="stat-title">Inactive Machines
                        </span>

                        <asp:Label ID="lblInactiveMachines" runat="server" CssClass="stat-number stat-number-orange" />

                    </div>

                </div>


                <!-- MAINTENANCE -->

                <div class="stat-card">

                    <div class="stat-icon stat-icon-red">

                        <i class="bi bi-wrench"></i>

                    </div>

                    <div class="stat-content">

                        <span class="stat-title">Maintenance
                        </span>

                        <asp:Label ID="lblMaintenanceMachines" runat="server" CssClass="stat-number stat-number-red" />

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

                    <asp:TextBox ID="txtSearchMachine" runat="server" placeholder="Search machines..."
                        CssClass="machine-search-input" />

                </div>


                <!-- MACHINE TYPE -->

                <asp:DropDownList ID="ddlTypeFilter" runat="server" CssClass="machine-filter">
                    <asp:ListItem Text="All Types" Value="" />
                </asp:DropDownList>


                <!-- STATUS -->

                <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="machine-filter">
                    <asp:ListItem Text="All Status" Value="" />
                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />
                    <asp:ListItem Text="Maintenance" Value="Maintenance" />
                </asp:DropDownList>


                <!-- CALIBRATION -->

                <asp:DropDownList ID="ddlCalibrationFilter" runat="server" CssClass="machine-filter">
                    <asp:ListItem Text="Calibration: All" Value="" />
                    <asp:ListItem Text="Due Soon" Value="due" />
                    <asp:ListItem Text="Overdue" Value="overdue" />
                    <asp:ListItem Text="Up to Date" Value="up-to-date" />
                </asp:DropDownList>


                <!-- SEARCH & CLEAR FILTERS -->

                <div class="machine-filter-actions">

                    <asp:Button ID="btnApplyFilters" runat="server" Text="Filter" CssClass="filter-apply-btn"
                        CausesValidation="false" OnClick="btnApplyFilters_Click" />

                    <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" CssClass="clear-filters-btn"
                        CausesValidation="false" OnClick="btnClearFilters_Click" />

                </div>


            </div>


            <asp:Panel ID="pnlMachineMessage" runat="server" Visible="false" CssClass="machine-message-banner">
                <asp:Label ID="lblMachineMessage" runat="server" EnableViewState="false" />
            </asp:Panel>

            <!-- ================================
             MACHINES TABLE
             ================================ -->

            <div class="machines-table-container">

                <table class="machines-table">


                    <!-- TABLE HEADER -->

                    <thead>

                        <tr>

                            <th>MACHINE
                                ID
                            </th>

                            <th>MACHINE NAME
                            </th>

                            <th>TYPE
                            </th>

                            <th>LAST
                                CALIBRATION
                            </th>

                            <th>NEXT
                                DUE DATE
                            </th>

                            <th>STATUS
                            </th>

                            <th>ACTIONS
                            </th>

                        </tr>

                    </thead>


                    <!-- TABLE BODY -->

                    <tbody>

                        <asp:Repeater ID="rptMachines" runat="server"
                            OnItemCommand="rptMachines_ItemCommand"
                            OnItemDataBound="rptMachines_ItemDataBound">
                            <ItemTemplate>
                                <tr>
                                    <td><span class="machine-id">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("MachineCode"))) %>
                                        </span></td>
                                    <td><span class="machine-name">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("MachineName"))) %>
                                        </span></td>
                                    <td><span class="machine-type">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName"))) %>
                                        </span></td>
                                    <td><span class="calibration-date">
                                            <%# Eval("CalibrationDate", "{0:dd MMM yyyy}" ) %>
                                        </span></td>
                                    <td><span class="due-date">
                                            <%# Eval("NextDueDate", "{0:dd MMM yyyy}" ) %>
                                        </span></td>
                                    <td><span class='<%# GetStatusCssClass(Eval("CurrentStatus")) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("CurrentStatus"))) %>
                                        </span></td>
                                    <td>
                                        <div class="machine-actions">
                                            <a class="action-btn" href='AddMachine.aspx?id=<%# Eval("MachineID") %>'
                                                title="Edit Machine"><i class="bi bi-pencil"></i></a>

                                            <asp:LinkButton ID="btnDeleteMachine" runat="server"
                                                CssClass="action-btn delete-action" CommandName="DeleteMachine"
                                                CommandArgument='<%# Eval("MachineID") %>' CausesValidation="false"
                                                ToolTip="Delete Machine Permanently">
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

            <!-- DELETE MACHINE CONFIRMATION MODAL -->
            <asp:Panel ID="pnlDeleteMachineConfirm" runat="server" Visible="false" CssClass="confirm-modal-backdrop">
                <div class="confirm-modal-card" role="dialog" aria-modal="true" aria-labelledby="confirmDeleteMachineHeading">
                    <div class="confirm-modal-header">
                        <div class="confirm-modal-icon">
                            <i class="bi bi-exclamation-triangle-fill"></i>
                        </div>
                        <div>
                            <h3 id="confirmDeleteMachineHeading">Confirm Machine Deletion</h3>
                            <p class="confirm-modal-subtitle">This permanently removes the machine from the database.</p>
                        </div>
                    </div>

                    <asp:HiddenField ID="hfDeleteMachineId" runat="server" />

                    <p class="confirm-modal-body">
                        <asp:Label ID="lblDeleteMachineConfirmMessage" runat="server" />
                    </p>

                    <p class="confirm-modal-note">
                        Note: Deletion is blocked if calibration or maintenance history records reference this machine.
                    </p>

                    <div class="confirm-modal-actions">
                        <asp:Button ID="btnCancelDeleteMachine" runat="server" Text="Cancel"
                            CssClass="confirm-btn-cancel" CausesValidation="false"
                            OnClick="btnCancelDeleteMachine_Click" />

                        <asp:Button ID="btnConfirmDeleteMachine" runat="server" Text="Delete Permanently"
                            CssClass="confirm-btn-danger" CausesValidation="false"
                            OnClick="btnConfirmDeleteMachine_Click" />
                    </div>
                </div>
            </asp:Panel>


        </div>

    </asp:Content>