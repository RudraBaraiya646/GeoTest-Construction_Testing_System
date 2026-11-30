<%@ Page Title="Item Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="InventoryDetails.aspx.cs" Inherits="GeoTest.Pages.Application.Inventory.InventoryDetails" %>

    <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">

        <link href="<%= ResolveUrl("~/Content/GeoTest/inventory-details.css?v=202611304") %>"
        rel="stylesheet" type="text/css" />

    </asp:Content>

    <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

        <a href="Inventory.aspx" class="back-inventory-btn">
            <i class="bi bi-arrow-left"></i>
            <span>Back to Inventory Page</span>
        </a>

    </asp:Content>


    <asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

        <div class="item-details-page">

            <!-- =========================
             PAGE HEADING
             ========================= -->

            <div class="details-heading">

                <h1>Item Details</h1>

                <p>
                    View detailed information about the inventory item
                </p>

                <asp:Label ID="lblActionMessage" runat="server" CssClass="inventory-validation-error"
                    EnableViewState="false" />

            </div>


            <!-- =========================
             ITEM SUMMARY
             ========================= -->

            <div class="item-summary">

                <div class="details-item-image">

                    <asp:Image ID="imgItem" runat="server" ImageUrl="~/Images/cement.png"
                        AlternateText="Inventory Item" />

                </div>


                <div class="details-item-information">

                    <h2>
                        <asp:Label ID="lblItemName" runat="server" />
                    </h2>

                    <p class="details-item-code">
                        <asp:Label ID="lblItemCode" runat="server" />
                    </p>

                    <p class="details-item-unit">
                        Unit :
                        <asp:Label ID="lblUnitSummary" runat="server" />
                    </p>

                    <asp:Label ID="lblStockBadge" runat="server" CssClass="details-stock-badge" />

                </div>


                <div class="current-stock-summary">

                    <strong>
                        <asp:Label ID="lblCurrentStockSummary" runat="server" />
                    </strong>

                    <span>
                        Current Stock
                    </span>

                </div>

            </div>


            <!-- =========================
             ITEM INFORMATION
             ========================= -->

            <div class="item-information-table">

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-box-seam"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Category</span>
                        <strong>
                            <asp:Label ID="lblCategory" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-hourglass-split"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Unit</span>
                        <strong>
                            <asp:Label ID="lblUnit" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-clipboard-check"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Current Stock</span>
                        <strong>
                            <asp:Label ID="lblCurrentStock" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-exclamation-triangle"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Minimum Stock Level</span>
                        <strong>
                            <asp:Label ID="lblMinimumStock" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-house"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Storage Location</span>
                        <strong>
                            <asp:Label ID="lblStorageLocation" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-truck"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Supplier</span>
                        <strong>
                            <asp:Label ID="lblSupplier" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell">
                    <div class="information-icon">
                        <i class="bi bi-calendar-event"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Purchase Date</span>
                        <strong>
                            <asp:Label ID="lblPurchaseDate" runat="server" />
                        </strong>
                    </div>
                </div>

                <div class="information-cell information-cell-wide">
                    <div class="information-icon">
                        <i class="bi bi-list"></i>
                    </div>
                    <div class="information-text">
                        <span class="information-label">Notes</span>
                        <strong>
                            <asp:Label ID="lblNotes" runat="server" />
                        </strong>
                    </div>
                </div>

            </div>


            <!-- =========================
             ACTION BUTTONS
             ========================= -->

            <div class="details-actions">

                <label for="stockInModal" class="details-action-button stock-in-btn">
                    <i class="bi bi-plus-circle"></i>
                    <span>Stock In</span>
                </label>

                <label for="stockOutModal" class="details-action-button stock-out-btn">
                    <i class="bi bi-dash-circle"></i>
                    <span>Stock Out</span>
                </label>

                <label for="editItemModal" class="details-action-button edit-item-btn">
                    <i class="bi bi-pencil"></i>
                    <span>Edit</span>
                </label>

            </div>


                                        <!-- =====================================================
             STOCK IN CHECKBOX
             ===================================================== -->

                                        <input type="checkbox" id="stockInModal" runat="server" clientidmode="Static"
                                            class="modal-toggle" />


                                        <!-- =========================
             STOCK IN MODAL
             ========================= -->

                                        <div class="inventory-modal">

                                            <div class="inventory-modal-content stock-modal-content">


                                                <!-- HEADER -->

                                                <div class="inventory-modal-header">

                                                    <div>

                                                        <div class="inventory-modal-title stock-in-title">

                                                            <i class="bi bi-plus-circle"></i>

                                                            <h2>
                                                                Stock In
                                                            </h2>

                                                        </div>

                                                        <p class="inventory-modal-description">
                                                            Add quantity to current stock.
                                                        </p>

                                                    </div>


                                                    <label for="stockInModal" class="modal-close">

                                                        <i class="bi bi-x"></i>

                                                    </label>

                                                </div>


                                                <!-- BODY -->

                                                <div class="inventory-modal-body">

                                                    <label for="txtStockInQuantity">
                                                        Quantity to Add
                                                    </label>


                                                    <asp:TextBox ID="txtStockInQuantity" runat="server"
                                                        CssClass="inventory-modal-input" TextMode="Number"
                                                        placeholder="Enter quantity">
                                                    </asp:TextBox>


                                                    <asp:RequiredFieldValidator ID="reqStockInQuantity" runat="server"
                                                        ControlToValidate="txtStockInQuantity" ValidationGroup="StockIn"
                                                        ErrorMessage="Please enter quantity."
                                                        CssClass="inventory-validation-error" Display="Dynamic">
                                                    </asp:RequiredFieldValidator>


                                                    <asp:RangeValidator ID="rangeStockInQuantity" runat="server"
                                                        ControlToValidate="txtStockInQuantity" ValidationGroup="StockIn"
                                                        Type="Integer" MinimumValue="1" MaximumValue="999999"
                                                        ErrorMessage="Quantity must be at least 1."
                                                        CssClass="inventory-validation-error" Display="Dynamic">
                                                    </asp:RangeValidator>

                                                </div>


                                                <!-- FOOTER -->

                                                <div class="inventory-modal-footer">

                                                    <label for="stockInModal" class="modal-cancel-btn">

                                                        Cancel

                                                    </label>


                                                    <asp:Button ID="btnAddStock" runat="server" Text="Add Stock"
                                                        ValidationGroup="StockIn" CausesValidation="true"
                                                        CssClass="modal-stock-in-btn" OnClick="btnAddStock_Click" />

                                                </div>

                                            </div>

                                        </div>


                                        <!-- =====================================================
             STOCK OUT CHECKBOX
             ===================================================== -->

                                        <input type="checkbox" id="stockOutModal" runat="server" clientidmode="Static"
                                            class="modal-toggle" />


                                        <!-- =========================
             STOCK OUT MODAL
             ========================= -->

                                        <div class="inventory-modal">

                                            <div class="inventory-modal-content stock-modal-content">


                                                <!-- HEADER -->

                                                <div class="inventory-modal-header">

                                                    <div>

                                                        <div class="inventory-modal-title stock-out-title">

                                                            <i class="bi bi-dash-circle"></i>

                                                            <h2>
                                                                Stock Out
                                                            </h2>

                                                        </div>

                                                        <p class="inventory-modal-description">
                                                            Remove quantity from current stock.
                                                        </p>

                                                    </div>


                                                    <label for="stockOutModal" class="modal-close">

                                                        <i class="bi bi-x"></i>

                                                    </label>

                                                </div>


                                                <!-- BODY -->

                                                <div class="inventory-modal-body">

                                                    <label for="txtStockOutQuantity">
                                                        Quantity to Remove
                                                    </label>


                                                    <asp:TextBox ID="txtStockOutQuantity" runat="server"
                                                        CssClass="inventory-modal-input" TextMode="Number"
                                                        placeholder="Enter quantity">
                                                    </asp:TextBox>


                                                    <asp:RequiredFieldValidator ID="reqStockOutQuantity" runat="server"
                                                        ControlToValidate="txtStockOutQuantity"
                                                        ValidationGroup="StockOut" ErrorMessage="Please enter quantity."
                                                        CssClass="inventory-validation-error" Display="Dynamic">
                                                    </asp:RequiredFieldValidator>


                                                    <asp:RangeValidator ID="rangeStockOutQuantity" runat="server"
                                                        ControlToValidate="txtStockOutQuantity"
                                                        ValidationGroup="StockOut" Type="Integer" MinimumValue="1"
                                                        MaximumValue="999999"
                                                        ErrorMessage="Quantity must be at least 1."
                                                        CssClass="inventory-validation-error" Display="Dynamic">
                                                    </asp:RangeValidator>

                                                    <asp:RangeValidator ID="RangeValidator1" runat="server"
                                                        ControlToValidate="txtStockOutQuantity"
                                                        ValidationGroup="StockOut" Type="Integer" MinimumValue="1"
                                                        MaximumValue="50"
                                                        ErrorMessage="Quantity must be between 1 and 50."
                                                        CssClass="inventory-validation-error" Display="Dynamic">
                                                    </asp:RangeValidator>

                                                </div>

                                                <!-- FOOTER -->

                                                <div class="inventory-modal-footer">

                                                    <label for="stockOutModal" class="modal-cancel-btn">

                                                        Cancel

                                                    </label>


                                                    <asp:Button ID="btnRemoveStock" runat="server" Text="Remove Stock"
                                                        ValidationGroup="StockOut" CausesValidation="true"
                                                        CssClass="modal-stock-out-btn" OnClick="btnRemoveStock_Click" />

                                                </div>

                                            </div>

                                        </div>


                                        <!-- =====================================================
             EDIT CHECKBOX
             ===================================================== -->

                                        <input type="checkbox" id="editItemModal" runat="server" clientidmode="Static"
                                            class="modal-toggle" />


                                        <!-- =========================
             EDIT MODAL
             ========================= -->

                                        <div class="inventory-modal">

                                            <div class="inventory-modal-content edit-modal-content">


                                                <!-- HEADER -->

                                                <div class="inventory-modal-header">

                                                    <div>

                                                        <div class="inventory-modal-title edit-title">

                                                            <i class="bi bi-pencil"></i>

                                                            <h2>
                                                                Edit Item
                                                            </h2>

                                                        </div>

                                                        <p class="inventory-modal-description">
                                                            Update inventory item information.
                                                        </p>

                                                    </div>


                                                    <label for="editItemModal" class="modal-close">

                                                        <i class="bi bi-x"></i>

                                                    </label>

                                                </div>


                                                <!-- BODY -->

                                                <div class="inventory-modal-body">


                                                    <!-- ITEM NAME -->

                                                    <div class="edit-form-group full-width">

                                                        <label for="txtEditItemName">
                                                            Item Name
                                                        </label>


                                                        <asp:TextBox ID="txtEditItemName" runat="server"
                                                            CssClass="edit-form-input" Text="Cement (OPC 53 Grade)">
                                                        </asp:TextBox>


                                                        <asp:RequiredFieldValidator ID="reqEditItemName" runat="server"
                                                            ControlToValidate="txtEditItemName"
                                                            ValidationGroup="EditItem"
                                                            ErrorMessage="Item name is required."
                                                            CssClass="inventory-validation-error" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>

                                                    </div>


                                                    <!-- ITEM CODE + CATEGORY -->

                                                    <div class="edit-form-row">

                                                        <div class="edit-form-group">

                                                            <label for="txtEditItemCode">
                                                                Item Code
                                                            </label>


                                                            <asp:TextBox ID="txtEditItemCode" runat="server"
                                                                CssClass="edit-form-input" Text="CEM - 001">
                                                            </asp:TextBox>


                                                            <asp:RequiredFieldValidator ID="reqEditItemCode"
                                                                runat="server" ControlToValidate="txtEditItemCode"
                                                                ValidationGroup="EditItem"
                                                                ErrorMessage="Item code is required."
                                                                CssClass="inventory-validation-error" Display="Dynamic">
                                                            </asp:RequiredFieldValidator>

                                                        </div>


                                                        <div class="edit-form-group">

                                                            <label for="txtEditCategory">
                                                                Category
                                                            </label>


                                                            <asp:TextBox ID="txtEditCategory" runat="server"
                                                                CssClass="edit-form-input" Text="Construction Material">
                                                            </asp:TextBox>


                                                            <asp:RequiredFieldValidator ID="reqEditCategory"
                                                                runat="server" ControlToValidate="txtEditCategory"
                                                                ValidationGroup="EditItem"
                                                                ErrorMessage="Category is required."
                                                                CssClass="inventory-validation-error" Display="Dynamic">
                                                            </asp:RequiredFieldValidator>

                                                        </div>

                                                    </div>


                                                    <!-- UNIT + MINIMUM STOCK -->

                                                    <div class="edit-form-row">

                                                        <div class="edit-form-group">

                                                            <label for="txtEditUnit">
                                                                Unit
                                                            </label>


                                                            <asp:TextBox ID="txtEditUnit" runat="server"
                                                                CssClass="edit-form-input" Text="Bag">
                                                            </asp:TextBox>


                                                            <asp:RequiredFieldValidator ID="reqEditUnit" runat="server"
                                                                ControlToValidate="txtEditUnit"
                                                                ValidationGroup="EditItem"
                                                                ErrorMessage="Unit is required."
                                                                CssClass="inventory-validation-error" Display="Dynamic">
                                                            </asp:RequiredFieldValidator>

                                                        </div>


                                                        <div class="edit-form-group">

                                                            <label for="txtEditMinimumStock">
                                                                Minimum Stock Level
                                                            </label>


                                                            <asp:TextBox ID="txtEditMinimumStock" runat="server"
                                                                CssClass="edit-form-input" TextMode="Number" Text="20">
                                                            </asp:TextBox>


                                                            <asp:RequiredFieldValidator ID="reqEditMinimumStock"
                                                                runat="server" ControlToValidate="txtEditMinimumStock"
                                                                ValidationGroup="EditItem"
                                                                ErrorMessage="Minimum stock level is required."
                                                                CssClass="inventory-validation-error" Display="Dynamic">
                                                            </asp:RequiredFieldValidator>


                                                            <asp:RangeValidator ID="rangeEditMinimumStock"
                                                                runat="server" ControlToValidate="txtEditMinimumStock"
                                                                ValidationGroup="EditItem" Type="Integer"
                                                                MinimumValue="0" MaximumValue="999999"
                                                                ErrorMessage="Minimum stock level cannot be negative."
                                                                CssClass="inventory-validation-error" Display="Dynamic">
                                                            </asp:RangeValidator>

                                                        </div>

                                                    </div>


                                                    <!-- STORAGE LOCATION -->

                                                    <div class="edit-form-group full-width">

                                                        <label for="txtEditStorageLocation">
                                                            Storage Location
                                                        </label>


                                                        <asp:TextBox ID="txtEditStorageLocation" runat="server"
                                                            CssClass="edit-form-input" Text="Godown - A">
                                                        </asp:TextBox>


                                                        <asp:RequiredFieldValidator ID="reqEditStorageLocation"
                                                            runat="server" ControlToValidate="txtEditStorageLocation"
                                                            ValidationGroup="EditItem"
                                                            ErrorMessage="Storage location is required."
                                                            CssClass="inventory-validation-error" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>

                                                    </div>


                                                    <!-- SUPPLIER -->

                                                    <div class="edit-form-group full-width">

                                                        <label for="txtEditSupplier">
                                                            Supplier
                                                        </label>


                                                        <asp:TextBox ID="txtEditSupplier" runat="server"
                                                            CssClass="edit-form-input" Text="UltraTech Cement">
                                                        </asp:TextBox>


                                                        <asp:RequiredFieldValidator ID="reqEditSupplier" runat="server"
                                                            ControlToValidate="txtEditSupplier"
                                                            ValidationGroup="EditItem"
                                                            ErrorMessage="Supplier is required."
                                                            CssClass="inventory-validation-error" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>

                                                    </div>


                                                    <!-- NOTES -->

                                                    <div class="edit-form-group full-width">

                                                        <label for="txtEditNotes">
                                                            Notes
                                                        </label>


                                                        <asp:TextBox ID="txtEditNotes" runat="server"
                                                            CssClass="edit-form-textarea" TextMode="MultiLine"
                                                            Text="Keep in dry place.">
                                                        </asp:TextBox>


                                                        <asp:RequiredFieldValidator ID="reqEditNotes" runat="server"
                                                            ControlToValidate="txtEditNotes" ValidationGroup="EditItem"
                                                            ErrorMessage="Notes are required."
                                                            CssClass="inventory-validation-error" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>

                                                    </div>

                                                </div>


                                                <!-- FOOTER -->

                                                <div class="inventory-modal-footer">

                                                    <label for="editItemModal" class="modal-cancel-btn">

                                                        Cancel

                                                    </label>


                                                    <asp:Button ID="btnSaveChanges" runat="server" Text="Save Changes"
                                                        ValidationGroup="EditItem" CausesValidation="true"
                                                        CssClass="modal-save-btn" OnClick="btnSaveChanges_Click"
                                                        UseSubmitBehavior="false" />

                                                </div>

                                            </div>

                                        </div>

                                    </div>

    </asp:Content>