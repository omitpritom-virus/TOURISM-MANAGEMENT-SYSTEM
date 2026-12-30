using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TourismManagementSystem.Database;
using TourismManagementSystem.UI;
using static TourismManagementSystem.UI.FormHelpers;

namespace TourismManagementSystem.Forms
{
    public partial class PaymentForm : Form
    {
        private readonly int tourId;
        private readonly decimal pricePerPerson;
        private readonly decimal commissionPercent;
        private readonly string tourSummary;
        private int maxPersons;
        private readonly int destinationId;
        private readonly string destinationName;

        public PaymentForm(int tourId)
        {
            this.tourId = tourId;

            DataTable tour = Db.GetTable(
                "SELECT t.DestinationID, d.DestinationName, g.GroupName, t.TourTitle, t.PricePerPerson, " +
                "g.CommissionPercent, t.MaxPersons " +
                "FROM TourPackages t " +
                "JOIN Destinations d ON d.DestinationID = t.DestinationID " +
                "JOIN TravelGroups g ON g.GroupID = t.GroupID " +
                "WHERE t.TourID = @tourId", ("@tourId", tourId));

            DataRow row = tour.Rows[0];

            pricePerPerson = Convert.ToDecimal(row["PricePerPerson"]);

            commissionPercent = Convert.ToDecimal(row["CommissionPercent"]);

            tourSummary = row["GroupName"] + " — " + row["DestinationName"] + " (" + row["TourTitle"] + ")";
            maxPersons = Convert.ToInt32(row["MaxPersons"]);
            destinationId = Convert.ToInt32(row["DestinationID"]);
            destinationName = row["DestinationName"].ToString();
            InitializeComponent();

            dtpTravelDate.MinDate = DateTime.Today.AddDays(3);
            dtpTravelDate.Value = DateTime.Today.AddDays(3);
            ShowTourSummary();
            ShowPrice();
            ShowAvailableSeats();

            ShowTotalPayable();
        }

        private RadioButton AddRadio(string text, int x, int y, bool isChecked)
        {
            var radio = new RadioButton
            {
                Text = text,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(110, 26),
                Checked = isChecked
            };
            Controls.Add(radio);
            return radio;
        }

        private decimal GetTotal()
        {
            return pricePerPerson * numPersons.Value;
        }

        private int GetBookedPersons(DateTime date)
        {
            return Db.GetInt(
                "SELECT ISNULL(SUM(NumberOfPersons), 0) FROM Bookings " +
                "WHERE TourID = @tourId AND TravelDate = @date " +
                "AND BookingStatus <> 'Cancelled'",
                ("@tourId", tourId), ("@date", date.Date));
        }

        private int GetAvailableSeats()
        {
            int booked = GetBookedPersons(dtpTravelDate.Value.Date);
            return Math.Max(0, maxPersons - booked);
        }

        private void ShowAvailableSeats()
        {
            lblAvailableSeats.Text = "Available Seats: " + GetAvailableSeats() + " / " + maxPersons;
        }

        private string SeatMessage(int available)
        {
            return "Only " + available + " seat(s) are available for this package on " +
                   dtpTravelDate.Value.Date.ToShortDateString() +
                   ". Please select another date or another package.";
        }

        private bool CheckSeats(int persons)
        {
            int available = GetAvailableSeats();
            if (persons > available)
            {
                MessageBox.Show(SeatMessage(available));
                ShowAvailableSeats();
                return false;
            }
            return true;
        }


        private void ShowTotalPayable()
        {
            lblTotalPayable.Text = "Total Payable: " + Db.FormatMoney(GetTotal()) +
                            "  (" + Db.FormatMoney(pricePerPerson) + " × " + numPersons.Value + " persons)";
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            if (dtpTravelDate.Value.Date < DateTime.Today.AddDays(3))
            {
                MessageBox.Show("Travel date must be at least 3 days after today. " +
                                "Please select " + DateTime.Today.AddDays(3).ToShortDateString() +
                                " or a later date.");
                return;
            }

            if (!CheckSeats((int)numPersons.Value)) return;

            string number = txtPayNumber.Text.Replace(" ", "").Replace("-", "").Trim();
            string method = rbCard.Checked ? "Card" : (rbBkash.Checked ? "bKash" : "Nagad");

            if (method == "Card")
            {
                if (number.Length != 16 || !long.TryParse(number, out _))
                {
                    MessageBox.Show("Please enter a valid 16-digit card number.");
                    return;
                }
            }
            else
            {
                if (number.Length != 11 || !number.StartsWith("01") || !long.TryParse(number, out _))
                {
                    MessageBox.Show("Please enter a valid 11-digit " + method + " number (01XXXXXXXXX).");
                    return;
                }
            }

            int persons = (int)numPersons.Value;
            decimal total = GetTotal();
            decimal profit = Math.Round(total * commissionPercent / 100m, 2);
            string transactionId = "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss") +
                                   new Random().Next(100, 999);
            int bookingId;

            try
            {
                using (var con = Db.OpenConnection())
                using (var tx = con.BeginTransaction())
                {
                    int bookedNow;
                    using (var cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(NumberOfPersons), 0) FROM Bookings " +
                        "WHERE TourID = @tourId AND TravelDate = @date " +
                        "AND BookingStatus <> 'Cancelled'", con, tx))
                    {
                        Db.AddValues(cmd, new (string, object)[]
                        {
                            ("@tourId", tourId), ("@date", dtpTravelDate.Value.Date)
                        });
                        bookedNow = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (persons > Math.Max(0, maxPersons - bookedNow))
                    {
                        tx.Rollback();
                        MessageBox.Show(SeatMessage(Math.Max(0, maxPersons - bookedNow)));
                        ShowAvailableSeats();
                        return;
                    }

                    using (var cmd = new SqlCommand(
                        "INSERT INTO Bookings (CustomerID, TourID, TravelDate, NumberOfPersons, " +
                        "PricePerPerson, TotalPrice, CommissionPercent, ProfitAmount, LossAmount, BookingStatus) " +
                        "OUTPUT INSERTED.BookingID VALUES (@customerId, @tourId, @travelDate, @persons, " +
                        "@price, @total, @commission, @profit, 0, 'Confirmed')", con, tx))
                    {
                        Db.AddValues(cmd, new (string, object)[]
                        {
                            ("@customerId", Session.CustomerId), ("@tourId", tourId),
                            ("@travelDate", dtpTravelDate.Value.Date), ("@persons", persons),
                            ("@price", pricePerPerson), ("@total", total),
                            ("@commission", commissionPercent), ("@profit", profit)
                        });
                        bookingId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Payments (BookingID, PaymentMethod, SenderAccountNumber, " +
                        "TransactionID, Amount, PaymentStatus) VALUES " +
                        "(@bookingId, @method, @number, @txn, @amount, 'Verified')", con, tx))
                    {
                        Db.AddValues(cmd, new (string, object)[]
                        {
                            ("@bookingId", bookingId), ("@method", method),
                            ("@number", method == "Card" ? "************" + number.Substring(12) : number), ("@txn", transactionId), ("@amount", total)
                        });
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment failed.\n" + ex.Message);
                return;
            }

            MessageBox.Show("Payment Done ✔\n" + method + " payment of " + Db.FormatMoney(total) +
                            " was successful.\nTransaction ID: " + transactionId);
            Nav.Open(this, new BookingConfirmedForm(bookingId));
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

        private void numPersons_ValueChanged(object sender, EventArgs e)
        {
            ShowTotalPayable();
            ShowAvailableSeats();
        }

        private void btnPayNow_Click(object sender, EventArgs e)
        {
            if (!CheckSeats((int)numPersons.Value)) return;
            ShowPayNumber();
            pnlPayNumber.Visible = true;
            txtPayNumber.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Open(this, new OffersForm(destinationId, destinationName));
        }

        private void pnlHeader_Click(object sender, EventArgs e)
        {
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Payment";
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
            lblSubtitle.Text = "Tourism Management System";
        }

        private void ShowTourSummary()
        {
            lblTourSummary.Text = tourSummary;
        }

        private void lblTourSummary_Click(object sender, EventArgs e)
        {
            ShowTourSummary();
        }

        private void ShowPrice()
        {
            lblPriceValue.Text = "Price per person: " + Db.FormatMoney(pricePerPerson);
        }

        private void lblPriceValue_Click(object sender, EventArgs e)
        {
            ShowPrice();
        }

        private void lblAvailableSeats_Click(object sender, EventArgs e)
        {
            ShowAvailableSeats();
        }


        private void lblPersons_Click(object sender, EventArgs e)
        {
            lblPersons.Text = "Number of Persons";
        }

        private void lblTravelDate_Click(object sender, EventArgs e)
        {
            lblTravelDate.Text = "Travel Date";
        }

        private void dtpTravelDate_ValueChanged(object sender, EventArgs e)
        {
            ShowAvailableSeats();
        }

        private void lblTotalPayable_Click(object sender, EventArgs e)
        {
            ShowTotalPayable();
        }

        private void lblPayMethod_Click(object sender, EventArgs e)
        {
            lblPayMethod.Text = "Select Payment Method";
        }

        private void rbBkash_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rbNagad_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rbCard_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void pnlPayNumber_Click(object sender, EventArgs e)
        {
        }

        private void ShowPayNumber()
        {
            lblPayNumber.Text = rbCard.Checked
                ? "Card Number (16 digits):"
                : (rbBkash.Checked ? "bKash Number:" : "Nagad Number:");
        }

        private void lblPayNumber_Click(object sender, EventArgs e)
        {
            ShowPayNumber();
        }

        private void txtPayNumber_TextChanged(object sender, EventArgs e)
        {
        }


        private void PaymentForm_Load(object sender, EventArgs e)
        {
        }
    }
}
