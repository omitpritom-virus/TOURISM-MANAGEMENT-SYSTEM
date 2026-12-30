using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            ShowWelcome();
            ShowCustomerCount();

            dgvCustomers.DataSource = Db.GetTable(
                "SELECT c.FullName AS [Customer], c.PhoneNumber AS [Phone], c.Email AS [Email], " +
                "ISNULL((SELECT TOP 1 d.DestinationName FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "WHERE b.CustomerID = c.CustomerID ORDER BY b.BookingID DESC), '-') AS [Latest Destination] " +
                "FROM Customers c ORDER BY c.FullName");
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

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Admin Dashboard";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void ShowWelcome()
        {
            lblWelcome.Text = "Welcome, " + Session.FullName + " (Admin)";
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            ShowWelcome();
        }

        private void ShowCustomerCount()
        {
            int customers = Db.GetInt("SELECT COUNT(*) FROM Customers");
            lblCustomerCount.Text = customers + " Total Customers";
        }

        private void lblCustomerCount_Click(object sender, EventArgs e)
        {
            ShowCustomerCount();
        }

        private void lblListTitle_Click(object sender, EventArgs e)
        {
            lblListTitle.Text = "Customer List";
        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }


        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
        }
    }
}
