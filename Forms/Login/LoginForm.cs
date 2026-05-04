using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;

        public LoginForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(26, 43, 74);
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise - Login";

            Panel card = new Panel();
            card.Size = new Size(380, 420);
            card.BackColor = Color.White;
            card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );

            Label lblLogo = new Label();
            lblLogo.Text = "LendWise";
            lblLogo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(26, 43, 74);
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point((card.Width - 120) / 2, 40);

            Label lblTagline = new Label();
            lblTagline.Text = "MSME Financing";
            lblTagline.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblTagline.ForeColor = Color.Gray;
            lblTagline.AutoSize = true;
            lblTagline.Location = new Point((card.Width - 100) / 2, 80);

            Label lblEmail = new Label();
            lblEmail.Text = "Username";
            lblEmail.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblEmail.ForeColor = Color.FromArgb(60, 60, 60);
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(40, 130);

            txtEmail = new TextBox();
            txtEmail.Size = new Size(300, 35);
            txtEmail.Location = new Point(40, 152);
            txtEmail.Font = new Font("Segoe UI", 10);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;

            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblPassword.ForeColor = Color.FromArgb(60, 60, 60);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(40, 200);

            txtPassword = new TextBox();
            txtPassword.Size = new Size(300, 35);
            txtPassword.Location = new Point(40, 222);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '●';

            Button btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.Size = new Size(300, 42);
            btnLogin.Location = new Point(40, 290);
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e);
            };

            LinkLabel lnkForgot = new LinkLabel();
            lnkForgot.Text = "Forgot password?";
            lnkForgot.Font = new Font("Segoe UI", 9);
            lnkForgot.Location = new Point(40, 348);
            lnkForgot.AutoSize = true;
            lnkForgot.LinkColor = Color.FromArgb(37, 99, 235);

            card.Controls.Add(lblLogo);
            card.Controls.Add(lblTagline);
            card.Controls.Add(lblEmail);
            card.Controls.Add(txtEmail);
            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);
            card.Controls.Add(btnLogin);
            card.Controls.Add(lnkForgot);

            this.Controls.Add(card);
        }

        private string HashSHA256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = HashSHA256(password);

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── STEP 1: Get user by username ──────────────────────────────
                    string query = @"
                        SELECT
                            u.UserID,
                            u.FirstName,
                            u.LastName,
                            u.Role,
                            u.Status,
                            u.Password,
                            m.MSMEID,
                            m.Tier,
                            m.CompanyName
                        FROM Users u
                        LEFT JOIN UserMSME um ON u.UserID = um.UserID
                        LEFT JOIN MSME m      ON um.MSMEID = m.MSMEID
                        WHERE u.Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.",
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string storedPassword = reader["Password"].ToString();
                            string status = reader["Status"].ToString();

                            bool isMatch = false;
                            bool needsUpgrade = false;

                            // ── STEP 2: Check hash match ──────────────────────────
                            if (storedPassword == hashedPassword)
                                isMatch = true;
                            // ── STEP 3: Check plaintext match (legacy) ────────────
                            else if (storedPassword == password)
                            { isMatch = true; needsUpgrade = true; }

                            if (!isMatch)
                            {
                                MessageBox.Show("Invalid username or password.",
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // ── STEP 4: Read all fields BEFORE closing reader ──────
                            int userID = Convert.ToInt32(reader["UserID"]);
                            string role = reader["Role"].ToString();
                            string firstName = reader["FirstName"].ToString();
                            string lastName = reader["LastName"].ToString();
                            string tier = reader["Tier"] == DBNull.Value ? "None" : reader["Tier"].ToString();
                            string companyName = reader["CompanyName"] == DBNull.Value ? "LendWise" : reader["CompanyName"].ToString();
                            int msmeID = reader["MSMEID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MSMEID"]);

                            reader.Close();

                            // ── STEP 5: Upgrade plaintext → hashed if needed ───────
                            if (needsUpgrade)
                            {
                                using (SqlCommand updateCmd = new SqlCommand(
                                    "UPDATE Users SET Password = @NewHash WHERE Username = @Username", conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@NewHash", hashedPassword);
                                    updateCmd.Parameters.AddWithValue("@Username", username);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            // ── STEP 6: Update LastLogin ───────────────────────────
                            using (SqlCommand updateLogin = new SqlCommand(
                                "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UID", conn))
                            {
                                updateLogin.Parameters.AddWithValue("@UID", userID);
                                updateLogin.ExecuteNonQuery();
                            }

                            // ── STEP 7: Check status ───────────────────────────────
                            if (status != "Active")
                            {
                                MessageBox.Show(
                                    "Your account is inactive. Please contact your administrator.",
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            // ── STEP 8: Route to correct form ──────────────────────
                            Program.LoggedInUserID = userID;  // ← add this
                            this.Hide();

                            if (role == "SuperAdmin")
                                new SuperAdminForm(firstName, lastName).Show();
                            else if (role == "Admin")
                                new AdminForm(firstName, lastName, tier, companyName, msmeID).Show();
                            else if (role == "Manager")
                                new ManagerForm(firstName, lastName, tier, companyName, msmeID).Show(); // -- Add userID later when working loan management in manager side --
                            else if (role == "Employee")
                                new EmployeeForm(firstName, lastName, tier, companyName, msmeID, userID).Show();
                            else
                            {
                                this.Show();
                                MessageBox.Show($"Unknown role \"{role}\".",
                                    "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}