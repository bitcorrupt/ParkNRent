using System;
using System.Drawing;
using System.Windows.Forms;
using ParkNRent.BL;
using ParkNRent.Models;

namespace ParkNRent.UI
{
    public class frmLogin : Form
    {
        // Define Controls programmatically
        private Label lblTitle;
        private Label lblSubTitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private LinkLabel lnkSignUp;
        private Label lblError;
        private Panel pnlLeft; // For design aesthetics

        public frmLogin()
        {
            // 1. Setup the Form itself
            this.Text = "Park 'N Rent - Login";
            this.Size = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // borderless for modern look
            this.BackColor = Color.White;

            InitializeUI();
        }

        private void InitializeUI()
        {
            // --- LEFT SIDE PANEL (Visuals) ---
            pnlLeft = new Panel();
            pnlLeft.Size = new Size(300, 450);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.BackColor = Color.FromArgb(6, 26, 67); // Nice Blue

            Label lblLogo = new Label();
            lblLogo.Text = "ParkNRent";
            lblLogo.Font = new Font("Segoe UI", 42, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(-3, 150);
            pnlLeft.Controls.Add(lblLogo);

            Label lblTagline = new Label();
            lblTagline.Text = "Drive. Park. Repeat.";
            lblTagline.Font = new Font("Segoe UI", 12, FontStyle.Italic);
            lblTagline.ForeColor = Color.WhiteSmoke;
            lblTagline.AutoSize = true;
            lblTagline.Location = new Point(50, 230);
            pnlLeft.Controls.Add(lblTagline);

            this.Controls.Add(pnlLeft);

            // --- RIGHT SIDE (Inputs) ---

            // Title
            lblTitle = new Label();
            lblTitle.Text = "Welcome Back";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(6, 26, 67);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(350, 50);
            this.Controls.Add(lblTitle);

            // Username Field
            Label lblUser = new Label();
            lblUser.Text = "Username:";
            lblUser.Font = new Font("Segoe UI", 10);
            lblUser.Location = new Point(350, 120);
            this.Controls.Add(lblUser);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(350, 145);
            txtUsername.Size = new Size(300, 30);
            txtUsername.Font = new Font("Segoe UI", 12);
            this.Controls.Add(txtUsername);

            // Password Field
            Label lblPass = new Label();
            lblPass.Text = "Password:";
            lblPass.Font = new Font("Segoe UI", 10);
            lblPass.Location = new Point(350, 190);
            this.Controls.Add(lblPass);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(350, 215);
            txtPassword.Size = new Size(300, 30);
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.PasswordChar = '•'; // Mask password
            this.Controls.Add(txtPassword);

            // Error Label
            lblError = new Label();
            lblError.Text = "";
            lblError.ForeColor = Color.Red;
            lblError.AutoSize = true;
            lblError.Location = new Point(350, 255);
            this.Controls.Add(lblError);

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.BackColor = Color.FromArgb(6, 26, 67);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.Size = new Size(140, 40);
            btnLogin.Location = new Point(350, 290);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += new EventHandler(BtnLogin_Click); // Attach Event
            this.Controls.Add(btnLogin);

            // Exit Button
            btnExit = new Button();
            btnExit.Text = "EXIT";
            btnExit.BackColor = Color.FromArgb(112, 0, 14);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExit.Size = new Size(140, 40);
            btnExit.Location = new Point(510, 290);
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += (s, e) => Application.Exit(); // Simple Lambda for exit
            this.Controls.Add(btnExit);

            // Sign Up Link
            lnkSignUp = new LinkLabel();
            lnkSignUp.Text = "Don't have an account? Sign Up";
            lnkSignUp.AutoSize = true;
            lnkSignUp.Location = new Point(410, 350);
            lnkSignUp.Font = new Font("Segoe UI", 9);
            lnkSignUp.LinkClicked += new LinkLabelLinkClickedEventHandler(LnkSignUp_Click);
            this.Controls.Add(lnkSignUp);
        }

        // --- EVENTS & LOGIC ---

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            UserBL logic = new UserBL();
            User validUser = logic.Login(user, pass);

            if (validUser != null)
            {
                this.Hide();
                // We will create this form in the next step
                frmDashboard dashboard = new frmDashboard(validUser);
                dashboard.ShowDialog();
                this.Show(); // Show login again if dashboard closes
                txtPassword.Clear();
                lblError.Text = "";
            }
            else
            {
                lblError.Text = "Invalid credentials. Please try again.";
            }
        }

        private void LnkSignUp_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            // We will create this form in step 3
            frmSignUp signUp = new frmSignUp();
            signUp.ShowDialog();
            this.Show();
        }
    }
}