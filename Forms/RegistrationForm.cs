using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string password = txtPassword.Text;

            if (name == "" || phone == "" || email == "" || password == "")
            {
                MessageBox.Show("Please fill in Full Name, Phone Number, Email and Password.");
                return;
            }
            if (!IsValidPhone(phone))
            {
                MessageBox.Show(PhoneMessage);
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show(EmailMessage);
                return;
            }
            if (!IsValidPassword(password))
            {
                MessageBox.Show(PasswordMessage);
                return;
            }

            try
            {
                if (Db.GetInt("SELECT COUNT(*) FROM Users WHERE Email = @email", ("@email", email)) > 0)
                {
                    MessageBox.Show("This email is already registered. Please log in.");
                    return;
                }

                if (Db.GetInt("SELECT COUNT(*) FROM Users WHERE SystemID = @phone OR PhoneNumber = @phone",
                        ("@phone", phone)) > 0 ||
                    Db.GetInt("SELECT COUNT(*) FROM Customers WHERE PhoneNumber = @phone",
                        ("@phone", phone)) > 0)
                {
                    MessageBox.Show("This phone number is already registered. " +
                                    "Please log in with your phone number.");
                    return;
                }

                string systemId = phone;

                using (var con = Db.OpenConnection())
                using (var tx = con.BeginTransaction())
                {
                    int userId;
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "INSERT INTO Users (SystemID, Password, Role, Email, PhoneNumber) " +
                        "OUTPUT INSERTED.UserID VALUES (@id, @password, 'Customer', @email, @phone)", con, tx))
                    {
                        Db.AddValues(cmd, new (string, object)[]
                        {
                            ("@id", systemId), ("@password", Db.HashPassword(password)),
                            ("@email", email), ("@phone", phone)
                        });
                        userId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "INSERT INTO Customers (UserID, FullName, PhoneNumber, Email, Address) " +
                        "VALUES (@userId, @name, @phone, @email, @address)", con, tx))
                    {
                        Db.AddValues(cmd, new (string, object)[]
                        {
                            ("@userId", userId), ("@name", name), ("@phone", phone),
                            ("@email", email), ("@address", address)
                        });
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }

                MessageBox.Show("Registration successful!\n" +
                                "Your phone number (" + phone + ") is your Login ID.\n" +
                                "Log in with your phone number and password.");
                Nav.Open(this, new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed.\n" + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new LoginForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Registration";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "REGISTRATION";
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

        private void lblPassword_Click(object sender, EventArgs e)
        {
            lblPassword.Text = "Password";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }


        private void RegistrationForm_Load(object sender, EventArgs e)
        {
        }
    }
}
