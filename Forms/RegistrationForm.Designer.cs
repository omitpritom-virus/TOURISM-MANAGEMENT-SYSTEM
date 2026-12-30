using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class RegistrationForm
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
            this.lblHeaderTitle.Text = "Registration";

            this.lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(220, 245, 245);
            this.lblSubtitle.Location = new Point(0, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(1120, 22);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Text = "Tourism Management System";
            this.lblTitle = new Label();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(0, 105, 120);
            this.lblTitle.Location = new Point(180, 155);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "REGISTRATION";
            this.Controls.Add(this.lblTitle);
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            this.lblFullName = new Label();
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new Font("Segoe UI", 12F);
            this.lblFullName.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblFullName.Location = new Point(180, 215);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "Full Name";
            this.Controls.Add(this.lblFullName);
            this.lblFullName.Click += new System.EventHandler(this.lblFullName_Click);
            this.txtFullName = new TextBox();
            this.txtFullName.BorderStyle = BorderStyle.FixedSingle;
            this.txtFullName.Font = new Font("Segoe UI", 12F);
            this.txtFullName.Location = new Point(180, 250);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new Size(365, 44);
            this.Controls.Add(this.txtFullName);
            this.txtFullName.TextChanged += new System.EventHandler(this.txtFullName_TextChanged);
            this.lblPhone = new Label();
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new Font("Segoe UI", 12F);
            this.lblPhone.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblPhone.Location = new Point(575, 215);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone Number";
            this.Controls.Add(this.lblPhone);
            this.lblPhone.Click += new System.EventHandler(this.lblPhone_Click);
            this.txtPhone = new TextBox();
            this.txtPhone.BorderStyle = BorderStyle.FixedSingle;
            this.txtPhone.Font = new Font("Segoe UI", 12F);
            this.txtPhone.Location = new Point(575, 250);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new Size(365, 44);
            this.Controls.Add(this.txtPhone);
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            this.lblEmail = new Label();
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new Font("Segoe UI", 12F);
            this.lblEmail.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblEmail.Location = new Point(180, 325);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            this.Controls.Add(this.lblEmail);
            this.lblEmail.Click += new System.EventHandler(this.lblEmail_Click);
            this.txtEmail = new TextBox();
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.Font = new Font("Segoe UI", 12F);
            this.txtEmail.Location = new Point(180, 360);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(365, 44);
            this.Controls.Add(this.txtEmail);
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.lblAddress = new Label();
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new Font("Segoe UI", 12F);
            this.lblAddress.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblAddress.Location = new Point(575, 325);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address";
            this.Controls.Add(this.lblAddress);
            this.lblAddress.Click += new System.EventHandler(this.lblAddress_Click);
            this.txtAddress = new TextBox();
            this.txtAddress.BorderStyle = BorderStyle.FixedSingle;
            this.txtAddress.Font = new Font("Segoe UI", 12F);
            this.txtAddress.Location = new Point(575, 360);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new Size(365, 44);
            this.Controls.Add(this.txtAddress);
            this.txtAddress.TextChanged += new System.EventHandler(this.txtAddress_TextChanged);
            this.lblPassword = new Label();
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 12F);
            this.lblPassword.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblPassword.Location = new Point(180, 435);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";
            this.Controls.Add(this.lblPassword);
            this.lblPassword.Click += new System.EventHandler(this.lblPassword_Click);
            this.txtPassword = new TextBox();
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.Font = new Font("Segoe UI", 12F);
            this.txtPassword.Location = new Point(180, 470);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(365, 44);
            this.Controls.Add(this.txtPassword);
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.PasswordChar = '*';
            this.btnRegister = new Button();
            this.btnRegister.BackColor = Color.FromArgb(0, 150, 110);
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 90);
            this.btnRegister.FlatAppearance.BorderSize = 1;
            this.btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.Location = new Point(180, 545);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(365, 52);
            this.btnRegister.Text = "Register";
            this.Controls.Add(this.btnRegister);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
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
            this.Name = "RegistrationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtPassword;
        private Button btnRegister;
        private Button btnBack;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblFullName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblAddress;
        private Label lblPassword;
    }
}
