using System;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.Models;

namespace ParkNRent.UI
{
    public class frmDashboard : Form
    {
        // Data
        private User currentUser;

        // UI Controls
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Label lblWelcome;
        private Label lblRole;

        // Navigation Buttons
        private Button btnVehicles;
        private Button btnRentals;
        private Button btnParking;
        private Button btnLogout;

        public frmDashboard(User user)
        {
            this.currentUser = user;

            // Form Settings
            this.Text = "Park 'N Rent - Dashboard";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            InitializeUI();
        }

        private void InitializeUI()
        {
            // 1. HEADER PANEL (Top Strip)
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 60;
            pnlHeader.BackColor = Color.White;
            this.Controls.Add(pnlHeader);

            lblWelcome = new Label();
            lblWelcome.Text = "Hello, " + currentUser.Username;
            lblWelcome.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(280, 15); // Offset to right of sidebar
            pnlHeader.Controls.Add(lblWelcome);

            lblRole = new Label();
            lblRole.Text = "Role: " + currentUser.Role;
            lblRole.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblRole.ForeColor = Color.Gray;
            lblRole.AutoSize = true;
            lblRole.Location = new Point(282, 40);
            pnlHeader.Controls.Add(lblRole);

            // 2. SIDEBAR PANEL (Left Navigation)
            pnlSidebar = new Panel();
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 250;
            pnlSidebar.BackColor = Color.FromArgb(6, 26, 67); // Dark Sidebar
            this.Controls.Add(pnlSidebar);

            // Sidebar Title
            Label lblBrand = new Label();
            lblBrand.Text = "PARK 'N RENT";
            lblBrand.ForeColor = Color.White;
            lblBrand.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBrand.Location = new Point(20, 20);
            lblBrand.AutoSize = true;
            pnlSidebar.Controls.Add(lblBrand);

            // 3. NAVIGATION BUTTONS
            int startY = 100;

            // Button: Manage Vehicles (ADMIN ONLY)
            if (currentUser.Role == "Admin")
            {
                btnVehicles = CreateNavButton("Manage Vehicles", startY);
                btnVehicles.Click += (s, e) => {
                    // We will create this form next
                    frmVehicles v = new frmVehicles();
                    v.ShowDialog();
                };
                pnlSidebar.Controls.Add(btnVehicles);
                startY += 60; // Move down for next button
            }

            // Button: Rentals
            btnRentals = CreateNavButton("Book a Rental", startY);
            btnRentals.Click += (s, e) => {
                frmBooking b = new frmBooking(currentUser);
                b.ShowDialog();
            };
            pnlSidebar.Controls.Add(btnRentals);
            startY += 60;

            // Button: Parking
            btnParking = CreateNavButton("Smart Parking", startY);
            btnParking.Click += (s, e) => {
                frmParking p = new frmParking();
                p.ShowDialog();
            };
            pnlSidebar.Controls.Add(btnParking);

            // Button: Logout (Bottom)
            btnLogout = new Button();
            btnLogout.Text = "LOGOUT";
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 50;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = Color.FromArgb(112, 0, 14);
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += (s, e) => { this.Close(); }; // Closes dashboard, returning to Login
            pnlSidebar.Controls.Add(btnLogout);

            // 4. MAIN CONTENT AREA (Instruction Text)
            Label lblHint = new Label();
            lblHint.Text = "Select an option from the sidebar to begin.";
            lblHint.Font = new Font("Segoe UI", 16);
            lblHint.ForeColor = Color.LightGray;
            lblHint.AutoSize = true;
            lblHint.Location = new Point(400, 250);
            this.Controls.Add(lblHint);
        }

        // Helper to make identical sidebar buttons
        private Button CreateNavButton(string text, int y)
        {
            Button btn = new Button();
            btn.Text = "  " + text; // Space for padding
            btn.Location = new Point(0, y);
            btn.Size = new Size(250, 50);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0); // Indent text
            btn.Cursor = Cursors.Hand;

            // Hover Effect
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(50, 50, 70);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;

            return btn;
        }
    }
}