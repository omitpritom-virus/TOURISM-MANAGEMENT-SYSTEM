using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class CustomerMainForm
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
            this.lblHeaderTitle.Text = "Customer Home";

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
            this.btnHome.BackColor = Color.FromArgb(10, 35, 75);
            this.btnHome.FlatStyle = FlatStyle.Flat;
            this.btnHome.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnHome.FlatAppearance.BorderSize = 2;
            this.btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnHome.ForeColor = Color.White;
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
            this.btnSupportChat.BackColor = Color.White;
            this.btnSupportChat.FlatStyle = FlatStyle.Flat;
            this.btnSupportChat.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnSupportChat.FlatAppearance.BorderSize = 2;
            this.btnSupportChat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSupportChat.ForeColor = Color.FromArgb(10, 35, 75);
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
            this.lblWelcome = new Label();
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(0, 105, 120);
            this.lblWelcome.Location = new Point(180, 255);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Welcome";
            this.Controls.Add(this.lblWelcome);
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            this.lblDestination = new Label();
            this.lblDestination.AutoSize = true;
            this.lblDestination.Font = new Font("Segoe UI", 13F);
            this.lblDestination.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblDestination.Location = new Point(180, 340);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Text = "Select Destination";
            this.Controls.Add(this.lblDestination);
            this.lblDestination.Click += new System.EventHandler(this.lblDestination_Click);
            this.cmbDestination = new ComboBox();
            this.cmbDestination.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDestination.FlatStyle = FlatStyle.Flat;
            this.cmbDestination.Font = new Font("Segoe UI", 12F);
            this.cmbDestination.Location = new Point(180, 382);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.Size = new Size(760, 46);
            this.Controls.Add(this.cmbDestination);
            this.cmbDestination.SelectedIndexChanged += new System.EventHandler(this.cmbDestination_SelectedIndexChanged);
            this.btnSearch = new Button();
            this.btnSearch.BackColor = Color.FromArgb(0, 150, 110);
            this.btnSearch.Cursor = Cursors.Hand;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 90);
            this.btnSearch.FlatAppearance.BorderSize = 1;
            this.btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(180, 465);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(760, 56);
            this.btnSearch.Text = "Search Destination";
            this.Controls.Add(this.btnSearch);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerMainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Customer Home";
            this.Load += new System.EventHandler(this.CustomerMainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ComboBox cmbDestination;
        private Button btnSearch;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Button btnProfile;
        private Button btnHome;
        private Button btnBooking;
        private Button btnSupportChat;
        private Button btnLogout;
        private Label lblWelcome;
        private Label lblDestination;
    }
}
