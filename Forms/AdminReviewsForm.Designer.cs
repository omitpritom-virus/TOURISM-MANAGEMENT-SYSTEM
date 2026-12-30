using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class AdminReviewsForm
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
            this.lblHeaderTitle.Text = "Manage Reviews";

            this.lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(220, 245, 245);
            this.lblSubtitle.Location = new Point(0, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(1120, 22);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Tourism Management System";
            this.lblReviews = new Label();
            this.lblReviews.AutoSize = true;
            this.lblReviews.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblReviews.ForeColor = Color.FromArgb(94, 64, 160);
            this.lblReviews.Location = new Point(60, 152);
            this.lblReviews.Name = "lblReviews";
            this.lblReviews.Text = "Customer Reviews";
            this.Controls.Add(this.lblReviews);
            this.lblReviews.Click += new System.EventHandler(this.lblReviews_Click);
            this.dgvReviews = new DataGridView();
            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.Font = new Font("Segoe UI", 11.5F);
            this.dgvReviews.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvReviews.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvReviews.BackgroundColor = Color.White;
            this.dgvReviews.BorderStyle = BorderStyle.FixedSingle;
            this.dgvReviews.ColumnHeadersHeight = 56;
            this.dgvReviews.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReviews.EnableHeadersVisualStyles = false;
            this.dgvReviews.GridColor = Color.FromArgb(197, 213, 224);
            this.dgvReviews.Location = new Point(60, 192);
            this.dgvReviews.MultiSelect = false;
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new Size(1000, 480);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.Controls.Add(this.dgvReviews);
            this.dgvReviews.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReviews_CellContentClick);
            this.btnDelete = new Button();
            this.btnDelete.BackColor = Color.White;
            this.btnDelete.Cursor = Cursors.Hand;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
            this.btnDelete.FlatAppearance.BorderSize = 2;
            this.btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnDelete.Location = new Point(60, 700);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(300, 52);
            this.btnDelete.Text = "Delete Review";
            this.Controls.Add(this.btnDelete);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.btnDashboard = new Button();
            this.btnDashboard.BackColor = Color.White;
            this.btnDashboard.Cursor = Cursors.Hand;
            this.btnDashboard.FlatStyle = FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
            this.btnDashboard.FlatAppearance.BorderSize = 2;
            this.btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDashboard.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnDashboard.Location = new Point(61, 84);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new Size(158, 46);
            this.btnDashboard.Text = "Dashboard";
            this.Controls.Add(this.btnDashboard);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnManage = new Button();
            this.btnManage.BackColor = Color.White;
            this.btnManage.Cursor = Cursors.Hand;
            this.btnManage.FlatStyle = FlatStyle.Flat;
            this.btnManage.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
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
            this.btnDestinations.BackColor = Color.White;
            this.btnDestinations.Cursor = Cursors.Hand;
            this.btnDestinations.FlatStyle = FlatStyle.Flat;
            this.btnDestinations.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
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
            this.btnReviews.BackColor = Color.FromArgb(94, 64, 160);
            this.btnReviews.Cursor = Cursors.Hand;
            this.btnReviews.FlatStyle = FlatStyle.Flat;
            this.btnReviews.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
            this.btnReviews.FlatAppearance.BorderSize = 2;
            this.btnReviews.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnReviews.ForeColor = Color.White;
            this.btnReviews.Location = new Point(565, 84);
            this.btnReviews.Name = "btnReviews";
            this.btnReviews.Size = new Size(158, 46);
            this.btnReviews.Text = "Reviews";
            this.Controls.Add(this.btnReviews);
            this.btnReviews.Click += new System.EventHandler(this.btnReviews_Click);
            this.btnCustomerChat = new Button();
            this.btnCustomerChat.BackColor = Color.White;
            this.btnCustomerChat.Cursor = Cursors.Hand;
            this.btnCustomerChat.FlatStyle = FlatStyle.Flat;
            this.btnCustomerChat.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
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
            this.btnLogout.BackColor = Color.White;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = Color.FromArgb(94, 64, 160);
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(94, 64, 160);
            this.btnLogout.Location = new Point(901, 84);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(158, 46);
            this.btnLogout.Text = "Logout";
            this.Controls.Add(this.btnLogout);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminReviewsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Manage Reviews";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.Load += new System.EventHandler(this.AdminReviewsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button btnLogout;
        private Button btnCustomerChat;
        private Button btnReviews;
        private Button btnDestinations;
        private Button btnManage;
        private Button btnDashboard;
        private DataGridView dgvReviews;
        private Button btnDelete;
        private Button btnBack;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Label lblReviews;
    }
}
