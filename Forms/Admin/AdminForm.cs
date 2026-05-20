using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm : Form
    {
       // ── Core fields ────────────────────────────────────────────────────────────
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;
        private string userLastName;
        private string userTier;
        private string userCompany;
        private int userMSMEID;

        // ── Per-module references ──────────────────────────────────────────────────
        private DataGridView dgvUsers;
        private TextBox txtUserSearch;

        // ── Header user label (updated after a tier upgrade) ──────────────────────
        private Label lblHeaderUser;

        // ═══════════════════════════════════════════════════════════════════════════
        // CONSTRUCTOR & SHELL
        // ═══════════════════════════════════════════════════════════════════════════

        public AdminForm(string firstName, string lastName, string tier, string company, int msmeID = 0)
        {
            InitializeComponent();
            userFirstName = firstName;
            userLastName = lastName;
            userTier = tier;
            userCompany = company;
            userMSMEID = msmeID;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise ERP - Admin";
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
            navY = AddNavButton(navPanel, "User Management", navY, "UserManagement");

            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Product Config", navY, "LoanProductConfig");

            navY = AddCategoryHeader(navPanel, "REPORTS & COMPLIANCE", navY);
            navY = AddNavButton(navPanel, "Generate Reports", navY, "GenerateReports");

            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddNavButton(navPanel, "Regulatory Reporting", navY, "RegulatoryReporting");
                navY = AddNavButton(navPanel, "Audit Trail", navY, "AuditTrail");
            }

            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "HR & ADMINISTRATION", navY);
                navY = AddNavButton(navPanel, "Payroll", navY, "Payroll");
            }

            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "Tax Management", navY, "TaxManagement");

            if (userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "ANALYTICS", navY);
                navY = AddNavButton(navPanel, "Analytics Dashboard", navY, "AnalyticsDashboard");
            }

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

            lblHeaderUser = new Label();
            lblHeaderUser.Text = userFirstName + " " + userLastName +
                                     "  |  Admin  |  " + userCompany + "  |  " + userTier;
            lblHeaderUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblHeaderUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblHeaderUser.AutoSize = true;
            lblHeaderUser.Location = new Point(620, 16);

            Button btnUpgrade = new Button();
            btnUpgrade.Text = "⬆  Upgrade Tier";
            btnUpgrade.Size = new Size(130, 30);
            btnUpgrade.Location = new Point(994, 10);
            btnUpgrade.BackColor = Color.FromArgb(37, 99, 235);
            btnUpgrade.ForeColor = Color.White;
            btnUpgrade.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnUpgrade.FlatStyle = FlatStyle.Flat;
            btnUpgrade.FlatAppearance.BorderSize = 0;
            btnUpgrade.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnUpgrade.Cursor = Cursors.Hand;
            btnUpgrade.Click += (s, e) => ShowUpgradeModal();

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblHeaderUser);
            header.Controls.Add(btnUpgrade);
            this.Controls.Add(header);

            contentPanel = new Panel();
            contentPanel.Size = new Size(1146, 718);
            contentPanel.Location = new Point(220, 50);
            contentPanel.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(contentPanel);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // UPGRADE TIER MODAL
        // ═══════════════════════════════════════════════════════════════════════════

        private void ShowUpgradeModal()
        {
            Form modal = new Form();
            modal.Text = "Upgrade Your MSME Tier — LendWise";
            modal.Size = new Size(860, 600);
            modal.StartPosition = FormStartPosition.CenterParent;
            modal.FormBorderStyle = FormBorderStyle.FixedDialog;
            modal.MaximizeBox = false;
            modal.MinimizeBox = false;
            modal.BackColor = Color.FromArgb(245, 247, 250);
            modal.Font = new Font("Segoe UI", 9);

            Panel modalHeader = new Panel();
            modalHeader.Size = new Size(860, 90);
            modalHeader.Location = new Point(0, 0);
            modalHeader.BackColor = Color.FromArgb(30, 30, 40);

            Label lblModalTitle = new Label();
            lblModalTitle.Text = "Upgrade Your MSME Tier";
            lblModalTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblModalTitle.ForeColor = Color.White;
            lblModalTitle.AutoSize = true;
            lblModalTitle.Location = new Point(36, 18);

            Label lblModalSub = new Label();
            lblModalSub.Text = "Choose the plan that fits your business — unlock more features as you grow.";
            lblModalSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblModalSub.ForeColor = Color.FromArgb(170, 180, 200);
            lblModalSub.AutoSize = true;
            lblModalSub.Location = new Point(38, 50);

            modalHeader.Controls.Add(lblModalTitle);
            modalHeader.Controls.Add(lblModalSub);
            modal.Controls.Add(modalHeader);

            var tiers = new (string Name, string Tag, string Price, string[] Features, Color Accent)[]
            {
                (
                    "Micro",
                    "Just getting started",
                    "Free",
                    new[] {
                        "✓  Up to 50 borrower records",
                        "✓  Basic loan tracking",
                        "✓  Generate basic reports",
                        "✓  Single admin account",
                        "✗  Regulatory reporting",
                        "✗  Payroll module",
                        "✗  Audit trail",
                        "✗  Analytics dashboard",
                    },
                    Color.FromArgb(100, 116, 139)
                ),
                (
                    "Small",
                    "Growing businesses",
                    "₱ 1,499 / mo",
                    new[] {
                        "✓  Up to 500 borrower records",
                        "✓  Full loan operations",
                        "✓  Generate & export reports",
                        "✓  Up to 5 admin accounts",
                        "✓  Regulatory reporting",
                        "✓  Payroll module",
                        "✓  Audit trail",
                        "✗  Analytics dashboard",
                    },
                    Color.FromArgb(37, 99, 235)
                ),
                (
                    "Medium",
                    "Established enterprises",
                    "₱ 3,999 / mo",
                    new[] {
                        "✓  Unlimited borrower records",
                        "✓  Full loan operations",
                        "✓  Generate & export reports",
                        "✓  Unlimited admin accounts",
                        "✓  Regulatory reporting",
                        "✓  Payroll module",
                        "✓  Audit trail",
                        "✓  Analytics dashboard",
                    },
                    Color.FromArgb(124, 58, 237)
                ),
            };

            int cardX = 28, cardY = 108, cardW = 254, cardH = 408, cardGap = 16;

            for (int i = 0; i < tiers.Length; i++)
            {
                var t = tiers[i];
                bool isCurrent = t.Name == userTier;
                bool isLower = TierRank(t.Name) < TierRank(userTier);

                Panel card = new Panel();
                card.Size = new Size(cardW, cardH);
                card.Location = new Point(cardX + i * (cardW + cardGap), cardY);
                card.BackColor = isCurrent ? Color.FromArgb(30, 30, 40) : Color.White;

                Panel topBar = new Panel();
                topBar.Size = new Size(cardW, 5);
                topBar.Location = new Point(0, 0);
                topBar.BackColor = isLower ? Color.FromArgb(180, 180, 180) : t.Accent;
                card.Controls.Add(topBar);

                if (isCurrent)
                {
                    Label badge = new Label();
                    badge.Text = "● CURRENT PLAN";
                    badge.Font = new Font("Segoe UI", 7, FontStyle.Bold);
                    badge.ForeColor = t.Accent;
                    badge.AutoSize = true;
                    badge.Location = new Point(16, 18);
                    card.Controls.Add(badge);
                }

                Label lblName = new Label();
                lblName.Text = t.Name.ToUpper();
                lblName.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblName.ForeColor = isCurrent ? Color.White
                                  : isLower ? Color.FromArgb(160, 160, 160)
                                              : Color.FromArgb(30, 30, 40);
                lblName.AutoSize = true;
                lblName.Location = new Point(16, isCurrent ? 38 : 20);
                card.Controls.Add(lblName);

                Label lblTag = new Label();
                lblTag.Text = t.Tag;
                lblTag.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                lblTag.ForeColor = isCurrent ? Color.FromArgb(170, 180, 200)
                                 : isLower ? Color.FromArgb(180, 180, 180)
                                             : Color.FromArgb(100, 110, 130);
                lblTag.AutoSize = true;
                lblTag.Location = new Point(16, isCurrent ? 62 : 44);
                card.Controls.Add(lblTag);

                Panel divider = new Panel();
                divider.Size = new Size(cardW - 32, 1);
                divider.Location = new Point(16, 82);
                divider.BackColor = isCurrent ? Color.FromArgb(60, 65, 80)
                                  : Color.FromArgb(220, 225, 235);
                card.Controls.Add(divider);

                Label lblPrice = new Label();
                lblPrice.Text = t.Price;
                lblPrice.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                lblPrice.ForeColor = isCurrent ? Color.White
                                   : isLower ? Color.FromArgb(160, 160, 160)
                                               : t.Accent;
                lblPrice.AutoSize = true;
                lblPrice.Location = new Point(16, 96);
                card.Controls.Add(lblPrice);

                int fy = 132;
                foreach (string feat in t.Features)
                {
                    bool included = feat.StartsWith("✓");
                    Label lf = new Label();
                    lf.Text = feat;
                    lf.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                    lf.ForeColor = included
                                  ? (isCurrent ? Color.FromArgb(200, 210, 230)
                                               : isLower ? Color.FromArgb(170, 170, 170)
                                                         : Color.FromArgb(50, 60, 80))
                                  : (isCurrent ? Color.FromArgb(100, 110, 130)
                                               : Color.FromArgb(190, 195, 205));
                    lf.AutoSize = false;
                    lf.Size = new Size(cardW - 32, 20);
                    lf.Location = new Point(16, fy);
                    card.Controls.Add(lf);
                    fy += 22;
                }

                Button btnCta = new Button();
                btnCta.Size = new Size(cardW - 32, 36);
                btnCta.Location = new Point(16, cardH - 52);
                btnCta.FlatStyle = FlatStyle.Flat;
                btnCta.FlatAppearance.BorderSize = 0;
                btnCta.Cursor = Cursors.Hand;
                btnCta.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                if (isCurrent)
                {
                    btnCta.Text = "Your Current Plan";
                    btnCta.BackColor = Color.FromArgb(55, 60, 78);
                    btnCta.ForeColor = Color.FromArgb(130, 140, 160);
                    btnCta.Enabled = false;
                }
                else if (isLower)
                {
                    btnCta.Text = "Downgrade";
                    btnCta.BackColor = Color.FromArgb(240, 240, 240);
                    btnCta.ForeColor = Color.FromArgb(160, 160, 160);
                    btnCta.FlatAppearance.BorderSize = 1;
                    btnCta.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
                    btnCta.Enabled = false;
                }
                else
                {
                    string targetTier = t.Name;
                    btnCta.Text = "Upgrade to " + t.Name;
                    btnCta.BackColor = t.Accent;
                    btnCta.ForeColor = Color.White;
                    btnCta.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(t.Accent, 0.1f);
                    btnCta.Click += (s, e) =>
                    {
                        var confirm = MessageBox.Show(
                            $"Upgrade {userCompany} from {userTier} to {targetTier} tier?\n\n" +
                            $"Your new billing will begin immediately.",
                            "Confirm Upgrade",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (confirm != DialogResult.Yes) return;

                        // ── Write new tier directly to dbo.MSME ───────────────
                        try
                        {
                            using (var conn = new SqlConnection(Program.ConnectionString))
                            {
                                conn.Open();
                                using (var cmd = new SqlCommand(
                                    "UPDATE dbo.MSME SET Tier = @tier WHERE MSMEID = @id", conn))
                                {
                                    cmd.Parameters.AddWithValue("@tier", targetTier);
                                    cmd.Parameters.AddWithValue("@id", userMSMEID);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowDbError(ex);
                            return; // don't update UI if DB write failed
                        }

                        // ── Update in-memory state & header label ─────────────
                        userTier = targetTier;
                        lblHeaderUser.Text = userFirstName + " " + userLastName +
                                             "  |  Admin  |  " + userCompany +
                                             "  |  " + userTier;
                        modal.Close();

                        MessageBox.Show(
                            $"Successfully upgraded to {targetTier} tier!\n\n" +
                            "Some new modules may require a restart to appear in the sidebar.",
                            "Upgrade Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    };
                }

                card.Controls.Add(btnCta);

                card.Paint += (s, pe) =>
                {
                    Color borderColor = isCurrent ? t.Accent : Color.FromArgb(218, 222, 230);
                    using (Pen pen = new Pen(borderColor, isCurrent ? 2 : 1))
                        pe.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                };

                modal.Controls.Add(card);
            }

            Label lblFooter = new Label();
            lblFooter.Text = "Pricing is in Philippine Peso (₱) and billed monthly. Contact support to cancel or change billing.";
            lblFooter.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            lblFooter.ForeColor = Color.FromArgb(150, 155, 170);
            lblFooter.AutoSize = false;
            lblFooter.Size = new Size(800, 20);
            lblFooter.Location = new Point(28, cardY + cardH + 16);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            modal.Controls.Add(lblFooter);

            modal.ShowDialog(this);
        }

        private static int TierRank(string tier)
        {
            switch (tier)
            {
                case "Micro": return 0;
                case "Small": return 1;
                case "Medium": return 2;
                default: return -1;
            }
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
            dgvUsers = null;
            txtUserSearch = null;

            switch (module)
            {
                case "Dashboard": LoadDashboard(); break;
                case "UserManagement": LoadUserManagement(); break;
                case "LoanProductConfig": LoadLoanProductConfig(); break;
                case "GenerateReports": LoadGenerateReports(); break;
                case "RegulatoryReporting": LoadRegulatoryReporting(); break;
                case "AuditTrail": LoadAuditTrail(); break;
                case "Payroll": LoadPayroll(); break;
                case "TaxManagement": LoadTaxManagement(); break;
                case "AnalyticsDashboard": LoadAnalyticsDashboard(); break;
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
                "Dashboard",
                "Welcome back, " + userFirstName + " " + userLastName +
                "  —  " + DateTime.Now.ToString("dddd, MMMM d, yyyy"));

            string[] kpiTitles = {
                "Total Active Loans",
                "Total Disbursed (₱)",
                "Overdue Accounts",
                "Registered MSMEs"
            };
            Color[] kpiColors = {
                Color.FromArgb(37,  99,  235),
                Color.FromArgb(16,  185, 129),
                Color.FromArgb(239, 68,  68),
                Color.FromArgb(245, 158, 11)
            };

            Label[] kpiValues = BuildSummaryCards(kpiTitles, kpiColors, y: 78);

            // ── KPI cards from DB ─────────────────────────────────────────────────
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Total Active Loans
                    using (var cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.Loans
                        WHERE MSMEID = @id AND Status IN ('Active', 'Approved', 'Overdue')", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        kpiValues[0].Text = ((int)cmd.ExecuteScalar()).ToString("N0");
                    }

                    // Total Disbursed
                    using (var cmd = new SqlCommand(
                        @"SELECT ISNULL(SUM(LoanAmount), 0) FROM dbo.Loans
                        WHERE MSMEID = @id AND Status IN ('Active', 'Overdue')", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        decimal disbursed = (decimal)cmd.ExecuteScalar();
                        kpiValues[1].Text = disbursed >= 1_000_000
                            ? (disbursed / 1_000_000m).ToString("0.0") + "M"
                            : disbursed.ToString("N0");
                    }

                    // Overdue Accounts
                    using (var cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.Loans
                          WHERE MSMEID = @id AND Status = 'Overdue'", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        kpiValues[2].Text = ((int)cmd.ExecuteScalar()).ToString();
                    }

                    // Registered MSMEs (system-wide)
                    using (var cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.MSME WHERE Status = 'Active'", conn))
                    {
                        kpiValues[3].Text = ((int)cmd.ExecuteScalar()).ToString("N0");
                    }
                }
            }
            catch (Exception ex)
            {
                foreach (var lbl in kpiValues) lbl.Text = "—";
                ShowDbError(ex);
            }

            // ── Trend labels ──────────────────────────────────────────────────────
            string[] trends = { "↑ 12 new this week", "↑ ₱2.1M this month", "↓ 5 resolved today", "↑ 8 new this month" };
            Color[] trendClr = {
                Color.FromArgb(16,  185, 129),
                Color.FromArgb(16,  185, 129),
                Color.FromArgb(239, 68,  68),
                Color.FromArgb(16,  185, 129)
            };
            for (int i = 0; i < trends.Length; i++)
            {
                contentPanel.Controls.Add(new Label
                {
                    Text = trends[i],
                    Font = new Font("Segoe UI", 7.5f, FontStyle.Regular),
                    ForeColor = trendClr[i],
                    AutoSize = true,
                    Location = new Point(30 + i * 275 + 20, 78 + 62)
                });
            }

            int sectionY = 200;

            contentPanel.Controls.Add(new Label
            {
                Text = "Recent Loan Applications",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, sectionY)
            });

            DataGridView dgvLoans = BuildDataGrid(
                new Point(30, sectionY + 28),
                new Size(670, 200));

            dgvLoans.Columns.Add("AppID", "Application ID");
            dgvLoans.Columns.Add("Borrower", "Borrower");
            dgvLoans.Columns.Add("Amount", "Amount (₱)");
            dgvLoans.Columns.Add("Status", "Status");
            dgvLoans.Columns.Add("Date", "Date Applied");

            // ── Recent loans from DB ──────────────────────────────────────────────
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        @"SELECT TOP 10
                            l.LoanID,
                            b.FirstName + ' ' + b.LastName AS Borrower,
                            l.LoanAmount,
                            l.Status,
                            l.DateFiled
                          FROM dbo.Loans     l
                          JOIN dbo.Borrowers b ON b.BorrowerID = l.BorrowerID
                          WHERE l.MSMEID = @id
                          ORDER BY l.DateFiled DESC, l.LoanID DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                dgvLoans.Rows.Add(
                                    "LW-" + rdr["LoanID"].ToString().PadLeft(4, '0'),
                                    rdr["Borrower"].ToString(),
                                    ((decimal)rdr["LoanAmount"]).ToString("N2"),
                                    rdr["Status"].ToString(),
                                    Convert.ToDateTime(rdr["DateFiled"]).ToString("MMM d, yyyy"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }

            dgvLoans.CellFormatting += (s, ev) =>
            {
                if (ev.ColumnIndex != dgvLoans.Columns["Status"].Index || ev.Value == null) return;
                ev.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                switch (ev.Value.ToString())
                {
                    case "Approved": ev.CellStyle.ForeColor = Color.FromArgb(16, 185, 129); break;
                    case "Pending": ev.CellStyle.ForeColor = Color.FromArgb(245, 158, 11); break;
                    case "Active": ev.CellStyle.ForeColor = Color.FromArgb(37, 99, 235); break;
                    case "Overdue": ev.CellStyle.ForeColor = Color.FromArgb(239, 68, 68); break;
                    case "Closed": ev.CellStyle.ForeColor = Color.FromArgb(130, 130, 130); break;
                }
            };

            contentPanel.Controls.Add(dgvLoans);

            // ── Quick Actions ─────────────────────────────────────────────────────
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
                ("➕  View Loan Products",      "LoanProductConfig"),
                ("👤  Add New Users",            "UserManagement"),
                ("📄  Generate Monthly Report",  "GenerateReports"),
                ("📊  View Analytics Dashboard", "AnalyticsDashboard"),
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
                btnQ.Tag = targetTag;
                btnQ.Click += (s, e) => { ActivateSidebarButton(targetTag); LoadContent(targetTag); };
                contentPanel.Controls.Add(btnQ);
            }

            // ── Portfolio Summary from DB ─────────────────────────────────────────
            int statY = sectionY + 248;

            contentPanel.Controls.Add(new Label
            {
                Text = "Portfolio Summary",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, statY)
            });

            string collectionRate = "—";
            string avgLoanSize = "—";
            string loansThisMonth = "—";
            string repaymentsToday = "—";

            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Collection Rate
                    using (var cmd = new SqlCommand(
                        @"SELECT
                            COUNT(CASE WHEN Status NOT IN ('Overdue','Rejected') THEN 1 END) * 100.0
                            / NULLIF(COUNT(*), 0)
                          FROM dbo.Loans WHERE MSMEID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        var val = cmd.ExecuteScalar();
                        collectionRate = (val == DBNull.Value || val == null)
                            ? "—"
                            : ((decimal)val).ToString("0.0") + "%";
                    }

                    // Avg Loan Size
                    using (var cmd = new SqlCommand(
                        @"SELECT ISNULL(AVG(LoanAmount), 0) FROM dbo.Loans WHERE MSMEID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        avgLoanSize = "₱ " + ((decimal)cmd.ExecuteScalar()).ToString("N0");
                    }

                    // Loans This Month
                    using (var cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.Loans
                          WHERE MSMEID = @id
                            AND MONTH(DateFiled) = MONTH(GETDATE())
                            AND YEAR(DateFiled)  = YEAR(GETDATE())", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        loansThisMonth = ((int)cmd.ExecuteScalar()).ToString();
                    }

                    // Repayments Today
                    using (var cmd = new SqlCommand(
                        @"SELECT ISNULL(SUM(lp.AmountPaid), 0)
                          FROM dbo.LoanPayments lp
                          JOIN dbo.Loans l ON l.LoanID = lp.LoanID
                          WHERE l.MSMEID = @id
                            AND CAST(lp.PaymentDate AS DATE) = CAST(GETDATE() AS DATE)", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userMSMEID);
                        repaymentsToday = "₱ " + ((decimal)cmd.ExecuteScalar()).ToString("N0");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }

            var portfolioStats = new (string Label, string Value)[]
            {
                ("Collection Rate",  collectionRate),
                ("Avg. Loan Size",   avgLoanSize),
                ("Loans This Month", loansThisMonth),
                ("Repayments Today", repaymentsToday),
            };

            int scW = 248, scH = 72, scGap = 18;
            for (int i = 0; i < portfolioStats.Length; i++)
            {
                contentPanel.Controls.Add(
                    MakeDashStatCard(
                        new Point(30 + i * (scW + scGap), statY + 28),
                        new Size(scW, scH),
                        portfolioStats[i].Label,
                        portfolioStats[i].Value));
            }

            // ── Bottom info banner ────────────────────────────────────────────────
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
            lblInfo.Text = $"Logged in as Admin  ·  {userCompany}  ·  {userTier} Tier  ·  MSME ID: {userMSMEID}";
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