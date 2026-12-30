using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class TourDetailsForm : Form
    {
        public TourDetailsForm()
        {
            InitializeComponent();

            LoadTours();

            FillBoxes();
        }

        private void LoadTours()
        {
            dgvTours.DataSource = Db.GetTable(
                "SELECT t.TourID, t.GroupID, d.DestinationName AS [Destination], " +
                "g.GroupName AS [Agency], t.TourTitle AS [Tour], t.DurationDays AS [Days], " +
                "t.DurationNights AS [Nights], t.IncludedFacilities AS [Facilities], " +
                "t.PricePerPerson AS [Price Per Person], g.CommissionPercent AS [Commission %] " +
                "FROM TourPackages t " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "WHERE t.IsActive = 1 ORDER BY d.DestinationName, t.PricePerPerson");
            HideGridColumns(dgvTours, "TourID", "GroupID");
        }

        private void FillBoxes()
        {
            if (dgvTours.CurrentRow == null || txtPrice == null) return;
            txtPrice.Text = GetSelectedText(dgvTours, "Price Per Person");
            txtCommission.Text = GetSelectedText(dgvTours, "Commission %");
            txtFacilities.Text = GetSelectedText(dgvTours, "Facilities");
            txtDays.Text = GetSelectedText(dgvTours, "Days");
            txtNights.Text = GetSelectedText(dgvTours, "Nights");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int tourId = GetSelectedId(dgvTours, "TourID");
            int groupId = GetSelectedId(dgvTours, "GroupID");
            if (tourId == 0) { MessageBox.Show("Please select a tour."); return; }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0 ||
                !decimal.TryParse(txtCommission.Text.Trim(), out decimal commission) ||
                !int.TryParse(txtDays.Text.Trim(), out int days) ||
                !int.TryParse(txtNights.Text.Trim(), out int nights))
            {
                MessageBox.Show("Please enter valid price, commission and duration values.");
                return;
            }
            Db.RunQuery("UPDATE TourPackages SET PricePerPerson = @price, DurationDays = @days, " +
                "DurationNights = @nights, IncludedFacilities = @facilities WHERE TourID = @tourId",
                ("@price", price), ("@days", days), ("@nights", nights),
                ("@facilities", txtFacilities.Text.Trim()), ("@tourId", tourId));
            Db.RunQuery("UPDATE TravelGroups SET CommissionPercent = @commission WHERE GroupID = @groupId",
                ("@commission", commission), ("@groupId", groupId));
            MessageBox.Show("Tour details updated successfully.");
            LoadTours();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new SuperAdminDashboardForm());
        }

        private void btnManageAdmins_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new ManageAdminsForm());
        }

        private void btnTourDetails_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new TourDetailsForm());
        }

        private void btnProfitLoss_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new ProfitLossForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Logout(); Nav.Open(this, new LoginForm());
        }

        private void dgvTours_SelectionChanged(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new SuperAdminDashboardForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Tour Details";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void dgvTours_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblPrice_Click(object sender, EventArgs e)
        {
            lblPrice.Text = "Price per Person (৳)";
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblCommission_Click(object sender, EventArgs e)
        {
            lblCommission.Text = "Commission Percent";
        }

        private void txtCommission_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblDays_Click(object sender, EventArgs e)
        {
            lblDays.Text = "Duration (Days)";
        }

        private void txtDays_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblNights_Click(object sender, EventArgs e)
        {
            lblNights.Text = "Duration (Nights)";
        }

        private void txtNights_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblFacilities_Click(object sender, EventArgs e)
        {
            lblFacilities.Text = "Included Facilities";
        }

        private void txtFacilities_TextChanged(object sender, EventArgs e)
        {
        }


        private void TourDetailsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
