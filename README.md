# St. Xavier's School — Web Application

A full-stack school management and public portal web application built with **ASP.NET Core MVC (.NET 10.0)** and **MySQL**. It allows visitors to explore campus life, submit online admission applications, and send contact inquiries, while giving administrators a secure panel to manage site content.

## Features
- **Public Portal:** Responsive Home page with hero banner slider, About Us, Principal's Message, and School Life Activities.
- **Online Admissions:** Validated admission application form stored directly in MySQL (`AdmissionApplications`).
- **Contact & Inquiries:** Contact form with dynamic school details (address, phone, email) loaded from `SiteSettings`.
- **Admin Panel:** Role-based authentication using ASP.NET Core Identity to manage activities, inquiries, admissions, and site settings.
- **Auto-Seeding & Migrations:** Automatically applies database migrations and seeds initial admin/site data on startup.

## Tech Stack
- **Backend:** ASP.NET Core MVC (.NET 10.0), C#
- **Database & ORM:** MySQL, Entity Framework Core (Pomelo.EntityFrameworkCore.MySql)
- **Authentication:** ASP.NET Core Identity
- **Frontend:** Razor Views (`.cshtml`), Bootstrap 5, HTML5, CSS3, AOS Animations
- **Deployment:** Docker

## Getting Started (Run Locally)

1. **Clone the repository**
   ```bash
   git clone [https://github.com/Dharma002/Aegisgrid.git](https://github.com/Dharma002/Aegisgrid.git)
   cd Aegisgrid
