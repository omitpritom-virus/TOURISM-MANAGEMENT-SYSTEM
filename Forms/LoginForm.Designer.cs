using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TourismManagementSystem.UI;

namespace TourismManagementSystem.Forms
{
    partial class LoginForm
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
            this.lblHeaderTitle.Text = "Login";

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
            this.lblTitle.Location = new Point(320, 175);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "LOGIN";
            this.Controls.Add(this.lblTitle);
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            this.lblLoginId = new Label();
            this.lblLoginId.AutoSize = true;
            this.lblLoginId.Font = new Font("Segoe UI", 12F);
            this.lblLoginId.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblLoginId.Location = new Point(320, 230);
            this.lblLoginId.Name = "lblLoginId";
            this.lblLoginId.Text = "Login ID";
            this.Controls.Add(this.lblLoginId);
            this.lblLoginId.Click += new System.EventHandler(this.lblLoginId_Click);
            this.txtLoginId = new TextBox();
            this.txtLoginId.BorderStyle = BorderStyle.FixedSingle;
            this.txtLoginId.Font = new Font("Segoe UI", 12F);
            this.txtLoginId.Location = new Point(320, 262);
            this.txtLoginId.Name = "txtLoginId";
            this.txtLoginId.Size = new Size(480, 44);
            this.Controls.Add(this.txtLoginId);
            this.txtLoginId.TextChanged += new System.EventHandler(this.txtLoginId_TextChanged);
            this.lblPassword = new Label();
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 12F);
            this.lblPassword.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblPassword.Location = new Point(320, 332);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";
            this.Controls.Add(this.lblPassword);
            this.lblPassword.Click += new System.EventHandler(this.lblPassword_Click);
            this.txtPassword = new TextBox();
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.Font = new Font("Segoe UI", 12F);
            this.txtPassword.Location = new Point(320, 364);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(480, 44);
            this.Controls.Add(this.txtPassword);
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            this.txtPassword.PasswordChar = '*';
            this.btnLogin = new Button();
            this.btnLogin.BackColor = Color.FromArgb(0, 150, 110);
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 90);
            this.btnLogin.FlatAppearance.BorderSize = 1;
            this.btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(320, 438);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(480, 52);
            this.btnLogin.Text = "Login";
            this.Controls.Add(this.btnLogin);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.lblNotRegistered = new Label();
            this.lblNotRegistered.AutoSize = true;
            this.lblNotRegistered.Font = new Font("Segoe UI", 12F);
            this.lblNotRegistered.ForeColor = Color.FromArgb(33, 47, 61);
            this.lblNotRegistered.Location = new Point(320, 622);
            this.lblNotRegistered.Name = "lblNotRegistered";
            this.lblNotRegistered.Text = "Not registered yet?";
            this.Controls.Add(this.lblNotRegistered);
            this.lblNotRegistered.Click += new System.EventHandler(this.lblNotRegistered_Click);
            this.btnRegister = new Button();
            this.btnRegister.BackColor = Color.White;
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderColor = Color.FromArgb(0, 105, 120);
            this.btnRegister.FlatAppearance.BorderSize = 2;
            this.btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnRegister.ForeColor = Color.FromArgb(0, 105, 120);
            this.btnRegister.Location = new Point(320, 654);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(480, 52);
            this.btnRegister.Text = "Register";
            this.Controls.Add(this.btnRegister);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(243, 247, 250);
            this.ClientSize = new Size(1120, 860);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Click += new System.EventHandler(this.pnlHeader_Click);
            this.Font = new Font("Segoe UI", 12F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TextBox txtLoginId;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblLoginId;
        private Label lblPassword;
        private Label lblNotRegistered;
    }
}
