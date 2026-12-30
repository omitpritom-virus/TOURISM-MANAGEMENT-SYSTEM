using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class SuperAdminDashboardForm : Form
    {
        public SuperAdminDashboardForm()
        {
            InitializeComponent();
            ShowAdminCount();
            dgvAdmins.DataSource = Db.GetTable(
                "SELECT u.SystemID AS [Admin ID], a.FullName AS [Admin Name], " +
                "a.PhoneNumber AS [Phone], a.Email AS [Email], " +
                "CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS [Status], " +
                "u.CreatedDate AS [Created Date] " +
                "FROM Admins a JOIN Users u ON u.UserID = a.UserID ORDER BY a.FullName");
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

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Super Admin Dashboard";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, Super Admin";
        }

        private void ShowAdminCount()
        {
            int admins = Db.GetInt("SELECT COUNT(*) FROM Admins a JOIN Users u ON u.UserID = a.UserID WHERE u.IsActive = 1");
            lblAdminCount.Text = admins + " Total Admins";
        }

        private void lblAdminCount_Click(object sender, EventArgs e)
        {
            ShowAdminCount();
        }


        private void lblAdminList_Click(object sender, EventArgs e)
        {
            lblAdminList.Text = "All Admins";
        }

        private void dgvAdmins_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void SuperAdminDashboardForm_Load(object sender, EventArgs e)
        {
        }
    }
}
