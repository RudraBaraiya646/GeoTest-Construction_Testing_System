
<%@ Page Title="Add New Item"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddInventory.aspx.cs"
    Inherits="GeoTest.Pages.Application.Inventory.AddInventory" %>

<asp:Content
    ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/add-inventory.css") %>"
          rel="stylesheet"
          type="text/css" />

</asp:Content>

<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <H2>
        Add Items
    </H2>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="add-inventory-page">

        <div class="add-page-heading">
            <h1>Add New Item</h1>
            <p>Fill in the details to add a new inventory item</p>
        </div>

        <div class="add-inventory-card">

            <!-- Existing Validation Messages -->

            <asp:Panel
                ID="pnlValidationErrors"
                runat="server"
                CssClass="validation-summary"
                Visible="false">

                <strong>Please correct the following errors:</strong>

                <asp:BulletedList
                    ID="blValidationErrors"
                    runat="server"
                    CssClass="validation-list" />

            </asp:Panel>


            <!-- FORM MESSAGE -->

            <asp:Label
                ID="lblFormMessage"
                runat="server"
                EnableViewState="false" />


            <!-- FORM FIELDS -->

            <div class="add-inventory-form">

                <!-- LEFT COLUMN -->

                <div class="form-column">

                    <!-- ITEM IMAGE -->

                    <div class="form-group">

                        <label for="itemImage">Item Image</label>

                        <label for="itemImage" class="image-upload-box">
                            <i class="bi bi-cloud-arrow-up"></i>
                            <span>Upload Image</span>
                        </label>

                        <asp:FileUpload
                            ID="itemImage"
                            ClientIDMode="Static"
                            runat="server"
                            CssClass="image-file-input"
                            accept=".jpg,.jpeg,.png,.webp" />

                    </div>


                    <!-- UNIT -->

                    <div class="form-group">

                        <label for="ddlUnit">
                            Unit <span class="required">*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlUnit"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control">

                            <asp:ListItem Text="Select Unit" Value="" />
                            <asp:ListItem Text="Bag" Value="Bag" />
                            <asp:ListItem Text="CFT" Value="CFT" />
                            <asp:ListItem Text="Piece" Value="Piece" />
                            <asp:ListItem Text="Kg" Value="Kg" />
                            <asp:ListItem Text="Litre" Value="Litre" />
                            <asp:ListItem Text="Box" Value="Box" />

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valUnit"
                            runat="server"
                            ControlToValidate="ddlUnit"
                            InitialValue=""
                            ErrorMessage="Please select a unit."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- MINIMUM STOCK -->

                    <div class="form-group">

                        <label for="txtMinimumStock">
                            Minimum Stock Level <span class="required">*</span>
                        </label>

                        <asp:TextBox
                            ID="txtMinimumStock"
                            runat="server"
                            ClientIDMode="Static"
                            TextMode="Number"
                            min="0"
                            step="1"
                            CssClass="form-control"
                            MaxLength="8"
                            placeholder="e.g. 20" />

                        <asp:RequiredFieldValidator
                            ID="valMinimumStockRequired"
                            runat="server"
                            ControlToValidate="txtMinimumStock"
                            ErrorMessage="Please enter the minimum stock level."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                        <asp:RegularExpressionValidator
                            ID="valMinimumStockFormat"
                            runat="server"
                            ControlToValidate="txtMinimumStock"
                            ValidationExpression="^[0-9]{1,8}$"
                            ErrorMessage="Minimum stock must be a whole number between 0 and 99999999."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- SUPPLIER (OPTIONAL) -->

                    <div class="form-group">

                        <label for="txtSupplier">Supplier</label>

                        <asp:TextBox
                            ID="txtSupplier"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="e.g. UltraTech Cement" />

                    </div>

                </div>


                <!-- RIGHT COLUMN -->

                <div class="form-column">

                    <!-- ITEM NAME -->

                    <div class="form-group">

                        <label for="txtItemName">
                            Item Name <span class="required">*</span>
                        </label>

                        <asp:TextBox
                            ID="txtItemName"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="e.g. Cement (OPC 53 Grade)" />

                        <asp:RequiredFieldValidator
                            ID="valItemName"
                            runat="server"
                            ControlToValidate="txtItemName"
                            ErrorMessage="Please enter the item name."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- CATEGORY -->

                    <div class="form-group">

                        <label for="ddlCategory">
                            Category <span class="required">*</span>
                        </label>

                        <asp:DropDownList
                            ID="ddlCategory"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control">

                            <asp:ListItem Text="Select Category" Value="" />
                            <asp:ListItem
                                Text="Construction Material"
                                Value="Construction Material" />
                            <asp:ListItem Text="Tools" Value="Tools" />
                            <asp:ListItem
                                Text="Safety Equipment"
                                Value="Safety Equipment" />
                            <asp:ListItem
                                Text="Electrical"
                                Value="Electrical" />
                            <asp:ListItem Text="Other" Value="Other" />

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valCategory"
                            runat="server"
                            ControlToValidate="ddlCategory"
                            InitialValue=""
                            ErrorMessage="Please select a category."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- CURRENT STOCK -->

                    <div class="form-group">

                        <label for="txtCurrentStock">
                            Current Stock <span class="required">*</span>
                        </label>

                        <asp:TextBox
                            ID="txtCurrentStock"
                            runat="server"
                            ClientIDMode="Static"
                            TextMode="Number"
                            min="0"
                            step="1"
                            CssClass="form-control"
                            MaxLength="8"
                            placeholder="e.g. 50" />

                        <asp:RequiredFieldValidator
                            ID="valCurrentStockRequired"
                            runat="server"
                            ControlToValidate="txtCurrentStock"
                            ErrorMessage="Please enter the current stock."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                        <asp:RegularExpressionValidator
                            ID="valCurrentStockFormat"
                            runat="server"
                            ControlToValidate="txtCurrentStock"
                            ValidationExpression="^[0-9]{1,8}$"
                            ErrorMessage="Current stock must be a whole number between 0 and 99999999."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- STORAGE LOCATION -->

                    <div class="form-group">

                        <label for="txtStorageLocation">
                            Storage Location <span class="required">*</span>
                        </label>

                        <asp:TextBox
                            ID="txtStorageLocation"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="e.g. Godown - A" />

                        <asp:RequiredFieldValidator
                            ID="valStorageLocation"
                            runat="server"
                            ControlToValidate="txtStorageLocation"
                            ErrorMessage="Please enter the storage location."
                            CssClass="add-validation-error"
                            Display="Dynamic"
                            ValidationGroup="AddInventory" />

                    </div>


                    <!-- PURCHASE DATE (OPTIONAL) -->

                    <div class="form-group">

                        <label for="txtPurchaseDate">Purchase Date</label>

                        <asp:TextBox
                            ID="txtPurchaseDate"
                            runat="server"
                            ClientIDMode="Static"
                            TextMode="Date"
                            CssClass="form-control" />

                    </div>

                </div>

            </div>


            


            <!-- FORM BUTTONS -->

            <div class="form-footer">

                <a href="Inventory.aspx" class="cancel-item-btn">
                    Cancel
                </a>

                <asp:Button
                    ID="btnSaveItem"
                    runat="server"
                    Text="Save Item"
                    CssClass="save-item-btn"
                    CausesValidation="true"
                    ValidationGroup="AddInventory"
                    OnClick="btnSaveItem_Click" />

            </div>

        </div>

    </div>

</asp:Content>