
<%@ Page Title="Generate Report"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="GenerateReport.aspx.cs"
    Inherits="GeoTest.Pages.Application.Reports.GenerateReport" %>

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

        <div class="report-steps report-steps-one">

            <div class="report-step report-step-active">
                <div class="report-step-number">1</div>
                <span class="report-step-text">Site &amp; Project Details</span>
            </div>

            <div class="report-step">
                <div class="report-step-number">2</div>
                <span class="report-step-text">Test Details</span>
            </div>

            <div class="report-step">
                <div class="report-step-number">3</div>
                <span class="report-step-text">Download Report</span>
            </div>

        </div>


        <!-- SITE AND PROJECT DETAILS -->

        <div class="report-form-container">

            <div class="report-form-heading">
                <h2>Site &amp; Project Details</h2>
                <p>Enter the Site and project related information</p>
            </div>

            <div class="report-form">

                <!-- CLIENT AND PROJECT -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtClientName">
                            Client/Company Name
                        </label>

                        <asp:TextBox
                            ID="txtClientName"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="Enter client or Company name" />

                        <asp:RequiredFieldValidator
                            ID="valClientName"
                            runat="server"
                            ControlToValidate="txtClientName"
                            ErrorMessage="Please enter the client/company name."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>


                    <div class="report-form-group">

                        <label for="txtProjectName">
                            Project/Site Name
                        </label>

                        <asp:TextBox
                            ID="txtProjectName"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="Enter Project or site name" />

                        <asp:RequiredFieldValidator
                            ID="valProjectName"
                            runat="server"
                            ControlToValidate="txtProjectName"
                            ErrorMessage="Please enter the project/site name."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>

                </div>


                <!-- SITE ADDRESS -->

                <div class="report-form-row">

                    <div class="report-form-group report-form-full">

                        <label for="txtSiteAddress">
                            Site Address / Location
                        </label>

                        <asp:TextBox
                            ID="txtSiteAddress"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="Enter site Address" />

                        <asp:RequiredFieldValidator
                            ID="valSiteAddress"
                            runat="server"
                            ControlToValidate="txtSiteAddress"
                            ErrorMessage="Please enter the site address."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>

                </div>


                <!-- WORK ORDER AND SAMPLE DATE -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtWorkOrder">
                            Work Order / Reference No.
                        </label>

                        <asp:TextBox
                            ID="txtWorkOrder"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="Enter Work Order or reference no." />

                        <asp:RequiredFieldValidator
                            ID="valWorkOrder"
                            runat="server"
                            ControlToValidate="txtWorkOrder"
                            ErrorMessage="Please enter the work order/reference number."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>


                    <div class="report-form-group">

                        <label for="txtSampleDate">
                            Sample Received Date
                        </label>

                        <asp:TextBox
                            ID="txtSampleDate"
                            runat="server"
                            CssClass="report-form-input"
                            TextMode="Date" />

                        <asp:RequiredFieldValidator
                            ID="valSampleDate"
                            runat="server"
                            ControlToValidate="txtSampleDate"
                            ErrorMessage="Please select the sample received date."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>

                </div>


                <!-- TEST DATE AND ENGINEER -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtTestDate">
                            Test Date
                        </label>

                        <asp:TextBox
                            ID="txtTestDate"
                            runat="server"
                            CssClass="report-form-input"
                            TextMode="Date" />

                        <asp:RequiredFieldValidator
                            ID="valTestDate"
                            runat="server"
                            ControlToValidate="txtTestDate"
                            ErrorMessage="Please select the test date."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>


                    <div class="report-form-group">

                        <label for="txtEngineer">
                            Engineer
                        </label>

                        <asp:TextBox
                            ID="txtEngineer"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="e.g. Garvi Patel" />

                        <asp:RequiredFieldValidator
                            ID="valEngineer"
                            runat="server"
                            ControlToValidate="txtEngineer"
                            ErrorMessage="Please enter the engineer's name."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>

                </div>


                <!-- CONTACT DETAILS -->

                <div class="report-form-row">

                    <div class="report-form-group">

                        <label for="txtSiteContact">
                            Site Contact Person
                        </label>

                        <asp:TextBox
                            ID="txtSiteContact"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="e.g. Mr. Om" />

                        <asp:RequiredFieldValidator
                            ID="valSiteContact"
                            runat="server"
                            ControlToValidate="txtSiteContact"
                            ErrorMessage="Please enter the site contact person."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>


                    <div class="report-form-group">

                        <label for="txtContactNumber">
                            Contact Number
                        </label>

                        <asp:TextBox
                            ID="txtContactNumber"
                            runat="server"
                            CssClass="report-form-input"
                            TextMode="Phone"
                            placeholder="+91 XXXXXXXXXX" />

                        <asp:RequiredFieldValidator
                            ID="valContactNumber"
                            runat="server"
                            ControlToValidate="txtContactNumber"
                            ErrorMessage="Please enter the contact number."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                        <asp:RegularExpressionValidator
                            ID="valContactNumberFormat"
                            runat="server"
                            ControlToValidate="txtContactNumber"
                            ValidationExpression="^\+?[0-9\s-]{10,15}$"
                            ErrorMessage="Enter a valid contact number."
                            CssClass="report-validation-error"
                            Display="Dynamic"
                            ValidationGroup="ReportDetails" />

                    </div>

                </div>


                <!-- REMARKS (OPTIONAL) -->

                <div class="report-form-row">

                    <div class="report-form-group report-form-full">

                        <label for="txtRemarks">
                            Remarks (Optional)
                        </label>

                        <asp:TextBox
                            ID="txtRemarks"
                            runat="server"
                            CssClass="report-form-input"
                            placeholder="E.g. Sample Collected From Site." />

                    </div>

                </div>


                <!-- VALIDATION SUMMARY -->

                <asp:ValidationSummary
                    ID="vsReportDetails"
                    runat="server"
                    ValidationGroup="ReportDetails"
                    CssClass="report-validation-summary"
                    HeaderText="Please correct the following:"
                    DisplayMode="BulletList"
                    ShowSummary="false"
                    ShowMessageBox="false" />


                <!-- FORM MESSAGE -->

                <asp:Label
                    ID="lblFormMessage"
                    runat="server"
                    CssClass="report-form-message" />


                <!-- BUTTONS -->

                <div class="report-form-actions">

                    <asp:Button
                        ID="btnCancel"
                        runat="server"
                        Text="Cancel"
                        CssClass="report-cancel-button"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />

                    <asp:Button
                        ID="btnSaveNext"
                        runat="server"
                        Text="Save &amp; Next"
                        CssClass="report-next-button"
                        CausesValidation="true"
                        ValidationGroup="ReportDetails"
                        OnClick="btnSaveNext_Click" />

                </div>

            </div>

        </div>

    </div>

</asp:Content>
