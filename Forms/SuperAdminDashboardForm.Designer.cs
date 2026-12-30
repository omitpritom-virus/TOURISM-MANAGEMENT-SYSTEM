using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class SuperAdminDashboardForm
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
            this.lblHeaderTitle.Text = "Super Admin Dashboard";

            this.lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(220, 245, 245);
            this.lblSubtitle.Location = new Point(0, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(1120, 22);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Tourism Management System";
            this.btnLogout = new Button();
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.BackColor = Color.White;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderColor = Color.FromArgb(10, 35, 75);
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.FromArgb(156, 52, 64);
            this.btnLogout.Location = new Point(866, 84);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(188, 46);
            this.btnLogout.Text = "Logout";
            this.Controls.Add(this.btnLogout);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.lblWelcome = new Label();
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(156, 52, 64);
            this.lblWelcome.Location = new Point(60, 158);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Welcome, Super Admin";
            this.Controls.Add(this.lblWelcome);
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            this.lblAdminCount = new Label();
            this.lblAdminCount.AutoSize = true;
            this.lblAdminCount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAdminCount.ForeColor = Color.FromArgb(156, 52, 64);
            this.lblAdminCount.Location = new Point(60, 205);
            this.lblAdminCount.Name = "lblAdminCount";
            this.lblAdminCount.Text = "Total Admins";
            this.Controls.Add(this.lblAdminCount);
            this.lblAdminCount.Click += new System.EventHandler(this.lblAdminCount_Click);
            this.btnDashboard = new Button();
            this.btnDashboard.BackColor = Color.FromArgb(156, 52, 64);
            this.btnDashboard.Cursor = Cursors.Hand;
            this.btnDashboard.FlatStyle = FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(156, 52, 64);
            this.btnDashboard.FlatAppearance.BorderSize = 2;
            this.btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnDashboard.ForeColor = Color.White;
            this.btnDashboard.Location = new Point(66, 84);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new Size(188, 46);
            this.btnDashboard.Text = "Dashboard";
            this.Controls.Add(this.btnDashboard);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnManageAdmins = new Button();
            this.btnManageAdmins.BackColor = Color.White;
            this.btnManageAdmins.Cursor = Cursors.Hand;
            this.btnManageAdmins.FlatStyle = FlatStyle.Flat;
            this.btnManageAdmins.FlatAppearance.BorderColor = Color.FromArgb(156, 52, 64);
            this.btnManageAdmins.FlatAppearance.BorderSize = 2;
            this.btnManageAdmins.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnManageAdmins.ForeColor = Color.FromArgb(156, 52, 64);
            this.btnManageAdmins.Location = new Point(266, 84);
            this.btnManageAdmins.Name = "btnManageAdmins";
            this.btnManageAdmins.Size = new Size(188, 46);
            this.btnManageAdmins.Text = "Manage Admins";
            this.Controls.Add(this.btnManageAdmins);
            this.btnManageAdmins.Click += new System.EventHandler(this.btnManageAdmins_Click);
            this.btnTourDetails = new Button();
            this.btnTourDetails.BackColor = Color.White;
            this.btnTourDetails.Cursor = Cursors.Hand;
            this.btnTourDetails.FlatStyle = FlatStyle.Flat;
            this.btnTourDetails.FlatAppearance.BorderColor = Color.FromArgb(156, 52, 64);
            this.btnTourDetails.FlatAppearance.BorderSize = 2;
            this.btnTourDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnTourDetails.ForeColor = Color.FromArgb(156, 52, 64);
            this.btnTourDetails.Location = new Point(466, 84);
            this.btnTourDetails.Name = "btnTourDetails";
            this.btnTourDetails.Size = new Size(188, 46);
            this.btnTourDetails.Text = "Tour Details";
            this.Controls.Add(this.btnTourDetails);
            this.btnTourDetails.Click += new System.EventHandler(this.btnTourDetails_Click);
            this.btnProfitLoss = new Button();
            this.btnProfitLoss.BackColor = Color.White;
            this.btnProfitLoss.Cursor = Cursors.Hand;
            this.btnProfitLoss.FlatStyle = FlatStyle.Flat;
            this.btnProfitLoss.FlatAppearance.BorderColor = Color.FromArgb(156, 52, 64);
            this.btnProfitLoss.FlatAppearance.BorderSize = 2;
            this.btnProfitLoss.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnProfitLoss.ForeColor = Color.FromArgb(156, 52, 64);
            this.btnProfitLoss.Location = new Point(666, 84);
            this.btnProfitLoss.Name = "btnProfitLoss";
            this.btnProfitLoss.Size = new Size(188, 46);
            this.btnProfitLoss.Text = "Profit Loss";
            this.Controls.Add(this.btnProfitLoss);
            this.btnProfitLoss.Click += new System.EventHandler(this.btnProfitLoss_Click);
            this.lblAdminList = new Label();
            this.lblAdminList.AutoSize = true;
            this.lblAdminList.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAdminList.ForeColor = Color.FromArgb(156, 52, 64);
            this.lblAdminList.Location = new Point(60, 262);
            this.lblAdminList.Name = "lblAdminList";
            this.lblAdminList.Text = "All Admins";
            this.Controls.Add(this.lblAdminList);
            this.lblAdminList.Click += new System.EventHandler(this.lblAdminList_Click);
            this.dgvAdmins = new DataGridView();
            this.dgvAdmins.AllowUserToAddRows = false;
            this.dgvAdmins.AllowUserToDeleteRows = false;
            this.dgvAdmins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdmins.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvAdmins.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvAdmins.BackgroundColor = Color.White;
            this.dgvAdmins.BorderStyle = BorderStyle.FixedSingle;
            this.dgvAdmins.ColumnHeadersHeight = 56;
            this.dgvAdmins.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvAdmins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAdmins.EnableHeadersVisualStyles = false;
            this.dgvAdmins.Font = new Font("Segoe UI", 11.5F);
            this.dgvAdmins.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.dgvAdmins.GridColor = Color.FromArgb(197, 213, 224);
            this.dgvAdmins.Location = new Point(60, 296);
            this.dgvAdmins.MultiSelect = false;
            this.dgvAdmins.Name = "dgvAdmins";
            this.dgvAdmins.ReadOnly = true;
            this.dgvAdmins.RowHeadersVisible = false;
            this.dgvAdmins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmins.Size = new Size(1000, 384);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).BeginInit();
            this.Controls.Add(this.dgvAdmins);
            this.dgvAdmins.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdmins_CellContentClick);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminDashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Super Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).EndInit();
            this.Load += new System.EventHandler(this.SuperAdminDashboardForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblAdminList;
        private DataGridView dgvAdmins;
        private Button btnProfitLoss;
        private Button btnTourDetails;
        private Button btnManageAdmins;
        private Button btnDashboard;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Button btnLogout;
        private Label lblWelcome;
        private Label lblAdminCount;
    }
}
