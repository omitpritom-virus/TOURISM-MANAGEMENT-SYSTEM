using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class AdminReviewsForm : Form
    {
        public AdminReviewsForm()
        {
            InitializeComponent();

            LoadReviews();
        }

        private void LoadReviews()
        {
            dgvReviews.DataSource = Db.GetTable(
                "SELECT r.ReviewID, c.FullName AS [Customer], d.DestinationName AS [Destination], " +
                "r.Rating AS [Rating], r.Comment AS [Review], r.ReviewDate AS [Date] " +
                "FROM Reviews r " +
                "JOIN Customers c ON c.CustomerID = r.CustomerID " +
                "JOIN TourPackages t ON t.TourID = r.TourID " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "ORDER BY r.ReviewID DESC");
            HideGridColumns(dgvReviews, "ReviewID");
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int reviewId = GetSelectedId(dgvReviews, "ReviewID");
            if (reviewId == 0) { MessageBox.Show("Please select a review."); return; }
            if (MessageBox.Show("Delete this review?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
            Db.RunQuery("DELETE FROM Reviews WHERE ReviewID = @id", ("@id", reviewId));
            LoadReviews();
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
            lblHeaderTitle.Text = "Manage Reviews";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblReviews_Click(object sender, EventArgs e)
        {
            lblReviews.Text = "Customer Reviews";
        }

        private void dgvReviews_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void AdminReviewsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
