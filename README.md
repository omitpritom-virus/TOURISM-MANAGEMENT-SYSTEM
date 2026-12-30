# Tourism Management System

A desktop tour booking application developed in C# with Windows Forms (.NET 8) and Microsoft SQL Server. Customers register, compare travel group offers for a destination, book a tour and pay directly from the Payment page. Admins manage customers, bookings, payments, destinations and reviews. The Super Admin manages Admin accounts and monitors profit and loss with agency commission.

**Course:** CSC 2210 Object Oriented Programming 2  
**Section:** L  
**Supervised by:** Dr. Md. Iftekharul Mobin

## Group Members

| Serial | Name | Student ID |
| --- | --- | --- |
| 01 | Pritom Chanda Amit | 25-62973-2 |
| 02 | Misbah Uddin Ahmed | 25-61769-1 |
| 03 | Sanjida Akter | 24-57429-2 |

## Features

- Sign In and Sign Up: the customer's 11-digit phone number is the Login ID, with email-format and strong-password validation.
- Payment system with bKash, Nagad or Card on the Payment page, with booking and payment history.
- User management with three user types: Customer, Admin and Super Admin.
- Admin dashboard with customer list and management of customers, bookings and payments.
- Book a tour service with per-person pricing; the number of persons can be changed on the Payment page.
- Booking status tracking: Pending, Confirmed and Cancelled.
- Seat availability per tour package and travel date: remaining seats are shown as seats left / maximum (for example 30 / 40), and booking more persons than the available seats is blocked with a message to select another date or another package.
- Filtering of destination offers, Admin records, and agency and month wise profit.
- Customer review with rating; the Admin can remove reviews.
- Customer-Admin support chat with multiline messages and unread message counts.
- Super Admin profit and loss calculation with agency commission, monthly sales and profit filtering, and Admin payment with payment history.
- Profile password change with current-password verification and automatic logout.
- Travel date restriction: minimum 3 days after today.
- Passwords are stored as SHA-256 hashes and database queries are parameterized.

## Screenshots

### Customer Home

![Customer Home](docs/screenshots/03_CustomerHome.png)

### Payment

![Payment](docs/screenshots/05_Payment.png)

### Support Chat

![Support Chat](docs/screenshots/09_SupportChat.png)

### Admin Dashboard

![Admin Dashboard](docs/screenshots/10_AdminDashboard.png)

### Profit Loss

![Profit Loss](docs/screenshots/18_ProfitLoss.png)

All 18 screens are available in [docs/screenshots](docs/screenshots).

## Documentation

- [Project Report](docs/Project_Report.pdf)
- [UI Navigation and Schema Diagram](docs/diagrams/Tourism_Management_System_UI_and_Schema_With_Support_Chat.xml)
- [Database Schema Diagram](docs/diagrams/Database_Schema_Diagram.png)
- [ER Diagram](docs/diagrams/ER_Diagram.png)

## Setup

1. Open SQL Server Management Studio and run the whole script [database/TourismManagementSystemDB.sql](database/TourismManagementSystemDB.sql). It creates the `TourismManagementSystemDB` database with 11 tables and sample data.
2. Open `TourismManagementSystem/TourismManagementSystem.csproj` in Visual Studio.
3. Run the project with F5.

## Test Logins

Password for all sample accounts: `1234`

| Role | Login ID |
| --- | --- |
| Customer | CUS-1001 |
| Admin | ADM-2001 |
| Super Admin | SUP-9001 |

New customers can also register from the Registration page; their phone number becomes their Login ID.
