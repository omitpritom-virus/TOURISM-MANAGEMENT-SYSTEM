using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class OffersForm : Form
    {
        private readonly int destinationId;
        private readonly string destinationName;

        public OffersForm(int destinationId, string destinationName)
        {
            this.destinationId = destinationId;
            this.destinationName = destinationName;
            InitializeComponent();
            ShowOffersTitle();

            dgvOffers.DataSource = Db.GetTable(
                "SELECT t.TourID, g.GroupName AS [Agency], t.TourTitle AS [Tour], " +
                "CAST(t.DurationDays AS VARCHAR) + ' Days ' + CAST(t.DurationNights AS VARCHAR) + ' Nights' AS [Duration], " +
                "t.IncludedFacilities AS [Included Facilities], t.PricePerPerson AS [Price per Person (৳)], " +
                "CAST(CASE WHEN t.MaxPersons - s.Booked < 0 THEN 0 ELSE t.MaxPersons - s.Booked END AS VARCHAR) " +
                "+ ' / ' + CAST(t.MaxPersons AS VARCHAR) AS [Seats Left / Max] " +
                "FROM TourPackages t " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "CROSS APPLY (SELECT ISNULL(SUM(b.NumberOfPersons), 0) AS Booked FROM Bookings b " +
                "WHERE b.TourID = t.TourID " +
                "AND b.TravelDate = DATEADD(day, 3, CAST(GETDATE() AS DATE)) " +
                "AND b.BookingStatus <> 'Cancelled') s " +
                "WHERE t.DestinationID = @destinationId AND t.IsActive = 1 " +
                "ORDER BY t.PricePerPerson",
                ("@destinationId", destinationId));

            HideGridColumns(dgvOffers, "TourID");

            dgvOffers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvOffers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            void Weight(string column, float weight)
            {
                if (dgvOffers.Columns.Contains(column))
                    dgvOffers.Columns[column].FillWeight = weight;
            }
            Weight("Agency", 20);
            Weight("Tour", 20);
            Weight("Duration", 14);
            Weight("Included Facilities", 30);
            Weight("Price per Person (৳)", 14);
            Weight("Seats Left / Max", 12);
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

        private void btnSelect_Click(object sender, EventArgs e)
        {
            int tourId = GetSelectedId(dgvOffers, "TourID");
            if (tourId == 0)
            {
                MessageBox.Show("Please select an offer first.");
                return;
            }
            Nav.Open(this, new PaymentForm(tourId));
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
            lblHeaderTitle.Text = "Travel Offers";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void ShowOffersTitle()
        {
            lblOffers.Text = destinationName + " — Available Travel Groups";
        }

        private void lblOffers_Click(object sender, EventArgs e)
        {
            ShowOffersTitle();
        }

        private void dgvOffers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }


        private void OffersForm_Load(object sender, EventArgs e)
        {
        }
    }
}
