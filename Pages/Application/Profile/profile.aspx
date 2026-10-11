<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="profile.aspx.cs" Inherits="GeoTest.Pages.Application.Profile.profile" %>

<asp:Content ID="HeaderContent"
    ContentPlaceHolderID="HeaderContent"
    runat="server">

    <link rel="stylesheet"
        href="<%= ResolveUrl("~/Content/GeoTest/profile-page.css") %>" />

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="profile-page">

        <div class="profile-layout">

            <!-- LEFT: PROFILE INFORMATION CARD -->

            <section class="profile-info-card">

                <h2 class="card-heading">Profile Information</h2>

                <div class="profile-avatar">
                    <span>G</span>
                </div>

                <div class="profile-identity">
                    <h3>Garvi Patel</h3>
                    <p>Site Engineer</p>
                </div>

                <div class="profile-status">
                    <span class="status-dot"></span>
                    ACTIVE
                </div>

                <div class="profile-divider"></div>

                <div class="profile-detail">
                    <i class="fa-regular fa-envelope"></i>
                    <div>
                        <span>Email</span>
                        <p>gpatel123@gmail.com</p>
                    </div>
                </div>

                <div class="profile-detail">
                    <i class="fa-solid fa-phone"></i>
                    <div>
                        <span>Phone</span>
                        <p>+91 9999999999</p>
                    </div>
                </div>

                <div class="profile-detail">
                    <i class="fa-solid fa-building"></i>
                    <div>
                        <span>Department</span>
                        <p>Construction</p>
                    </div>
                </div>

                <div class="profile-detail">
                    <i class="fa-solid fa-location-dot"></i>
                    <div>
                        <span>Location</span>
                        <p>Ahmedabad, Gujarat</p>
                    </div>
                </div>

            </section>


            <!-- RIGHT: ACCOUNT DETAILS CARD -->

            <section class="account-card">

                <div class="account-section">

                    <h2 class="card-heading">Account Details</h2>

                    <div class="account-grid">

                        <div class="profile-field">
                            <asp:Label ID="lblFullName"
                                runat="server"
                                AssociatedControlID="txtFullName"
                                Text="Full Name" />

                            <asp:TextBox ID="txtFullName"
                                runat="server"
                                CssClass="profile-input"
                                Text="Garvi Patel"
                                ReadOnly="true" />
                        </div>

                        <div class="profile-field">
                            <asp:Label ID="lblDesignation"
                                runat="server"
                                AssociatedControlID="txtDesignation"
                                Text="Designation" />

                            <asp:TextBox ID="txtDesignation"
                                runat="server"
                                CssClass="profile-input"
                                Text="Site Engineer"
                                ReadOnly="true" />
                        </div>

                        <div class="profile-field">
                            <asp:Label ID="lblEmail"
                                runat="server"
                                AssociatedControlID="txtEmail"
                                Text="Email" />

                            <asp:TextBox ID="txtEmail"
                                runat="server"
                                CssClass="profile-input"
                                Text="gpatel123@gmail.com"
                                ReadOnly="true" />
                        </div>

                        <div class="profile-field">
                            <asp:Label ID="lblPhone"
                                runat="server"
                                AssociatedControlID="txtPhone"
                                Text="Phone Number" />

                            <asp:TextBox ID="txtPhone"
                                runat="server"
                                CssClass="profile-input"
                                Text="+91 9999999999"
                                ReadOnly="true" />
                        </div>

                        <div class="profile-field">
                            <asp:Label ID="lblDepartment"
                                runat="server"
                                AssociatedControlID="txtDepartment"
                                Text="Department" />

                            <asp:TextBox ID="txtDepartment"
                                runat="server"
                                CssClass="profile-input"
                                Text="Construction"
                                ReadOnly="true" />
                        </div>

                        <div class="profile-field">
                            <asp:Label ID="lblLocation"
                                runat="server"
                                AssociatedControlID="txtLocation"
                                Text="Location" />

                            <asp:TextBox ID="txtLocation"
                                runat="server"
                                CssClass="profile-input"
                                Text="Ahmedabad, Gujarat"
                                ReadOnly="true" />
                        </div>

                    </div>

                </div>


                <!-- CHANGE PASSWORD -->

                <div class="password-section">

                    <h2 class="card-heading">Change Password</h2>

                    <div class="password-field">

                        <asp:Label ID="lblCurrentPassword"
                            runat="server"
                            AssociatedControlID="txtCurrentPassword"
                            Text="Current Password" />

                        <asp:TextBox ID="txtCurrentPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-input"
                            placeholder="Enter current password" />

                        <asp:RequiredFieldValidator
                            ID="rfvCurrentPassword"
                            runat="server"
                            ControlToValidate="txtCurrentPassword"
                            ErrorMessage="Current Password is required."
                            Display="Dynamic"
                            CssClass="validation-error"
                            ValidationGroup="ProfileGroup" />

                    </div>

                    <div class="password-field">

                        <asp:Label ID="lblNewPassword"
                            runat="server"
                            AssociatedControlID="txtNewPassword"
                            Text="New Password" />

                        <asp:TextBox ID="txtNewPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-input"
                            placeholder="Enter new password" />

                        <asp:RequiredFieldValidator
                            ID="rfvNewPassword"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ErrorMessage="New Password is required."
                            Display="Dynamic"
                            CssClass="validation-error"
                            ValidationGroup="ProfileGroup" />

                    </div>

                    <div class="password-field">

                        <asp:Label ID="lblConfirmPassword"
                            runat="server"
                            AssociatedControlID="txtConfirmPassword"
                            Text="Confirm Password" />

                        <asp:TextBox ID="txtConfirmPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-input"
                            placeholder="Confirm new password" />

                        <asp:RequiredFieldValidator
                            ID="rfvConfirmPassword"
                            runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Confirm Password is required."
                            Display="Dynamic"
                            CssClass="validation-error"
                            ValidationGroup="ProfileGroup" />

                        <asp:CompareValidator
                            ID="cvConfirmPassword"
                            runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtNewPassword"
                            Operator="Equal"
                            Type="String"
                            ErrorMessage="Passwords do not match."
                            Display="Dynamic"
                            CssClass="validation-error"
                            ValidationGroup="ProfileGroup" />

                    </div>

                    <asp:ValidationSummary
                        ID="vsProfile"
                        runat="server"
                        ValidationGroup="ProfileGroup"
                        CssClass="validation-summary"
                        HeaderText="Please correct the following:"
                        DisplayMode="BulletList" />

                    <div class="profile-actions">

                        <asp:Button
                            ID="btnCancel"
                            runat="server"
                            Text="Cancel"
                            CausesValidation="false"
                            CssClass="profile-btn profile-btn-cancel"
                            OnClick="btnCancel_Click" />

                        <asp:Button
                            ID="btnSaveChanges"
                            runat="server"
                            Text="Save Changes"
                            CausesValidation="true"
                            ValidationGroup="ProfileGroup"
                            CssClass="profile-btn profile-btn-save"
                            OnClick="btnSaveChanges_Click" />

                    </div>

                </div>

            </section>

        </div>

    </div>

</asp:Content>

