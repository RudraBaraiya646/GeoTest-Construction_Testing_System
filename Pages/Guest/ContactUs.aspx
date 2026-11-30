<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ContactUs.aspx.cs" Inherits="GeoTest.Pages.Guest.ContactUs" %>

    <!DOCTYPE html>
    <html lang="en">

    <head runat="server">
        <meta charset="UTF-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>Contact Us | GeoTest</title>

        <link rel="preconnect" href="https://fonts.googleapis.com" />
        <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
        <link
            href="https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&family=Inter:wght@600;700&display=swap"
            rel="stylesheet" />

        <link rel="stylesheet" href="<%= ResolveUrl("~/Content/GeoTest/contactus.css") %>" />
    </head>

    <body>
        <form id="form1" runat="server">

            <main class="page">

                <header class="page-head">
                    <h1>Contact Us</h1>
                    <p>Get in touch with our engineering and consultancy teams.</p>
                </header>

                <div class="content-grid">

                    <!-- MESSAGE FORM -->
                    <section class="card form-card">

                        <h2 class="card-title">Send a Message</h2>

                        <!-- FULL NAME -->
                        <div class="row-2">

                            <div class="field">
                                <label for="<%= txtFullName.ClientID %>">Full Name</label>

                                <asp:TextBox ID="txtFullName" runat="server" CssClass="contact-input"
                                    placeholder="e.g Om Variya" />

                                <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
                                    ControlToValidate="txtFullName" ErrorMessage="Full Name is required."
                                    ValidationGroup="ContactGroup" CssClass="validation-error" Display="Dynamic" />

                                <asp:RegularExpressionValidator ID="revFullName" runat="server"
                                    ControlToValidate="txtFullName" ValidationExpression="^[A-Za-z ]+$"
                                    ErrorMessage="Enter a valid name using letters and spaces only."
                                    ValidationGroup="ContactGroup" CssClass="validation-error" Display="Dynamic" />
                            </div>

                            <!-- EMAIL -->
                            <div class="field">
                                <label for="<%= txtEmail.ClientID %>">Email Address</label>

                                <asp:TextBox ID="txtEmail" runat="server" CssClass="contact-input"
                                    placeholder="om@company.com" TextMode="Email" />

                                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                    ErrorMessage="Email address is required." ValidationGroup="ContactGroup"
                                    CssClass="validation-error" Display="Dynamic" />

                                <asp:RegularExpressionValidator ID="revEmail" runat="server"
                                    ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                    ErrorMessage="Enter a valid email address." ValidationGroup="ContactGroup"
                                    CssClass="validation-error" Display="Dynamic" />
                            </div>

                        </div>

                        <!-- SUBJECT -->
                        <div class="field">
                            <label for="<%= ddlSubject.ClientID %>">Subject</label>

                            <div class="select-wrap">
                                <asp:DropDownList ID="ddlSubject" runat="server" CssClass="contact-input">

                                    <asp:ListItem Text="Select an inquiry type..." Value="" Selected="True" />

                                    <asp:ListItem Text="General Inquiry" Value="general" />
                                    <asp:ListItem Text="Testing Services" Value="testing" />
                                    <asp:ListItem Text="Request a Quote" Value="quote" />
                                    <asp:ListItem Text="Technical Support" Value="support" />
                                    <asp:ListItem Text="Other" Value="other" />

                                </asp:DropDownList>
                            </div>

                            <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="ddlSubject"
                                InitialValue="" ErrorMessage="Please select an inquiry type."
                                ValidationGroup="ContactGroup" CssClass="validation-error" Display="Dynamic" />
                        </div>

                        <!-- MESSAGE / DESCRIPTION -->
                        <div class="field">
                            <label for="<%= txtMessage.ClientID %>">Message</label>

                            <asp:TextBox ID="txtMessage" runat="server" CssClass="contact-input" TextMode="MultiLine"
                                Rows="5" placeholder="How can we help you today?" />

                            <asp:RequiredFieldValidator ID="rfvMessage" runat="server" ControlToValidate="txtMessage"
                                ErrorMessage="Message is required." ValidationGroup="ContactGroup"
                                CssClass="validation-error" Display="Dynamic" />

                            <asp:RegularExpressionValidator ID="revMessage" runat="server"
                                ControlToValidate="txtMessage" ValidationExpression="[\s\S]{10,}"
                                ErrorMessage="Message must contain at least 10 characters."
                                ValidationGroup="ContactGroup" CssClass="validation-error" Display="Dynamic" />
                        </div>

                        <!-- SUBMIT -->
                        <asp:Label ID="lblContactMessage" runat="server" CssClass="validation-error"
                            EnableViewState="false" />

                        <asp:Button ID="btnSubmit" runat="server" Text="Submit Inquiry" CssClass="btn-submit"
                            ValidationGroup="ContactGroup" CausesValidation="true" OnClick="btnSubmit_Click" />

                    </section>

                    <!-- RIGHT COLUMN -->
                    <div class="side-col">

                        <!-- DIRECT CONTACT -->
                        <section class="card info-card">
                            <h2 class="card-title">Direct Contact</h2>

                            <div class="contact-row">
                                <div>
                                    <span class="tiny-label">PHONE SUPPORT</span>
                                    <p class="strong">+91 12345 67890</p>
                                    <p class="muted">Mon-Fri, 9am-6pm IST</p>
                                </div>
                            </div>

                            <div class="contact-row">
                                <div>
                                    <span class="tiny-label">EMAIL INQUIRIES</span>
                                    <p class="strong">geotest@gmail.com</p>
                                </div>
                            </div>
                        </section>

                        <!-- OFFICE -->
                        <section class="card info-card">
                            <h2 class="card-title">Our Offices</h2>

                            <span class="tiny-label">GLOBAL HEADQUARTERS</span>

                            <address>
                                42, Shreeji Park Society,<br />
                                Near Sardar Patel Circle,<br />
                                Vadodara, Gujarat - 390019,<br />
                                India
                            </address>

                            <div class="map">
                                <iframe title="Office location"
                                    src="https://www.google.com/maps?q=Vadodara,Gujarat&output=embed" loading="lazy"
                                    referrerpolicy="no-referrer-when-downgrade">
                                </iframe>
                            </div>
                        </section>

                    </div>
                </div>
            </main>

            <!-- FOOTER -->
            <footer class="footer">
                <div class="footer-inner">

                    <div class="footer-grid">

                        <div class="footer-col about">
                            <h3>About Us</h3>
                            <p>
                                GeoConsult provides industry-leading civil engineering
                                consultancy and testing services. We empower construction
                                projects with accurate data, reliable reporting, and
                                innovative solutions for a safer tomorrow.
                            </p>
                        </div>

                        <div class="footer-col">
                            <h3>Quick Links</h3>
                            <ul>
                                <li><a href="#">Dashboard</a></li>
                                <li><a href="#">Machines</a></li>
                                <li><a href="#">Employees</a></li>
                                <li><a href="#">Reports</a></li>
                                <li><a href="#">Inventory</a></li>
                            </ul>
                        </div>

                        <div class="footer-col">
                            <h3>Quick Links</h3>
                            <ul>
                                <li><a href="../Authentication/Login.aspx">Dashboard</a></li>
                                <li><a href="../Authentication/Login.aspx">Machines</a></li>
                                <li><a href="../Authentication/Login.aspx">Employees</a></li>
                                <li><a href="../Authentication/Login.aspx">Reports</a></li>
                                <li><a href="../Authentication/Login.aspx">Inventory</a></li>
                            </ul>
                        </div>

                        <div class="footer-col">
                            <h3>Contact Us</h3>
                            <ul class="contact-list">
                                <li><span>geotest@gmail.com</span></li>
                                <li><span>+91 12345 67890</span></li>
                                <li>
                                    <span>
                                        42, Shreeji Park Society, Near Sardar Patel Circle,
                                        Vadodara, Gujarat - 390019, India
                                    </span>
                                </li>
                            </ul>
                        </div>

                    </div>
                </div>
            </footer>

        </form>
    </body>

    </form>
    </body>

    </html>