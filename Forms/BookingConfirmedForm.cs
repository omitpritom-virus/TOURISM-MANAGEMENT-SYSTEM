using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class BookingConfirmedForm : Form
    {
        private readonly int bookingId;
        private readonly int tourId;
        private DataRow row;

        public BookingConfirmedForm(int bookingId)
        {
            this.bookingId = bookingId;

            DataTable table = Db.GetTable(
                "SELECT b.TourID, d.DestinationName, g.GroupName, b.NumberOfPersons, " +
                "b.TravelDate, b.TotalPrice, p.PaymentMethod " +
                "FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "LEFT JOIN Payments p ON p.BookingID = b.BookingID " +
                "WHERE b.BookingID = @bookingId", ("@bookingId", bookingId));
            row = table.Rows[0];

            tourId = Convert.ToInt32(row["TourID"]);
            InitializeComponent();
            ShowBookingDetails();

            cmbRating.Items.AddRange(new object[] { "★★★★★ (5)", "★★★★☆ (4)", "★★★☆☆ (3)", "★★☆☆☆ (2)", "★☆☆☆☆ (1)" });

            cmbRating.SelectedIndex = 0;

            if (Db.GetInt("SELECT COUNT(*) FROM Reviews WHERE BookingID = @bookingId",
                    ("@bookingId", bookingId)) > 0)
            {
                btnReview.Enabled = false;
                btnReview.Text = "Review Submitted ✔";
            }
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            int rating = 5 - cmbRating.SelectedIndex;
            string comment = txtReview.Text.Trim();
            if (comment == "")
            {
                MessageBox.Show("Please write your review first.");
                return;
            }
            Db.RunQuery(
                "INSERT INTO Reviews (BookingID, CustomerID, TourID, Rating, Comment) " +
                "VALUES (@bookingId, @customerId, @tourId, @rating, @comment)",
                ("@bookingId", bookingId), ("@customerId", Session.CustomerId),
                ("@tourId", tourId), ("@rating", rating), ("@comment", comment));
            MessageBox.Show("Thank you! Your review has been submitted.");
            btnReview.Enabled = false;
            btnReview.Text = "Review Submitted ✔";
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new ProfileForm());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerMainForm());
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new MyBookingsForm());
        }

        private void btnSupportChat_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new SupportChatForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Logout(); Nav.Open(this, new LoginForm());
        }

        private void btnMyBooking_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new MyBookingsForm());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerMainForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Booking Confirmed";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblConfirmed_Click(object sender, EventArgs e)
        {
            lblConfirmed.Text = "Payment Done";
        }

        private void ShowBookingDetails()
        {
            lblDetails.Text = "Booking ID: BK-" + (1000 + bookingId) + "\n" +
                    "Destination: " + row["DestinationName"] + "\n" +
                    "Travel Group: " + row["GroupName"] + "\n" +
                    "Persons: " + row["NumberOfPersons"] +
                    "   |   Travel Date: " + Convert.ToDateTime(row["TravelDate"]).ToShortDateString() + "\n" +
                    "Total Paid: " + Db.FormatMoney(Convert.ToDecimal(row["TotalPrice"])) +
                    " (" + row["PaymentMethod"] + ")";
        }

        private void lblDetails_Click(object sender, EventArgs e)
        {
            ShowBookingDetails();
        }

        private void lblReview_Click(object sender, EventArgs e)
        {
            lblReview.Text = "Write Review";
        }

        private void lblRating_Click(object sender, EventArgs e)
        {
            lblRating.Text = "Rating";
        }

        private void cmbRating_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtReview_TextChanged(object sender, EventArgs e)
        {
        }

        private void BookingConfirmedForm_Load(object sender, EventArgs e)
        {
        }
    }
}
