USE master;
GO

IF DB_ID('TourismManagementSystemDB') IS NOT NULL
BEGIN
    ALTER DATABASE TourismManagementSystemDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TourismManagementSystemDB;
END
GO

CREATE DATABASE TourismManagementSystemDB;
GO

USE TourismManagementSystemDB;
GO

CREATE TABLE Users
(
    UserID          INT IDENTITY(1,1) PRIMARY KEY,
    SystemID        NVARCHAR(30)  NOT NULL UNIQUE,
    Password        NVARCHAR(128) NOT NULL,
    Role            NVARCHAR(20)  NOT NULL
                    CHECK (Role IN ('Customer', 'Admin', 'SuperAdmin')),
    Email           NVARCHAR(120) NOT NULL UNIQUE,
    PhoneNumber     NVARCHAR(20)  NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedByUserID INT           NULL REFERENCES Users(UserID),
    CreatedDate     DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

CREATE UNIQUE INDEX UX_Users_OneSuperAdmin
    ON Users(Role) WHERE Role = 'SuperAdmin';
GO

CREATE TABLE Customers
(
    CustomerID  INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT NOT NULL UNIQUE REFERENCES Users(UserID),
    FullName    NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20)  NOT NULL,
    Email       NVARCHAR(120) NOT NULL,
    Address     NVARCHAR(250) NULL
);
GO

CREATE TABLE Admins
(
    AdminID     INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT NOT NULL UNIQUE REFERENCES Users(UserID),
    FullName    NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20)  NULL,
    Email       NVARCHAR(120) NOT NULL
);
GO

CREATE TABLE Destinations
(
    DestinationID   INT IDENTITY(1,1) PRIMARY KEY,
    DestinationName NVARCHAR(100) NOT NULL UNIQUE,
    District        NVARCHAR(100) NULL,
    Description     NVARCHAR(500) NULL,
    ImageURL        NVARCHAR(300) NULL,
    IsActive        BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE TravelGroups
(
    GroupID           INT IDENTITY(1,1) PRIMARY KEY,
    GroupName         NVARCHAR(120) NOT NULL UNIQUE,
    ContactNumber     NVARCHAR(20)  NULL,
    Email             NVARCHAR(120) NULL,
    CommissionPercent DECIMAL(5,2)  NOT NULL DEFAULT 5,
    Description       NVARCHAR(500) NULL
);
GO

CREATE TABLE TourPackages
(
    TourID             INT IDENTITY(1,1) PRIMARY KEY,
    DestinationID      INT NOT NULL REFERENCES Destinations(DestinationID),
    GroupID            INT NOT NULL REFERENCES TravelGroups(GroupID),
    TourTitle          NVARCHAR(150) NOT NULL,
    DurationDays       INT NOT NULL,
    DurationNights     INT NOT NULL,
    IncludedFacilities NVARCHAR(300) NULL,
    PricePerPerson     DECIMAL(12,2) NOT NULL CHECK (PricePerPerson > 0),
    MaxPersons         INT NOT NULL DEFAULT 50,
    IsActive           BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Bookings
(
    BookingID         INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID        INT NOT NULL REFERENCES Customers(CustomerID),
    TourID            INT NOT NULL REFERENCES TourPackages(TourID),
    BookingDate       DATETIME NOT NULL DEFAULT GETDATE(),
    TravelDate        DATE NOT NULL,
    NumberOfPersons   INT NOT NULL CHECK (NumberOfPersons > 0),
    PricePerPerson    DECIMAL(12,2) NOT NULL,
    TotalPrice        DECIMAL(12,2) NOT NULL,
    CommissionPercent DECIMAL(5,2)  NOT NULL,
    ProfitAmount      DECIMAL(12,2) NOT NULL DEFAULT 0,
    LossAmount        DECIMAL(12,2) NOT NULL DEFAULT 0,
    BookingStatus     NVARCHAR(20) NOT NULL DEFAULT 'Pending'
                      CHECK (BookingStatus IN ('Pending', 'Confirmed', 'Cancelled'))
);
GO

CREATE TABLE Payments
(
    PaymentID           INT IDENTITY(1,1) PRIMARY KEY,
    BookingID           INT NOT NULL REFERENCES Bookings(BookingID),
    PaymentMethod       NVARCHAR(20) NOT NULL
                        CHECK (PaymentMethod IN ('bKash', 'Nagad', 'Card')),
    SenderAccountNumber NVARCHAR(30) NOT NULL,
    TransactionID       NVARCHAR(50) NOT NULL UNIQUE,
    Amount              DECIMAL(12,2) NOT NULL,
    PaymentStatus       NVARCHAR(20) NOT NULL DEFAULT 'Pending'
                        CHECK (PaymentStatus IN ('Pending', 'Verified')),
    PaymentDate         DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Reviews
(
    ReviewID   INT IDENTITY(1,1) PRIMARY KEY,
    BookingID  INT NOT NULL UNIQUE REFERENCES Bookings(BookingID),
    CustomerID INT NOT NULL REFERENCES Customers(CustomerID),
    TourID     INT NOT NULL REFERENCES TourPackages(TourID),
    Rating     INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment    NVARCHAR(500) NOT NULL,
    ReviewDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE AdminPayments
(
    AdminPaymentID INT IDENTITY(1,1) PRIMARY KEY,
    AdminID        INT NOT NULL REFERENCES Admins(AdminID),
    PaidByUserID   INT NOT NULL REFERENCES Users(UserID),
    Amount         DECIMAL(12,2) NOT NULL CHECK (Amount > 0),
    PaymentMethod  NVARCHAR(20) NOT NULL
                   CHECK (PaymentMethod IN ('bKash', 'Nagad', 'Card', 'Bank')),
    PaymentMonth   NVARCHAR(100) NULL,
    PaymentStatus  NVARCHAR(20) NOT NULL DEFAULT 'Paid'
                   CHECK (PaymentStatus IN ('Pending', 'Paid')),
    PaymentDate    DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Messages
(
    MessageID      INT IDENTITY(1,1) PRIMARY KEY,
    SenderUserID   INT NOT NULL REFERENCES Users(UserID),
    ReceiverUserID INT NOT NULL REFERENCES Users(UserID),
    MessageText    NVARCHAR(1000) NOT NULL,
    IsRead         BIT NOT NULL DEFAULT 0,
    SentDate       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

DECLARE @Hash1234 NVARCHAR(128) =
    LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2));

INSERT INTO Users (SystemID, Password, Role, Email, PhoneNumber)
VALUES ('SUP-9001', @Hash1234, 'SuperAdmin', 'superadmin@tourism.com', '01700000001');
DECLARE @SuperUserID INT = SCOPE_IDENTITY();

INSERT INTO Users (SystemID, Password, Role, Email, PhoneNumber, CreatedByUserID)
VALUES ('ADM-2001', @Hash1234, 'Admin', 'admin@tourism.com', '01700000002', @SuperUserID);
DECLARE @AdminUserID INT = SCOPE_IDENTITY();

INSERT INTO Admins (UserID, FullName, PhoneNumber, Email)
VALUES (@AdminUserID, 'Admin One', '01700000002', 'admin@tourism.com');
DECLARE @AdminID INT = SCOPE_IDENTITY();

INSERT INTO Users (SystemID, Password, Role, Email, PhoneNumber)
VALUES ('CUS-1001', @Hash1234, 'Customer', 'customer@tourism.com', '01700001001');
DECLARE @CustomerUserID INT = SCOPE_IDENTITY();

INSERT INTO Customers (UserID, FullName, PhoneNumber, Email, Address)
VALUES (@CustomerUserID, 'Tauhid', '01700001001', 'customer@tourism.com', 'Dhaka');
DECLARE @CustomerID INT = SCOPE_IDENTITY();

INSERT INTO Destinations (DestinationName, District) VALUES
('Cox''s Bazar', 'Cox''s Bazar'),
('Sajek Valley', 'Rangamati'),
('Saint Martin', 'Cox''s Bazar'),
('Bandarban', 'Bandarban'),
('Kuakata', 'Patuakhali');

INSERT INTO TravelGroups (GroupName, ContactNumber, CommissionPercent) VALUES
('Sea Pearl Travels',  '01800000001', 5),
('Cox Tour & Travel',  '01800000002', 5),
('Beach Holiday BD',   '01800000003', 5),
('Hill Tour BD',       '01800000004', 5);

DECLARE @Cox INT    = (SELECT DestinationID FROM Destinations WHERE DestinationName = 'Cox''s Bazar');
DECLARE @Sajek INT  = (SELECT DestinationID FROM Destinations WHERE DestinationName = 'Sajek Valley');
DECLARE @Martin INT = (SELECT DestinationID FROM Destinations WHERE DestinationName = 'Saint Martin');
DECLARE @Bandarban INT = (SELECT DestinationID FROM Destinations WHERE DestinationName = 'Bandarban');

DECLARE @SeaPearl INT = (SELECT GroupID FROM TravelGroups WHERE GroupName = 'Sea Pearl Travels');
DECLARE @CoxTour INT  = (SELECT GroupID FROM TravelGroups WHERE GroupName = 'Cox Tour & Travel');
DECLARE @Beach INT    = (SELECT GroupID FROM TravelGroups WHERE GroupName = 'Beach Holiday BD');
DECLARE @Hill INT     = (SELECT GroupID FROM TravelGroups WHERE GroupName = 'Hill Tour BD');

INSERT INTO TourPackages
    (DestinationID, GroupID, TourTitle, DurationDays, DurationNights,
     IncludedFacilities, PricePerPerson, MaxPersons) VALUES
(@Cox,       @SeaPearl, 'Cox''s Bazar Sea Tour', 3, 2, 'Hotel + AC Bus + Breakfast + Guide', 5000, 50),
(@Cox,       @CoxTour,  'Cox''s Bazar Budget Tour', 2, 1, 'Hotel + Non-AC Bus + Guide', 4200, 50),
(@Cox,       @Beach,    'Cox''s Bazar Premium Tour', 4, 3, 'Resort + AC Bus + All Food + Boat', 8500, 40),
(@Sajek,     @Hill,     'Sajek Valley Hill Tour', 2, 1, 'Resort + Jeep + Guide', 5000, 30),
(@Martin,    @Beach,    'Saint Martin Island Tour', 3, 2, 'Hotel + Ship + Breakfast', 6500, 40),
(@Bandarban, @Hill,     'Bandarban Hill Tour', 4, 3, 'Hotel + Guide + Transport', 9000, 30);

DECLARE @CoxTourID INT = (SELECT TourID FROM TourPackages
                          WHERE DestinationID = @Cox AND GroupID = @SeaPearl);
DECLARE @SajekTourID INT = (SELECT TourID FROM TourPackages
                            WHERE DestinationID = @Sajek AND GroupID = @Hill);

INSERT INTO Bookings
    (CustomerID, TourID, TravelDate, NumberOfPersons, PricePerPerson,
     TotalPrice, CommissionPercent, ProfitAmount, LossAmount, BookingStatus)
VALUES (@CustomerID, @CoxTourID, DATEADD(DAY, 30, GETDATE()), 4, 5000,
        20000, 5, 1000, 0, 'Confirmed');
DECLARE @BookingID INT = SCOPE_IDENTITY();

INSERT INTO Payments
    (BookingID, PaymentMethod, SenderAccountNumber, TransactionID, Amount, PaymentStatus)
VALUES (@BookingID, 'bKash', '01700001001', 'TXN-SAMPLE-001', 20000, 'Verified');

INSERT INTO Reviews (BookingID, CustomerID, TourID, Rating, Comment)
VALUES (@BookingID, @CustomerID, @CoxTourID, 5, 'Excellent tour!');

INSERT INTO Bookings
    (CustomerID, TourID, TravelDate, NumberOfPersons, PricePerPerson,
     TotalPrice, CommissionPercent, ProfitAmount, LossAmount, BookingStatus)
VALUES (@CustomerID, @SajekTourID, DATEADD(DAY, 45, GETDATE()), 2, 5000,
        10000, 5, 500, 0, 'Pending');
DECLARE @PendingBookingID INT = SCOPE_IDENTITY();

INSERT INTO Payments
    (BookingID, PaymentMethod, SenderAccountNumber, TransactionID, Amount, PaymentStatus)
VALUES (@PendingBookingID, 'Nagad', '01700001001', 'TXN-SAMPLE-002', 10000, 'Pending');

INSERT INTO AdminPayments
    (AdminID, PaidByUserID, Amount, PaymentMethod, PaymentMonth, PaymentStatus)
VALUES (@AdminID, @SuperUserID, 15000, 'bKash', 'December 2026', 'Paid');

INSERT INTO Messages (SenderUserID, ReceiverUserID, MessageText, IsRead) VALUES
(@CustomerUserID, @AdminUserID, 'Hello, I paid by bKash but my booking is still Pending.', 1),
(@AdminUserID, @CustomerUserID, 'Hello! Please share your Transaction ID, I will verify it now.', 1),
(@CustomerUserID, @AdminUserID, 'TXN-SAMPLE-002', 0);
GO

PRINT 'SUCCESS: TourismManagementSystemDB created with 11 tables and sample data.';
PRINT 'Test logins (password 1234): CUS-1001 / ADM-2001 / SUP-9001';
GO

SELECT name AS TableName FROM sys.tables ORDER BY name;
GO
