<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ContactUs.aspx.cs" Inherits="GeoTest.Pages.Guest.ContactUs" %>

<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Contact Us | GeoTest</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&family=Inter:wght@600;700&display=swap" rel="stylesheet">
    <link rel="stylesheet"
      href="<%= ResolveUrl("~/Content/GeoTest/contactus.css") %>" />
</head>
<body>

  <!-- ================= MAIN ================= -->
  <main class="page">

    <header class="page-head">
      <h1>Contact Us</h1>
      <p>Get in touch with our engineering and consultancy teams.</p>
    </header>

    <div class="content-grid">

      <!-- Left: message form -->
      <section class="card form-card">
        <h2 class="card-title">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="14" rx="2"/><path d="m3 7 9 6 9-6"/></svg>
          Send a Message
        </h2>

          <div class="row-2">
            <div class="field">
              <label for="fullName">Full Name</label>
              <input type="text" id="FullName" name="fullName" placeholder="e.g Om Variya">
            </div>
            <div class="field">
              <label for="email">Email Address</label>
              <input type="email" id="Email" name="email" placeholder="om@company.com">
            </div>
          </div>

          <div class="field">
            <label for="subject">Subject</label>
            <div class="select-wrap">
              <select id="subject" name="subject">
                <option value="" selected>Select an inquiry type...</option>
                <option value="general">General Inquiry</option>
                <option value="testing">Testing Services</option>
                <option value="quote">Request a Quote</option>
                <option value="support">Technical Support</option>
                <option value="other">Other</option>
              </select>
              <svg class="chevron" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="m6 9 6 6 6-6"/></svg>
            </div>
          </div>

          <div class="field">
            <label for="message">Message</label>
            <textarea id="message" name="message" rows="5" placeholder="How can we help you today?"></textarea>
          </div>

          <button type="submit" class="btn-submit">
            <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 2 11 13"/><path d="M22 2 15 22l-4-9-9-4 20-7z"/></svg>
            Submit Inquiry
          </button>

      </section>

      <!-- Right: contact info -->
      <div class="side-col">

        <section class="card info-card">
          <h2 class="card-title">Direct Contact</h2>

          <div class="contact-row">
            <span class="icon-circle">
              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.9v3a2 2 0 0 1-2.2 2 19.8 19.8 0 0 1-8.6-3.1 19.5 19.5 0 0 1-6-6A19.8 19.8 0 0 1 2.1 4.2 2 2 0 0 1 4.1 2h3a2 2 0 0 1 2 1.7c.1 1 .4 1.9.7 2.8a2 2 0 0 1-.5 2.1L8.1 9.9a16 16 0 0 0 6 6l1.3-1.3a2 2 0 0 1 2.1-.4c.9.3 1.8.6 2.8.7a2 2 0 0 1 1.7 2z"/></svg>
            </span>
            <div>
              <span class="tiny-label">PHONE SUPPORT</span>
              <p class="strong">+91 12345 67890</p>
              <p class="muted">Mon-Fri, 9am-6pm IST</p>
            </div>
          </div>

          <div class="contact-row">
            <span class="icon-circle">
              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="4"/><path d="M16 8v5a3 3 0 0 0 6 0v-1a10 10 0 1 0-4 8"/></svg>
            </span>
            <div>
              <span class="tiny-label">EMAIL INQUIRIES</span>
              <p class="strong">gectest@gmail.com</p>
            </div>
          </div>
        </section>

        <section class="card info-card">
          <h2 class="card-title">
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 21s-7-6.2-7-11.5A7 7 0 0 1 19 9.5C19 14.8 12 21 12 21z"/><circle cx="12" cy="9.5" r="2.5"/></svg>
            Our Offices
          </h2>

          <span class="tiny-label">GLOBAL HEADQUARTERS</span>
          <address>
            42, Shreeji Park Society,<br>
            Near Sardar Patel Circle,<br>
            Vadodara, Gujarat - 390019,<br>
            India
          </address>

          <div class="map">
            <iframe
              title="Office location"
              src="https://www.google.com/maps?q=Vadodara,Gujarat&output=embed"
              loading="lazy"
              referrerpolicy="no-referrer-when-downgrade"></iframe>
          </div>
        </section>

      </div>
    </div>
  </main>

  <!-- ================= FOOTER ================= -->
  <footer class="footer">
    <div class="footer-inner">

      <div class="footer-grid">
        <div class="footer-col about">
          <h3>About Us</h3>
          <p>GeoConsult provides industry-leading civil engineering consultancy and testing services. We empower construction projects with accurate data, reliable reporting, and innovative solutions for a safer tomorrow.</p>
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
          <h3>Support</h3>
          <ul>
            <li><a href="#">Home</a></li>
            <li><a href="#">Contact Us</a></li>
            <li><a href="#">FAQS</a></li>
            <li><a href="#">About Us</a></li>
          </ul>
        </div>

        <div class="footer-col">
          <h3>Contact Us</h3>
          <ul class="contact-list">
            <li>
              <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="5" width="18" height="14" rx="2"/><path d="m3 7 9 6 9-6"/></svg>
              <span>geotest@gmail.com</span>
            </li>
            <li>
              <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.9v3a2 2 0 0 1-2.2 2 19.8 19.8 0 0 1-8.6-3.1 19.5 19.5 0 0 1-6-6A19.8 19.8 0 0 1 2.1 4.2 2 2 0 0 1 4.1 2h3a2 2 0 0 1 2 1.7c.1 1 .4 1.9.7 2.8a2 2 0 0 1-.5 2.1L8.1 9.9a16 16 0 0 0 6 6l1.3-1.3a2 2 0 0 1 2.1-.4c.9.3 1.8.6 2.8.7a2 2 0 0 1 1.7 2z"/></svg>
              <span>+91 12345 67890</span>
            </li>
            <li>
              <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 21s-7-6.2-7-11.5A7 7 0 0 1 19 9.5C19 14.8 12 21 12 21z"/><circle cx="12" cy="9.5" r="2.5"/></svg>
              <span>42, Shreeji Park Society, Near Sardar Patel Circle, Vadodara, Gujarat - 390019, India</span>
            </li>
          </ul>
        </div>
      </div>

      

    </div>
  </footer>

</body>
</html>

