using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.BL;
using ParkNRent.Models;

namespace ParkNRent.UI
{
    public class frmBooking : Form
    {
        // Data & Logic
        private User currentUser;
        private RentalBL rentalLogic = new RentalBL();
        private VehicleBL vehicleLogic = new VehicleBL();
        private decimal currentDailyRate = 0;

        // UI Controls
        private ComboBox cmbVehicles;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private CheckBox chkDriver;

        // Summary Labels
        private Label lblRateDisplay;
        private Label lblDaysDisplay;
        private Label lblDriverCost;
        private Label lblTotalCost; // The Big Number

        private Button btnConfirm;
        private Button btnCancel;

        public frmBooking(User user)
        {
            this.currentUser = user;

            // Form Settings
            this.Text = "Park 'N Rent - New Reservation";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(112,0, 14);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            InitializeUI();
            LoadVehicles();
        }

        private void InitializeUI()
        {
            // --- TITLE HEADER ---
            Label lblTitle = new Label();
            lblTitle.Text = "Book Your Ride";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 255, 255);
            lblTitle.Location = new Point(30, 20);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // --- LEFT SIDE: INPUTS ---
            int startX = 30;
            int startY = 80;
            int spacing = 70;

            // 1. Select Vehicle
            CreateLabel("Select Vehicle:", startX, startY);
            cmbVehicles = new ComboBox();
            cmbVehicles.Location = new Point(startX, startY + 25);
            cmbVehicles.Size = new Size(300, 30);
            cmbVehicles.Font = new Font("Segoe UI", 11);
            cmbVehicles.ForeColor = Color.FromArgb(255, 255, 255);
            cmbVehicles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicles.SelectedIndexChanged += UpdateCalculation; // Event trigger
            this.Controls.Add(cmbVehicles);

            // 2. Start Date
            CreateLabel("Pickup Date:", startX, startY + spacing);
            dtpStart = new DateTimePicker();
            dtpStart.Location = new Point(startX, startY + spacing + 25);
            dtpStart.Size = new Size(300, 30);
            dtpStart.Font = new Font("Segoe UI", 11);
            dtpStart.Format = DateTimePickerFormat.Short;
            dtpStart.ValueChanged += UpdateCalculation; // Event trigger
            this.Controls.Add(dtpStart);

            // 3. End Date
            CreateLabel("Return Date:", startX, startY + (spacing * 2));
            dtpEnd = new DateTimePicker();
            dtpEnd.Location = new Point(startX, startY + (spacing * 2) + 25);
            dtpEnd.Size = new Size(300, 30);
            dtpEnd.Font = new Font("Segoe UI", 11);
            dtpEnd.Format = DateTimePickerFormat.Short;
            dtpEnd.Value = DateTime.Now.AddDays(1); // Default to tomorrow
            dtpEnd.ValueChanged += UpdateCalculation; // Event trigger
            this.Controls.Add(dtpEnd);

            // 4. Driver Option
            chkDriver = new CheckBox();
            chkDriver.Text = " Request Chauffeur (+$50/day)";
            chkDriver.Font = new Font("Segoe UI", 11);
            chkDriver.ForeColor = Color.FromArgb(255, 255, 255);
            chkDriver.Location = new Point(startX, startY + (spacing * 3) + 10);
            chkDriver.AutoSize = true;
            chkDriver.CheckedChanged += UpdateCalculation; // Event trigger
            this.Controls.Add(chkDriver);

            // --- RIGHT SIDE: SUMMARY CARD ---
            Panel pnlSummary = new Panel();
            pnlSummary.Location = new Point(400, 80);
            pnlSummary.Size = new Size(350, 320);
            pnlSummary.BackColor = Color.FromArgb(245, 245, 255); // Light Blue-ish bg
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(pnlSummary);

            Label lblSumTitle = new Label();
            lblSumTitle.Text = "Booking Summary";
            lblSumTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSumTitle.Location = new Point(20, 20);
            lblSumTitle.AutoSize = true;
            pnlSummary.Controls.Add(lblSumTitle);

            // Summary Details
            lblRateDisplay = CreateSummaryLabel(pnlSummary, "Vehicle Rate: $0.00 / day", 60);
            lblDaysDisplay = CreateSummaryLabel(pnlSummary, "Duration: 1 Day", 90);
            lblDriverCost = CreateSummaryLabel(pnlSummary, "Driver Fee: $0.00", 120);

            // Separator Line
            Label lblLine = new Label();
            lblLine.Text = "________________________________________________";
            lblLine.ForeColor = Color.LightGray;
            lblLine.Location = new Point(10, 150);
            lblLine.AutoSize = true;
            pnlSummary.Controls.Add(lblLine);

            // TOTAL
            Label lblTotalTitle = new Label();
            lblTotalTitle.Text = "ESTIMATED TOTAL";
            lblTotalTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.Gray;
            lblTotalTitle.Location = new Point(20, 180);
            lblTotalTitle.AutoSize = true;
            pnlSummary.Controls.Add(lblTotalTitle);

            lblTotalCost = new Label();
            lblTotalCost.Text = "$0.00";
            lblTotalCost.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTotalCost.ForeColor = Color.SeaGreen;
            lblTotalCost.Location = new Point(15, 200);
            lblTotalCost.AutoSize = true;
            pnlSummary.Controls.Add(lblTotalCost);

            // --- CONFIRM BUTTON ---
            btnConfirm = new Button();
            btnConfirm.Text = "CONFIRM BOOKING";
            btnConfirm.BackColor = Color.FromArgb(6,26,67);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnConfirm.Size = new Size(310, 45);
            btnConfirm.Location = new Point(20, 260);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Click += BtnConfirm_Click;
            pnlSummary.Controls.Add(btnConfirm);
        }

        // --- HELPERS ---
        private void CreateLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            l.ForeColor = Color.Gray;
            l.AutoSize = true;
            this.Controls.Add(l);
        }

        private Label CreateSummaryLabel(Panel p, string text, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(20, y);
            l.Font = new Font("Segoe UI", 10);
            l.AutoSize = true;
            p.Controls.Add(l);
            return l;
        }

        // --- LOGIC ---
        private void LoadVehicles()
        {
            DataTable dt = vehicleLogic.GetVehicleList();

            // We only want Available vehicles (IsAvailable = 1)
            // But logic handles that in DB or we filter here. 
            // For now, let's assume the list is correct.

            cmbVehicles.DataSource = dt;
            cmbVehicles.DisplayMember = "ModelName"; // Show "Toyota Camry"
            cmbVehicles.ValueMember = "VehicleId";   // Store "1"
        }

        // The "Brain" of this form: Updates math whenever you touch anything
        private void UpdateCalculation(object sender, EventArgs e)
        {
            if (cmbVehicles.SelectedValue == null) return;

            // 1. Get Rate safely from ComboBox
            DataRowView row = (DataRowView)cmbVehicles.SelectedItem;
            currentDailyRate = Convert.ToDecimal(row["DailyRate"]);

            // 2. Calculate using BL
            decimal total = rentalLogic.CalculateTotal(currentDailyRate, dtpStart.Value, dtpEnd.Value, chkDriver.Checked);

            // 3. Update UI
            TimeSpan duration = dtpEnd.Value - dtpStart.Value;
            int days = (duration.Days < 1) ? 1 : duration.Days;

            lblRateDisplay.Text = $"Vehicle Rate: ${currentDailyRate:F0} / day";
            lblDaysDisplay.Text = $"Duration: {days} Days";

            decimal driverFee = chkDriver.Checked ? (days * 50) : 0;
            lblDriverCost.Text = $"Driver Fee: ${driverFee:F0}";

            lblTotalCost.Text = $"${total:F2}";
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                RentalBooking b = new RentalBooking();
                b.CustomerId = currentUser.UserId;
                b.VehicleId = Convert.ToInt32(cmbVehicles.SelectedValue);
                b.RentalDate = dtpStart.Value;
                b.ReturnDate = dtpEnd.Value;
                b.IsDriverRequested = chkDriver.Checked;

                // Send to BL
                string result = rentalLogic.ProcessBooking(b, currentDailyRate);
                MessageBox.Show(result);

                if (result.Contains("Success"))
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing booking: " + ex.Message);
            }
        }
    }
}