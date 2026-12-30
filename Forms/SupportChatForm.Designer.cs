using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class SupportChatForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblHeaderTitle = new Label();
            this.lblSubtitle = new Label();
            this.SuspendLayout();

            this.pnlHeader.BackColor = Color.FromArgb(10, 35, 75);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.lblSubtitle.Click += new System.EventHandler(this.lblSubtitle_Click);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.lblHeaderTitle.Click += new System.EventHandler(this.lblHeaderTitle_Click);
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1120, 72);

            this.lblHeaderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Location = new Point(0, 5);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new Size(1120, 36);
            this.lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblHeaderTitle.Text = "Support Chat";

            this.lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(220, 245, 245);
            this.lblSubtitle.Location = new Point(0, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(1120, 22);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Tourism Management System";
            this.btnProfile = new Button();
            this.btnProfile.Cursor = Cursors.Hand;
            this.btnProfile.BackColor = Color.White;
            this.btnProfile.FlatStyle = FlatStyle.Flat;
            this.btnProfile.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnProfile.FlatAppearance.BorderSize = 2;
            this.btnProfile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnProfile.ForeColor = Color.FromArgb(10, 35, 75);
            this.btnProfile.Location = new Point(66, 84);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new Size(188, 46);
            this.btnProfile.Text = "Profile";
            this.Controls.Add(this.btnProfile);
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            this.btnHome = new Button();
            this.btnHome.Cursor = Cursors.Hand;
            this.btnHome.BackColor = Color.White;
            this.btnHome.FlatStyle = FlatStyle.Flat;
            this.btnHome.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnHome.FlatAppearance.BorderSize = 2;
            this.btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnHome.ForeColor = Color.FromArgb(10, 35, 75);
            this.btnHome.Location = new Point(266, 84);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new Size(188, 46);
            this.btnHome.Text = "Home";
            this.Controls.Add(this.btnHome);
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            this.btnBooking = new Button();
            this.btnBooking.Cursor = Cursors.Hand;
            this.btnBooking.BackColor = Color.White;
            this.btnBooking.FlatStyle = FlatStyle.Flat;
            this.btnBooking.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnBooking.FlatAppearance.BorderSize = 2;
            this.btnBooking.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnBooking.ForeColor = Color.FromArgb(10, 35, 75);
            this.btnBooking.Location = new Point(466, 84);
            this.btnBooking.Name = "btnBooking";
            this.btnBooking.Size = new Size(188, 46);
            this.btnBooking.Text = "Booking";
            this.Controls.Add(this.btnBooking);
            this.btnBooking.Click += new System.EventHandler(this.btnBooking_Click);
            this.btnSupportChat = new Button();
            this.btnSupportChat.Cursor = Cursors.Hand;
            this.btnSupportChat.BackColor = Color.FromArgb(10, 35, 75);
            this.btnSupportChat.FlatStyle = FlatStyle.Flat;
            this.btnSupportChat.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnSupportChat.FlatAppearance.BorderSize = 2;
            this.btnSupportChat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSupportChat.ForeColor = Color.White;
            this.btnSupportChat.Location = new Point(666, 84);
            this.btnSupportChat.Name = "btnSupportChat";
            this.btnSupportChat.Size = new Size(188, 46);
            this.btnSupportChat.Text = "Support Chat";
            this.Controls.Add(this.btnSupportChat);
            this.btnSupportChat.Click += new System.EventHandler(this.btnSupportChat_Click);
            this.btnLogout = new Button();
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.BackColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(10, 35, 75);
            this.btnLogout.Location = new Point(866, 84);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(188, 46);
            this.btnLogout.Text = "Logout";
            this.Controls.Add(this.btnLogout);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.lblChatTitle = new Label();
            this.lblChatTitle.AutoSize = true;
            this.lblChatTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblChatTitle.ForeColor = Color.FromArgb(0, 105, 120);
            this.lblChatTitle.Location = new Point(60, 152);
            this.lblChatTitle.Name = "lblChatTitle";
            this.lblChatTitle.Text = "Support Chat";
            this.Controls.Add(this.lblChatTitle);
            this.lblChatTitle.Click += new System.EventHandler(this.lblChatTitle_Click);
            this.txtChatHistory = new TextBox();
            this.txtChatHistory.Location = new System.Drawing.Point(60, 192);
            this.txtChatHistory.Size = new System.Drawing.Size(1000, 340);
            this.txtChatHistory.Multiline = true;
            this.txtChatHistory.ReadOnly = true;
            this.txtChatHistory.ScrollBars = ScrollBars.Vertical;
            this.txtChatHistory.BackColor = System.Drawing.Color.White;
            this.txtChatHistory.Name = "txtChatHistory";
            this.Controls.Add(this.txtChatHistory);
            this.txtChatHistory.TextChanged += new System.EventHandler(this.txtChatHistory_TextChanged);
            this.txtMessage = new TextBox();
            this.txtMessage.BorderStyle = BorderStyle.FixedSingle;
            this.txtMessage.Font = new Font("Segoe UI", 12F);
            this.txtMessage.Location = new Point(60, 552);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new Size(820, 92);
            this.txtMessage.Multiline = true;
            this.txtMessage.AcceptsReturn = true;
            this.txtMessage.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(this.txtMessage);
            this.txtMessage.TextChanged += new System.EventHandler(this.txtMessage_TextChanged);
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);
            this.txtMessage.MaxLength = 1000;
            this.btnSend = new Button();
            this.btnSend.BackColor = Color.FromArgb(0, 150, 110);
            this.btnSend.Cursor = Cursors.Hand;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 90);
            this.btnSend.FlatAppearance.BorderSize = 1;
            this.btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.Location = new Point(896, 552);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new Size(164, 92);
            this.btnSend.Text = "Send";
            this.Controls.Add(this.btnSend);
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            this.btnRefresh = new Button();
            this.btnRefresh.BackColor = Color.White;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 105, 120);
            this.btnRefresh.FlatAppearance.BorderSize = 2;
            this.btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.FromArgb(0, 105, 120);
            this.btnRefresh.Location = new Point(60, 664);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(200, 50);
            this.btnRefresh.Text = "Refresh";
            this.Controls.Add(this.btnRefresh);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnBack = new Button();
            this.btnBack.BackColor = Color.White;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.FromArgb(10, 35, 75);
            this.btnBack.Location = new Point(16, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(132, 46);
            this.btnBack.Text = "\u2190 Back";
            this.Controls.Add(this.btnBack);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SupportChatForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Support Chat";
            this.Load += new System.EventHandler(this.SupportChatForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button btnBack;

        private TextBox txtChatHistory;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnRefresh;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Button btnProfile;
        private Button btnHome;
        private Button btnBooking;
        private Button btnSupportChat;
        private Button btnLogout;
        private Label lblChatTitle;
    }
}
