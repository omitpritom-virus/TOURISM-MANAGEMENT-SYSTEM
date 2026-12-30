using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class MyBookingsForm : Form
    {
        public MyBookingsForm()
        {
            InitializeComponent();

            LoadBookings();
        }

        private void LoadBookings()
        {
            dgvMyBookings.DataSource = Db.GetTable(
                "SELECT b.BookingID, 'BK-' + CAST(1000 + b.BookingID AS VARCHAR) AS [Booking ID], " +
                "d.DestinationName AS [Destination], g.GroupName AS [Travel Group], " +
                "b.NumberOfPersons AS [Persons], b.TravelDate AS [Travel Date], " +
                "b.TotalPrice AS [Total (৳)], b.BookingStatus AS [Status] " +
                "FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "WHERE b.CustomerID = @customerId ORDER BY b.BookingID DESC",
                ("@customerId", Session.CustomerId));
            HideGridColumns(dgvMyBookings, "BookingID");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            int bookingId = GetSelectedId(dgvMyBookings, "BookingID");
            if (bookingId == 0) { MessageBox.Show("Please select a booking."); return; }
            if (GetSelectedText(dgvMyBookings, "Status") == "Cancelled")
            {
                MessageBox.Show("This booking is already cancelled.");
                return;
            }
            if (MessageBox.Show("Are you sure you want to cancel this booking?",
                    "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            Db.RunQuery(
                "UPDATE Bookings SET BookingStatus = 'Cancelled', LossAmount = ProfitAmount " +
                "WHERE BookingID = @bookingId", ("@bookingId", bookingId));
            MessageBox.Show("Booking cancelled.");
            LoadBookings();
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

        private void btnDetails_Click(object sender, EventArgs e)
        {
            int bookingId = GetSelectedId(dgvMyBookings, "BookingID");
            if (bookingId == 0) { MessageBox.Show("Please select a booking."); return; }
            Nav.Open(this, new BookingConfirmedForm(bookingId));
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
            lblHeaderTitle.Text = "My Bookings";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblBookingsTitle_Click(object sender, EventArgs e)
        {
            lblBookingsTitle.Text = "My Bookings";
        }

        private void dgvMyBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void MyBookingsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
