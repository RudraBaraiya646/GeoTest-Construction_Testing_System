<%@ Page Title="Generate Report"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TestDetails.aspx.cs"
    Inherits="GeoTest.Pages.Application.Reports.TestDetails" %>

<asp:Content
    ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link href="<%= ResolveUrl("~/Content/GeoTest/generate-report.css") %>"
        rel="stylesheet"
        type="text/css" />

</asp:Content>

<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <div class="generate-report-page-header">
        <h1>Generate Report</h1>
    </div>

</asp:Content>

<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="generate-report-page">

        <!-- STEP INDICATOR -->

        <div class="report-steps report-steps-two">

            <div class="report-step report-step-active">
                <div class="report-step-number">1</div>
                <span class="report-step-text">Site &amp; Project Details</span>
            </div>

            <div class="report-step report-step-active">
                <div class="report-step-number">2</div>
                <span class="report-step-text">Test Details</span>
            </div>

            <div class="report-step">
                <div class="report-step-number">3</div>
                <span class="report-step-text">Download Report</span>
            </div>

        </div>


        <!-- TEST DETAILS FORM -->

        <div class="report-form-container">

            <div class="report-form-heading">
                <h2>Test Details</h2>
                <p>Add the Tests performed and their results</p>
            </div>

            <div class="report-form">

                <!-- MACHINE TYPE AND TEST TYPE -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtMachineType">
                            Machine Type
                        </label>

                        <asp:TextBox
                            ID="txtMachineType"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="Select Machine Type" />

                        <asp:RequiredFieldValidator
                            ID="valMachineType"
                            runat="server"
                            ControlToValidate="txtMachineType"
                            ErrorMessage="Please enter the machine type."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />

                    </div>

                    <div class="report-form-group">

                        <label for="ddlTestType">
                            Test Type
                        </label>

                        <asp:DropDownList
                            ID="ddlTestType"
                            runat="server"
                            CssClass="report-form-input">

                            <asp:ListItem
                                Text="Select Type"
                                Value=""
                                Selected="True" />

                            <asp:ListItem
                                Text="Compressive Strength Test"
                                Value="CompressiveStrength" />

                            <asp:ListItem
                                Text="Concrete Cube Test"
                                Value="ConcreteCube" />

                            <asp:ListItem
                                Text="Soil Test"
                                Value="Soil" />

                            <asp:ListItem
                                Text="Aggregate Test"
                                Value="Aggregate" />

                            <asp:ListItem
                                Text="Other"
                                Value="Other" />

                        </asp:DropDownList>

                        <asp:RequiredFieldValidator
                            ID="valTestType"
                            runat="server"
                            ControlToValidate="ddlTestType"
                            InitialValue=""
                            ErrorMessage="Please select a test type."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />

                    </div>

                </div>


                <!-- SAMPLE DESCRIPTION -->

                <div class="report-form-row">

                    <div class="report-form-group report-form-full">

                        <label for="txtSampleDescription">
                            Sample Description / Id
                        </label>

                        <asp:TextBox
                            ID="txtSampleDescription"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="e.g. ABC - 020" />

                        <asp:RequiredFieldValidator
                            ID="valSampleDescription"
                            runat="server"
                            ControlToValidate="txtSampleDescription"
                            ErrorMessage="Please enter the sample description or ID."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />

                    </div>

                </div>


                <!-- QUANTITY AND TEST METHOD -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtQuantity">
                            Quantity
                        </label>

                       
                        <asp:TextBox
                            ID="txtQuantity"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="e.g. 3" />

                        <asp:RequiredFieldValidator
                            ID="valQuantity"
                            runat="server"
                            ControlToValidate="txtQuantity"
                            ErrorMessage="Please enter the quantity."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />

                        <asp:RegularExpressionValidator
                            ID="valQuantityFormat"
                            runat="server"
                            ControlToValidate="txtQuantity"
                            ValidationExpression="^[0-9]+$"
                            ErrorMessage="Quantity must contain numbers only."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />
                        

                    </div>

                    <div class="report-form-group">

                        <label for="txtTestMethod">
                            Test Method / Standard
                        </label>

                        <asp:TextBox
                            ID="txtTestMethod"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="e.g. 516 : 1959" />

                        <asp:RequiredFieldValidator
                            ID="valTestMethod"
                            runat="server"
                            ControlToValidate="txtTestMethod"
                            ErrorMessage="Please enter the test method or standard."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="TestDetails" />

                    </div>

                </div>


                <!-- FORM MESSAGE -->

                <asp:Label
                    ID="lblFormMessage"
                    runat="server"
                    CssClass="report-form-message" />


                <!-- BUTTONS -->

                <div class="report-form-actions">

                    <asp:Button
                        ID="btnBack"
                        runat="server"
                        Text="← Back"
                        CssClass="report-cancel-button"
                        CausesValidation="false"
                        OnClick="btnBack_Click" />

                    <asp:Button
                        ID="btnSaveNext"
                        runat="server"
                        Text="Save &amp; Next"
                        CssClass="report-next-button"
                        CausesValidation="true"
                        ValidationGroup="TestDetails"
                        OnClick="btnSaveNext_Click" />

                </div>

            </div>

        </div>

    </div>

</asp:Content>
