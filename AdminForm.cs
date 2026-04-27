using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;
        private string userLastName;
        private string userTier;
        private string userCompany;

        public AdminForm(string firstName, string lastName, string tier, string company)
        {
            InitializeComponent();
            userFirstName = firstName;
            userLastName = lastName;
            userTier = tier;
            userCompany = company;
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
        }

        private void BuildSidebar()
        {
            sidebar = new Panel();
            sidebar.Size = new Size(220, 768);
            sidebar.Location = new Point(0, 0);
            sidebar.BackColor = Color.FromArgb(45, 45, 45);

            // Logo area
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

            // Clipping container
            Panel navClip = new Panel();
            navClip.Size = new Size(220, 698);
            navClip.Location = new Point(0, 70);
            navClip.BackColor = Color.FromArgb(45, 45, 45);
            navClip.AutoScroll = false;

            // Inner nav panel
            Panel navPanel = new Panel();
            navPanel.AutoSize = false;
            navPanel.BackColor = Color.FromArgb(45, 45, 45);
            navPanel.Location = new Point(0, 0);

            int navY = 10;

            // SYSTEM MANAGEMENT
            navY = AddCategoryHeader(navPanel, "SYSTEM MANAGEMENT", navY);
            navY = AddNavButton(navPanel, "User Management", navY, "UserManagement");

            // LOAN OPERATIONS
            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Product Config", navY, "LoanProductConfig");

            // REPORTS & COMPLIANCE
            navY = AddCategoryHeader(navPanel, "REPORTS & COMPLIANCE", navY);
            navY = AddNavButton(navPanel, "Generate Reports", navY, "GenerateReports");

            // Only show Regulatory Reporting for Small and Medium
            if (userTier == "Small" || userTier == "Medium")
                navY = AddNavButton(navPanel, "Regulatory Reporting", navY, "RegulatoryReporting");

            // Only show Audit Trail for Small and Medium
            if (userTier == "Small" || userTier == "Medium")
                navY = AddNavButton(navPanel, "Audit Trail", navY, "AuditTrail");

            // HR & ADMINISTRATION
            // Only show Payroll for Small and Medium
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "HR & ADMINISTRATION", navY);
                navY = AddNavButton(navPanel, "Payroll", navY, "Payroll");
            }

            // ACCOUNTING
            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "Tax Management", navY, "TaxManagement");

            // ANALYTICS
            // Only show Analytics Dashboard for Medium
            if (userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "ANALYTICS", navY);
                navY = AddNavButton(navPanel, "Analytics Dashboard", navY, "AnalyticsDashboard");
            }

            // ACCOUNT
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
            vScroll.Scroll += (s, e) =>
            {
                navPanel.Location = new Point(0, -e.NewValue);
            };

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

        private void BuildContentPanel()
        {
            // Top header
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
            lblUser.Text = userFirstName + " " + userLastName + "  |  Admin  |  " + userCompany + "  |  " + userTier;
            lblUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(700, 16);

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblUser);
            this.Controls.Add(header);

            // Main content panel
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

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(45, 45, 45);
                activeButton.ForeColor = Color.FromArgb(210, 210, 210);
            }

            btn.BackColor = Color.FromArgb(37, 99, 235);
            btn.ForeColor = Color.White;
            activeButton = btn;

            LoadContent(btn.Tag.ToString());
        }

        private void LoadContent(string module)
        {
            contentPanel.Controls.Clear();

            switch (module)
            {
                case "UserManagement":
                    LoadUserManagement();
                    break;
                case "LoanProductConfig":
                    LoadLoanProductConfig();
                    break;
                case "GenerateReports":
                    LoadGenerateReports();
                    break;
                case "RegulatoryReporting":
                    LoadRegulatoryReporting();
                    break;
                case "AuditTrail":
                    LoadAuditTrail();
                    break;
                case "Payroll":
                    LoadPayroll();
                    break;
                case "TaxManagement":
                    LoadTaxManagement();
                    break;
                case "AnalyticsDashboard":
                    LoadAnalyticsDashboard();
                    break;
                default:
                    Label lblPage = new Label();
                    lblPage.Text = module + " — coming soon";
                    lblPage.Font = new Font("Segoe UI", 14, FontStyle.Regular);
                    lblPage.ForeColor = Color.FromArgb(120, 120, 120);
                    lblPage.AutoSize = true;
                    lblPage.Location = new Point(40, 40);
                    contentPanel.Controls.Add(lblPage);
                    break;
            }
        }

        // ─── USER MANAGEMENT ─────────────────────────────────────────────────────────

        private void LoadUserManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "User Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 65);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add User", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDelete = MakeToolbarButton("Delete", 200, Color.FromArgb(239, 68, 68));
            Button btnResetPw = MakeToolbarButton("Reset Password", 280, Color.FromArgb(99, 102, 241));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search users...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnResetPw, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 120), new Size(1080, 540));
            dgv.Columns.Add("UserID", "User ID");
            dgv.Columns.Add("FirstName", "First Name");
            dgv.Columns.Add("LastName", "Last Name");
            dgv.Columns.Add("Username", "Username");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("LastLogin", "Last Login");

            dgv.Rows.Add("USR-001", "Maria", "Santos", "m.santos", "Manager", "Active", "Jan 15, 2025 09:10 AM");
            dgv.Rows.Add("USR-002", "Roberto", "Reyes", "r.reyes", "Manager", "Active", "Jan 14, 2025 04:45 PM");
            dgv.Rows.Add("USR-003", "Ana", "Lim", "a.lim", "Employee", "Active", "Jan 15, 2025 07:55 AM");
            dgv.Rows.Add("USR-004", "Carlos", "Mendoza", "c.mendoza", "Employee", "Inactive", "Jan 10, 2025 02:00 PM");
            dgv.Rows.Add("USR-005", "Luisa", "Fernandez", "l.fernandez", "Manager", "Active", "Jan 13, 2025 11:20 AM");

            contentPanel.Controls.Add(dgv);
        }

        // ─── LOAN PRODUCT CONFIGURATION ──────────────────────────────────────────────

        private void LoadLoanProductConfig()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Loan Product Configuration";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "View and manage loan products available for your tier.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Products",  Value = "8",    Color = Color.FromArgb(37, 99, 235)   },
                new { Title = "Active Products", Value = "6",    Color = Color.FromArgb(16, 185, 129)  },
                new { Title = "Inactive",        Value = "2",    Color = Color.FromArgb(107, 114, 128) },
                new { Title = "Avg Interest",    Value = "2.8%", Color = Color.FromArgb(245, 158, 11)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Product", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDeactivate = MakeToolbarButton("Deactivate", 195, Color.FromArgb(107, 114, 128));
            Button btnExport = MakeToolbarButton("Export", 290, Color.FromArgb(16, 185, 129));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search products...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ProductID", "Product ID");
            dgv.Columns.Add("ProductName", "Product Name");
            dgv.Columns.Add("Tier", "Tier");
            dgv.Columns.Add("MinAmount", "Min Amount (₱)");
            dgv.Columns.Add("MaxAmount", "Max Amount (₱)");
            dgv.Columns.Add("InterestRate", "Interest Rate");
            dgv.Columns.Add("MinTerm", "Min Term");
            dgv.Columns.Add("MaxTerm", "Max Term");
            dgv.Columns.Add("Penalty", "Penalty Rate");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("PRD-001", "Micro Business Loan", "Micro", "5,000.00", "50,000.00", "2.5%/mo", "3 mos", "24 mos", "5%", "Active");
            dgv.Rows.Add("PRD-002", "Quick Cash Loan", "Micro", "1,000.00", "20,000.00", "3.0%/mo", "1 mo", "12 mos", "5%", "Active");
            dgv.Rows.Add("PRD-003", "SME Growth Loan", "Small", "50,000.00", "300,000.00", "2.0%/mo", "6 mos", "36 mos", "3%", "Active");
            dgv.Rows.Add("PRD-004", "SME Expansion Loan", "Small", "100,000.00", "500,000.00", "1.8%/mo", "12 mos", "48 mos", "3%", "Active");
            dgv.Rows.Add("PRD-005", "Equipment Financing", "Small", "50,000.00", "400,000.00", "1.5%/mo", "12 mos", "60 mos", "3%", "Active");
            dgv.Rows.Add("PRD-006", "Corporate Loan", "Medium", "500,000.00", "5,000,000.00", "1.2%/mo", "12 mos", "84 mos", "2%", "Active");
            dgv.Rows.Add("PRD-007", "Working Capital Loan", "Medium", "200,000.00", "2,000,000.00", "1.5%/mo", "6 mos", "36 mos", "2%", "Inactive");
            dgv.Rows.Add("PRD-008", "Property Backed Loan", "Medium", "1,000,000.00", "10,000,000.00", "1.0%/mo", "24 mos", "120 mos", "2%", "Inactive");

            contentPanel.Controls.Add(dgv);
        }

        // ─── GENERATE REPORTS ────────────────────────────────────────────────────────

        private void LoadGenerateReports()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Generate Reports";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Generate and export financial and operational reports.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var reports = new[]
            {
                new { Title = "Loan Portfolio Report",  Desc = "Summary of all active, closed, and overdue loans",  Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Collection Report",      Desc = "Daily, weekly, monthly collection summaries",       Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Financial Statement",    Desc = "Income statement, balance sheet, cash flow",        Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Borrower Report",        Desc = "Borrower profile and loan history summary",         Color = Color.FromArgb(99, 102, 241) },
                new { Title = "Overdue & Delinquency",  Desc = "Accounts with missed or late payments",             Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Tax Summary Report",     Desc = "Taxable income, VAT, and withholding summaries",    Color = Color.FromArgb(20, 184, 166) },
            };

            int cardW = 330, cardH = 90, startX = 30, startY = 90, gapX = 20, gapY = 14;
            int col = 0, row = 0;

            foreach (var report in reports)
            {
                int x = startX + col * (cardW + gapX);
                int y = startY + row * (cardH + gapY);

                Panel pCard = new Panel();
                pCard.Size = new Size(cardW, cardH);
                pCard.Location = new Point(x, y);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, cardW, cardH, 10, 10));
                pCard.Cursor = Cursors.Hand;

                Panel accent = new Panel();
                accent.Size = new Size(5, cardH);
                accent.Location = new Point(0, 0);
                accent.BackColor = report.Color;
                pCard.Controls.Add(accent);

                Label lblReportTitle = new Label();
                lblReportTitle.Text = report.Title;
                lblReportTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblReportTitle.ForeColor = report.Color;
                lblReportTitle.AutoSize = true;
                lblReportTitle.Location = new Point(20, 18);
                pCard.Controls.Add(lblReportTitle);

                Label lblReportDesc = new Label();
                lblReportDesc.Text = report.Desc;
                lblReportDesc.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                lblReportDesc.ForeColor = Color.FromArgb(120, 120, 120);
                lblReportDesc.Size = new Size(300, 30);
                lblReportDesc.Location = new Point(20, 45);
                pCard.Controls.Add(lblReportDesc);

                contentPanel.Controls.Add(pCard);

                col++;
                if (col >= 3) { col = 0; row++; }
            }

            int sectionY = startY + 2 * (cardH + gapY) + 20;

            Panel filterPanel = new Panel();
            filterPanel.Size = new Size(1080, 60);
            filterPanel.Location = new Point(30, sectionY);
            filterPanel.BackColor = Color.White;

            Label lblFrom = new Label();
            lblFrom.Text = "Date From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 18);

            DateTimePicker dtFrom = new DateTimePicker();
            dtFrom.Size = new Size(130, 28);
            dtFrom.Location = new Point(85, 14);
            dtFrom.Font = new Font("Segoe UI", 9);
            dtFrom.Format = DateTimePickerFormat.Short;

            Label lblTo = new Label();
            lblTo.Text = "Date To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(230, 18);

            DateTimePicker dtTo = new DateTimePicker();
            dtTo.Size = new Size(130, 28);
            dtTo.Location = new Point(285, 14);
            dtTo.Font = new Font("Segoe UI", 9);
            dtTo.Format = DateTimePickerFormat.Short;

            Button btnPDF = MakeToolbarButton("Export PDF", 440, Color.FromArgb(239, 68, 68));
            btnPDF.Location = new Point(440, 14);

            Button btnExcel = MakeToolbarButton("Export Excel", 550, Color.FromArgb(16, 185, 129));
            btnExcel.Location = new Point(550, 14);

            Button btnPreview = MakeToolbarButton("Preview", 670, Color.FromArgb(37, 99, 235));
            btnPreview.Location = new Point(660, 14);

            filterPanel.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnPDF, btnExcel, btnPreview });
            contentPanel.Controls.Add(filterPanel);

            int gridY = sectionY + 75;

            Label lblRecent = new Label();
            lblRecent.Text = "Recently Generated Reports";
            lblRecent.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(45, 45, 45);
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, gridY);
            contentPanel.Controls.Add(lblRecent);

            DataGridView dgv = BuildDataGrid(new Point(30, gridY + 28), new Size(1080, 200));
            dgv.Columns.Add("ReportID", "Report #");
            dgv.Columns.Add("ReportType", "Report Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("GeneratedBy", "Generated By");
            dgv.Columns.Add("GeneratedOn", "Generated On");
            dgv.Columns.Add("Format", "Format");

            dgv.Rows.Add("RPT-001", "Loan Portfolio Report", "Jan 1-15, 2025", "Admin User", "Jan 15, 2025 09:00 AM", "PDF");
            dgv.Rows.Add("RPT-002", "Collection Report", "Jan 2025", "Admin User", "Jan 14, 2025 04:30 PM", "Excel");
            dgv.Rows.Add("RPT-003", "Financial Statement", "Q4 2024", "Admin User", "Jan 10, 2025 10:15 AM", "PDF");
            dgv.Rows.Add("RPT-004", "Overdue & Delinquency", "Jan 1-15, 2025", "Admin User", "Jan 13, 2025 02:00 PM", "Excel");

            contentPanel.Controls.Add(dgv);
        }

        // ─── REGULATORY REPORTING ────────────────────────────────────────────────────

        private void LoadRegulatoryReporting()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Regulatory Reporting";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage and submit compliance reports to regulatory bodies.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Submissions",  Value = "24",     Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Submission", Value = "3",      Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Overdue Filings",    Value = "1",      Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Next Deadline",      Value = "Jan 25", Color = Color.FromArgb(16, 185, 129) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Report", 10, Color.FromArgb(37, 99, 235));
            Button btnSubmit = MakeToolbarButton("Submit", 120, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 200, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search reports...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnSubmit, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ReportID", "Report #");
            dgv.Columns.Add("RegBody", "Regulatory Body");
            dgv.Columns.Add("ReportType", "Report Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("Deadline", "Deadline");
            dgv.Columns.Add("SubmittedOn", "Submitted On");
            dgv.Columns.Add("SubmittedBy", "Submitted By");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("REG-001", "BIR", "Monthly VAT Return (2550M)", "Dec 2024", "Jan 20, 2025", "Jan 18, 2025", "Admin User", "Submitted");
            dgv.Rows.Add("REG-002", "BIR", "Withholding Tax Return (1601C)", "Dec 2024", "Jan 10, 2025", "Jan 09, 2025", "Admin User", "Submitted");
            dgv.Rows.Add("REG-003", "SEC", "General Information Sheet", "FY 2024", "Jan 30, 2025", "—", "—", "Pending");
            dgv.Rows.Add("REG-004", "BIR", "Monthly VAT Return (2550M)", "Jan 2025", "Feb 20, 2025", "—", "—", "Upcoming");
            dgv.Rows.Add("REG-005", "AMLC", "Covered Transaction Report", "Q4 2024", "Jan 15, 2025", "—", "—", "Overdue");
            dgv.Rows.Add("REG-006", "BIR", "Annual Income Tax Return (1702)", "FY 2024", "Apr 15, 2025", "—", "—", "Upcoming");
            dgv.Rows.Add("REG-007", "SEC", "Audited Financial Statements", "FY 2024", "Jun 30, 2025", "—", "—", "Upcoming");
            dgv.Rows.Add("REG-008", "BIR", "Withholding Tax Return (1601C)", "Jan 2025", "Feb 10, 2025", "—", "—", "Upcoming");

            contentPanel.Controls.Add(dgv);
        }

        // ─── AUDIT TRAIL ─────────────────────────────────────────────────────────────

        private void LoadAuditTrail()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Audit Trail";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Track all system activities, changes, and user actions.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 80);
            toolbar.BackColor = Color.White;

            Label lblFrom = new Label();
            lblFrom.Text = "From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 13);

            DateTimePicker dtFrom = new DateTimePicker();
            dtFrom.Size = new Size(130, 28);
            dtFrom.Location = new Point(50, 8);
            dtFrom.Font = new Font("Segoe UI", 9);
            dtFrom.Format = DateTimePickerFormat.Short;

            Label lblTo = new Label();
            lblTo.Text = "To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(195, 13);

            DateTimePicker dtTo = new DateTimePicker();
            dtTo.Size = new Size(130, 28);
            dtTo.Location = new Point(215, 8);
            dtTo.Font = new Font("Segoe UI", 9);
            dtTo.Format = DateTimePickerFormat.Short;

            Button btnFilter = MakeToolbarButton("Filter", 360, Color.FromArgb(37, 99, 235));
            btnFilter.Location = new Point(360, 8);

            Button btnExport = MakeToolbarButton("Export", 450, Color.FromArgb(107, 114, 128));
            btnExport.Location = new Point(450, 8);

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search logs...";

            toolbar.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnFilter, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgv.Columns.Add("LogID", "Log #");
            dgv.Columns.Add("DateTime", "Date & Time");
            dgv.Columns.Add("User", "User");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("Module", "Module");
            dgv.Columns.Add("Action", "Action");
            dgv.Columns.Add("Details", "Details");
            dgv.Columns.Add("IPAddress", "IP Address");

            dgv.Rows.Add("LOG-001", "Jan 15, 2025 08:32 AM", "admin", "Admin", "Login", "User Login", "Successful login", "192.168.1.10");
            dgv.Rows.Add("LOG-002", "Jan 15, 2025 08:35 AM", "admin", "Admin", "Generate Reports", "Export", "Loan Portfolio Report exported", "192.168.1.10");
            dgv.Rows.Add("LOG-003", "Jan 15, 2025 09:00 AM", "m.santos", "Manager", "Loan Management", "Status Update", "LN-2024-003 set to Approved", "192.168.1.12");
            dgv.Rows.Add("LOG-004", "Jan 15, 2025 09:15 AM", "r.reyes", "Manager", "Collections", "Record Payment", "Payment recorded for LN-2024-001", "192.168.1.14");
            dgv.Rows.Add("LOG-005", "Jan 15, 2025 10:00 AM", "admin", "Admin", "User Management", "Add Record", "New user a.lim created", "192.168.1.10");
            dgv.Rows.Add("LOG-006", "Jan 15, 2025 10:45 AM", "m.santos", "Manager", "Borrower Management", "Edit Record", "Updated borrower profile BRW-002", "192.168.1.12");
            dgv.Rows.Add("LOG-007", "Jan 15, 2025 11:00 AM", "a.lim", "Employee", "Collections", "Record Payment", "Payment recorded for LN-2024-004", "192.168.1.15");
            dgv.Rows.Add("LOG-008", "Jan 15, 2025 11:30 AM", "admin", "Admin", "Tax Management", "Add Record", "New filing TAX-2025-004 created", "192.168.1.10");

            contentPanel.Controls.Add(dgv);
        }

        // ─── PAYROLL ─────────────────────────────────────────────────────────────────

        private void LoadPayroll()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Payroll";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage employee salaries, deductions, and payroll processing.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Employees",    Value = "22",        Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Payroll",      Value = "₱ 385,000", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Total Deductions",   Value = "₱ 48,200",  Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Net Pay This Month", Value = "₱ 336,800", Color = Color.FromArgb(245, 158, 11) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnProcess = MakeToolbarButton("Process Payroll", 10, Color.FromArgb(37, 99, 235));
            Button btnSlip = MakeToolbarButton("Pay Slip", 135, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 220, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search employee...";

            toolbar.Controls.AddRange(new Control[] { btnProcess, btnSlip, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("EmpID", "Employee ID");
            dgv.Columns.Add("Name", "Full Name");
            dgv.Columns.Add("Position", "Position");
            dgv.Columns.Add("BasicPay", "Basic Pay (₱)");
            dgv.Columns.Add("Allowance", "Allowance (₱)");
            dgv.Columns.Add("GrossPay", "Gross Pay (₱)");
            dgv.Columns.Add("SSS", "SSS (₱)");
            dgv.Columns.Add("PhilHealth", "PhilHealth (₱)");
            dgv.Columns.Add("Pagibig", "Pag-IBIG (₱)");
            dgv.Columns.Add("Tax", "Tax (₱)");
            dgv.Columns.Add("NetPay", "Net Pay (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("EMP-001", "Maria Santos", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-002", "Roberto Reyes", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-003", "Ana Lim", "Employee", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "Processed");
            dgv.Rows.Add("EMP-004", "Carlos Mendoza", "Employee", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "On Hold");
            dgv.Rows.Add("EMP-005", "Luisa Fernandez", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");

            contentPanel.Controls.Add(dgv);
        }

        // ─── TAX MANAGEMENT ──────────────────────────────────────────────────────────

        private void LoadTaxManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Tax Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage tax filings, computations, and compliance records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Tax Due This Month", Value = "₱ 48,200",  Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Tax Paid YTD",       Value = "₱ 320,500", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Pending Filings",    Value = "3",          Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Next Filing Due",    Value = "Jan 25",     Color = Color.FromArgb(37, 99, 235)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ New Filing", 10, Color.FromArgb(37, 99, 235));
            Button btnMark = MakeToolbarButton("Mark Filed", 120, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 210, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search filings...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnMark, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("FilingID", "Filing #");
            dgv.Columns.Add("TaxType", "Tax Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("DueDate", "Due Date");
            dgv.Columns.Add("TaxBase", "Tax Base (₱)");
            dgv.Columns.Add("TaxDue", "Tax Due (₱)");
            dgv.Columns.Add("Penalty", "Penalty (₱)");
            dgv.Columns.Add("TotalDue", "Total Due (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("TAX-2025-001", "Income Tax (CIT)", "Q4 2024", "Apr 15, 2025", "2,400,000.00", "720,000.00", "0.00", "720,000.00", "Pending");
            dgv.Rows.Add("TAX-2025-002", "VAT", "Dec 2024", "Jan 20, 2025", "820,000.00", "98,400.00", "0.00", "98,400.00", "Filed");
            dgv.Rows.Add("TAX-2025-003", "Withholding Tax", "Dec 2024", "Jan 10, 2025", "185,000.00", "18,500.00", "0.00", "18,500.00", "Filed");
            dgv.Rows.Add("TAX-2025-004", "DST", "Jan 2025", "Jan 25, 2025", "450,000.00", "4,500.00", "0.00", "4,500.00", "Pending");
            dgv.Rows.Add("TAX-2025-005", "VAT", "Jan 2025", "Feb 20, 2025", "—", "—", "0.00", "—", "Upcoming");
            dgv.Rows.Add("TAX-2025-006", "Withholding Tax", "Jan 2025", "Feb 10, 2025", "—", "—", "0.00", "—", "Upcoming");
            dgv.Rows.Add("TAX-2024-012", "VAT", "Nov 2024", "Dec 20, 2024", "760,000.00", "91,200.00", "2,280.00", "93,480.00", "Filed Late");
            dgv.Rows.Add("TAX-2024-011", "Withholding Tax", "Nov 2024", "Dec 10, 2024", "170,000.00", "17,000.00", "0.00", "17,000.00", "Filed");

            contentPanel.Controls.Add(dgv);
        }

        // ─── ANALYTICS DASHBOARD ─────────────────────────────────────────────────────

        private void LoadAnalyticsDashboard()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Analytics Dashboard";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Visual overview of loan portfolio performance and borrower trends.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Portfolio Growth", Value = "+18.4%", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Collection Rate",  Value = "92.3%",  Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Default Rate",     Value = "4.9%",   Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Avg Credit Score", Value = "724",    Color = Color.FromArgb(245, 158, 11) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            // Loan Status Breakdown
            Panel loanBreakdown = new Panel();
            loanBreakdown.Size = new Size(520, 280);
            loanBreakdown.Location = new Point(30, 185);
            loanBreakdown.BackColor = Color.White;
            loanBreakdown.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 520, 280, 10, 10));

            Label lblBreakdownTitle = new Label();
            lblBreakdownTitle.Text = "Loan Status Breakdown";
            lblBreakdownTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblBreakdownTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblBreakdownTitle.AutoSize = true;
            lblBreakdownTitle.Location = new Point(16, 14);
            loanBreakdown.Controls.Add(lblBreakdownTitle);

            var bars = new[]
            {
                new { Label = "Active",  Value = 847, Max = 1284, Color = Color.FromArgb(37, 99, 235)  },
                new { Label = "Overdue", Value = 63,  Max = 1284, Color = Color.FromArgb(239, 68, 68)  },
                new { Label = "Closed",  Value = 320, Max = 1284, Color = Color.FromArgb(16, 185, 129) },
                new { Label = "Pending", Value = 54,  Max = 1284, Color = Color.FromArgb(245, 158, 11) },
            };

            int barY = 50;
            int maxBarWidth = 360;

            foreach (var bar in bars)
            {
                Label lblBarLabel = new Label();
                lblBarLabel.Text = bar.Label;
                lblBarLabel.Font = new Font("Segoe UI", 9);
                lblBarLabel.ForeColor = Color.FromArgb(80, 80, 80);
                lblBarLabel.Size = new Size(80, 20);
                lblBarLabel.Location = new Point(16, barY + 5);
                loanBreakdown.Controls.Add(lblBarLabel);

                int barWidth = (int)((double)bar.Value / bar.Max * maxBarWidth);

                Panel barFill = new Panel();
                barFill.Size = new Size(barWidth, 24);
                barFill.Location = new Point(100, barY);
                barFill.BackColor = bar.Color;
                loanBreakdown.Controls.Add(barFill);

                Label lblBarVal = new Label();
                lblBarVal.Text = bar.Value.ToString();
                lblBarVal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblBarVal.ForeColor = Color.FromArgb(60, 60, 60);
                lblBarVal.AutoSize = true;
                lblBarVal.Location = new Point(100 + barWidth + 8, barY + 5);
                loanBreakdown.Controls.Add(lblBarVal);

                barY += 46;
            }

            contentPanel.Controls.Add(loanBreakdown);

            // Monthly Collections
            Panel monthlyPanel = new Panel();
            monthlyPanel.Size = new Size(530, 280);
            monthlyPanel.Location = new Point(570, 185);
            monthlyPanel.BackColor = Color.White;
            monthlyPanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 530, 280, 10, 10));

            Label lblMonthlyTitle = new Label();
            lblMonthlyTitle.Text = "Monthly Collections (₱)";
            lblMonthlyTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMonthlyTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblMonthlyTitle.AutoSize = true;
            lblMonthlyTitle.Location = new Point(16, 14);
            monthlyPanel.Controls.Add(lblMonthlyTitle);

            var months = new[]
            {
                new { Month = "Aug", Value = 820000  },
                new { Month = "Sep", Value = 950000  },
                new { Month = "Oct", Value = 880000  },
                new { Month = "Nov", Value = 1050000 },
                new { Month = "Dec", Value = 1200000 },
                new { Month = "Jan", Value = 980000  },
            };

            int maxVal = 1200000;
            int maxColHeight = 160;
            int colW = 55;
            int colStartX = 40;
            int colBaseY = 230;

            foreach (var m in months)
            {
                int colHeight = (int)((double)m.Value / maxVal * maxColHeight);

                Panel col = new Panel();
                col.Size = new Size(colW, colHeight);
                col.Location = new Point(colStartX, colBaseY - colHeight);
                col.BackColor = Color.FromArgb(37, 99, 235);
                monthlyPanel.Controls.Add(col);

                Label lblMonth = new Label();
                lblMonth.Text = m.Month;
                lblMonth.Font = new Font("Segoe UI", 8);
                lblMonth.ForeColor = Color.FromArgb(100, 100, 100);
                lblMonth.AutoSize = true;
                lblMonth.Location = new Point(colStartX + 10, colBaseY + 5);
                monthlyPanel.Controls.Add(lblMonth);

                colStartX += 75;
            }

            contentPanel.Controls.Add(monthlyPanel);
        }

        // ─── SHARED HELPERS ──────────────────────────────────────────────────────────

        private DataGridView BuildDataGrid(Point location, Size size)
        {
            DataGridView dgv = new DataGridView();
            dgv.Location = location;
            dgv.Size = size;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 99, 235);
            dgv.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;
            return dgv;
        }

        private Button MakeToolbarButton(string text, int x, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(100, 30);
            btn.Location = new Point(x, 7);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }
    }
}