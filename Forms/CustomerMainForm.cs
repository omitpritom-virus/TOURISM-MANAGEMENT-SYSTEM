using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class CustomerMainForm : Form
    {
        public CustomerMainForm()
        {
            InitializeComponent();
            ShowWelcome();

            cmbDestination.DisplayMember = "DestinationName";

            cmbDestination.ValueMember = "DestinationID";

            cmbDestination.DataSource = Db.GetTable(
                "SELECT DestinationID, DestinationName FROM Destinations WHERE IsActive = 1 ORDER BY DestinationName");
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbDestination.SelectedValue == null)
            {
                MessageBox.Show("Please select a destination.");
                return;
            }
            int destinationId = Convert.ToInt32(cmbDestination.SelectedValue);
            string destinationName = cmbDestination.Text;
            Nav.Open(this, new OffersForm(destinationId, destinationName));
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Customer Home";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void ShowWelcome()
        {
            lblWelcome.Text = "Welcome, " + Session.FullName + "! Where Would You Like to Go?";
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            ShowWelcome();
        }

        private void lblDestination_Click(object sender, EventArgs e)
        {
            lblDestination.Text = "Select Destination";
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


        private void CustomerMainForm_Load(object sender, EventArgs e)
        {
        }
    }
}
