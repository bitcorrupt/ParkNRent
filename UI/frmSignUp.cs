using System;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.BL;
using ParkNRent.Models;

namespace ParkNRent.UI
{
    public class frmSignUp : Form
    {
        // UI Controls
        private ComboBox cmbRole;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnRegister;
        private Button btnBack;

        // Dynamic Panels for specific roles
        private Panel pnlDynamicArea;

        // Specific Input References (to grab data later)
        private TextBox txtLicense;
        private TextBox txtWallet;
        private TextBox txtShift;
        private TextBox txtCategory;
        private TextBox txtExperience;

        public frmSignUp()
        {
            this.Text = "Park 'N Rent - New Account";
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.WhiteSmoke;

            InitializeUI();

            // Default selection
            cmbRole.SelectedIndex = 0;
        }

        private void InitializeUI()
        {
            // --- HEADER ---
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 80;
            pnlHeader.BackColor = Color.FromArgb(41, 128, 185);

            Label lblTitle = new Label();
            lblTitle.Text = "Create Account";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(140, 20);
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // --- COMMON FIELDS ---
            int startY = 110;
            int spacing = 60;

            // Role Selection
            CreateLabel("Select Role:", 50, startY);
            cmbRole = new ComboBox();
            cmbRole.Items.AddRange(new string[] { "Customer", "Admin", "Chauffeur" });
            cmbRole.Location = new Point(50, startY + 25);
            cmbRole.Size = new Size(400, 30);
            cmbRole.Font = new Font("Segoe UI", 11);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;
            this.Controls.Add(cmbRole);

            // Username
            CreateLabel("Username:", 50, startY + spacing);
            txtUsername = CreateTextBox(50, startY + spacing + 25);
            this.Controls.Add(txtUsername);

            // Password
            CreateLabel("Password:", 50, startY + (spacing * 2));
            txtPassword = CreateTextBox(50, startY + (spacing * 2) + 25);
            txtPassword.PasswordChar = '•';
            this.Controls.Add(txtPassword);

            // --- DYNAMIC AREA (Where the magic happens) ---
            pnlDynamicArea = new Panel();
            pnlDynamicArea.Location = new Point(50, startY + (spacing * 3));
            pnlDynamicArea.Size = new Size(400, 150);
            pnlDynamicArea.BackColor = Color.Transparent;
            this.Controls.Add(pnlDynamicArea);

            // --- BUTTONS ---
            btnRegister = new Button();
            btnRegister.Text = "REGISTER";
            btnRegister.BackColor = Color.SeaGreen;
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnRegister.Size = new Size(400, 45);
            btnRegister.Location = new Point(50, 530);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);

            btnBack = new Button();
            btnBack.Text = "Cancel";
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Size = new Size(400, 30);
            btnBack.Location = new Point(50, 585);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        // --- HELPER METHODS TO CREATE CONTROLS FAST ---
        private void CreateLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            l.ForeColor = Color.Gray;
            l.AutoSize = true;
            this.Controls.Add(l);
        }

        private TextBox CreateTextBox(int x, int y)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(400, 30);
            t.Font = new Font("Segoe UI", 11);
            return t;
        }

        // --- LOGIC: CHANGE FIELDS BASED ON ROLE ---
        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlDynamicArea.Controls.Clear();
            string role = cmbRole.Text;

            if (role == "Customer")
            {
                // License Field
                Label lblLic = new Label { Text = "License Number:", Location = new Point(0, 0), AutoSize = true, Font = new Font("Segoe UI", 10) };
                txtLicense = new TextBox { Location = new Point(0, 25), Size = new Size(400, 30), Font = new Font("Segoe UI", 11) };

                // Wallet Field
                Label lblWal = new Label { Text = "Initial Wallet Deposit ($):", Location = new Point(0, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };
                txtWallet = new TextBox { Location = new Point(0, 85), Size = new Size(400, 30), Font = new Font("Segoe UI", 11) };

                pnlDynamicArea.Controls.Add(lblLic);
                pnlDynamicArea.Controls.Add(txtLicense);
                pnlDynamicArea.Controls.Add(lblWal);
                pnlDynamicArea.Controls.Add(txtWallet);
            }
            else if (role == "Admin")
            {
                // Shift Field
                Label lblShift = new Label { Text = "Shift Details (e.g. Morning/Night):", Location = new Point(0, 0), AutoSize = true, Font = new Font("Segoe UI", 10) };
                txtShift = new TextBox { Location = new Point(0, 25), Size = new Size(400, 30), Font = new Font("Segoe UI", 11) };

                pnlDynamicArea.Controls.Add(lblShift);
                pnlDynamicArea.Controls.Add(txtShift);
            }
            else if (role == "Chauffeur")
            {
                // Category
                Label lblCat = new Label { Text = "License Category (LTV/HTV):", Location = new Point(0, 0), AutoSize = true, Font = new Font("Segoe UI", 10) };
                txtCategory = new TextBox { Location = new Point(0, 25), Size = new Size(400, 30), Font = new Font("Segoe UI", 11) };

                // Experience
                Label lblExp = new Label { Text = "Years of Experience:", Location = new Point(0, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };
                txtExperience = new TextBox { Location = new Point(0, 85), Size = new Size(400, 30), Font = new Font("Segoe UI", 11) };

                pnlDynamicArea.Controls.Add(lblCat);
                pnlDynamicArea.Controls.Add(txtCategory);
                pnlDynamicArea.Controls.Add(lblExp);
                pnlDynamicArea.Controls.Add(txtExperience);
            }
        }

        // --- REGISTRATION LOGIC ---
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string role = cmbRole.Text;
                User newUser = null;

                // Polymorphism: Create the correct child object
                if (role == "Customer")
                {
                    Customer c = new Customer();
                    c.LicenseNumber = txtLicense.Text;
                    c.WalletBalance = decimal.Parse(txtWallet.Text);
                    newUser = c;
                }
                else if (role == "Admin")
                {
                    Admin a = new Admin();
                    a.ShiftDetails = txtShift.Text;
                    newUser = a;
                }
                else if (role == "Chauffeur")
                {
                    Chauffeur ch = new Chauffeur();
                    ch.LicenseCategory = txtCategory.Text;
                    ch.ExperienceYears = int.Parse(txtExperience.Text);
                    newUser = ch;
                }

                // Common Data
                newUser.Username = txtUsername.Text;
                newUser.Password = txtPassword.Text;
                newUser.Role = role;

                // Send to BL
                UserBL logic = new UserBL();
                if (logic.SignUp(newUser))
                {
                    MessageBox.Show("Registration Successful! Please Login.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Registration Failed. Username might be taken.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\nCheck your inputs (numbers/dates).");
            }
        }
    }
}