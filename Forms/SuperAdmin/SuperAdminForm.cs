using System;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class SuperAdminForm : Form
    {
        private string userLastName;
       // ── Core fields ────────────────────────────────────────────────────────────
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;

        // ── Per-module references ──────────────────────────────────────────────────
        private DataGridView dgvUsers;
        private TextBox txtUserSearch;

        private DataGridView dgvMSME;
        private TextBox txtMSMESearch;

        // ═══════════════════════════════════════════════════════════════════════════
        // CONSTRUCTOR & SHELL
        // ═══════════════════════════════════════════════════════════════════════════

        public SuperAdminForm(string firstName, string lastName)
        {
            InitializeComponent();
            userFirstName = firstName;
            userLastName = lastName;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise ERP - Super Admin";
            this.BackColor = Color.FromArgb(245, 245, 245);
            BuildSidebar();
            BuildContentPanel();

            ActivateSidebarButton("Dashboard");
            LoadContent("Dashboard");
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // SIDEBAR
        // ═══════════════════════════════════════════════════════════════════════════

        private void BuildSidebar()
        {
            sidebar = new Panel();
            sidebar.Size = new Size(220, 768);
            sidebar.Location = new Point(0, 0);
            sidebar.BackColor = Color.FromArgb(45, 45, 45);

            Panel logoPanel = new Panel();
            logoPanel.Size = new Size(220, 70);
            logoPanel.Location = new Point(0, 0);
            logoPanel.BackColor = Color.FromArgb(35, 35, 35);

            Label lblLogo = new Label();
            lblLogo.Text = "LendWise";
            lblLogo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(16, 14);

            Label lblTagline = new Label();
            lblTagline.Text = "MSME Financing";
            lblTagline.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            lblTagline.ForeColor = Color.FromArgb(180, 180, 180);
            lblTagline.AutoSize = true;
            lblTagline.Location = new Point(16, 38);

            logoPanel.Controls.Add(lblLogo);
            logoPanel.Controls.Add(lblTagline);
            sidebar.Controls.Add(logoPanel);

            Panel navClip = new Panel();
            navClip.Size = new Size(220, 698);
            navClip.Location = new Point(0, 70);
            navClip.BackColor = Color.FromArgb(45, 45, 45);
            navClip.AutoScroll = false;

            Panel navPanel = new Panel();
            navPanel.AutoSize = false;
            navPanel.BackColor = Color.FromArgb(45, 45, 45);
            navPanel.Location = new Point(0, 0);

            int navY = 10;

            navY = AddCategoryHeader(navPanel, "OVERVIEW", navY);
            navY = AddNavButton(navPanel, "Dashboard", navY, "Dashboard");

            navY = AddCategoryHeader(navPanel, "SYSTEM MANAGEMENT", navY);
            navY = AddNavButton(navPanel, "MSME Management", navY, "MSMEManagement");
            navY = AddNavButton(navPanel, "User Management", navY, "UserManagement");

            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Product Config", navY, "LoanProductConfig");

            navY = AddCategoryHeader(navPanel, "ACCOUNT", navY);
            navY = AddNavButton(navPanel, "Logout", navY, "Logout");

            int totalNavHeight = navY + 30;
            navPanel.Size = new Size(203, totalNavHeight);

            VScrollBar vScroll = new VScrollBar();
            vScroll.Size = new Size(17, 698);
            vScroll.Location = new Point(203, 0);
            vScroll.Minimum = 0;
            vScroll.Maximum = Math.Max(0, totalNavHeight - 698 + vScroll.LargeChange - 1);
            vScroll.SmallChange = 36;
            vScroll.LargeChange = 100;
            vScroll.Scroll += (s, e) => { navPanel.Location = new Point(0, -e.NewValue); };

            navClip.MouseWheel += (s, e) =>
            {
                int newVal = Math.Max(vScroll.Minimum,
                             Math.Min(vScroll.Maximum, vScroll.Value - e.Delta / 3));
                vScroll.Value = newVal;
                navPanel.Location = new Point(0, -newVal);
            };

            navClip.Controls.Add(navPanel);
            navClip.Controls.Add(vScroll);
            sidebar.Controls.Add(navClip);
            this.Controls.Add(sidebar);
        }

        private int AddCategoryHeader(Panel parent, string title, int y)
        {
            Label lbl = new Label();
            lbl.Text = title;
            lbl.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(140, 140, 140);
            lbl.AutoSize = false;
            lbl.Size = new Size(200, 24);
            lbl.Location = new Point(12, y + 8);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(lbl);
            return y + 34;
        }

        private int AddNavButton(Panel parent, string text, int y, string tag)
        {
            Button btn = new Button();
            btn.Text = "  " + text;
            btn.Size = new Size(203, 36);
            btn.Location = new Point(0, y);
            btn.BackColor = Color.FromArgb(45, 45, 45);
            btn.ForeColor = Color.FromArgb(210, 210, 210);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
            btn.Tag = tag;
            btn.Click += NavButton_Click;
            parent.Controls.Add(btn);
            return y + 36;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // CONTENT PANEL & HEADER
        // ═══════════════════════════════════════════════════════════════════════════

        private void BuildContentPanel()
        {
            Panel header = new Panel();
            header.Size = new Size(1146, 50);
            header.Location = new Point(220, 0);
            header.BackColor = Color.White;

            Label lblHeader = new Label();
            lblHeader.Text = "LendWise Finance ERP System";
            lblHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(45, 45, 45);
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 14);

            Label lblUser = new Label();
            lblUser.Text = userFirstName + " " + userLastName + "  |  Super Admin";
            lblUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(850, 16);

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblUser);
            this.Controls.Add(header);

            contentPanel = new Panel();
            contentPanel.Size = new Size(1146, 718);
            contentPanel.Location = new Point(220, 50);
            contentPanel.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(contentPanel);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // SIDEBAR ACTIVATION HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private void ActivateSidebarButton(string tag)
        {
            Button match = FindNavButton(sidebar, tag);
            if (match == null) return;

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(45, 45, 45);
                activeButton.ForeColor = Color.FromArgb(210, 210, 210);
            }

            match.BackColor = Color.FromArgb(37, 99, 235);
            match.ForeColor = Color.White;
            activeButton = match;
        }

        private Button FindNavButton(Control parent, string tag)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn && btn.Tag?.ToString() == tag)
                    return btn;
                Button found = FindNavButton(ctrl, tag);
                if (found != null) return found;
            }
            return null;
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Tag.ToString() == "Logout")
            {
                BtnLogout_Click(sender, e);
                return;
            }
            ActivateSidebarButton(btn.Tag.ToString());
            LoadContent(btn.Tag.ToString());
        }

        private void LoadContent(string module)
        {
            contentPanel.Controls.Clear();
            dgvUsers = null; txtUserSearch = null;
            dgvMSME = null; txtMSMESearch = null;

            switch (module)
            {
                case "Dashboard": LoadDashboard(); break;
                case "MSMEManagement": LoadMSMEManagement(); break;
                case "UserManagement": LoadUserManagement(); break;
                case "LoanProductConfig": LoadLoanProductConfig(); break;
                default:
                    Label lbl = new Label();
                    lbl.Text = module + " — coming soon";
                    lbl.Font = new Font("Segoe UI", 14, FontStyle.Regular);
                    lbl.ForeColor = Color.FromArgb(120, 120, 120);
                    lbl.AutoSize = true;
                    lbl.Location = new Point(40, 40);
                    contentPanel.Controls.Add(lbl);
                    break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DASHBOARD MODULE
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadDashboard()
        {
            AddPageTitle(
                "System Dashboard",
                "Platform overview  —  " + DateTime.Now.ToString("dddd, MMMM d, yyyy  hh:mm tt"));

            // ── KPI Cards: platform-level counts ─────────────────────────────────
            string[] kpiTitles = {
                "Total MSMEs",
                "Active Users",
                "Loan Products",
                "New MSMEs This Month"
            };
            Color[] kpiColors = {
                Color.FromArgb(37,  99,  235),
                Color.FromArgb(16,  185, 129),
                Color.FromArgb(245, 158,  11),
                Color.FromArgb(139,  92, 246)
            };

            Label[] kpiValues = BuildSummaryCards(kpiTitles, kpiColors, y: 78);

            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Total MSMEs
                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.MSME", conn))
                        kpiValues[0].Text = ((int)cmd.ExecuteScalar()).ToString("N0");

                    // Active Users (all roles)
                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Users WHERE Status = 'Active'", conn))
                        kpiValues[1].Text = ((int)cmd.ExecuteScalar()).ToString("N0");

                    // Active Loan Products
                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.LoanProduct WHERE Status = 'Active'", conn))
                        kpiValues[2].Text = ((int)cmd.ExecuteScalar()).ToString("N0");

                    // New MSMEs this month
                    using (var cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.MSME
                          WHERE MONTH(CreatedAt) = MONTH(GETDATE())
                            AND YEAR(CreatedAt)  = YEAR(GETDATE())", conn))
                        kpiValues[3].Text = ((int)cmd.ExecuteScalar()).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                foreach (var lbl in kpiValues) lbl.Text = "—";
                ShowDbError(ex);
            }

            int sectionY = 200;

            // ── Left: Recently Registered MSMEs ───────────────────────────────────
            contentPanel.Controls.Add(new Label
            {
                Text = "Recently Registered MSMEs",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, sectionY)
            });

            DataGridView dgvMsmes = BuildDataGrid(
                new Point(30, sectionY + 28),
                new Size(670, 200));

            dgvMsmes.Columns.Add("Company", "Company Name");
            dgvMsmes.Columns.Add("Tier", "Tier");
            dgvMsmes.Columns.Add("Status", "Status");
            dgvMsmes.Columns.Add("Email", "Contact Email");
            dgvMsmes.Columns.Add("Registered", "Registered On");

            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        @"SELECT TOP 10
                            CompanyName,
                            Tier,
                            Status,
                            ContactEmail,
                            CreatedAt
                          FROM dbo.MSME
                          ORDER BY CreatedAt DESC", conn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            dgvMsmes.Rows.Add(
                                rdr["CompanyName"].ToString(),
                                rdr["Tier"].ToString(),
                                rdr["Status"].ToString(),
                                rdr["ContactEmail"] == DBNull.Value ? "—" : rdr["ContactEmail"].ToString(),
                                Convert.ToDateTime(rdr["CreatedAt"]).ToString("MMM d, yyyy"));
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            // Color-code Tier column
            dgvMsmes.CellFormatting += (s, ev) =>
            {
                if (ev.ColumnIndex != dgvMsmes.Columns["Tier"].Index || ev.Value == null) return;
                ev.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                switch (ev.Value.ToString())
                {
                    case "Micro": ev.CellStyle.ForeColor = Color.FromArgb(100, 116, 139); break;
                    case "Small": ev.CellStyle.ForeColor = Color.FromArgb(37, 99, 235); break;
                    case "Medium": ev.CellStyle.ForeColor = Color.FromArgb(124, 58, 237); break;
                }
            };

            contentPanel.Controls.Add(dgvMsmes);

            // ── Right: Quick Actions ──────────────────────────────────────────────
            contentPanel.Controls.Add(new Label
            {
                Text = "Quick Actions",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(726, sectionY)
            });

            var quickActions = new (string Label, string TargetTag)[]
            {
                ("🏢  Manage MSMEs",          "MSMEManagement"),
                ("👥  Manage Users",           "UserManagement"),
                ("📋  Configure Loan Products","LoanProductConfig"),
            };

            for (int i = 0; i < quickActions.Length; i++)
            {
                string targetTag = quickActions[i].TargetTag;
                Button btnQ = new Button();
                btnQ.Text = quickActions[i].Label;
                btnQ.Size = new Size(370, 40);
                btnQ.Location = new Point(726, sectionY + 28 + i * 48);
                btnQ.BackColor = Color.White;
                btnQ.ForeColor = Color.FromArgb(37, 99, 235);
                btnQ.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                btnQ.FlatStyle = FlatStyle.Flat;
                btnQ.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
                btnQ.FlatAppearance.BorderSize = 1;
                btnQ.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
                btnQ.TextAlign = ContentAlignment.MiddleLeft;
                btnQ.Padding = new Padding(12, 0, 0, 0);
                btnQ.Cursor = Cursors.Hand;
                btnQ.Click += (s, e) => { ActivateSidebarButton(targetTag); LoadContent(targetTag); };
                contentPanel.Controls.Add(btnQ);
            }

            // ── Platform Summary stat cards ───────────────────────────────────────
            int statY = sectionY + 248;

            contentPanel.Controls.Add(new Label
            {
                Text = "Platform Summary",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, statY)
            });

            string microCount = "—";
            string smallCount = "—";
            string mediumCount = "—";
            string inactiveUsers = "—";

            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.MSME WHERE Tier = 'Micro'", conn))
                        microCount = ((int)cmd.ExecuteScalar()).ToString();

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.MSME WHERE Tier = 'Small'", conn))
                        smallCount = ((int)cmd.ExecuteScalar()).ToString();

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.MSME WHERE Tier = 'Medium'", conn))
                        mediumCount = ((int)cmd.ExecuteScalar()).ToString();

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Users WHERE Status = 'Inactive'", conn))
                        inactiveUsers = ((int)cmd.ExecuteScalar()).ToString();
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            var summaryStats = new (string Label, string Value)[]
            {
                ("Micro Tier MSMEs",   microCount),
                ("Small Tier MSMEs",   smallCount),
                ("Medium Tier MSMEs",  mediumCount),
                ("Inactive Users",     inactiveUsers),
            };

            int scW = 248, scH = 72, scGap = 18;
            for (int i = 0; i < summaryStats.Length; i++)
            {
                contentPanel.Controls.Add(
                    MakeDashStatCard(
                        new Point(30 + i * (scW + scGap), statY + 28),
                        new Size(scW, scH),
                        summaryStats[i].Label,
                        summaryStats[i].Value));
            }

            // ── Info Banner ───────────────────────────────────────────────────────
            int bannerY = statY + 116;

            Panel banner = new Panel();
            banner.Size = new Size(1086, 48);
            banner.Location = new Point(30, bannerY);
            banner.BackColor = Color.FromArgb(239, 246, 255);

            Panel accentBar = new Panel();
            accentBar.Size = new Size(4, 48);
            accentBar.Location = new Point(0, 0);
            accentBar.BackColor = Color.FromArgb(37, 99, 235);
            banner.Controls.Add(accentBar);

            Label lblInfo = new Label();
            lblInfo.Text = $"Logged in as  ·  {userFirstName} {userLastName}  ·  Super Admin  ·  {DateTime.Now:MMM dd, yyyy  hh:mm tt}";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblInfo.ForeColor = Color.FromArgb(37, 99, 235);
            lblInfo.AutoSize = false;
            lblInfo.Size = new Size(1060, 48);
            lblInfo.Location = new Point(16, 0);
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            banner.Controls.Add(lblInfo);

            contentPanel.Controls.Add(banner);
        }

        private Panel MakeDashStatCard(Point loc, Size size, string label, string value)
        {
            Panel card = new Panel();
            card.Location = loc;
            card.Size = size;
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
                e.Graphics.DrawRectangle(
                    new Pen(Color.FromArgb(225, 225, 225), 1),
                    0, 0, card.Width - 1, card.Height - 1);

            card.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                AutoSize = true,
                Location = new Point(14, 8)
            });
            card.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(130, 130, 130),
                AutoSize = true,
                Location = new Point(14, 38)
            });

            return card;
        }
    }
}