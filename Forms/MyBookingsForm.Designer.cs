using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class MyBookingsForm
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
            this.lblHeaderTitle.Text = "My Bookings";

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
            this.btnBooking.BackColor = Color.FromArgb(10, 35, 75);
            this.btnBooking.FlatStyle = FlatStyle.Flat;
            this.btnBooking.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnBooking.FlatAppearance.BorderSize = 2;
            this.btnBooking.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnBooking.ForeColor = Color.White;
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
            this.lblBookingsTitle = new Label();
            this.lblBookingsTitle.AutoSize = true;
            this.lblBookingsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblBookingsTitle.ForeColor = Color.FromArgb(0, 105, 120);
            this.lblBookingsTitle.Location = new Point(60, 152);
            this.lblBookingsTitle.Name = "lblBookingsTitle";
            this.lblBookingsTitle.Text = "My Bookings";
            this.Controls.Add(this.lblBookingsTitle);
            this.lblBookingsTitle.Click += new System.EventHandler(this.lblBookingsTitle_Click);
            this.dgvMyBookings = new DataGridView();
            this.dgvMyBookings.AllowUserToAddRows = false;
            this.dgvMyBookings.Font = new Font("Segoe UI", 11.5F);
            this.dgvMyBookings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.dgvMyBookings.AllowUserToDeleteRows = false;
            this.dgvMyBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyBookings.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvMyBookings.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvMyBookings.BackgroundColor = Color.White;
            this.dgvMyBookings.BorderStyle = BorderStyle.FixedSingle;
            this.dgvMyBookings.ColumnHeadersHeight = 56;
            this.dgvMyBookings.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvMyBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMyBookings.EnableHeadersVisualStyles = false;
            this.dgvMyBookings.GridColor = Color.FromArgb(197, 213, 224);
            this.dgvMyBookings.Location = new Point(60, 192);
            this.dgvMyBookings.MultiSelect = false;
            this.dgvMyBookings.Name = "dgvMyBookings";
            this.dgvMyBookings.ReadOnly = true;
            this.dgvMyBookings.RowHeadersVisible = false;
            this.dgvMyBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyBookings.Size = new Size(1000, 480);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBookings)).BeginInit();
            this.Controls.Add(this.dgvMyBookings);
            this.dgvMyBookings.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyBookings_CellContentClick);
            this.btnDetails = new Button();
            this.btnDetails.BackColor = Color.White;
            this.btnDetails.Cursor = Cursors.Hand;
            this.btnDetails.FlatStyle = FlatStyle.Flat;
            this.btnDetails.FlatAppearance.BorderColor = Color.FromArgb(0, 105, 120);
            this.btnDetails.FlatAppearance.BorderSize = 2;
            this.btnDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDetails.ForeColor = Color.FromArgb(0, 105, 120);
            this.btnDetails.Location = new Point(60, 700);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new Size(260, 52);
            this.btnDetails.Text = "View Details";
            this.Controls.Add(this.btnDetails);
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            this.btnCancel = new Button();
            this.btnCancel.BackColor = Color.White;
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderColor = Color.FromArgb(0, 105, 120);
            this.btnCancel.FlatAppearance.BorderSize = 2;
            this.btnCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.FromArgb(0, 105, 120);
            this.btnCancel.Location = new Point(340, 700);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(260, 52);
            this.btnCancel.Text = "Cancel Booking";
            this.Controls.Add(this.btnCancel);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            this.Name = "MyBookingsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "My Bookings";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBookings)).EndInit();
            this.Load += new System.EventHandler(this.MyBookingsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DataGridView dgvMyBookings;
        private Button btnDetails;
        private Button btnCancel;
        private Button btnBack;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Button btnProfile;
        private Button btnHome;
        private Button btnBooking;
        private Button btnSupportChat;
        private Button btnLogout;
        private Label lblBookingsTitle;
    }
}
