<%@ Page Title="Inventory"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Inventory.aspx.cs"
    Inherits="GeoTest.Pages.Application.Inventory.Inventory" %>

<%@ MasterType VirtualPath="~/Site.Master" %>




<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <style>
        .page-heading {
/*            padding: 20px 40px;*/
        }

            .page-heading h1 {
                margin: 0;
                color: #172033;
                font-size: 25px;
                line-height: 1.2;
                font-weight: 700;
            }

            .page-heading p {
                margin: 0;
                color: #7b8494;
                font-size: 12px;
                line-height: 1.4;
                font-weight: 400;
            }
    </style>

    <div class="page-heading">

        <h1>Inventory</h1>

        <p>
            Manage and track your construction materials and supplies
        </p>

    </div>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/inventory.css") %>"
        rel="stylesheet" />

    <div class="inventory-page">

        <!-- =====================================
             SEARCH, FILTER AND ADD INVENTORY
             ===================================== -->

        <div class="inventory-actions">

            <!-- Search -->
            <div class="search-box">

                <asp:TextBox
                    ID="txtSearch"
                    runat="server"
                    CssClass="search-input"
                    placeholder="Search Item...">
                </asp:TextBox>

                <i class="bi bi-search search-icon"></i>

            </div>


            <!-- Filter -->
            <div class="filter-dropdown">

                <i class="bi bi-funnel filter-icon"></i>

                <asp:DropDownList
                    ID="ddlStockFilter"
                    runat="server"
                    CssClass="filter-select">

                    <asp:ListItem Text="All Items" Value="All" />
                    <asp:ListItem Text="In Stock" Value="InStock" />
                    <asp:ListItem Text="Low Stock" Value="LowStock" />
                    <asp:ListItem Text="Out Of Stock" Value="OutOfStock" />

                </asp:DropDownList>

            </div>


            <!-- Add Inventory -->
            <a href="AddInventory.aspx"
                class="add-inventory-btn">

                <i class="bi bi-plus-lg"></i>

                <span>Add Inventory</span>

            </a>

        </div>


        <!-- =====================================
             INVENTORY LIST
             ===================================== -->

        <div class="inventory-list">


            <!-- =================================
                 CEMENT
                 ================================= -->

            <a href="InventoryDetails.aspx"
                class="inventory-item">

                <div class="item-image">

                    <img src="../../../../Images/Cement.png"
                        alt="Cement" />

                </div>


                <div class="item-information">

                    <h3>Cement (OPC 53 Grade)
                    </h3>

                    <p class="item-code">
                        CEM - 001
                    </p>

                    <p class="item-unit">
                        Unit : Bag
                    </p>

                </div>


                <div class="stock-information">

                    <div class="stock-quantity">
                        50
                    </div>

                    <div class="stock-status in-stock">
                        In Stock
                    </div>

                </div>


                <div class="item-arrow">

                    <i class="bi bi-chevron-right"></i>

                </div>

            </a>


            <!-- =================================
                 AGGREGATE
                 ================================= -->

            <a href="InventoryDetails.aspx"
                class="inventory-item">

                <div class="item-image">

                    <img src="../../../../Images/Aggregate.png"
                        alt="Aggregate" />

                </div>


                <div class="item-information">

                    <h3>Aggregate (20mm)
                    </h3>

                    <p class="item-code">
                        AGG - 020
                    </p>

                    <p class="item-unit">
                        Unit : CFT
                    </p>

                </div>


                <div class="stock-information">

                    <div class="stock-quantity">
                        25
                    </div>

                    <div class="stock-status low-stock">
                        Low Stock
                    </div>

                </div>


                <div class="item-arrow">

                    <i class="bi bi-chevron-right"></i>

                </div>

            </a>


            <!-- =================================
                 STEEL TMT BAR
                 ================================= -->

            <a href="InventoryDetails.aspx"
                class="inventory-item">

                <div class="item-image">

                    <img src="../../../../Images/Steel-TMT-Bar.png"
                        alt="Steel TMT Bar" />

                </div>


                <div class="item-information">

                    <h3>Steel TMT Bar (12mm)
                    </h3>

                    <p class="item-code">
                        STL - 012
                    </p>

                    <p class="item-unit">
                        Unit : Piece
                    </p>

                </div>


                <div class="stock-information">

                    <div class="stock-quantity">
                        0
                    </div>

                    <div class="stock-status out-of-stock">
                        Out Of Stock
                    </div>

                </div>


                <div class="item-arrow">

                    <i class="bi bi-chevron-right"></i>

                </div>

            </a>

        </div>

    </div>

</asp:Content>
