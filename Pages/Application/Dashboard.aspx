<%@ Page Title="Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="GeoTest.Pages.Dashboard" %>

<asp:Content
    ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <div>

        <h1 class="page-title">
            Dashboard
        </h1>

        <p class="page-subtitle">
            Welcome back, Garvi. Here's an overview of your GeoTest system.
        </p>

    </div>

</asp:Content>


<asp:Content
    ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="dashboard-cards">

        <div class="dashboard-card">

            <div class="dashboard-card-top">

                <div class="dashboard-card-icon">
                    <i class="bi bi-tools"></i>
                </div>

            </div>

            <div class="dashboard-card-label">
                Total Machines
            </div>

            <div class="dashboard-card-number">
                12
            </div>

        </div>


        <div class="dashboard-card">

            <div class="dashboard-card-top">

                <div class="dashboard-card-icon">
                    <i class="bi bi-people"></i>
                </div>

            </div>

            <div class="dashboard-card-label">
                Total Employees
            </div>

            <div class="dashboard-card-number">
                24
            </div>

        </div>


        <div class="dashboard-card">

            <div class="dashboard-card-top">

                <div class="dashboard-card-icon">
                    <i class="bi bi-file-earmark-text"></i>
                </div>

            </div>

            <div class="dashboard-card-label">
                Total Reports
            </div>

            <div class="dashboard-card-number">
                48
            </div>

        </div>


        <div class="dashboard-card">

            <div class="dashboard-card-top">

                <div class="dashboard-card-icon">
                    <i class="bi bi-box-seam"></i>
                </div>

            </div>

            <div class="dashboard-card-label">
                Inventory Items
            </div>

            <div class="dashboard-card-number">
                86
            </div>

        </div>

    </div>


    <div class="dashboard-section">

        <h2 class="dashboard-section-title">
            GeoTest Overview
        </h2>

        <p class="dashboard-section-text">
            GeoTest helps manage construction site testing,
            machines, employees, reports and inventory from one place.
        </p>

    </div>

</asp:Content>