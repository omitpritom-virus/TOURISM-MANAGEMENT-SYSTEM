using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string systemId = txtLoginId.Text.Trim();
            string password = txtPassword.Text;
            if (systemId == "" || password == "")
            {
                MessageBox.Show("Please enter your Login ID (phone number for customers) and password.");
                return;
            }

            try
            {
                DataTable table = Db.GetTable(
                    "SELECT u.UserID, u.SystemID, u.Role, " +
                    "ISNULL(c.CustomerID, 0) AS CustomerID, ISNULL(a.AdminID, 0) AS AdminID, " +
                    "ISNULL(c.FullName, ISNULL(a.FullName, u.SystemID)) AS FullName " +
                    "FROM Users u " +
                    "LEFT JOIN Customers c ON c.UserID = u.UserID " +
                    "LEFT JOIN Admins a ON a.UserID = u.UserID " +
                    "WHERE u.SystemID = @id AND u.Password = @password AND u.IsActive = 1",
                    ("@id", systemId), ("@password", Db.HashPassword(password)));

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("Wrong Login ID or Password.");
                    return;
                }

                DataRow row = table.Rows[0];
                Session.UserId = Convert.ToInt32(row["UserID"]);
                Session.SystemId = row["SystemID"].ToString();
                Session.Role = row["Role"].ToString();
                Session.FullName = row["FullName"].ToString();
                Session.CustomerId = Convert.ToInt32(row["CustomerID"]);
                Session.AdminId = Convert.ToInt32(row["AdminID"]);

                if (Session.Role == "Customer")
                    Nav.Open(this, new CustomerMainForm());
                else if (Session.Role == "Admin")
                    Nav.Open(this, new AdminDashboardForm());
                else if (Session.Role == "SuperAdmin")
                    Nav.Open(this, new SuperAdminDashboardForm());
                else
                    MessageBox.Show("Unknown user role.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed.\n" +
                                "Run Database\\TourismManagementSystemDB.sql in SSMS first, " +
                                "and check the server name in Database\\Db.cs.\n\n" + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new RegistrationForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Login";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "LOGIN";
        }

        private void lblLoginId_Click(object sender, EventArgs e)
        {
            lblLoginId.Text = "Login ID";
        }

        private void txtLoginId_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            lblPassword.Text = "Password";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }


        private void lblNotRegistered_Click(object sender, EventArgs e)
        {
            lblNotRegistered.Text = "Not registered yet?";
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}
