
<%@ Page Title="Item Details"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="InventoryDetails.aspx.cs"
    Inherits="GeoTest.Pages.Application.Inventory.InventoryDetails" %>

<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/inventory-details.css") %>"
          rel="stylesheet" />

    <a href="Inventory.aspx" class="back-inventory-btn">
        <i class="bi bi-arrow-left"></i>
        <span>Back to Inventory Page</span>
    </a>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="item-details-page">

        <!-- Page Heading -->

        <div class="details-heading">
            <h1>Item Details</h1>
            <p>View detailed information about the inventory item</p>
        </div>


        <!-- Item Summary -->

        <div class="item-summary">

            <div class="details-item-image">
                <img src="../../../../Images/Cement.png"
                     alt="Cement OPC 53 Grade" />
            </div>

            <div class="details-item-information">

                <h2>Cement (OPC 53 Grade)</h2>

                <p class="details-item-code">CEM - 001</p>

                <p class="details-item-unit">Unit : Bag</p>

                <span class="details-stock-badge">In Stock</span>

            </div>

            <div class="current-stock-summary">
                <strong>50</strong>
                <span>Current Stock</span>
            </div>

        </div>


        <!-- Item Information Table -->

        <div class="item-information-table">

            <!-- Row 1 -->

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-box-seam"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Category</span>
                    <strong>Construction Material</strong>
                </div>

            </div>

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-hourglass-split"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Unit</span>
                    <strong>Bag</strong>
                </div>

            </div>


            <!-- Row 2 -->

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-clipboard-check"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Current Stock</span>
                    <strong>50 Unit</strong>
                </div>

            </div>

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-exclamation-triangle"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Minimum Stock Level</span>
                    <strong>20 Unit</strong>
                </div>

            </div>


            <!-- Row 3 -->

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-house"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Storage Location</span>
                    <strong>Godown - A</strong>
                </div>

            </div>

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-truck"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Supplier</span>
                    <strong>UltraTech Cement</strong>
                </div>

            </div>


            <!-- Row 4 -->

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-calendar-event"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Purchase Date</span>
                    <strong>15-07-2026</strong>
                </div>

            </div>

            <div class="information-cell">

                <div class="information-icon">
                    <i class="bi bi-list"></i>
                </div>

                <div class="information-text">
                    <span class="information-label">Notes</span>
                    <strong>Keep in dry place.</strong>
                </div>

            </div>

        </div>


        <!-- Action Buttons -->

        <div class="details-actions">

            <button type="button" class="stock-in-btn">
                <i class="bi bi-plus-circle"></i>
                <span>Stock In</span>
            </button>

            <button type="button" class="stock-out-btn">
                <i class="bi bi-dash-circle"></i>
                <span>Stock Out</span>
            </button>

            <button type="button" class="edit-item-btn">
                <i class="bi bi-pencil"></i>
                <span>Edit</span>
            </button>

        </div>

    </div>

</asp:Content>
