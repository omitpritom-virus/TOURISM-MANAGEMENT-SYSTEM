using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class ProfitLossForm : Form
    {
        private decimal salesAmount;
        private decimal profitAmount;
        private decimal lossAmount;
        private decimal adminPaidAmount;

        public ProfitLossForm()
        {
            InitializeComponent();

            DataTable agencies = Db.GetTable(
                "SELECT 0 AS GroupID, 'All Agencies' AS GroupName UNION ALL " +
                "SELECT GroupID, GroupName FROM TravelGroups ORDER BY GroupName");

            cmbAgency.DisplayMember = "GroupName";

            cmbAgency.ValueMember = "GroupID";

            cmbAgency.DataSource = agencies;

            cmbMonth.Items.Add("All Months");

            DataTable months = Db.GetTable(
                "SELECT DISTINCT FORMAT(BookingDate, 'yyyy-MM') AS Month FROM Bookings ORDER BY Month DESC");

            foreach (DataRow row in months.Rows)
            cmbMonth.Items.Add(row["Month"].ToString());

            cmbMonth.SelectedIndex = 0;

            cmbAdmin.DisplayMember = "DisplayName";

            cmbAdmin.ValueMember = "AdminID";

            cmbAdmin.DataSource = Db.GetTable(
                "SELECT a.AdminID, a.FullName + ' (' + u.SystemID + ')' AS DisplayName " +
                "FROM Admins a JOIN Users u ON u.UserID = a.UserID " +
                "WHERE u.IsActive = 1 ORDER BY a.FullName");

            cmbPayMethod.Items.AddRange(new object[] { "bKash", "Nagad", "Card", "Bank" });

            cmbPayMethod.SelectedIndex = 0;

            LoadSummary();

            LoadPayments();
        }

        private void LoadSummary()
        {
            int groupId = cmbAgency.SelectedValue == null
            ? 0 : Convert.ToInt32(cmbAgency.SelectedValue);
            string month = cmbMonth.SelectedItem == null
            ? "All Months" : cmbMonth.SelectedItem.ToString();

            string where = "WHERE (@groupId = 0 OR g.GroupID = @groupId) " +
            "AND (@month = 'All Months' OR FORMAT(b.BookingDate, 'yyyy-MM') = @month) ";
            var parameters = new (string, object)[] { ("@groupId", groupId), ("@month", month) };

            decimal sales = Db.GetDecimal(
                "SELECT ISNULL(SUM(b.TotalPrice), 0) FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                where + "AND b.BookingStatus = 'Confirmed'", parameters);
            decimal profit = Db.GetDecimal(
                "SELECT ISNULL(SUM(b.ProfitAmount), 0) FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                where + "AND b.BookingStatus = 'Confirmed'", parameters);
            decimal loss = Db.GetDecimal(
                "SELECT ISNULL(SUM(b.LossAmount), 0) FROM Bookings b " +
                "JOIN TourPackages t ON t.TourID = b.TourID JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                where, parameters);
            decimal adminPaid = Db.GetDecimal(
                "SELECT ISNULL(SUM(Amount), 0) FROM AdminPayments WHERE PaymentStatus = 'Paid'");

            salesAmount = sales;
            profitAmount = profit;
            lossAmount = loss;
            adminPaidAmount = adminPaid;
            ShowSummary();

            dgvProfit.DataSource = Db.GetTable(
                "SELECT g.GroupName AS [Agency], d.DestinationName AS [Destination], " +
                "t.PricePerPerson AS [Price Per Person], " +
                "ISNULL(SUM(CASE WHEN b.BookingStatus = 'Confirmed' THEN b.NumberOfPersons ELSE 0 END), 0) AS [Persons], " +
                "ISNULL(SUM(CASE WHEN b.BookingStatus = 'Confirmed' THEN b.TotalPrice ELSE 0 END), 0) AS [Sales (৳)], " +
                "g.CommissionPercent AS [Profit %], " +
                "ISNULL(SUM(CASE WHEN b.BookingStatus = 'Confirmed' THEN b.ProfitAmount ELSE 0 END), 0) AS [Profit Received (৳)], " +
                "ISNULL(SUM(b.LossAmount), 0) AS [Loss (৳)] " +
                "FROM TourPackages t " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "LEFT JOIN Bookings b ON b.TourID = t.TourID " +
                "AND (@month = 'All Months' OR FORMAT(b.BookingDate, 'yyyy-MM') = @month) " +
                "WHERE (@groupId = 0 OR g.GroupID = @groupId) " +
                "GROUP BY g.GroupName, d.DestinationName, t.PricePerPerson, g.CommissionPercent " +
                "ORDER BY [Profit Received (৳)] DESC",
                parameters);
        }

        private void LoadPayments()
        {
            dgvPayHistory.DataSource = Db.GetTable(
                "SELECT a.FullName AS [Admin], u.SystemID AS [Admin ID], ap.Amount AS [Amount (৳)], " +
                "ap.PaymentMethod AS [Method], ap.PaymentMonth AS [Payment Month], " +
                "ap.PaymentStatus AS [Status], ap.PaymentDate AS [Date] " +
                "FROM AdminPayments ap " +
                "JOIN Admins a ON a.AdminID = ap.AdminID " +
                "JOIN Users u ON u.UserID = a.UserID " +
                "ORDER BY ap.AdminPaymentID DESC");
        }

        private void btnPayAdmin_Click(object sender, EventArgs e)
        {
            if (cmbAdmin.SelectedValue == null)
            {
                MessageBox.Show("Please select an admin.");
                return;
            }
            if (!decimal.TryParse(txtPayAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }
            int adminId = Convert.ToInt32(cmbAdmin.SelectedValue);
            Db.RunQuery(
                "INSERT INTO AdminPayments (AdminID, PaidByUserID, Amount, PaymentMethod, " +
                "PaymentMonth, PaymentStatus) VALUES (@adminId, @paidBy, @amount, @method, @note, 'Paid')",
                ("@adminId", adminId), ("@paidBy", Session.UserId), ("@amount", amount),
                ("@method", cmbPayMethod.SelectedItem.ToString()), ("@note", txtPaymentNote.Text.Trim()));
            MessageBox.Show("Admin payment of " + Db.FormatMoney(amount) + " completed successfully.");
            txtPayAmount.Text = "";
            txtPaymentNote.Text = "";
            LoadSummary();
            LoadPayments();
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

        private void btnShowFilter_Click(object sender, EventArgs e)
        {
            LoadSummary();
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
            lblHeaderTitle.Text = "Profit Loss";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void pnlProfitSummary_Click(object sender, EventArgs e)
        {
        }

        private void lblSummary_Click(object sender, EventArgs e)
        {
            lblSummary.Text = "Summary";
        }

        private void ShowSummary()
        {
            lblTotalSales.Text = "Total Sales:  " + Db.FormatMoney(salesAmount);
            lblProfit.Text = "Profit:  " + Db.FormatMoney(profitAmount);
            lblLossRefund.Text = "Loss Refund:  " + Db.FormatMoney(lossAmount);
            lblNetProfit.Text = "Net Profit:  " + Db.FormatMoney(profitAmount - lossAmount);
            lblPaidAdmins.Text = "Paid to Admins:  " + Db.FormatMoney(adminPaidAmount);
            lblFinalBalance.Text = "Final Balance:  " + Db.FormatMoney(profitAmount - lossAmount - adminPaidAmount);
        }

        private void lblTotalSales_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblProfit_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblLossRefund_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblNetProfit_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblPaidAdmins_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblFinalBalance_Click(object sender, EventArgs e)
        {
            ShowSummary();
        }

        private void lblAgency_Click(object sender, EventArgs e)
        {
            lblAgency.Text = "Filter by Agency";
        }

        private void cmbAgency_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lblMonth_Click(object sender, EventArgs e)
        {
            lblMonth.Text = "Filter by Month";
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dgvProfit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblPayAdmin_Click(object sender, EventArgs e)
        {
            lblPayAdmin.Text = "Pay Admin";
        }

        private void lblAdmin_Click(object sender, EventArgs e)
        {
            lblAdmin.Text = "Select Admin";
        }

        private void cmbAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lblAmount_Click(object sender, EventArgs e)
        {
            lblAmount.Text = "Amount (৳)";
        }

        private void txtPayAmount_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblMethod_Click(object sender, EventArgs e)
        {
            lblMethod.Text = "Method";
        }

        private void cmbPayMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lblMonthNote_Click(object sender, EventArgs e)
        {
            lblMonthNote.Text = "Payment Month";
        }

        private void txtPaymentNote_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPayHistory_Click(object sender, EventArgs e)
        {
            lblPayHistory.Text = "Admin Payment History";
        }

        private void dgvPayHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void ProfitLossForm_Load(object sender, EventArgs e)
        {
        }
    }
}
