using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class AdminDashboardForm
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
            this.lblHeaderTitle.Text = "Admin Dashboard";

            this.lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(220, 245, 245);
            this.lblSubtitle.Location = new Point(0, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(1120, 22);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Tourism Management System";
            this.btnDashboard = new Button();
            this.btnDashboard.Cursor = Cursors.Hand;
            this.btnDashboard.BackColor = Color.FromArgb(94, 64, 160);
            this.btnDashboard.FlatStyle = FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnDashboard.FlatAppearance.BorderSize = 2;
            this.btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDashboard.ForeColor = Color.White;
            this.btnDashboard.Location = new Point(61, 84);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new Size(158, 46);
            this.btnDashboard.Text = "Dashboard";
            this.Controls.Add(this.btnDashboard);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnManage = new Button();
            this.btnManage.Cursor = Cursors.Hand;
            this.btnManage.BackColor = Color.White;
            this.btnManage.FlatStyle = FlatStyle.Flat;
            this.btnManage.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnManage.FlatAppearance.BorderSize = 2;
            this.btnManage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnManage.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnManage.Location = new Point(229, 84);
            this.btnManage.Name = "btnManage";
            this.btnManage.Size = new Size(158, 46);
            this.btnManage.Text = "Manage";
            this.Controls.Add(this.btnManage);
            this.btnManage.Click += new System.EventHandler(this.btnManage_Click);
            this.btnDestinations = new Button();
            this.btnDestinations.Cursor = Cursors.Hand;
            this.btnDestinations.BackColor = Color.White;
            this.btnDestinations.FlatStyle = FlatStyle.Flat;
            this.btnDestinations.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnDestinations.FlatAppearance.BorderSize = 2;
            this.btnDestinations.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDestinations.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnDestinations.Location = new Point(397, 84);
            this.btnDestinations.Name = "btnDestinations";
            this.btnDestinations.Size = new Size(158, 46);
            this.btnDestinations.Text = "Destinations";
            this.Controls.Add(this.btnDestinations);
            this.btnDestinations.Click += new System.EventHandler(this.btnDestinations_Click);
            this.btnReviews = new Button();
            this.btnReviews.Cursor = Cursors.Hand;
            this.btnReviews.BackColor = Color.White;
            this.btnReviews.FlatStyle = FlatStyle.Flat;
            this.btnReviews.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnReviews.FlatAppearance.BorderSize = 2;
            this.btnReviews.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnReviews.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnReviews.Location = new Point(565, 84);
            this.btnReviews.Name = "btnReviews";
            this.btnReviews.Size = new Size(158, 46);
            this.btnReviews.Text = "Reviews";
            this.Controls.Add(this.btnReviews);
            this.btnReviews.Click += new System.EventHandler(this.btnReviews_Click);
            this.btnCustomerChat = new Button();
            this.btnCustomerChat.Cursor = Cursors.Hand;
            this.btnCustomerChat.BackColor = Color.White;
            this.btnCustomerChat.FlatStyle = FlatStyle.Flat;
            this.btnCustomerChat.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnCustomerChat.FlatAppearance.BorderSize = 2;
            this.btnCustomerChat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnCustomerChat.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnCustomerChat.Location = new Point(733, 84);
            this.btnCustomerChat.Name = "btnCustomerChat";
            this.btnCustomerChat.Size = new Size(158, 46);
            this.btnCustomerChat.Text = "Customer Chat";
            this.Controls.Add(this.btnCustomerChat);
            this.btnCustomerChat.Click += new System.EventHandler(this.btnCustomerChat_Click);
            this.btnLogout = new Button();
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.BackColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnLogout.Location = new Point(901, 84);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(158, 46);
            this.btnLogout.Text = "Logout";
            this.Controls.Add(this.btnLogout);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.lblWelcome = new Label();
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(94, 64, 160);
            this.lblWelcome.Location = new Point(60, 152);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Welcome";
            this.Controls.Add(this.lblWelcome);
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            this.lblCustomerCount = new Label();
            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblCustomerCount.ForeColor = Color.FromArgb(94, 64, 160);
            this.lblCustomerCount.Location = new Point(60, 198);
            this.lblCustomerCount.Name = "lblCustomerCount";
            this.lblCustomerCount.Text = "Total Customers";
            this.Controls.Add(this.lblCustomerCount);
            this.lblCustomerCount.Click += new System.EventHandler(this.lblCustomerCount_Click);
            this.lblListTitle = new Label();
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblListTitle.ForeColor = Color.FromArgb(94, 64, 160);
            this.lblListTitle.Location = new Point(60, 250);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Text = "Customer List";
            this.Controls.Add(this.lblListTitle);
            this.lblListTitle.Click += new System.EventHandler(this.lblListTitle_Click);
            this.dgvCustomers = new DataGridView();
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.Font = new Font("Segoe UI", 11.5F);
            this.dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvCustomers.BackgroundColor = Color.White;
            this.dgvCustomers.BorderStyle = BorderStyle.FixedSingle;
            this.dgvCustomers.ColumnHeadersHeight = 56;
            this.dgvCustomers.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCustomers.EnableHeadersVisualStyles = false;
            this.dgvCustomers.GridColor = Color.FromArgb(197, 213, 224);
            this.dgvCustomers.Location = new Point(60, 288);
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new Size(1000, 400);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.Controls.Add(this.dgvCustomers);
            this.dgvCustomers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellContentClick);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Button btnDashboard;
        private Button btnManage;
        private Button btnDestinations;
        private Button btnReviews;
        private Button btnCustomerChat;
        private Button btnLogout;
        private Label lblWelcome;
        private Label lblCustomerCount;
        private Label lblListTitle;
    }
}
