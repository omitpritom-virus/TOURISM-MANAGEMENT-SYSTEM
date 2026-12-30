using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class CustomerChatForm : Form
    {
        private bool loadingGrid;

        public CustomerChatForm()
        {
            InitializeComponent();

            LoadCustomers();

            LoadConversation();
        }

        private void LoadCustomers()
        {
            loadingGrid = true;
            dgvCustomers.DataSource = Db.GetTable(
                "SELECT u.UserID, c.FullName AS [Customer], c.PhoneNumber AS [Phone], " +
                "(SELECT COUNT(*) FROM Messages m WHERE m.SenderUserID = u.UserID " +
                " AND m.IsRead = 0 AND m.ReceiverUserID IN " +
                " (SELECT UserID FROM Users WHERE Role = 'Admin')) AS [Unread Messages] " +
                "FROM Customers c JOIN Users u ON u.UserID = c.UserID " +
                "ORDER BY c.FullName");
            HideGridColumns(dgvCustomers, "UserID");
            loadingGrid = false;
        }

        private void LoadConversation()
        {
            int customerUserId = GetSelectedId(dgvCustomers, "UserID");
            ShowConversation();
            if (customerUserId == 0)
            {
                txtChatHistory.Text = "No customer selected.";
                return;
            }

            DataTable table = Db.GetTable(
                "SELECT m.SenderUserID, m.MessageText, m.SentDate FROM Messages m " +
                "WHERE (m.SenderUserID = @customer AND m.ReceiverUserID IN " +
                "       (SELECT UserID FROM Users WHERE Role = 'Admin')) " +
                "   OR (m.ReceiverUserID = @customer AND m.SenderUserID IN " +
                "       (SELECT UserID FROM Users WHERE Role = 'Admin')) " +
                "ORDER BY m.SentDate, m.MessageID",
                ("@customer", customerUserId));

            var lines = new System.Collections.Generic.List<string>();
            foreach (DataRow row in table.Rows)
            {
                string who = Convert.ToInt32(row["SenderUserID"]) == customerUserId
                    ? GetSelectedText(dgvCustomers, "Customer") : "You (Admin)";
                string time = Convert.ToDateTime(row["SentDate"]).ToString("dd MMM, hh:mm tt");
                lines.Add("[" + time + "] " + who + ": " + row["MessageText"]);
                lines.Add("");
            }
            txtChatHistory.Text = lines.Count == 0
                ? "No messages with this customer yet."
                : string.Join(Environment.NewLine, lines);
            txtChatHistory.SelectionStart = txtChatHistory.Text.Length;
            txtChatHistory.ScrollToCaret();

            Db.RunQuery("UPDATE Messages SET IsRead = 1 " +
                       "WHERE SenderUserID = @customer AND IsRead = 0",
                       ("@customer", customerUserId));
        }

        private void SendReply()
        {
            int customerUserId = GetSelectedId(dgvCustomers, "UserID");
            if (customerUserId == 0)
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }
            string text = txtReply.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Please write a reply first.");
                return;
            }
            Db.RunQuery(
                "INSERT INTO Messages (SenderUserID, ReceiverUserID, MessageText) " +
                "VALUES (@sender, @receiver, @text)",
                ("@sender", Session.UserId), ("@receiver", customerUserId),
                ("@text", text));
            txtReply.Clear();
            LoadCustomers();
            foreach (DataGridViewRow r in dgvCustomers.Rows)
                if (r.Cells["UserID"].Value != null &&
                    Convert.ToInt32(r.Cells["UserID"].Value) == customerUserId)
                { dgvCustomers.CurrentCell = r.Cells["Customer"]; break; }
            LoadConversation();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminDashboardForm());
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

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadingGrid) LoadConversation();
        }

        private void txtReply_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                SendReply();
                e.SuppressKeyPress = true;
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendReply();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers(); LoadConversation();
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Customer Chat";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {
            lblCustomer.Text = "Select a customer to see the conversation";
        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void ShowConversation()
        {
            int customerUserId = GetSelectedId(dgvCustomers, "UserID");
            lblConversation.Text = customerUserId == 0
                ? "Conversation"
                : "Conversation with " + GetSelectedText(dgvCustomers, "Customer");
        }

        private void lblConversation_Click(object sender, EventArgs e)
        {
            ShowConversation();
        }

        private void txtChatHistory_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtReply_TextChanged(object sender, EventArgs e)
        {
        }


        private void CustomerChatForm_Load(object sender, EventArgs e)
        {
        }
    }
}
