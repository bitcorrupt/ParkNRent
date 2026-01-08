using System;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.BL;
using ParkNRent.Models;

namespace ParkNRent.UI
{
    public class frmVehicles : Form
    {
        // Business Logic
        VehicleBL logic = new VehicleBL();
        int selectedVehicleId = 0;

        // UI Controls
        private DataGridView dgvVehicles;
        private ComboBox cmbType;
        private TextBox txtPlate;
        private TextBox txtModel;
        private TextBox txtRate;
        private TextBox txtLoad;
        private Label lblLoad;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        public frmVehicles()
        {
            this.Text = "Park 'N Rent - Fleet Management";
            this.Size = new Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            // --- 1. LEFT PANEL (Inputs) ---
            Panel pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Width = 300;
            pnlLeft.BackColor = Color.FromArgb(40, 40, 50);
            this.Controls.Add(pnlLeft);

            // --- 2. BODY PANEL (Grid Container) ---
            Panel pnlBody = new Panel();
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.BackColor = Color.WhiteSmoke;
            this.Controls.Add(pnlBody);

            // --- 3. LEFT PANEL CONTENTS ---
            Label lblTitle = new Label();
            lblTitle.Text = "Manage Fleet";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;
            pnlLeft.Controls.Add(lblTitle);

            // Inputs
            int startY = 80;
            int spacing = 60;

            CreateLabel(pnlLeft, "Vehicle Type:", 20, startY);
            cmbType = new ComboBox();
            cmbType.Items.AddRange(new string[] { "Car", "Bike", "Truck" });
            cmbType.Location = new Point(20, startY + 25);
            cmbType.Size = new Size(250, 30);
            cmbType.Font = new Font("Segoe UI", 11);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;
            pnlLeft.Controls.Add(cmbType);

            CreateLabel(pnlLeft, "License Plate:", 20, startY + spacing);
            txtPlate = CreateTextBox(20, startY + spacing + 25);
            pnlLeft.Controls.Add(txtPlate);

            CreateLabel(pnlLeft, "Model Name:", 20, startY + (spacing * 2));
            txtModel = CreateTextBox(20, startY + (spacing * 2) + 25);
            pnlLeft.Controls.Add(txtModel);

            CreateLabel(pnlLeft, "Hourly Rate ($):", 20, startY + (spacing * 3));
            txtRate = CreateTextBox(20, startY + (spacing * 3) + 25);
            pnlLeft.Controls.Add(txtRate);

            lblLoad = CreateLabel(pnlLeft, "Load Capacity (Tons):", 20, startY + (spacing * 4));
            lblLoad.Visible = false;
            txtLoad = CreateTextBox(20, startY + (spacing * 4) + 25);
            txtLoad.Visible = false;
            pnlLeft.Controls.Add(txtLoad);

            // Buttons
            int btnY = 420;
            btnAdd = CreateButton("ADD", Color.SeaGreen, 20, btnY);
            btnAdd.Click += BtnAdd_Click;
            pnlLeft.Controls.Add(btnAdd);

            btnUpdate = CreateButton("UPDATE", Color.Orange, 110, btnY);
            btnUpdate.Width = 80;
            btnUpdate.Click += BtnUpdate_Click;
            pnlLeft.Controls.Add(btnUpdate);

            btnDelete = CreateButton("DELETE", Color.Crimson, 200, btnY);
            btnDelete.Width = 80;
            btnDelete.Click += BtnDelete_Click;
            pnlLeft.Controls.Add(btnDelete);

            // --- 4. DATA GRID (Inside Body Panel) ---
            dgvVehicles = new DataGridView();
            dgvVehicles.Dock = DockStyle.Fill;
            dgvVehicles.BackgroundColor = Color.WhiteSmoke;
            dgvVehicles.BorderStyle = BorderStyle.None;
            dgvVehicles.ColumnHeadersHeight = 40;
            dgvVehicles.RowTemplate.Height = 35;
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.ReadOnly = true;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvVehicles.EnableHeadersVisualStyles = false;
            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvVehicles.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvVehicles.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;

            dgvVehicles.CellClick += DgvVehicles_CellClick;

            // Add Grid to Body Panel
            pnlBody.Controls.Add(dgvVehicles);

            // --- 5. THE FIX ---
            // Send pnlLeft to BACK so it docks FIRST (claiming the left edge).
            // Bring pnlBody to FRONT so it docks LAST (filling the remaining space).
            pnlLeft.SendToBack();
            pnlBody.BringToFront();
        }

        // --- HELPER METHODS ---
        private Label CreateLabel(Panel p, string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.ForeColor = Color.LightGray;
            l.Font = new Font("Segoe UI", 9);
            l.AutoSize = true;
            p.Controls.Add(l);
            return l;
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(250, 30);
            t.Font = new Font("Segoe UI", 11);
            return t;
        }

        private Button CreateButton(string text, Color color, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Location = new Point(x, y);
            btn.Size = new Size(80, 40);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // --- LOGIC ---
        private void LoadData()
        {
            dgvVehicles.DataSource = logic.GetVehicleList();
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isTruck = cmbType.Text == "Truck";
            lblLoad.Visible = isTruck;
            txtLoad.Visible = isTruck;
        }

        private void DgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];

                selectedVehicleId = Convert.ToInt32(row.Cells["VehicleId"].Value);
                txtPlate.Text = row.Cells["PlateNumber"].Value.ToString();
                txtModel.Text = row.Cells["ModelName"].Value.ToString();
                txtRate.Text = row.Cells["HourlyRate"].Value.ToString();
                cmbType.Text = row.Cells["VehicleType"].Value.ToString();

                if (cmbType.Text == "Truck" && row.Cells["LoadCapacity"].Value != DBNull.Value)
                {
                    txtLoad.Text = row.Cells["LoadCapacity"].Value.ToString();
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Vehicle v = CreateVehicleObject();
                if (v != null && logic.AddVehicle(v))
                {
                    MessageBox.Show("Saved Successfully!");
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Error: Could not save (Duplicate Plate?)");
                }
            }
            catch (Exception ex) { MessageBox.Show("Invalid Input: " + ex.Message); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId == 0) return;

            try
            {
                Vehicle v = CreateVehicleObject();
                if (v != null)
                {
                    v.VehicleId = selectedVehicleId;
                    if (logic.UpdateVehicle(v))
                    {
                        MessageBox.Show("Updated Successfully!");
                        LoadData();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Update Failed: " + ex.Message); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId == 0)
            {
                MessageBox.Show("Select a vehicle first.");
                return;
            }

            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                logic.RemoveVehicle(selectedVehicleId);
                LoadData();
                ClearForm();
            }
        }

        private Vehicle CreateVehicleObject()
        {
            string type = cmbType.Text;
            Vehicle v = null;

            if (type == "Car") v = new Car { NumberOfDoors = 4, HasAC = true };
            else if (type == "Bike") v = new Bike { HasHelmet = true };
            else if (type == "Truck") v = new Truck { LoadCapacity = decimal.Parse(txtLoad.Text) };
            else return null;

            v.PlateNumber = txtPlate.Text;
            v.ModelName = txtModel.Text;
            v.HourlyRate = decimal.Parse(txtRate.Text);
            v.DailyRate = v.HourlyRate * 10;
            v.VehicleType = type;

            return v;
        }

        private void ClearForm()
        {
            txtPlate.Clear();
            txtModel.Clear();
            txtRate.Clear();
            txtLoad.Clear();
            selectedVehicleId = 0;
            cmbType.SelectedIndex = -1;
        }
    }
}