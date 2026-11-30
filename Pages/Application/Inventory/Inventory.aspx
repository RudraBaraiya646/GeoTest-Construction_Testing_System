<%@ Page Title="Inventory" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Inventory.aspx.cs" Inherits="GeoTest.Pages.Application.Inventory.Inventory" %>

    <%@ MasterType VirtualPath="~/Site.Master" %>

        <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
            <link href="<%= ResolveUrl("~/Content/GeoTest/inventory.css?v=202611304") %>"
            rel="stylesheet" type="text/css" />
        </asp:Content>


        <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

            <div class="page-heading">

                <h1>Inventory</h1>

                <p>
                    Manage and track your construction materials and supplies
                </p>

            </div>

        </asp:Content>


        <asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

            <div class="inventory-page">

                <!-- =====================================
             SEARCH, FILTER AND ADD INVENTORY
             ===================================== -->

                <div class="inventory-actions">

                    <!-- Search -->
                    <div class="search-box">

                        <asp:TextBox ID="txtSearch" runat="server" CssClass="search-input" placeholder="Search Item..."
                            AutoPostBack="true" OnTextChanged="FilterChanged">
                        </asp:TextBox>

                        <i class="bi bi-search search-icon"></i>

                    </div>


                    <!-- Filter -->
                    <div class="filter-dropdown">

                        <i class="bi bi-funnel filter-icon"></i>

                        <asp:DropDownList ID="ddlStockFilter" runat="server" CssClass="filter-select"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">

                            <asp:ListItem Text="All Items" Value="All" />
                            <asp:ListItem Text="In Stock" Value="InStock" />
                            <asp:ListItem Text="Low Stock" Value="LowStock" />
                            <asp:ListItem Text="Out Of Stock" Value="OutOfStock" />

                        </asp:DropDownList>

                    </div>


                    <!-- Add Inventory -->
                    <a href="AddInventory.aspx" class="add-inventory-btn">

                        <i class="bi bi-plus-lg"></i>

                        <span>Add Inventory</span>

                    </a>

                </div>


                <asp:Panel ID="pnlInventoryMessage" runat="server" Visible="false" CssClass="inventory-message-banner">
                    <asp:Label ID="lblInventoryMessage" runat="server" EnableViewState="false" />
                </asp:Panel>

                <!-- =====================================
             INVENTORY LIST
             ===================================== -->

                <div class="inventory-list">
                    <asp:Repeater ID="rptInventory" runat="server"
                        OnItemCommand="rptInventory_ItemCommand"
                        OnItemDataBound="rptInventory_ItemDataBound">
                        <ItemTemplate>
                            <div class="inventory-item-row">
                                <a href='InventoryDetails.aspx?id=<%# Eval("ItemID") %>' class="inventory-item">
                                    <div class="item-image"><i class="bi bi-box-seam"></i></div>
                                    <div class="item-information">
                                        <h3>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %>
                                        </h3>
                                        <p class="item-code">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("ItemCode"))) %>
                                        </p>
                                        <p class="item-unit">Current stock: <%#
                                                Server.HtmlEncode(Convert.ToString(Eval("CurrentStock"))) %>
                                        </p>
                                    </div>
                                    <div class="stock-information">
                                        <div class="stock-quantity">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("CurrentStock"))) %>
                                        </div>
                                        <div
                                            class='stock-status <%# Server.HtmlEncode(Convert.ToString(Eval("StockClass"))) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("StockStatus"))) %>
                                        </div>
                                    </div>
                                    <div class="item-arrow"><i class="bi bi-chevron-right"></i></div>
                                </a>

                                <asp:LinkButton ID="btnDeleteInventory" runat="server"
                                    CssClass="inventory-row-delete-btn" CommandName="DeleteItem"
                                    CommandArgument='<%# Eval("ItemID") %>' CausesValidation="false"
                                    ToolTip="Delete Item Permanently">
                                    <i class="bi bi-trash"></i>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- DELETE INVENTORY CONFIRMATION MODAL -->
                <asp:Panel ID="pnlDeleteInventoryConfirm" runat="server" Visible="false" CssClass="confirm-modal-backdrop">
                    <div class="confirm-modal-card" role="dialog" aria-modal="true" aria-labelledby="confirmDeleteInventoryHeading">
                        <div class="confirm-modal-header">
                            <div class="confirm-modal-icon">
                                <i class="bi bi-exclamation-triangle-fill"></i>
                            </div>
                            <div>
                                <h3 id="confirmDeleteInventoryHeading">Confirm Inventory Item Deletion</h3>
                                <p class="confirm-modal-subtitle">This permanently removes the inventory item.</p>
                            </div>
                        </div>

                        <asp:HiddenField ID="hfDeleteInventoryId" runat="server" />

                        <p class="confirm-modal-body">
                            <asp:Label ID="lblDeleteInventoryConfirmMessage" runat="server" />
                        </p>

                        <p class="confirm-modal-note">
                            Note: Deletion is blocked if stock transaction history exists for this item in Inventory_Transactions.
                        </p>

                        <div class="confirm-modal-actions">
                            <asp:Button ID="btnCancelDeleteInventory" runat="server" Text="Cancel"
                                CssClass="confirm-btn-cancel" CausesValidation="false"
                                OnClick="btnCancelDeleteInventory_Click" />

                            <asp:Button ID="btnConfirmDeleteInventory" runat="server" Text="Delete Permanently"
                                CssClass="confirm-btn-danger" CausesValidation="false"
                                OnClick="btnConfirmDeleteInventory_Click" />
                        </div>
                    </div>
                </asp:Panel>

            </div>

        </asp:Content>