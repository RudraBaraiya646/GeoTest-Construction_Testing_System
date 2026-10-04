<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddMachine.aspx.cs" Inherits="GeoTest.Pages.AddMachine" %>
<asp:Content ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <h2>Add Machine</h2>

</asp:Content>


<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/addmachine.css") %>"
          rel="stylesheet" />

    <div class="add-machine-page">

        <div class="machine-form-card">

            <!-- ================= CARD HEADER ================= -->

            <div class="machine-form-header">

                <h2>Machine Information</h2>

                <p>
                    Enter the details of the machine to add in the system.
                </p>

            </div>


            <!-- ================= FORM BODY ================= -->

            <div class="machine-form-body">



                <!-- ================= ROW 1 ================= -->

                <div class="form-row">

                    <!-- MACHINE NAME -->

                    <div class="form-group">

                        <label>Machine Name</label>

                        <asp:TextBox
                            ID="txtMachineName"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter machine name">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvMachineName"
                            runat="server"
                            ControlToValidate="txtMachineName"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Machine Name is required."
                            Text="Machine name is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>


                    <!-- MACHINE CODE -->

                    <div class="form-group">

                        <label>Machine Code / ID</label>

                        <asp:TextBox
                            ID="txtMachineCode"
                            runat="server"
                            CssClass="form-control"
                            placeholder="e.g. MCH-001">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvMachineCode"
                            runat="server"
                            ControlToValidate="txtMachineCode"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Machine Code / ID is required."
                            Text="Machine code is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>


                    <!-- MACHINE CATEGORY -->

                    <div class="form-group">

                        <label>Machine Category</label>

                        <asp:DropDownList
                            ID="ddlMachineCategory"
                            runat="server"
                            CssClass="form-control">

                            <asp:ListItem
                                Text="Select category"
                                Value="">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Concrete Testing"
                                Value="Concrete Testing">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Material Testing"
                                Value="Material Testing">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Soil Testing"
                                Value="Soil Testing">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="General Testing"
                                Value="General Testing">
                            </asp:ListItem>

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="rfvMachineCategory"
                            runat="server"
                            ControlToValidate="ddlMachineCategory"
                            InitialValue=""
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Please select a machine category."
                            Text="Category is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>

                </div>


                <!-- ================= ROW 2 ================= -->

                <div class="form-row">

                    <!-- MANUFACTURER -->

                    <div class="form-group">

                        <label>Manufacturer</label>

                        <asp:TextBox
                            ID="txtManufacturer"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter manufacturer">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvManufacturer"
                            runat="server"
                            ControlToValidate="txtManufacturer"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Manufacturer is required."
                            Text="Manufacturer is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>


                    <!-- MODEL -->

                    <div class="form-group">

                        <label>Model</label>

                        <asp:TextBox
                            ID="txtModel"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter model number">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvModel"
                            runat="server"
                            ControlToValidate="txtModel"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Model is required."
                            Text="Model is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>


                    <!-- SERIAL NUMBER -->

                    <div class="form-group">

                        <label>Serial Number</label>

                        <asp:TextBox
                            ID="txtSerialNumber"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter serial number">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvSerialNumber"
                            runat="server"
                            ControlToValidate="txtSerialNumber"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Serial Number is required."
                            Text="Serial number is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>

                </div>


                <!-- ================= ROW 3 ================= -->

                <div class="form-row">

                    <!-- PURCHASE DATE -->

                    <div class="form-group">

                        <label>Purchase Date</label>

                        <asp:TextBox
                            ID="txtPurchaseDate"
                            runat="server"
                            CssClass="form-control"
                            placeholder="mm/dd/yyyy">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvPurchaseDate"
                            runat="server"
                            ControlToValidate="txtPurchaseDate"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Purchase Date is required."
                            Text="Purchase date is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="revPurchaseDate"
                            runat="server"
                            ControlToValidate="txtPurchaseDate"
                            ValidationGroup="MachineValidation"
                            ValidationExpression="^(0[1-9]|1[0-2])/(0[1-9]|[12][0-9]|3[01])/[0-9]{4}$"
                            ErrorMessage="Purchase Date must be in MM/DD/YYYY format."
                            Text="Use MM/DD/YYYY."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RegularExpressionValidator>

                    </div>


                    <!-- PURCHASE PRICE -->

                    <div class="form-group">

                        <label>Purchase Price</label>

                        <asp:TextBox
                            ID="txtPurchasePrice"
                            runat="server"
                            CssClass="form-control"
                            placeholder="0.00">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvPurchasePrice"
                            runat="server"
                            ControlToValidate="txtPurchasePrice"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Purchase Price is required."
                            Text="Purchase price is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="revPurchasePrice"
                            runat="server"
                            ControlToValidate="txtPurchasePrice"
                            ValidationGroup="MachineValidation"
                            ValidationExpression="^\d+(\.\d{1,2})?$"
                            ErrorMessage="Purchase Price must be a valid number."
                            Text="Enter a valid price."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RegularExpressionValidator>

                    </div>


                    <!-- CURRENT STATUS -->

                    <div class="form-group">

                        <label>Current Status</label>

                        <asp:DropDownList
                            ID="ddlCurrentStatus"
                            runat="server"
                            CssClass="form-control">

                            <asp:ListItem
                                Text="Active"
                                Value="Active">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Inactive"
                                Value="Inactive">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Maintenance"
                                Value="Maintenance">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>

                </div>


                <!-- ================= ROW 4 ================= -->

                <div class="form-row">

                    <!-- MACHINE LOCATION -->

                    <div class="form-group form-group-wide">

                        <label>Machine Location</label>

                        <asp:TextBox
                            ID="txtMachineLocation"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter location or lab area">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvMachineLocation"
                            runat="server"
                            ControlToValidate="txtMachineLocation"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Machine Location is required."
                            Text="Location is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                    </div>


                    <!-- OPERATING CONDITION -->

                    <div class="form-group">

                        <label>Operating Condition</label>

                        <asp:DropDownList
                            ID="ddlOperatingCondition"
                            runat="server"
                            CssClass="form-control">

                            <asp:ListItem
                                Text="Good"
                                Value="Good">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Fair"
                                Value="Fair">
                            </asp:ListItem>

                            <asp:ListItem
                                Text="Poor"
                                Value="Poor">
                            </asp:ListItem>

                        </asp:DropDownList>

                    </div>

                </div>


                <!-- ================= ROW 5 ================= -->

                <div class="form-row">

                    <!-- CALIBRATION DATE -->

                    <div class="form-group">

                        <label>Calibration Due Date</label>

                        <asp:TextBox
                            ID="txtCalibrationDueDate"
                            runat="server"
                            CssClass="form-control"
                            placeholder="mm/dd/yyyy">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvCalibrationDate"
                            runat="server"
                            ControlToValidate="txtCalibrationDueDate"
                            ValidationGroup="MachineValidation"
                            ErrorMessage="Calibration Due Date is required."
                            Text="Calibration date is required."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator
                            ID="revCalibrationDate"
                            runat="server"
                            ControlToValidate="txtCalibrationDueDate"
                            ValidationGroup="MachineValidation"
                            ValidationExpression="^(0[1-9]|1[0-2])/(0[1-9]|[12][0-9]|3[01])/[0-9]{4}$"
                            ErrorMessage="Calibration Due Date must be in MM/DD/YYYY format."
                            Text="Use MM/DD/YYYY."
                            Display="Dynamic"
                            CssClass="validation-error" ForeColor="Red"></asp:RegularExpressionValidator>

                    </div>


                    <!-- REMARKS -->

                    <div class="form-group form-group-wide">

                        <label>Remarks</label>

                        <asp:TextBox
                            ID="txtRemarks"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Any additional notes...">
                        </asp:TextBox>

                    </div>

                </div>


                <!-- ================= MACHINE IMAGE ================= -->
                

<div class="form-group image-upload-group">

    <label>Machine Image (Optional)</label>

    <asp:FileUpload
        ID="fuMachineImage"
        runat="server"
        CssClass="machine-image-input"
        accept=".png,.jpg,.jpeg" />

    <label for="<%= fuMachineImage.ClientID %>"
           class="image-upload-box">

        <div class="upload-content">

            <div class="upload-icon">
                <i class="bi bi-file-earmark-arrow-up-fill"></i>
            </div>

            <span class="upload-title">
                Click to upload
            </span>

            <span class="upload-description">
                PNG, JPG (max. 800×400px)
            </span>

        </div>

    </label>

</div>


                

            </div>


            <!-- ================= FOOTER ================= -->

            <div class="machine-form-footer">

                <asp:Button
                    ID="btnBack"
                    runat="server"
                    Text="Back"
                    CssClass="btn-secondary"
                    CausesValidation="false"
                    PostBackUrl="Application/Machines.aspx" />


                <div class="footer-actions">

                    <asp:Button
                        ID="btnCancel"
                        runat="server"
                        Text="Cancel"
                        CssClass="btn-secondary"
                        CausesValidation="false"
                        PostBackUrl="#" />


                    <asp:Button
                        ID="btnSaveMachine"
                        runat="server"
                        Text="Save Machine"
                        CssClass="btn-primary"
                        ValidationGroup="MachineValidation"
                        CausesValidation="true"
                        OnClick="btnSaveMachine_Click" />

                </div>

            </div>

        </div>

    </div>

</asp:Content>
