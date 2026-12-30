using System;
using System.Data;
using System.Windows.Forms;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class AdminManageForm : Form
    {
        public AdminManageForm()
        {
            InitializeComponent();

            cmbManage.Items.AddRange(new object[] { "Customers", "Bookings", "Payments" });

            cmbManage.SelectedIndex = 1;

            LoadRecords();
        }

        private string SelectedMode => cmbManage.SelectedItem.ToString();

        private void LoadRecords()
        {
            if (dgvRecords == null) return;
            if (SelectedMode == "Customers")
            {
                dgvRecords.DataSource = Db.GetTable(
                    "SELECT CustomerID, FullName AS [Customer], PhoneNumber AS [Phone], " +
                    "Email AS [Email], Address AS [Address] FROM Customers ORDER BY FullName");
                HideGridColumns(dgvRecords, "CustomerID");
            }
            else if (SelectedMode == "Bookings")
            {
                dgvRecords.DataSource = Db.GetTable(
                    "SELECT b.BookingID, 'BK-' + CAST(1000 + b.BookingID AS VARCHAR) AS [Booking ID], " +
                    "c.FullName AS [Customer], d.DestinationName AS [Destination], " +
                    "g.GroupName AS [Agency], b.NumberOfPersons AS [Persons], " +
                    "b.PricePerPerson AS [Price Per Person], b.TotalPrice AS [Total (৳)], " +
                    "b.BookingStatus AS [Status] FROM Bookings b " +
                    "JOIN Customers c ON c.CustomerID = b.CustomerID " +
                    "JOIN TourPackages t ON t.TourID = b.TourID " +
                    "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                    "JOIN TravelGroups g ON g.GroupID = t.GroupID ORDER BY b.BookingID DESC");
                HideGridColumns(dgvRecords, "BookingID");
            }
            else
            {
                dgvRecords.DataSource = Db.GetTable(
                    "SELECT p.PaymentID, 'BK-' + CAST(1000 + p.BookingID AS VARCHAR) AS [Booking ID], " +
                    "p.PaymentMethod AS [Method], p.SenderAccountNumber AS [Sender Number], " +
                    "p.TransactionID AS [Transaction ID], p.Amount AS [Amount (৳)], " +
                    "p.PaymentStatus AS [Status], p.PaymentDate AS [Date] " +
                    "FROM Payments p ORDER BY p.PaymentID DESC");
                HideGridColumns(dgvRecords, "PaymentID");
            }
            ShowFieldLabels();
            btnApprove.Enabled = SelectedMode == "Bookings";
            btnVerify.Enabled = SelectedMode == "Payments";
            FillBoxes();
        }

        private void ShowFieldLabels()
        {
            if (SelectedMode == "Customers")
                SetLabels("Full Name", "Phone Number", "Email", "Address");
            else if (SelectedMode == "Bookings")
                SetLabels("Persons", "Status", "", "");
            else
                SetLabels("Status", "", "", "");
        }

        private void SetLabels(string f1, string f2, string f3, string f4)
        {
            lblFullName.Text = f1; lblPhoneNumber.Text = f2; lblEmail.Text = f3; lblAddress.Text = f4;
            txtFullName.Visible = lblFullName.Visible = f1 != "";
            txtPhoneNumber.Visible = lblPhoneNumber.Visible = f2 != "";
            txtEmail.Visible = lblEmail.Visible = f3 != "";
            txtAddress.Visible = lblAddress.Visible = f4 != "";
        }

        private void FillBoxes()
        {
            if (dgvRecords.CurrentRow == null) return;
            if (SelectedMode == "Customers")
            {
                txtFullName.Text = GetSelectedText(dgvRecords, "Customer");
                txtPhoneNumber.Text = GetSelectedText(dgvRecords, "Phone");
                txtEmail.Text = GetSelectedText(dgvRecords, "Email");
                txtAddress.Text = GetSelectedText(dgvRecords, "Address");
            }
            else if (SelectedMode == "Bookings")
            {
                txtFullName.Text = GetSelectedText(dgvRecords, "Persons");
                txtPhoneNumber.Text = GetSelectedText(dgvRecords, "Status");
            }
            else
            {
                txtFullName.Text = GetSelectedText(dgvRecords, "Status");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedMode == "Customers")
                {
                    int id = GetSelectedId(dgvRecords, "CustomerID");
                    if (id == 0) { MessageBox.Show("Please select a customer."); return; }
                    if (!IsValidEmail(txtEmail.Text.Trim()))
                    {
                        MessageBox.Show(EmailMessage);
                        return;
                    }
                    Db.RunQuery("UPDATE Customers SET FullName = @name, PhoneNumber = @phone, " +
                        "Email = @email, Address = @address WHERE CustomerID = @id",
                        ("@name", txtFullName.Text.Trim()), ("@phone", txtPhoneNumber.Text.Trim()),
                        ("@email", txtEmail.Text.Trim()), ("@address", txtAddress.Text.Trim()),
                        ("@id", id));
                }
                else if (SelectedMode == "Bookings")
                {
                    int id = GetSelectedId(dgvRecords, "BookingID");
                    if (id == 0) { MessageBox.Show("Please select a booking."); return; }
                    if (!int.TryParse(txtFullName.Text.Trim(), out int persons) || persons < 1)
                    {
                        MessageBox.Show("Persons must be a positive number.");
                        return;
                    }
                    string status = txtPhoneNumber.Text.Trim();
                    if (status != "Pending" && status != "Confirmed" && status != "Cancelled")
                    {
                        MessageBox.Show("Status must be Pending, Confirmed or Cancelled.");
                        return;
                    }

                    Db.RunQuery(
                        "UPDATE Bookings SET NumberOfPersons = @persons, " +
                        "TotalPrice = PricePerPerson * @persons, " +
                        "ProfitAmount = ROUND(PricePerPerson * @persons * CommissionPercent / 100, 2), " +
                        "LossAmount = CASE WHEN @status = 'Cancelled' " +
                        "THEN ROUND(PricePerPerson * @persons * CommissionPercent / 100, 2) ELSE 0 END, " +
                        "BookingStatus = @status WHERE BookingID = @id",
                        ("@persons", persons), ("@status", status), ("@id", id));
                }
                else
                {
                    int id = GetSelectedId(dgvRecords, "PaymentID");
                    if (id == 0) { MessageBox.Show("Please select a payment."); return; }
                    string status = txtFullName.Text.Trim();
                    if (status != "Pending" && status != "Verified")
                    {
                        MessageBox.Show("Status must be Pending or Verified.");
                        return;
                    }
                    Db.RunQuery("UPDATE Payments SET PaymentStatus = @status WHERE PaymentID = @id",
                        ("@status", status), ("@id", id));
                }
                MessageBox.Show("Updated successfully.");
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed.\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete the selected record?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
            try
            {
                if (SelectedMode == "Customers")
                {
                    int id = GetSelectedId(dgvRecords, "CustomerID");
                    if (id == 0) return;
                    int userId = Db.GetInt("SELECT UserID FROM Customers WHERE CustomerID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Reviews WHERE CustomerID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Payments WHERE BookingID IN " +
                        "(SELECT BookingID FROM Bookings WHERE CustomerID = @id)", ("@id", id));
                    Db.RunQuery("DELETE FROM Bookings WHERE CustomerID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Customers WHERE CustomerID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Messages WHERE SenderUserID = @userId OR ReceiverUserID = @userId",
                        ("@userId", userId));
                    Db.RunQuery("DELETE FROM Users WHERE UserID = @userId", ("@userId", userId));
                }
                else if (SelectedMode == "Bookings")
                {
                    int id = GetSelectedId(dgvRecords, "BookingID");
                    if (id == 0) return;
                    Db.RunQuery("DELETE FROM Reviews WHERE BookingID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Payments WHERE BookingID = @id", ("@id", id));
                    Db.RunQuery("DELETE FROM Bookings WHERE BookingID = @id", ("@id", id));
                }
                else
                {
                    int id = GetSelectedId(dgvRecords, "PaymentID");
                    if (id == 0) return;
                    Db.RunQuery("DELETE FROM Payments WHERE PaymentID = @id", ("@id", id));
                }
                MessageBox.Show("Deleted successfully.");
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed.\n" + ex.Message);
            }
        }

        private void SetBookingStatus(string status)
        {
            int id = GetSelectedId(dgvRecords, "BookingID");
            if (id == 0) { MessageBox.Show("Please select a booking."); return; }
            Db.RunQuery("UPDATE Bookings SET BookingStatus = @status WHERE BookingID = @id",
                ("@status", status), ("@id", id));
            MessageBox.Show("Booking " + status.ToLower() + ".");
            LoadRecords();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            int id = GetSelectedId(dgvRecords, "PaymentID");
            if (id == 0) { MessageBox.Show("Please select a payment."); return; }
            Db.RunQuery("UPDATE Payments SET PaymentStatus = 'Verified' WHERE PaymentID = @id",
                ("@id", id));
            MessageBox.Show("Payment verified.");
            LoadRecords();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminDashboardForm());
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminManageForm());
        }

        private void btnDestinations_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new DestinationForm());
        }

        private void btnReviews_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminReviewsForm());
        }

        private void btnCustomerChat_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new CustomerChatForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Logout(); Nav.Open(this, new LoginForm());
        }

        private void cmbManage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void dgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            SetBookingStatus("Confirmed");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new AdminDashboardForm());
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Manage Records";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void lblSelectType_Click(object sender, EventArgs e)
        {
            lblSelectType.Text = "Select Type";
        }

        private void dgvRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblFullName_Click(object sender, EventArgs e)
        {
            ShowFieldLabels();
        }

        private void txtFullName_Click(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void lblPhoneNumber_Click(object sender, EventArgs e)
        {
            ShowFieldLabels();
        }

        private void txtPhoneNumber_Click(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void lblEmail_Click(object sender, EventArgs e)
        {
            ShowFieldLabels();
        }

        private void txtEmail_Click(object sender, EventArgs e)
        {
            FillBoxes();
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {
            ShowFieldLabels();
        }

        private void txtAddress_Click(object sender, EventArgs e)
        {
            FillBoxes();
        }


        private void AdminManageForm_Load(object sender, EventArgs e)
        {
        }
    }
}
