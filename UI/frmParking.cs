using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.BL;

namespace ParkNRent.UI
{
    public class frmParking : Form
    {
        // Logic
        ParkingBL logic = new ParkingBL();

        // UI Controls
        private Panel pnlControls; // Left Sidebar
        private Panel pnlBody;     // New Container for Grid
        private FlowLayoutPanel pnlGrid; // The Grid itself
        private TextBox txtPlate;
        private ComboBox cmbType;
        private Button btnPark;
        private Button btnExit;

        // Status Labels
        private Label lblStatus;

        public frmParking()
        {
            this.Text = "Park 'N Rent - Live Parking Status";
            this.Size = new Size(1100, 600); // Made slightly wider
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30); // Dark Theme

            InitializeUI();
            RefreshSlots(); // Load initial state from DB
        }

        private void InitializeUI()
        {
            // --- 1. LEFT CONTROL PANEL ---
            pnlControls = new Panel();
            pnlControls.Dock = DockStyle.Left;
            pnlControls.Width = 280;
            pnlControls.BackColor = Color.FromArgb(45, 45, 48);
            pnlControls.Padding = new Padding(20);
            this.Controls.Add(pnlControls);

            // --- 2. BODY PANEL (The Fix) ---
            // This panel fills the REST of the screen.
            pnlBody = new Panel();
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.BackColor = Color.FromArgb(30, 30, 30);
            this.Controls.Add(pnlBody);

            // --- 3. CONTROLS CONTENT ---
            Label lblTitle = new Label();
            lblTitle.Text = "CONTROL\nCENTER";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 30);
            pnlControls.Controls.Add(lblTitle);

            // Inputs
            int startY = 150;

            CreateLabel(pnlControls, "License Plate:", 20, startY);
            txtPlate = new TextBox();
            txtPlate.Location = new Point(20, startY + 25);
            txtPlate.Size = new Size(220, 30);
            txtPlate.Font = new Font("Segoe UI", 12);
            txtPlate.BackColor = Color.FromArgb(60, 60, 60);
            txtPlate.ForeColor = Color.White;
            txtPlate.BorderStyle = BorderStyle.FixedSingle;
            pnlControls.Controls.Add(txtPlate);

            CreateLabel(pnlControls, "Vehicle Type:", 20, startY + 70);
            cmbType = new ComboBox();
            cmbType.Items.AddRange(new string[] { "Car", "Bike", "Truck" });
            cmbType.Location = new Point(20, startY + 95);
            cmbType.Size = new Size(220, 30);
            cmbType.Font = new Font("Segoe UI", 11);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.BackColor = Color.FromArgb(60, 60, 60);
            cmbType.ForeColor = Color.White;
            cmbType.SelectedIndex = 0;
            pnlControls.Controls.Add(cmbType);

            // Buttons
            btnPark = CreateButton("ENTRY (PARK)", Color.SeaGreen, 20, 350);
            btnPark.Click += BtnPark_Click;
            pnlControls.Controls.Add(btnPark);

            btnExit = CreateButton("EXIT (PAY)", Color.Crimson, 20, 420);
            btnExit.Click += BtnExit_Click;
            pnlControls.Controls.Add(btnExit);

            // Legend
            DrawLegend(20, 500);

            // --- 4. GRID SETUP (Inside Body Panel) ---
            pnlGrid = new FlowLayoutPanel();
            pnlGrid.Dock = DockStyle.Fill; // Fill the Body Panel
            pnlGrid.AutoScroll = true;
            pnlGrid.Padding = new Padding(40);
            pnlGrid.BackColor = Color.FromArgb(30, 30, 30);

            // Add Grid to Body Panel (NOT Form)
            pnlBody.Controls.Add(pnlGrid);

            // --- 5. Z-ORDER FIX ---
            // Left Panel docks FIRST (Back), Body Panel fills LAST (Front)
            pnlControls.SendToBack();
            pnlBody.BringToFront();
        }

        // --- DRAWING LOGIC ---
        private void RefreshSlots()
        {
            pnlGrid.Controls.Clear();

            DataTable dt = logic.GetStatus();

            foreach (DataRow row in dt.Rows)
            {
                string slotNum = row["SlotNumber"].ToString();
                string type = row["SlotType"].ToString();
                bool isOccupied = Convert.ToBoolean(row["IsOccupied"]);

                Button btnSlot = new Button();
                btnSlot.Size = new Size(120, 100);
                btnSlot.Margin = new Padding(15);
                btnSlot.FlatStyle = FlatStyle.Flat;
                btnSlot.FlatAppearance.BorderSize = 0;
                btnSlot.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnSlot.ForeColor = Color.White;

                if (isOccupied)
                {
                    btnSlot.Text = $"{slotNum}\nOCCUPIED\n({type})";
                    btnSlot.BackColor = Color.FromArgb(112, 0, 14); // Red
                }
                else
                {
                    btnSlot.Text = $"{slotNum}\nFREE\n({type})";
                    btnSlot.BackColor = Color.FromArgb(0, 51, 0); // Green
                }

                pnlGrid.Controls.Add(btnSlot);
            }
        }

        // --- EVENTS ---
        private void BtnPark_Click(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.ToUpper();
            string type = cmbType.Text;

            string result = logic.EnterParking(plate, type);
            MessageBox.Show(result);

            if (result.StartsWith("Success"))
            {
                txtPlate.Clear();
                RefreshSlots();
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            string plate = txtPlate.Text.ToUpper();
            string type = cmbType.Text;
            decimal dummyRate = 10.00m;

            string result = logic.ExitParking(plate, dummyRate, type);
            MessageBox.Show(result);

            if (result.StartsWith("Success"))
            {
                txtPlate.Clear();
                RefreshSlots();
            }
        }

        // --- HELPERS ---
        private Label CreateLabel(Panel p, string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.ForeColor = Color.Silver;
            l.Font = new Font("Segoe UI", 10);
            l.AutoSize = true;
            p.Controls.Add(l);
            return l;
        }

        private Button CreateButton(string text, Color color, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.Size = new Size(220, 50);
            btn.Location = new Point(x, y);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void DrawLegend(int x, int y)
        {
            Panel pnlGreen = new Panel { Size = new Size(20, 20), BackColor = Color.FromArgb(39, 174, 96), Location = new Point(x, y) };
            Label lblFree = new Label { Text = "Available", ForeColor = Color.White, Location = new Point(x + 25, y), AutoSize = true };

            Panel pnlRed = new Panel { Size = new Size(20, 20), BackColor = Color.FromArgb(112, 0, 14), Location = new Point(x, y + 30) };
            Label lblBusy = new Label { Text = "Occupied", ForeColor = Color.White, Location = new Point(x + 25, y + 30), AutoSize = true };

            pnlControls.Controls.Add(pnlGreen);
            pnlControls.Controls.Add(lblFree);
            pnlControls.Controls.Add(pnlRed);
            pnlControls.Controls.Add(lblBusy);
        }
    }
}