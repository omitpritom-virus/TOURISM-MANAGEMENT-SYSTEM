using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class SupportChatForm : Form
    {
        public SupportChatForm()
        {
            InitializeComponent();

            LoadMessages();
        }

        private void LoadMessages()
        {
            DataTable table = Db.GetTable(
                "SELECT m.SenderUserID, m.MessageText, m.SentDate FROM Messages m " +
                "WHERE (m.SenderUserID = @me AND m.ReceiverUserID IN " +
                "       (SELECT UserID FROM Users WHERE Role = 'Admin')) " +
                "   OR (m.ReceiverUserID = @me AND m.SenderUserID IN " +
                "       (SELECT UserID FROM Users WHERE Role = 'Admin')) " +
                "ORDER BY m.SentDate, m.MessageID",
                ("@me", Session.UserId));

            var lines = new System.Collections.Generic.List<string>();
            foreach (DataRow row in table.Rows)
            {
                string who = Convert.ToInt32(row["SenderUserID"]) == Session.UserId
                    ? "You" : "Admin";
                string time = Convert.ToDateTime(row["SentDate"]).ToString("dd MMM, hh:mm tt");
                lines.Add("[" + time + "] " + who + ": " + row["MessageText"]);
                lines.Add("");
            }
            txtChatHistory.Text = lines.Count == 0
                ? "No messages yet. Write your first message below."
                : string.Join(Environment.NewLine, lines);
            txtChatHistory.SelectionStart = txtChatHistory.Text.Length;
            txtChatHistory.ScrollToCaret();

            Db.RunQuery("UPDATE Messages SET IsRead = 1 " +
                       "WHERE ReceiverUserID = @me AND IsRead = 0",
                       ("@me", Session.UserId));
        }

        private void SendMessage()
        {
            string text = txtMessage.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Please write a message first.");
                return;
            }
            int adminUserId = Db.GetInt(
                "SELECT TOP 1 UserID FROM Users " +
                "WHERE Role = 'Admin' AND IsActive = 1 ORDER BY UserID");
            if (adminUserId == 0)
            {
                MessageBox.Show("No Admin is available right now. Please try again later.");
                return;
            }
            Db.RunQuery(
                "INSERT INTO Messages (SenderUserID, ReceiverUserID, MessageText) " +
                "VALUES (@sender, @receiver, @text)",
                ("@sender", Session.UserId), ("@receiver", adminUserId),
                ("@text", text));
            txtMessage.Clear();
            LoadMessages();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerMainForm());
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

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                SendMessage();
                e.SuppressKeyPress = true;
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMessages();
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Support Chat";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblChatTitle_Click(object sender, EventArgs e)
        {
            lblChatTitle.Text = "Support Chat";
        }

        private void txtChatHistory_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {
        }


        private void SupportChatForm_Load(object sender, EventArgs e)
        {
        }
    }
}
