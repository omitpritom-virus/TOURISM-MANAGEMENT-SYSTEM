using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class ProfileForm : Form
    {
        private DataRow row;

        public ProfileForm()
        {
            InitializeComponent();
            ShowLoginId();

            DataTable table = Db.GetTable(
                "SELECT FullName, PhoneNumber, Email, Address FROM Customers WHERE CustomerID = @id",
                ("@id", Session.CustomerId));
            row = table.Rows[0];
            txtFullName.Text = row["FullName"].ToString();
            txtPhone.Text = row["PhoneNumber"].ToString();
            txtEmail.Text = row["Email"].ToString();
            txtAddress.Text = row["Address"].ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            bool changingPassword = txtNewPass.Text != "";
            if (txtFullName.Text.Trim() == "" || phone == "" || txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Full Name, Phone Number and Email cannot be empty.");
                return;
            }
            if (!IsValidPhone(phone))
            {
                MessageBox.Show(PhoneMessage);
                return;
            }
            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show(EmailMessage);
                return;
            }
            try
            {
                if (Db.GetInt("SELECT COUNT(*) FROM Users WHERE UserID <> @userId " +
                        "AND (SystemID = @phone OR PhoneNumber = @phone)",
                        ("@userId", Session.UserId), ("@phone", phone)) > 0)
                {
                    MessageBox.Show("This phone number is already used by another account.");
                    return;
                }
                if (changingPassword)
                {
                    if (txtOldPassword.Text == "")
                    {
                        MessageBox.Show("Please enter your current password to change your password.");
                        return;
                    }
                    int ok = Db.GetInt(
                        "SELECT COUNT(*) FROM Users WHERE UserID = @userId AND Password = @password",
                        ("@userId", Session.UserId), ("@password", Db.HashPassword(txtOldPassword.Text)));
                    if (ok == 0)
                    {
                        MessageBox.Show("Current password is wrong. Password was not changed.");
                        return;
                    }
                    if (!IsValidPassword(txtNewPass.Text))
                    {
                        MessageBox.Show(PasswordMessage);
                        return;
                    }
                }

                Db.RunQuery(
                    "UPDATE Customers SET FullName = @name, PhoneNumber = @phone, " +
                    "Email = @email, Address = @address WHERE CustomerID = @id",
                    ("@name", txtFullName.Text.Trim()), ("@phone", phone),
                    ("@email", txtEmail.Text.Trim()), ("@address", txtAddress.Text.Trim()),
                    ("@id", Session.CustomerId));

                Db.RunQuery(
                    "UPDATE Users SET SystemID = @phone, Email = @email, PhoneNumber = @phone " +
                    "WHERE UserID = @userId",
                    ("@phone", phone), ("@email", txtEmail.Text.Trim()),
                    ("@userId", Session.UserId));
                Session.SystemId = phone;
                Session.FullName = txtFullName.Text.Trim();

                if (changingPassword)
                {
                    Db.RunQuery("UPDATE Users SET Password = @password WHERE UserID = @userId",
                        ("@password", Db.HashPassword(txtNewPass.Text)), ("@userId", Session.UserId));
                    MessageBox.Show("Password changed successfully.\n" +
                                    "You have been logged out. Please log in again with your " +
                                    "phone number and new password.");
                    Session.Logout();
                    Nav.Open(this, new LoginForm());
                    return;
                }
                MessageBox.Show("Profile updated successfully.\n" +
                                "Your Login ID is your phone number: " + phone);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed. The email may already be used by another account.\n" + ex.Message);
            }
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerMainForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "My Profile";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "My Profile";
        }

        private void ShowLoginId()
        {
            lblLoginValue.Text = "Login ID: " + Session.SystemId;
        }

        private void lblLoginValue_Click(object sender, EventArgs e)
        {
            ShowLoginId();
        }

        private void lblFullName_Click(object sender, EventArgs e)
        {
            lblFullName.Text = "Full Name";
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPhone_Click(object sender, EventArgs e)
        {
            lblPhone.Text = "Phone Number";
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblEmail_Click(object sender, EventArgs e)
        {
            lblEmail.Text = "Email";
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {
            lblAddress.Text = "Address";
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblNewPass_Click(object sender, EventArgs e)
        {
            lblNewPass.Text = "New Password";
        }

        private void txtNewPass_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblOldPassword_Click(object sender, EventArgs e)
        {
            lblOldPassword.Text = "Current Password";
        }

        private void txtOldPassword_TextChanged(object sender, EventArgs e)
        {
        }


        private void ProfileForm_Load(object sender, EventArgs e)
        {
        }
    }
}
