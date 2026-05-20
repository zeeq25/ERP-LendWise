using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;
        private string userLastName;
        private string userTier;
        private string userCompany;
        private int userMSMEID;
        private int userID;

        public EmployeeForm(string firstName, string lastName, string tier, string company, int msmeID = 0, int userID = 0)
        {
            InitializeComponent();
            userFirstName = firstName;
            userLastName = lastName;
            userTier = tier;
            userCompany = company;
            userMSMEID = msmeID;
            this.userID = userID;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise ERP - Employee";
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

            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Management", navY, "LoanManagement");

            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "AR / AP", navY, "ARAP");

            navY = AddCategoryHeader(navPanel, "COLLECTIONS", navY);
            navY = AddNavButton(navPanel, "Collections", navY, "Collections");

            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "BORROWER & CREDIT", navY);
                navY = AddNavButton(navPanel, "Borrower Management", navY, "BorrowerManagement");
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

        // ═══════════════════════════════════════════════════════════════════════════
        // CONTENT PANEL & NAV ROUTING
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
            lblUser.Text = userFirstName + " " + userLastName
                                    + "  |  Employee  |  " + userCompany
                                    + "  |  " + userTier;
            lblUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(700, 16);

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblUser);
            this.Controls.Add(header);

            contentPanel = new Panel();
            contentPanel.Size = new Size(1146, 718);
            contentPanel.Location = new Point(220, 50);
            contentPanel.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(contentPanel);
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
            NullModuleRefs();

            switch (module)
            {
                case "Dashboard": LoadDashboard(); break;
                case "LoanManagement": LoadLoanManagement(); break;
                case "ARAP": LoadARAP(); break;
                case "Collections": LoadCollections(); break;
                case "BorrowerManagement": LoadBorrowerManagement(); break;
                default:
                    contentPanel.Controls.Add(new Label
                    {
                        Text = module + " — coming soon",
                        Font = new Font("Segoe UI", 14, FontStyle.Regular),
                        ForeColor = Color.FromArgb(120, 120, 120),
                        AutoSize = true,
                        Location = new Point(40, 40)
                    });
                    break;
            }
        }

        // Nulled in LoadContent so stale refs don't linger between module switches
        partial void NullModuleRefs();

        // ═══════════════════════════════════════════════════════════════════════════
        // DASHBOARD MODULE
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadDashboard()
        {
            Panel scroll = new Panel();
            scroll.Size = contentPanel.Size;
            scroll.Location = new Point(0, 0);
            scroll.AutoScroll = true;
            scroll.BackColor = Color.FromArgb(245, 245, 245);
            contentPanel.Controls.Add(scroll);

            // Title
            scroll.Controls.Add(new Label
            {
                Text = "Employee Dashboard",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, 25)
            });
            scroll.Controls.Add(new Label
            {
                Text = "Welcome back, " + userFirstName + " " + userLastName
                                + "   •   " + userCompany + "   •   " + userTier + " Tier"
                                + "   •   " + DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(140, 140, 140),
                AutoSize = true,
                Location = new Point(32, 57)
            });

            // ── KPI Cards ─────────────────────────────────────────────────────────
            string[] kpiTitles = {
                "Active Loans",
                "Collections Today (₱)",
                "Overdue Payments",
                "Pending Applications"
            };
            Color[] kpiColors = {
                Color.FromArgb(37,  99, 235),
                Color.FromArgb(22, 163,  74),
                Color.FromArgb(220,  38,  38),
                Color.FromArgb(234, 179,   8),
            };
            Label[] kpiValues = BuildScrollCards(scroll, kpiTitles, kpiColors, y: 90);

            int sectionY = 200;

            // ── My Assigned Loans ─────────────────────────────────────────────────
            scroll.Controls.Add(new Label
            {
                Text = "My Assigned Loans",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, sectionY)
            });

            DataGridView dgvLoansD = BuildDataGrid(
                new Point(30, sectionY + 28), new Size(670, 200));
            dgvLoansD.Columns.Add("LoanID", "Loan ID");
            dgvLoansD.Columns.Add("Borrower", "Borrower");
            dgvLoansD.Columns.Add("Amount", "Amount (₱)");
            dgvLoansD.Columns.Add("Stage", "Stage");
            dgvLoansD.Columns.Add("DueDate", "Maturity Date");
            dgvLoansD.Columns.Add("Status", "Status");
            scroll.Controls.Add(dgvLoansD);

            // ── Quick Actions ─────────────────────────────────────────────────────
            scroll.Controls.Add(new Label
            {
                Text = "Quick Actions",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(726, sectionY)
            });

            var qaItems = new (string Label, string Tag)[]
            {
                ("📋  View Loan Management",  "LoanManagement"),
                ("💰  Go to Collections",     "Collections"),
                ("📊  View AR / AP",          "ARAP"),
                ("👤  Borrower Management",   "BorrowerManagement"),
            };

            int qaY = sectionY + 28;
            foreach (var qa in qaItems)
            {
                bool restricted = qa.Tag == "BorrowerManagement"
                                  && userTier != "Small" && userTier != "Medium";
                if (restricted) continue;

                string navTag = qa.Tag;
                Button qaBtn = new Button();
                qaBtn.Text = qa.Label;
                qaBtn.Size = new Size(370, 40);
                qaBtn.Location = new Point(726, qaY);
                qaBtn.BackColor = Color.White;
                qaBtn.ForeColor = Color.FromArgb(37, 99, 235);
                qaBtn.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                qaBtn.FlatStyle = FlatStyle.Flat;
                qaBtn.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
                qaBtn.FlatAppearance.BorderSize = 1;
                qaBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
                qaBtn.TextAlign = ContentAlignment.MiddleLeft;
                qaBtn.Padding = new Padding(12, 0, 0, 0);
                qaBtn.Cursor = Cursors.Hand;
                qaBtn.Click += (s, e) => { ActivateSidebarButton(navTag); LoadContent(navTag); };
                scroll.Controls.Add(qaBtn);
                qaY += 48;
            }

            sectionY += 240;

            // ── Upcoming Repayments ───────────────────────────────────────────────
            scroll.Controls.Add(new Label
            {
                Text = "Upcoming Repayments (Next 30 Days)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, sectionY)
            });

            DataGridView dgvRepay = BuildDataGrid(
                new Point(30, sectionY + 28), new Size(1086, 190));
            dgvRepay.Columns.Add("Borrower", "Borrower");
            dgvRepay.Columns.Add("LoanRef", "Loan Ref");
            dgvRepay.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvRepay.Columns.Add("DueDate", "Due Date");
            dgvRepay.Columns.Add("DaysLeft", "Days Left");
            dgvRepay.Columns.Add("PayStatus", "Payment Status");
            scroll.Controls.Add(dgvRepay);

            sectionY += 230;

            // ── Collections Summary ───────────────────────────────────────────────
            scroll.Controls.Add(new Label
            {
                Text = "Collections Summary",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, sectionY)
            });

            string[] collTitles = {
                "Collected Today", "Collected MTD", "Outstanding AR", "Overdue Amount (₱)"
            };
            Color[] collColors = {
                Color.FromArgb(22,  163,  74),
                Color.FromArgb(37,   99, 235),
                Color.FromArgb(234, 179,   8),
                Color.FromArgb(220,  38,  38),
            };
            Label[] collValues = BuildScrollCards(scroll, collTitles, collColors, y: sectionY + 28);

            sectionY += 120;

            // ── Info banner ───────────────────────────────────────────────────────
            Panel banner = new Panel();
            banner.Size = new Size(1086, 48);
            banner.Location = new Point(30, sectionY);
            banner.BackColor = Color.FromArgb(239, 246, 255);

            Panel accentBar = new Panel();
            accentBar.Size = new Size(4, 48);
            accentBar.Location = Point.Empty;
            accentBar.BackColor = Color.FromArgb(37, 99, 235);
            banner.Controls.Add(accentBar);

            Label lblInfo = new Label();
            lblInfo.Text = $"Logged in as Employee  ·  {userCompany}  ·  {userTier} Tier  ·  MSME ID: {userMSMEID}";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblInfo.ForeColor = Color.FromArgb(37, 99, 235);
            lblInfo.AutoSize = false;
            lblInfo.Size = new Size(1060, 48);
            lblInfo.Location = new Point(16, 0);
            lblInfo.TextAlign = ContentAlignment.MiddleLeft;
            banner.Controls.Add(lblInfo);
            scroll.Controls.Add(banner);

            // Bottom padding
            scroll.Controls.Add(new Panel
            {
                Size = new Size(10, 30),
                Location = new Point(0, sectionY + 68)
            });

            PopulateDashboard(kpiValues, dgvLoansD, dgvRepay, collValues);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // SCROLL-PANEL CARD BUILDER
        // ═══════════════════════════════════════════════════════════════════════════

        private Label[] BuildScrollCards(Panel parent, string[] titles, Color[] colors, int y)
        {
            Label[] values = new Label[titles.Length];
            int x = 30, cardW = 255, gap = 20;

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = new Panel();
                card.Size = new Size(cardW, 80);
                card.Location = new Point(x, y);
                card.BackColor = Color.White;

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = Point.Empty;
                accent.BackColor = colors[i];
                card.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = "—";
                lblVal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblVal.ForeColor = colors[i];
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                card.Controls.Add(lblVal);

                Label lblTitle = new Label();
                lblTitle.Text = titles[i];
                lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 50);
                card.Controls.Add(lblTitle);

                parent.Controls.Add(card);
                values[i] = lblVal;
                x += cardW + gap;
            }

            return values;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DASHBOARD DB POPULATION
        // ═══════════════════════════════════════════════════════════════════════════

        private void PopulateDashboard(
            Label[] kpiLabels,
            DataGridView dgvLoansD,
            DataGridView dgvRepay,
            Label[] collLabels)
        {
            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();

                    // KPI – Active Loans
                    kpiLabels[0].Text = DbScalarStr(con,
                        "SELECT COUNT(*) FROM Loans WHERE MSMEID=@m AND Status='Active'");

                    // KPI – Collections Today
                    kpiLabels[1].Text = "₱" + DbScalarDec(con, @"
                        SELECT ISNULL(SUM(AmountPaid), 0) FROM LoanPayments
                        WHERE MSMEID=@m
                          AND PaymentDate = CAST(GETDATE() AS DATE)").ToString("N0");

                    // KPI – Overdue Payments
                    kpiLabels[2].Text = DbScalarStr(con, @"
                        SELECT COUNT(*) FROM LoanSchedule ls
                        INNER JOIN Loans l ON l.LoanID = ls.LoanID
                        WHERE l.MSMEID=@m AND ls.Status='Pending'
                          AND ls.DueDate < CAST(GETDATE() AS DATE)");

                    // KPI – Pending Applications
                    kpiLabels[3].Text = DbScalarStr(con,
                        "SELECT COUNT(*) FROM Loans WHERE MSMEID=@m AND Status='Pending'");

                    // My Assigned Loans — filed by this user
                    using (var cmd = new SqlCommand(@"
                        SELECT TOP 10
                            l.LoanID,
                            b.FirstName+' '+b.LastName         AS Borrower,
                            FORMAT(l.LoanAmount,'N2')           AS Amount,
                            l.Status                            AS Stage,
                            FORMAT(l.MaturityDate,'yyyy-MM-dd') AS DueDate,
                            l.Status
                        FROM Loans l
                        INNER JOIN Borrowers b ON b.BorrowerID = l.BorrowerID
                        WHERE l.MSMEID=@m AND l.FiledByUserID=@u
                        ORDER BY l.CreatedAt DESC", con))
                    {
                        cmd.Parameters.AddWithValue("@m", userMSMEID);
                        cmd.Parameters.AddWithValue("@u", userID);
                        using (var dr = cmd.ExecuteReader())
                            while (dr.Read())
                                dgvLoansD.Rows.Add(
                                    dr["LoanID"], dr["Borrower"], dr["Amount"],
                                    dr["Stage"], dr["DueDate"], dr["Status"]);
                    }

                    // Upcoming Repayments
                    using (var cmd = DbCmd(con, @"
                        SELECT TOP 10
                            b.FirstName+' '+b.LastName                        AS Borrower,
                            l.LoanID                                          AS LoanRef,
                            FORMAT(ls.AmountDue,'N2')                         AS AmountDue,
                            FORMAT(ls.DueDate,'yyyy-MM-dd')                   AS DueDate,
                            DATEDIFF(DAY,CAST(GETDATE() AS DATE),ls.DueDate)  AS DaysLeft,
                            ls.Status                                         AS PayStatus
                        FROM LoanSchedule ls
                        INNER JOIN Loans l     ON l.LoanID     = ls.LoanID
                        INNER JOIN Borrowers b ON b.BorrowerID = l.BorrowerID
                        WHERE l.MSMEID=@m AND ls.Status='Pending'
                          AND ls.DueDate BETWEEN CAST(GETDATE() AS DATE)
                                             AND DATEADD(DAY,30,CAST(GETDATE() AS DATE))
                        ORDER BY ls.DueDate ASC"))
                    using (var dr = cmd.ExecuteReader())
                        while (dr.Read())
                            dgvRepay.Rows.Add(
                                dr["Borrower"], dr["LoanRef"], dr["AmountDue"],
                                dr["DueDate"], dr["DaysLeft"], dr["PayStatus"]);

                    // Collections – Collected Today
                    collLabels[0].Text = "₱" + DbScalarDec(con, @"
                        SELECT ISNULL(SUM(AmountPaid), 0) FROM LoanPayments
                        WHERE MSMEID=@m
                          AND PaymentDate = CAST(GETDATE() AS DATE)").ToString("N0");

                    // Collections – Collected MTD
                    collLabels[1].Text = "₱" + DbScalarDec(con, @"
                        SELECT ISNULL(SUM(AmountPaid), 0) FROM LoanPayments
                        WHERE MSMEID=@m
                          AND MONTH(PaymentDate)=MONTH(GETDATE())
                          AND YEAR(PaymentDate)=YEAR(GETDATE())").ToString("N0");

                    // Collections – Outstanding AR (pending schedule amounts)
                    collLabels[2].Text = "₱" + DbScalarDec(con, @"
                        SELECT ISNULL(SUM(ls.AmountDue), 0)
                        FROM LoanSchedule ls
                        INNER JOIN Loans l ON l.LoanID = ls.LoanID
                        WHERE l.MSMEID=@m AND ls.Status='Pending'").ToString("N0");

                    // Collections – Overdue Amount
                    collLabels[3].Text = "₱" + DbScalarDec(con, @"
                        SELECT ISNULL(SUM(ls.AmountDue), 0)
                        FROM LoanSchedule ls
                        INNER JOIN Loans l ON l.LoanID = ls.LoanID
                        WHERE l.MSMEID=@m AND ls.Status='Pending'
                          AND ls.DueDate < CAST(GETDATE() AS DATE)").ToString("N0");
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DB HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private SqlCommand DbCmd(SqlConnection con, string sql)
        {
            var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            return cmd;
        }

        private string DbScalarStr(SqlConnection con, string sql)
        {
            using (var cmd = DbCmd(con, sql))
                return cmd.ExecuteScalar()?.ToString() ?? "0";
        }

        private decimal DbScalarDec(SqlConnection con, string sql)
        {
            using (var cmd = DbCmd(con, sql))
                return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // LOGOUT
        // ═══════════════════════════════════════════════════════════════════════════

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}