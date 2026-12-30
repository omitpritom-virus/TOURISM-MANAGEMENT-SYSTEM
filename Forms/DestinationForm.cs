using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class DestinationForm : Form
    {
        public DestinationForm()
        {
            InitializeComponent();

            LoadDestinations();

            FillBoxes();
        }

        private void LoadDestinations()
        {
            dgvDestinations.DataSource = Db.GetTable(
                "SELECT t.TourID, d.DestinationName AS [Destination], g.GroupName AS [Agency], " +
                "t.DurationDays AS [Days], t.DurationNights AS [Nights], " +
                "t.IncludedFacilities AS [Facilities], t.PricePerPerson AS [Price Per Person], " +
                "g.CommissionPercent AS [Commission %], t.MaxPersons AS [Max Persons] " +
                "FROM TourPackages t " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "WHERE t.IsActive = 1 ORDER BY d.DestinationName, t.PricePerPerson");
            HideGridColumns(dgvDestinations, "TourID");
        }

        private void FillBoxes()
        {
            if (dgvDestinations.CurrentRow == null || txtDestination == null) return;
            txtDestination.Text = GetSelectedText(dgvDestinations, "Destination");
            txtAgencyName.Text = GetSelectedText(dgvDestinations, "Agency");
            txtDays.Text = GetSelectedText(dgvDestinations, "Days");
            txtNights.Text = GetSelectedText(dgvDestinations, "Nights");
            txtPrice.Text = GetSelectedText(dgvDestinations, "Price Per Person");
            txtCommission.Text = GetSelectedText(dgvDestinations, "Commission %");
            txtFacilities.Text = GetSelectedText(dgvDestinations, "Facilities");
            txtMaxPersons.Text = GetSelectedText(dgvDestinations, "Max Persons");
        }

        private void ClearBoxes()
        {
            foreach (var box in new[] { txtDestination, txtAgencyName, txtDays, txtNights,
                    txtPrice, txtCommission, txtFacilities, txtMaxPersons })
            box.Text = "";
            dgvDestinations.ClearSelection();
        }

        private int GetDestinationId(string name)
        {
            int id = Db.GetInt("SELECT DestinationID FROM Destinations WHERE DestinationName = @name",
                ("@name", name));
            if (id > 0) return id;
            return Db.GetInt(
                "INSERT INTO Destinations (DestinationName) OUTPUT INSERTED.DestinationID VALUES (@name)",
                ("@name", name));
        }

        private int GetAgencyId(string name, decimal commission)
        {
            int id = Db.GetInt("SELECT GroupID FROM TravelGroups WHERE GroupName = @name",
                ("@name", name));
            if (id > 0)
            {
                Db.RunQuery("UPDATE TravelGroups SET CommissionPercent = @commission WHERE GroupID = @id",
                    ("@commission", commission), ("@id", id));
                return id;
            }
            return Db.GetInt(
                "INSERT INTO TravelGroups (GroupName, CommissionPercent) " +
                "OUTPUT INSERTED.GroupID VALUES (@name, @commission)",
                ("@name", name), ("@commission", commission));
        }

        private void SaveDestination(bool add)
        {
            if (txtDestination.Text.Trim() == "" || txtAgencyName.Text.Trim() == "" ||
                !int.TryParse(txtDays.Text.Trim(), out int days) ||
                !int.TryParse(txtNights.Text.Trim(), out int nights) ||
                !decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price <= 0 ||
                !decimal.TryParse(txtCommission.Text.Trim(), out decimal commission) ||
                !int.TryParse(txtMaxPersons.Text.Trim(), out int maxPersons) || maxPersons < 1)
            {
                MessageBox.Show("Please fill in all fields with valid values.");
                return;
            }
            try
            {
                int destinationId = GetDestinationId(txtDestination.Text.Trim());
                int groupId = GetAgencyId(txtAgencyName.Text.Trim(), commission);
                if (add)
                {
                    Db.RunQuery(
                        "INSERT INTO TourPackages (DestinationID, GroupID, TourTitle, DurationDays, " +
                        "DurationNights, IncludedFacilities, PricePerPerson, MaxPersons) VALUES " +
                        "(@destinationId, @groupId, @title, @days, @nights, @facilities, @price, @max)",
                        ("@destinationId", destinationId), ("@groupId", groupId),
                        ("@title", txtDestination.Text.Trim()), ("@days", days), ("@nights", nights),
                        ("@facilities", txtFacilities.Text.Trim()), ("@price", price),
                        ("@max", maxPersons));
                    MessageBox.Show("Destination added successfully.");
                }
                else
                {
                    int tourId = GetSelectedId(dgvDestinations, "TourID");
                    if (tourId == 0) { MessageBox.Show("Please select a destination to update."); return; }
                    Db.RunQuery(
                        "UPDATE TourPackages SET DestinationID = @destinationId, GroupID = @groupId, " +
                        "TourTitle = @title, DurationDays = @days, DurationNights = @nights, " +
                        "IncludedFacilities = @facilities, PricePerPerson = @price, MaxPersons = @max " +
                        "WHERE TourID = @tourId",
                        ("@destinationId", destinationId), ("@groupId", groupId),
                        ("@title", txtDestination.Text.Trim()), ("@days", days), ("@nights", nights),
                        ("@facilities", txtFacilities.Text.Trim()), ("@price", price),
                        ("@max", maxPersons), ("@tourId", tourId));
                    MessageBox.Show("Destination updated successfully.");
                }
                LoadDestinations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed.\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int tourId = GetSelectedId(dgvDestinations, "TourID");
            if (tourId == 0) { MessageBox.Show("Please select a destination."); return; }
            if (MessageBox.Show("Are you sure you want to delete this destination?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
            try
            {
                int bookings = Db.GetInt("SELECT COUNT(*) FROM Bookings WHERE TourID = @id",
                    ("@id", tourId));
                if (bookings > 0)
                {
                    Db.RunQuery("UPDATE TourPackages SET IsActive = 0 WHERE TourID = @id",
                        ("@id", tourId));
                    MessageBox.Show("This destination has bookings, so it was deactivated instead of deleted.");
                }
                else
                {
                    Db.RunQuery("DELETE FROM Reviews WHERE TourID = @id", ("@id", tourId));
                    Db.RunQuery("DELETE FROM TourPackages WHERE TourID = @id", ("@id", tourId));
                    MessageBox.Show("Destination deleted successfully.");
                }
                LoadDestinations();
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed.\n" + ex.Message);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminDashboardForm());
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminManageForm());
        }

        private void btnDestinations_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new DestinationForm());
        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminReviewsForm());
        }

        private void btnCustomerChat_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerChatForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Logout(); Nav.Open(this, new LoginForm());
        }

        private void dgvDestinations_SelectionChanged(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SaveDestination(add: true);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveDestination(add: false);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminDashboardForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Destination Manage";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void dgvDestinations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblDestination_Click(object sender, EventArgs e)
        {
            lblDestination.Text = "Destination";
        }

        private void txtDestination_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblAgencyName_Click(object sender, EventArgs e)
        {
            lblAgencyName.Text = "Agency Name";
        }

        private void txtAgencyName_TextChanged(object sender, EventArgs e)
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

        private void lblPrice_Click(object sender, EventArgs e)
        {
            lblPrice.Text = "Price per Person (৳)";
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblMaxPersons_Click(object sender, EventArgs e)
        {
            lblMaxPersons.Text = "Max Persons";
        }

        private void txtMaxPersons_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblFacilities_Click(object sender, EventArgs e)
        {
            lblFacilities.Text = "Included Facilities";
        }

        private void txtFacilities_TextChanged(object sender, EventArgs e)
        {
        }


        private void DestinationForm_Load(object sender, EventArgs e)
        {
        }
    }
}
