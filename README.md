# Tourism Management System

C# Windows Forms project (.NET 8) built exactly from the revised
**UI Navigation Flow** diagram (18 screens) and **Database Schema** (11 tables).

## How to run

1. Open **SQL Server Management Studio (SSMS)**, open
   `Database/TourismManagementSystemDB.sql`, select the **whole script**
   (**Ctrl+A**), then press **F5** / **Execute**.
   (Running only a selected part can leave the old database in place.)
   Success shows: `SUCCESS: TourismManagementSystemDB created with 11 tables`
   followed by the list of 11 tables, including `Messages`.
   It creates the `TourismManagementSystemDB` database with 11 tables and sample data.
   (Re-running the script recreates the database fresh — old data in it is deleted.
   Your separate assignment database is not touched.)
2. Open `TourismManagementSystem.csproj` in **Visual Studio**.
3. If your SQL Server instance is not `localhost\SQLEXPRESS`, change the
   server name in `Database/Db.cs`.
4. Press **F5** (Start) in Visual Studio.

## Test logins (password for all: `1234`)

| Role | System ID |
|---|---|
| Customer | `CUS-1001` |
| Admin | `ADM-2001` |
| Super Admin | `SUP-9001` |

New customers register from the Login page with an 11-digit phone number
starting with `01` — **the phone number itself is the Login ID** (no
generated System ID). New passwords must be at least 6 characters with one
capital letter, one small letter and one number (example: `Abc123`).
The email address must be in valid email format
(for example: `name@example.com`) or registration will not proceed.
The sample customer `CUS-1001` above can still log in.

## Rules implemented

### Customer
- One common Login page for everyone; customers log in with their phone
  number, Admin / Super Admin with their System ID.
- Registration is for customers only — Admins cannot self-register.
- Customer Home → select destination → travel offers.
  There is no separate "Tours — All Destinations" page.
- Every package price is **per person**. Selecting an offer goes
  **directly to the Payment Page** (no booking-details page).
- Number of persons is increased on the Payment Page; total updates automatically.
- Travel date must be at least **3 days after today**
  (for example: booking on the 16th, earliest travel date is the 19th).
- After login, the top navigation buttons stay on every page of that role;
  the current page's button is highlighted bright, the others are dim.
- bKash / Nagad / Card have **no separate pages**: clicking **Pay Now** shows
  the number field on the same Payment Page, **Done** shows the
  "Payment Done" message there, then the Booking Confirmed page opens.
- Review is given from the **Booking Confirmed page** itself — no separate review page.
- **Seat availability**: each tour package has a maximum number of persons per travel date; remaining seats are shown as seats left / maximum (for example 30 / 40) and booking beyond the available seats is blocked.
- Profile is edited **directly on the Profile page** — no separate Edit Profile page.
- My Bookings: view details and cancel a booking.
- **Support Chat**: chat with the Admin for booking and payment support.

### Admin
- Dashboard shows **Total Customers** and the **customer list**.
- **Manage** option opens one page where Customer Booking Payment are
  managed through a **dropdown** (edit, delete, approve booking, verify payment).
- **Destinations** option opens one page for destination **add / edit /
  delete** (a destination with bookings is deactivated instead of deleted,
  to keep history).
- Reviews page: view and delete customer reviews.
- **Customer Chat**: support inbox — read and reply to customer messages, with unread counts.

### Super Admin (single user only — enforced in the database)
- Logs in to the **Super Admin Dashboard**; every Super Admin page is opened from there.
- **Manage Admins**: add / edit / delete Admin accounts on one page
  (an admin with payment history is deactivated instead of deleted).
- **Tour Details & Edit**: view tour details and edit price, commission,
  duration and facilities.
- **Profit Loss**: profit from each agency/tour
  (example: agency price ৳5,000 per person, profit 5% = ৳250 per person),
  total sales, profit, loss, net profit, agency/month filter, and
  **Pay Admin** with payment history on the same page.

## Database (11 tables)

`Users`, `Customers`, `Admins`, `Destinations`, `TravelGroups` (agencies,
with `CommissionPercent`), `TourPackages` (`PricePerPerson`), `Bookings`
(persons, total, profit/loss amounts), `Payments`, `Reviews`
(linked to the booking), `AdminPayments`, `Messages`
(Customer–Admin support chat: sender, receiver, text, read status).

Passwords are stored as SHA-256 hashes, never as plain text.

## Project structure

```
TourismManagementSystem/
├── TourismManagementSystem.csproj
├── Program.cs                  App start + navigation handling
├── Database/
│   ├── Db.cs                   Connection string, query helpers, session, hashing
│   └── TourismManagementSystemDB.sql
├── UI/
│   └── Ui.cs                   Theme, base form, menu/navigation helpers
└── Forms/                      One pair of files per form (18 forms):
    ├── LoginForm.cs            Logic (event handlers, database code)
    ├── LoginForm.Designer.cs   Design (controls created in InitializeComponent)
    ├── RegistrationForm.cs / .Designer.cs
    ├── CustomerMainForm.cs / .Designer.cs
    ├── OffersForm.cs / .Designer.cs
    ├── PaymentForm.cs / .Designer.cs
    ├── BookingConfirmedForm.cs / .Designer.cs
    ├── ProfileForm.cs / .Designer.cs
    ├── MyBookingsForm.cs / .Designer.cs
    ├── SupportChatForm.cs / .Designer.cs
    ├── AdminDashboardForm.cs / .Designer.cs
    ├── AdminManageForm.cs / .Designer.cs
    ├── DestinationForm.cs / .Designer.cs
    ├── AdminReviewsForm.cs / .Designer.cs
    ├── CustomerChatForm.cs / .Designer.cs
    ├── SuperAdminDashboardForm.cs / .Designer.cs
    ├── ManageAdminsForm.cs / .Designer.cs
    ├── TourDetailsForm.cs / .Designer.cs
    └── ProfitLossForm.cs / .Designer.cs
```
