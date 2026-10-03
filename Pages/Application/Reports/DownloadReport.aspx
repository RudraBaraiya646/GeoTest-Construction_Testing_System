
<%@ Page Title="Generate Report"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DownloadReport.aspx.cs"
    Inherits="GeoTest.Pages.Application.Reports.DownloadReport" %>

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

        <div class="report-steps report-steps-three">

            <div class="report-step report-step-active">
                <div class="report-step-number">1</div>
                <span class="report-step-text">
                    Site &amp; Project Details
                </span>
            </div>

            <div class="report-step report-step-active">
                <div class="report-step-number">2</div>
                <span class="report-step-text">
                    Test Details
                </span>
            </div>

            <div class="report-step report-step-active">
                <div class="report-step-number">3</div>
                <span class="report-step-text">
                    Download Report
                </span>
            </div>

        </div>


        <!-- DOWNLOAD REPORT HEADING -->

        <div class="download-report-heading">
            <h2>Download Report</h2>
        </div>


        <!-- SUCCESS CARD -->

        <div class="download-report-content">

            <div class="download-success-card">

                <div class="download-success-icon">
                    <i class="bi bi-check2-square"></i>
                </div>

                <h2>Report Generated Successfully!</h2>

                <p class="download-success-description">
                    Your report is ready to download
                </p>

                <p class="download-success-instruction">
                    Click the below button to Download the Report
                </p>


                <!-- DOWNLOAD BUTTON -->

                <asp:Button
                    ID="btnDownloadReport"
                    runat="server"
                    Text="↓   Download Report"
                    CssClass="download-report-button"
                    OnClick="btnDownloadReport_Click" />


                <!-- DOWNLOAD MESSAGE -->

                <asp:Label
                    ID="lblDownloadMessage"
                    runat="server"
                    CssClass="download-report-message" />


                <!-- BACK TO REPORTS -->

                <asp:Button
                    ID="btnBackToReports"
                    runat="server"
                    Text="↩   Back To Reports"
                    CssClass="back-to-reports-button"
                    CausesValidation="false"
                    OnClick="btnBackToReports_Click" />

            </div>

        </div>


        <!-- BACK BUTTON -->

        <div class="download-page-actions">

            <asp:Button
                ID="btnBack"
                runat="server"
                Text="← Back"
                CssClass="report-cancel-button"
                CausesValidation="false"
                OnClick="btnBack_Click" />

        </div>

    </div>

</asp:Content>
