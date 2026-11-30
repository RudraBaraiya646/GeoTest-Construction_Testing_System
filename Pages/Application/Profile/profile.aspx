<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="profile.aspx.cs" Inherits="GeoTest.Pages.Application.Profile.profile" %>

    <asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">

        <link rel="stylesheet" href="<%= ResolveUrl("~/Content/GeoTest/profile.css?v=202611305") %>" type="text/css" />

    </asp:Content>

    <asp:Content ID="HeaderContent" ContentPlaceHolderID="HeaderContent" runat="server">

        <div class="profile-page-header">
            <h1>Profile</h1>
            <p>View your account details and manage your password.</p>
        </div>

    </asp:Content>

    <asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

        <div class="profile-page">

            <div class="profile-layout">

                <!-- LEFT: PROFILE INFORMATION CARD -->

                <section class="profile-info-card">

                    <h2 class="card-heading">Profile Information</h2>

                    <div class="profile-avatar">
                        <asp:Label ID="lblCardInitial" runat="server" />
                    </div>

                    <div class="profile-identity">
                        <h3>
                            <asp:Label ID="lblCardName" runat="server" />
                        </h3>
                        <p>
                            <asp:Label ID="lblCardDesignation" runat="server" />
                        </p>
                    </div>

                    <div class="profile-status">
                        <span class="status-dot"></span>
                        <asp:Label ID="lblCardStatus" runat="server" />
                    </div>

                    <div class="profile-divider"></div>

                    <div class="profile-detail">
                        <i class="bi bi-envelope"></i>
                        <div>
                            <span>Email</span>
                            <p>
                                <asp:Label ID="lblCardEmail" runat="server" />
                            </p>
                        </div>
                    </div>

                    <div class="profile-detail">
                        <i class="bi bi-telephone"></i>
                        <div>
                            <span>Phone</span>
                            <p>
                                <asp:Label ID="lblCardPhone" runat="server" />
                            </p>
                        </div>
                    </div>

                    <div class="profile-detail">
                        <i class="bi bi-building"></i>
                        <div>
                            <span>Department</span>
                            <p>
                                <asp:Label ID="lblCardDepartment" runat="server" />
                            </p>
                        </div>
                    </div>

                    <div class="profile-detail">
                        <i class="bi bi-geo-alt"></i>
                        <div>
                            <span>Location</span>
                            <p>
                                <asp:Label ID="lblCardLocation" runat="server" />
                            </p>
                        </div>
                    </div>

                </section>


                <!-- RIGHT: ACCOUNT DETAILS CARD -->

                <section class="account-card">

                    <div class="account-section">

                        <h2 class="card-heading">Account Details</h2>

                        <div class="account-grid">

                            <div class="profile-field">
                                <asp:Label ID="lblFullName" runat="server" AssociatedControlID="txtFullName"
                                    Text="Full Name" />

                                <asp:TextBox ID="txtFullName" runat="server" CssClass="profile-input" ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblDesignation" runat="server" AssociatedControlID="txtDesignation"
                                    Text="Designation" />

                                <asp:TextBox ID="txtDesignation" runat="server" CssClass="profile-input"
                                    ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" Text="Email" />

                                <asp:TextBox ID="txtEmail" runat="server" CssClass="profile-input" ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblPhone" runat="server" AssociatedControlID="txtPhone"
                                    Text="Phone Number" />

                                <asp:TextBox ID="txtPhone" runat="server" CssClass="profile-input" ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblDepartment" runat="server" AssociatedControlID="txtDepartment"
                                    Text="Department" />

                                <asp:TextBox ID="txtDepartment" runat="server" CssClass="profile-input"
                                    ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblLocation" runat="server" AssociatedControlID="txtLocation"
                                    Text="Location" />

                                <asp:TextBox ID="txtLocation" runat="server" CssClass="profile-input" ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblEmployeeId" runat="server" AssociatedControlID="txtEmployeeId"
                                    Text="Employee ID" />

                                <asp:TextBox ID="txtEmployeeId" runat="server" CssClass="profile-input"
                                    ReadOnly="true" />
                            </div>

                            <div class="profile-field">
                                <asp:Label ID="lblAccountRole" runat="server" AssociatedControlID="txtAccountRole"
                                    Text="Account Role" />

                                <asp:TextBox ID="txtAccountRole" runat="server" CssClass="profile-input"
                                    ReadOnly="true" />
                            </div>

                        </div>


                        <!-- CHANGE PASSWORD -->
                    </div>


                    <div class="password-section">

                        <h2 class="card-heading">Change Password</h2>

                        <div class="password-field">

                            <asp:Label ID="lblCurrentPassword" runat="server" AssociatedControlID="txtCurrentPassword"
                                Text="Current Password" />

                            <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password"
                                CssClass="profile-input" placeholder="Enter current password" />

                            <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server"
                                ControlToValidate="txtCurrentPassword" ErrorMessage="Current Password is required."
                                Display="Dynamic" CssClass="validation-error" ValidationGroup="ProfileGroup" />

                        </div>

                        <div class="password-field">

                            <asp:Label ID="lblNewPassword" runat="server" AssociatedControlID="txtNewPassword"
                                Text="New Password" />

                            <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="profile-input"
                                placeholder="Enter new password" />

                            <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server"
                                ControlToValidate="txtNewPassword" ErrorMessage="New Password is required."
                                Display="Dynamic" CssClass="validation-error" ValidationGroup="ProfileGroup" />

                        </div>

                        <asp:RegularExpressionValidator ID="revNewPasswordLength" runat="server"
                            ControlToValidate="txtNewPassword" ValidationExpression="^.{8,}$"
                            ErrorMessage="New Password must be at least 8 characters." Display="Dynamic"
                            CssClass="validation-error" ValidationGroup="ProfileGroup" />

                        <div class="password-field">

                            <asp:Label ID="lblConfirmPassword" runat="server" AssociatedControlID="txtConfirmPassword"
                                Text="Confirm Password" />

                            <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"
                                CssClass="profile-input" placeholder="Confirm new password" />

                            <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server"
                                ControlToValidate="txtConfirmPassword" ErrorMessage="Confirm Password is required."
                                Display="Dynamic" CssClass="validation-error" ValidationGroup="ProfileGroup" />

                            <asp:CompareValidator ID="cvConfirmPassword" runat="server"
                                ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword"
                                Operator="Equal" Type="String" ErrorMessage="Passwords do not match." Display="Dynamic"
                                CssClass="validation-error" ValidationGroup="ProfileGroup" />

                        </div>


                        <div class="profile-actions">

                            <asp:Label ID="lblMessage" runat="server" CssClass="validation-error" />

                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false"
                                CssClass="profile-btn profile-btn-cancel" OnClick="btnCancel_Click" />

                            <asp:Button ID="btnSaveChanges" runat="server" Text="Save Changes" CausesValidation="true"
                                ValidationGroup="ProfileGroup" CssClass="profile-btn profile-btn-save"
                                OnClick="btnSaveChanges_Click" />

                        </div>

                    </div>

                </section>

            </div>

        </div>

    </asp:Content>