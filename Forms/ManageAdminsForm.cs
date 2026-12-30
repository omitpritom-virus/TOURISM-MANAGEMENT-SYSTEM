using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class ManageAdminsForm : Form
    {
        public ManageAdminsForm()
        {
            InitializeComponent();

            LoadAdmins();

            FillBoxes();
        }

        private void LoadAdmins()
        {
            dgvAdmins.DataSource = Db.GetTable(
                "SELECT a.AdminID, a.UserID, a.FullName AS [Admin Name], u.SystemID AS [Admin ID], " +
                "a.PhoneNumber AS [Phone], a.Email AS [Email], " +
                "CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS [Status] " +
                "FROM Admins a JOIN Users u ON u.UserID = a.UserID ORDER BY a.FullName");
            HideGridColumns(dgvAdmins, "AdminID", "UserID");
        }

        private void FillBoxes()
        {
            if (dgvAdmins.CurrentRow == null || txtAdminName == null) return;
            txtAdminName.Text = GetSelectedText(dgvAdmins, "Admin Name");
            txtAdminId.Text = GetSelectedText(dgvAdmins, "Admin ID");
            txtPhone.Text = GetSelectedText(dgvAdmins, "Phone");
            txtEmail.Text = GetSelectedText(dgvAdmins, "Email");
            txtPassword.Text = "";
        }

        private void ClearBoxes()
        {
            txtAdminName.Text = txtAdminId.Text = txtPassword.Text = txtPhone.Text = txtEmail.Text = "";
            dgvAdmins.ClearSelection();
        }

        private void SaveAdmin(bool add)
        {
            string name = txtAdminName.Text.Trim();
            string systemId = txtAdminId.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            if (name == "" || systemId == "" || email == "" || (add && txtPassword.Text == ""))
            {
                MessageBox.Show("Please fill in Admin Name, Admin ID, Email" +
                    (add ? " and Password." : "."));
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show(EmailMessage);
                return;
            }
            if (txtPassword.Text != "" && !IsValidPassword(txtPassword.Text))
            {
                MessageBox.Show(PasswordMessage);
                return;
            }
            try
            {
                if (add)
                {
                    if (Db.GetInt("SELECT COUNT(*) FROM Users WHERE SystemID = @id OR Email = @email",
                        ("@id", systemId), ("@email", email)) > 0)
                    {
                        MessageBox.Show("This Admin ID or email is already used.");
                        return;
                    }
                    using (var con = Db.OpenConnection())
                    using (var tx = con.BeginTransaction())
                    {
                        int userId;
                        using (var cmd = new SqlCommand(
                            "INSERT INTO Users (SystemID, Password, Role, Email, PhoneNumber, CreatedByUserID) " +
                            "OUTPUT INSERTED.UserID VALUES (@id, @password, 'Admin', @email, @phone, @createdBy)",
                            con, tx))
                        {
                            Db.AddValues(cmd, new (string, object)[]
                                {
                                    ("@id", systemId), ("@password", Db.HashPassword(txtPassword.Text)),
                                    ("@email", email), ("@phone", phone), ("@createdBy", Session.UserId)
                                });
                            userId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        using (var cmd = new SqlCommand(
                            "INSERT INTO Admins (UserID, FullName, PhoneNumber, Email) " +
                            "VALUES (@userId, @name, @phone, @email)", con, tx))
                        {
                            Db.AddValues(cmd, new (string, object)[]
                                {
                                    ("@userId", userId), ("@name", name),
                                    ("@phone", phone), ("@email", email)
                                });
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    MessageBox.Show("Admin account created successfully.");
                }
                else
                {
                    int adminId = GetSelectedId(dgvAdmins, "AdminID");
                    int userId = GetSelectedId(dgvAdmins, "UserID");
                    if (adminId == 0) { MessageBox.Show("Please select an admin to update."); return; }
                    Db.RunQuery("UPDATE Admins SET FullName = @name, PhoneNumber = @phone, Email = @email " +
                        "WHERE AdminID = @adminId",
                        ("@name", name), ("@phone", phone), ("@email", email), ("@adminId", adminId));
                    Db.RunQuery("UPDATE Users SET SystemID = @id, Email = @email, PhoneNumber = @phone, " +
                        "IsActive = 1 WHERE UserID = @userId",
                        ("@id", systemId), ("@email", email), ("@phone", phone), ("@userId", userId));
                    if (txtPassword.Text != "")
                    Db.RunQuery("UPDATE Users SET Password = @password WHERE UserID = @userId",
                        ("@password", Db.HashPassword(txtPassword.Text)), ("@userId", userId));
                    MessageBox.Show("Admin updated successfully.");
                }
                LoadAdmins();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed.\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int adminId = GetSelectedId(dgvAdmins, "AdminID");
            int userId = GetSelectedId(dgvAdmins, "UserID");
            if (adminId == 0) { MessageBox.Show("Please select an admin."); return; }
            if (MessageBox.Show("Are you sure you want to delete this admin account?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
            try
            {
                int payments = Db.GetInt(
                    "SELECT COUNT(*) FROM AdminPayments WHERE AdminID = @id", ("@id", adminId));
                if (payments > 0)
                {
                    Db.RunQuery("UPDATE Users SET IsActive = 0 WHERE UserID = @userId",
                        ("@userId", userId));
                    MessageBox.Show("This admin has payment history, so the account was " +
                        "deactivated instead of deleted. The admin can no longer log in.");
                }
                else
                {
                    Db.RunQuery("DELETE FROM Messages WHERE SenderUserID = @userId OR ReceiverUserID = @userId",
                        ("@userId", userId));
                    Db.RunQuery("DELETE FROM Admins WHERE AdminID = @id", ("@id", adminId));
                    Db.RunQuery("DELETE FROM Users WHERE UserID = @userId", ("@userId", userId));
                    MessageBox.Show("Admin account deleted.");
                }
                LoadAdmins();
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed.\n" + ex.Message);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new SuperAdminDashboardForm());
        }

        private void btnManageAdmins_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new ManageAdminsForm());
        }

        private void btnTourDetails_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new TourDetailsForm());
        }

        private void btnProfitLoss_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new ProfitLossForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Logout(); Nav.Open(this, new LoginForm());
        }

        private void dgvAdmins_SelectionChanged(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SaveAdmin(add: true);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveAdmin(add: false);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new SuperAdminDashboardForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Manage Admins";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void dgvAdmins_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblAdminName_Click(object sender, EventArgs e)
        {
            lblAdminName.Text = "Admin Name";
        }

        private void txtAdminName_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblAdminId_Click(object sender, EventArgs e)
        {
            lblAdminId.Text = "Admin ID";
        }

        private void txtAdminId_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            lblPassword.Text = "Password";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPhone_Click(object sender, EventArgs e)
        {
            lblPhone.Text = "Phone";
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


        private void ManageAdminsForm_Load(object sender, EventArgs e)
        {
        }
    }
}
