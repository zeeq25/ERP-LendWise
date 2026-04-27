using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class MainForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;

        public MainForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise ERP";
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

            // MAIN
            navY = AddCategoryHeader(navPanel, "MAIN", navY);
            navY = AddNavButton(navPanel, "Dashboard", navY, "Dashboard");

            // SYSTEM MANAGEMENT
            navY = AddCategoryHeader(navPanel, "SYSTEM MANAGEMENT", navY);
            navY = AddNavButton(navPanel, "User Management", navY, "UserManagement");
            navY = AddNavButton(navPanel, "MSME Management", navY, "MSMEManagement");

            // LOAN OPERATIONS
            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Management", navY, "LoanManagement");
            navY = AddNavButton(navPanel, "Loan Product Config", navY, "LoanProductConfig");
            navY = AddNavButton(navPanel, "Credit Scoring", navY, "CreditScoring");
            navY = AddNavButton(navPanel, "Loan Restructuring", navY, "LoanRestructuring");
            navY = AddNavButton(navPanel, "Collections", navY, "Collections");

            // ACCOUNTING
            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "General Ledger", navY, "GeneralLedger");
            navY = AddNavButton(navPanel, "AR / AP", navY, "ARAP");
            navY = AddNavButton(navPanel, "Cash Management", navY, "CashManagement");
            navY = AddNavButton(navPanel, "Tax Management", navY, "TaxManagement");

            // REPORTS & COMPLIANCE
            navY = AddCategoryHeader(navPanel, "REPORTS & COMPLIANCE", navY);
            navY = AddNavButton(navPanel, "Generate Reports", navY, "GenerateReports");
            navY = AddNavButton(navPanel, "Regulatory Reporting", navY, "RegulatoryReporting");
            navY = AddNavButton(navPanel, "Audit Trail", navY, "AuditTrail");

            // HR & ADMINISTRATION
            navY = AddCategoryHeader(navPanel, "HR & ADMINISTRATION", navY);
            navY = AddNavButton(navPanel, "Payroll", navY, "Payroll");
            navY = AddNavButton(navPanel, "Document Management", navY, "DocumentManagement");

            // BORROWER MANAGEMENT
            navY = AddCategoryHeader(navPanel, "BORROWER MANAGEMENT", navY);
            navY = AddNavButton(navPanel, "Borrower Management", navY, "BorrowerManagement");

            // ANALYTICS
            navY = AddCategoryHeader(navPanel, "ANALYTICS", navY);
            navY = AddNavButton(navPanel, "Analytics Dashboard", navY, "AnalyticsDashboard");
            navY = AddNavButton(navPanel, "Budget & Forecasting", navY, "BudgetForecasting");

            // ACCOUNT
            navY = AddCategoryHeader(navPanel, "ACCOUNT", navY);
            navY = AddNavButton(navPanel, "Logout", navY, "Logout");

            int totalNavHeight = navY + 30;
            navPanel.Size = new Size(203, totalNavHeight);

            // Vertical scrollbar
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

            // Mouse wheel support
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

            header.Controls.Add(lblHeader);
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

            // Handle logout separately
            if (btn.Tag.ToString() == "Logout")
            {
                BtnLogout_Click(sender, e);
                return;
            }

            // Reset previous active button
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
                case "Dashboard":
                    LoadDashboard();
                    break;
                case "UserManagement":
                    LoadUserManagement();
                    break;
                case "LoanManagement":
                    LoadLoanManagement();
                    break;
                case "MSMEManagement":
                    LoadMSMEManagement();
                    break;
                case "Collections":
                    LoadCollections();
                    break;
                case "GeneralLedger":
                    LoadGeneralLedger();
                    break;
                case "ARAP":
                    LoadARAP();
                    break;
                case "CashManagement":
                    LoadCashManagement();
                    break;
                case "TaxManagement":
                    LoadTaxManagement();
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
                case "DocumentManagement":
                    LoadDocumentManagement();
                    break;
                case "BorrowerManagement":
                    LoadBorrowerManagement();
                    break;
                case "AnalyticsDashboard":
                    LoadAnalyticsDashboard();
                    break;
                case "BudgetForecasting":
                    LoadBudgetForecasting();
                    break;
                case "LoanProductConfig":
                    LoadLoanProductConfig();
                    break;
                case "CreditScoring":
                    LoadCreditScoring();
                    break;
                case "LoanRestructuring":
                    LoadLoanRestructuring();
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

        // ─── DASHBOARD ───────────────────────────────────────────────────────────────

        private void LoadDashboard()
        {
            // Page title
            Label lblTitle = new Label();
            lblTitle.Text = "Dashboard";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Welcome back! Here's your overview.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // KPI card data
            var cards = new[]
            {
        new { Title = "Total Borrowers",    Value = "1,284",    Sub = "+12 this month",   Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Active Loans",       Value = "847",      Sub = "₱ 24.6M outstanding", Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Total Disbursed",    Value = "₱ 58.3M",  Sub = "Fiscal Year 2024",  Color = Color.FromArgb(245, 158, 11)  },
        new { Title = "Overdue Loans",      Value = "63",       Sub = "Requires follow-up", Color = Color.FromArgb(239, 68, 68)  },
        new { Title = "Collections Today",  Value = "₱ 142,500",Sub = "28 payments received",Color = Color.FromArgb(99, 102, 241) },
        new { Title = "Pending Applications",Value = "34",      Sub = "Awaiting approval",  Color = Color.FromArgb(20, 184, 166) },
        new { Title = "Loan Products",      Value = "8",        Sub = "Active products",    Color = Color.FromArgb(236, 72, 153) },
        new { Title = "Staff Accounts",     Value = "22",       Sub = "Active users",       Color = Color.FromArgb(107, 114, 128)},
    };

            int cardW = 240, cardH = 110, startX = 30, startY = 90, gapX = 20, gapY = 16;
            int col = 0, row = 0, perRow = 4;

            foreach (var card in cards)
            {
                int x = startX + col * (cardW + gapX);
                int y = startY + row * (cardH + gapY);

                Panel pCard = new Panel();
                pCard.Size = new Size(cardW, cardH);
                pCard.Location = new Point(x, y);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, cardW, cardH, 10, 10));

                // Left accent bar
                Panel accent = new Panel();
                accent.Size = new Size(5, cardH);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 18);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(60, 60, 60);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 52);
                pCard.Controls.Add(lblCardTitle);

                Label lblCardSub = new Label();
                lblCardSub.Text = card.Sub;
                lblCardSub.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                lblCardSub.ForeColor = Color.FromArgb(160, 160, 160);
                lblCardSub.AutoSize = true;
                lblCardSub.Location = new Point(20, 72);
                pCard.Controls.Add(lblCardSub);

                contentPanel.Controls.Add(pCard);

                col++;
                if (col >= perRow) { col = 0; row++; }
            }

            // Recent activity section
            int tableY = startY + 2 * (cardH + gapY) + 20;

            Label lblRecent = new Label();
            lblRecent.Text = "Recent Loan Applications";
            lblRecent.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(45, 45, 45);
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, tableY);
            contentPanel.Controls.Add(lblRecent);

            DataGridView dgv = BuildDataGrid(new Point(30, tableY + 30), new Size(1080, 180));
            dgv.Columns.Add("AppID", "App #");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("Amount", "Loan Amount");
            dgv.Columns.Add("Type", "Product");
            dgv.Columns.Add("Date", "Date Applied");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("LA-2024-001", "Juan dela Cruz", "₱ 50,000", "Micro Business Loan", "Jan 10, 2025", "Approved");
            dgv.Rows.Add("LA-2024-002", "Maria Santos", "₱ 120,000", "SME Expansion Loan", "Jan 11, 2025", "Pending");
            dgv.Rows.Add("LA-2024-003", "Roberto Reyes", "₱ 30,000", "Quick Cash Loan", "Jan 12, 2025", "Under Review");
            dgv.Rows.Add("LA-2024-004", "Ana Lim", "₱ 75,000", "Micro Business Loan", "Jan 13, 2025", "Approved");
            dgv.Rows.Add("LA-2024-005", "Carlos Mendoza", "₱ 200,000", "SME Expansion Loan", "Jan 14, 2025", "Rejected");

            contentPanel.Controls.Add(dgv);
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 65);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add User", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDelete = MakeToolbarButton("Delete", 200, Color.FromArgb(239, 68, 68));
            Button btnResetPw = MakeToolbarButton("Reset Password", 280, Color.FromArgb(99, 102, 241));

            // Search box
            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search users...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnResetPw, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 120), new Size(1080, 540));
            dgv.Columns.Add("UserID", "User ID");
            dgv.Columns.Add("FullName", "Full Name");
            dgv.Columns.Add("Username", "Username");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("Department", "Department");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("LastLogin", "Last Login");

            dgv.Rows.Add("USR-001", "Admin User", "admin", "System Admin", "IT", "Active", "Jan 15, 2025 08:32 AM");
            dgv.Rows.Add("USR-002", "Maria Santos", "m.santos", "Loan Officer", "Operations", "Active", "Jan 15, 2025 09:10 AM");
            dgv.Rows.Add("USR-003", "Roberto Reyes", "r.reyes", "Credit Analyst", "Credit", "Active", "Jan 14, 2025 04:45 PM");
            dgv.Rows.Add("USR-004", "Ana Lim", "a.lim", "Cashier", "Finance", "Active", "Jan 15, 2025 07:55 AM");
            dgv.Rows.Add("USR-005", "Carlos Mendoza", "c.mendoza", "Collections", "Operations", "Inactive", "Jan 10, 2025 02:00 PM");
            dgv.Rows.Add("USR-006", "Luisa Fernandez", "l.fernandez", "Loan Officer", "Operations", "Active", "Jan 13, 2025 11:20 AM");
            dgv.Rows.Add("USR-007", "Jose Bautista", "j.bautista", "Accountant", "Finance", "Active", "Jan 15, 2025 08:00 AM");
            dgv.Rows.Add("USR-008", "Patricia Cruz", "p.cruz", "HR Officer", "HR", "Active", "Jan 12, 2025 03:30 PM");

            contentPanel.Controls.Add(dgv);
        }

        // ─── LOAN MANAGEMENT ─────────────────────────────────────────────────────────

        private void LoadLoanManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Loan Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 65);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Loan", 10, Color.FromArgb(37, 99, 235));
            Button btnView = MakeToolbarButton("View", 120, Color.FromArgb(16, 185, 129));
            Button btnApprove = MakeToolbarButton("Approve", 195, Color.FromArgb(245, 158, 11));
            Button btnReject = MakeToolbarButton("Reject", 280, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 355, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnView, btnApprove, btnReject, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 120), new Size(1080, 540));
            dgv.Columns.Add("LoanID", "Loan ID");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("Product", "Loan Product");
            dgv.Columns.Add("Principal", "Principal");
            dgv.Columns.Add("Balance", "Outstanding");
            dgv.Columns.Add("Rate", "Int. Rate");
            dgv.Columns.Add("Term", "Term");
            dgv.Columns.Add("DueDate", "Next Due");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("LN-2024-001", "Juan dela Cruz", "Micro Business Loan", "₱ 50,000", "₱ 32,500", "2.5%", "24 mos", "Feb 01, 2025", "Active");
            dgv.Rows.Add("LN-2024-002", "Maria Santos", "SME Expansion Loan", "₱ 120,000", "₱ 98,000", "3.0%", "36 mos", "Feb 05, 2025", "Active");
            dgv.Rows.Add("LN-2024-003", "Roberto Reyes", "Quick Cash Loan", "₱ 30,000", "₱ 30,000", "2.0%", "12 mos", "—", "Pending");
            dgv.Rows.Add("LN-2024-004", "Ana Lim", "Micro Business Loan", "₱ 75,000", "₱ 60,000", "2.5%", "24 mos", "Feb 10, 2025", "Active");
            dgv.Rows.Add("LN-2024-005", "Carlos Mendoza", "SME Expansion Loan", "₱ 200,000", "₱ 185,000", "3.0%", "48 mos", "Jan 20, 2025", "Overdue");
            dgv.Rows.Add("LN-2024-006", "Luisa Fernandez", "Micro Business Loan", "₱ 40,000", "₱ 15,200", "2.5%", "24 mos", "Feb 03, 2025", "Active");
            dgv.Rows.Add("LN-2024-007", "Jose Bautista", "Quick Cash Loan", "₱ 25,000", "₱ 25,000", "2.0%", "12 mos", "—", "Under Review");
            dgv.Rows.Add("LN-2024-008", "Patricia Cruz", "SME Expansion Loan", "₱ 150,000", "₱ 0", "3.0%", "36 mos", "—", "Closed");

            contentPanel.Controls.Add(dgv);
        }

        // ─── MSME MANAGEMENT ─────────────────────────────────────────────────────────

        private void LoadMSMEManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "MSME Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage and monitor MSME enterprises in the system.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total MSMEs", Value = "5", Color = Color.FromArgb(37, 99, 235) },
        new { Title = "Micro",       Value = "1", Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Small",       Value = "2", Color = Color.FromArgb(245, 158, 11) },
        new { Title = "Medium",      Value = "2", Color = Color.FromArgb(139, 92, 246) },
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
                lblVal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add MSME", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDelete = MakeToolbarButton("Delete", 200, Color.FromArgb(239, 68, 68));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search by company name...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("MSMEID", "MSME ID");
            dgv.Columns.Add("CompanyName", "Company Name");
            dgv.Columns.Add("Sector", "Sector");
            dgv.Columns.Add("Tier", "Tier");
            dgv.Columns.Add("Contact", "Contact Person");
            dgv.Columns.Add("Email", "Email");
            dgv.Columns.Add("Revenue", "Annual Revenue");
            dgv.Columns.Add("Employees", "Employees");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("MSME-001", "TechStart Solutions", "Technology", "Small", "Sarah Johnson", "sarah@techstart.com", "₱ 450,000", "25", "Active");
            dgv.Rows.Add("MSME-002", "Green Farms Co.", "Agriculture", "Medium", "Michael Brown", "michael@greenfarms.com", "₱ 1,200,000", "48", "Active");
            dgv.Rows.Add("MSME-003", "Urban Retail Ltd", "Trade", "Medium", "Emily Davis", "emily@urbanretail.com", "₱ 980,000", "35", "Active");
            dgv.Rows.Add("MSME-004", "Precision Manufacturing", "Manufacturing", "Small", "David Wilson", "david@precisionmfg.com", "₱ 520,000", "28", "Active");
            dgv.Rows.Add("MSME-005", "CloudNet Services", "Services", "Micro", "Lisa Anderson", "lisa@cloudnet.com", "₱ 180,000", "8", "Inactive");

            contentPanel.Controls.Add(dgv);
        }

        // ─── COLLECTIONS ─────────────────────────────────────────────────────────────

        private void LoadCollections()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Collections";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Track and manage loan repayments and overdue accounts.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Due Today",   Value = "₱ 142,500", Color = Color.FromArgb(37, 99, 235) },
        new { Title = "Collected Today",   Value = "₱ 98,200",  Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Overdue Accounts",  Value = "63",         Color = Color.FromArgb(239, 68, 68) },
        new { Title = "Overdue Amount",    Value = "₱ 820,000",  Color = Color.FromArgb(245, 158, 11) },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnRecord = MakeToolbarButton("+ Record Payment", 10, Color.FromArgb(16, 185, 129));
            Button btnSendNotice = MakeToolbarButton("Send Notice", 135, Color.FromArgb(245, 158, 11));
            Button btnExport = MakeToolbarButton("Export", 235, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrower...";

            toolbar.Controls.AddRange(new Control[] { btnRecord, btnSendNotice, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("LoanID", "Loan ID");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("DueDate", "Due Date");
            dgv.Columns.Add("AmountDue", "Amount Due");
            dgv.Columns.Add("AmountPaid", "Amount Paid");
            dgv.Columns.Add("Balance", "Remaining Balance");
            dgv.Columns.Add("DaysOverdue", "Days Overdue");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("LN-2024-001", "Juan dela Cruz", "Jan 01, 2025", "₱ 2,500", "₱ 2,500", "₱ 0", "0", "Paid");
            dgv.Rows.Add("LN-2024-002", "Maria Santos", "Jan 05, 2025", "₱ 4,200", "₱ 0", "₱ 4,200", "10", "Overdue");
            dgv.Rows.Add("LN-2024-003", "Roberto Reyes", "Jan 10, 2025", "₱ 1,800", "₱ 1,800", "₱ 0", "0", "Paid");
            dgv.Rows.Add("LN-2024-004", "Ana Lim", "Jan 10, 2025", "₱ 3,500", "₱ 2,000", "₱ 1,500", "5", "Partial");
            dgv.Rows.Add("LN-2024-005", "Carlos Mendoza", "Dec 20, 2024", "₱ 6,800", "₱ 0", "₱ 6,800", "26", "Overdue");
            dgv.Rows.Add("LN-2024-006", "Luisa Fernandez", "Jan 03, 2025", "₱ 2,100", "₱ 2,100", "₱ 0", "0", "Paid");
            dgv.Rows.Add("LN-2024-007", "Jose Bautista", "Jan 15, 2025", "₱ 3,200", "₱ 0", "₱ 3,200", "0", "Due Today");
            dgv.Rows.Add("LN-2024-008", "Patricia Cruz", "Dec 15, 2024", "₱ 5,500", "₱ 0", "₱ 5,500", "31", "Overdue");

            contentPanel.Controls.Add(dgv);
        }

        // ─── GENERAL LEDGER ──────────────────────────────────────────────────────────

        private void LoadGeneralLedger()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "General Ledger";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "View and manage all financial journal entries.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 80);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Entry", 10, Color.FromArgb(37, 99, 235));
            Button btnPost = MakeToolbarButton("Post", 120, Color.FromArgb(16, 185, 129));
            Button btnVoid = MakeToolbarButton("Void", 195, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 270, Color.FromArgb(107, 114, 128));

            // Date filter
            Label lblFrom = new Label();
            lblFrom.Text = "From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(580, 12);

            DateTimePicker dtFrom = new DateTimePicker();
            dtFrom.Size = new Size(120, 28);
            dtFrom.Location = new Point(615, 8);
            dtFrom.Font = new Font("Segoe UI", 9);
            dtFrom.Format = DateTimePickerFormat.Short;

            Label lblTo = new Label();
            lblTo.Text = "To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(745, 12);

            DateTimePicker dtTo = new DateTimePicker();
            dtTo.Size = new Size(120, 28);
            dtTo.Location = new Point(768, 8);
            dtTo.Font = new Font("Segoe UI", 9);
            dtTo.Format = DateTimePickerFormat.Short;

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnPost, btnVoid, btnExport, lblFrom, dtFrom, lblTo, dtTo });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgv.Columns.Add("EntryID", "Entry #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("Account", "Account");
            dgv.Columns.Add("AccountCode", "Acct. Code");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Reference", "Reference");
            dgv.Columns.Add("Debit", "Debit (₱)");
            dgv.Columns.Add("Credit", "Credit (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("JE-2025-001", "Jan 01, 2025", "Cash on Hand", "1010", "Loan disbursement - Juan dela Cruz", "LN-2024-001", "50,000.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-002", "Jan 01, 2025", "Loans Receivable", "1200", "Loan disbursement - Juan dela Cruz", "LN-2024-001", "—", "50,000.00", "Posted");
            dgv.Rows.Add("JE-2025-003", "Jan 05, 2025", "Cash on Hand", "1010", "Loan repayment - Juan dela Cruz", "COL-001", "2,500.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-004", "Jan 05, 2025", "Interest Income", "4010", "Interest earned - Jan 2025", "COL-001", "—", "2,500.00", "Posted");
            dgv.Rows.Add("JE-2025-005", "Jan 10, 2025", "Cash on Hand", "1010", "Loan disbursement - Maria Santos", "LN-2024-002", "120,000.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-006", "Jan 10, 2025", "Loans Receivable", "1200", "Loan disbursement - Maria Santos", "LN-2024-002", "—", "120,000.00", "Posted");
            dgv.Rows.Add("JE-2025-007", "Jan 12, 2025", "Penalty Income", "4020", "Late payment penalty - Carlos Mendoza", "COL-005", "—", "680.00", "Posted");
            dgv.Rows.Add("JE-2025-008", "Jan 15, 2025", "Operating Expense", "5010", "Staff salaries - January 2025", "PAY-001", "85,000.00", "—", "Draft");

            contentPanel.Controls.Add(dgv);
        }

        // ─── AR / AP ─────────────────────────────────────────────────────────────────

        private void LoadARAP()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Accounts Receivable / Accounts Payable";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            // Tab-style toggle
            Button btnAR = new Button();
            btnAR.Text = "Accounts Receivable";
            btnAR.Size = new Size(200, 35);
            btnAR.Location = new Point(30, 65);
            btnAR.BackColor = Color.FromArgb(37, 99, 235);
            btnAR.ForeColor = Color.White;
            btnAR.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAR.FlatStyle = FlatStyle.Flat;
            btnAR.FlatAppearance.BorderSize = 0;
            btnAR.Cursor = Cursors.Hand;

            Button btnAP = new Button();
            btnAP.Text = "Accounts Payable";
            btnAP.Size = new Size(200, 35);
            btnAP.Location = new Point(235, 65);
            btnAP.BackColor = Color.FromArgb(200, 200, 200);
            btnAP.ForeColor = Color.FromArgb(60, 60, 60);
            btnAP.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAP.FlatStyle = FlatStyle.Flat;
            btnAP.FlatAppearance.BorderSize = 0;
            btnAP.Cursor = Cursors.Hand;

            contentPanel.Controls.Add(btnAR);
            contentPanel.Controls.Add(btnAP);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Receivable", Value = "₱ 2.4M",  Color = Color.FromArgb(37, 99, 235) },
        new { Title = "Total Payable",    Value = "₱ 380,000", Color = Color.FromArgb(239, 68, 68) },
        new { Title = "Net Position",     Value = "₱ 2.02M", Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Overdue AR",       Value = "₱ 820,000", Color = Color.FromArgb(245, 158, 11) },
    };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 115);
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 210);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Invoice", 10, Color.FromArgb(37, 99, 235));
            Button btnMarkPaid = MakeToolbarButton("Mark Paid", 120, Color.FromArgb(16, 185, 129));
            Button btnVoid = MakeToolbarButton("Void", 210, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 285, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnMarkPaid, btnVoid, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // AR Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 265), new Size(1080, 390));
            dgv.Columns.Add("InvoiceID", "Invoice #");
            dgv.Columns.Add("Borrower", "Borrower / Vendor");
            dgv.Columns.Add("Type", "Type");
            dgv.Columns.Add("IssueDate", "Issue Date");
            dgv.Columns.Add("DueDate", "Due Date");
            dgv.Columns.Add("Amount", "Amount (₱)");
            dgv.Columns.Add("Paid", "Paid (₱)");
            dgv.Columns.Add("Balance", "Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("INV-2025-001", "Juan dela Cruz", "Receivable", "Jan 01, 2025", "Feb 01, 2025", "2,500.00", "2,500.00", "0.00", "Paid");
            dgv.Rows.Add("INV-2025-002", "Maria Santos", "Receivable", "Jan 05, 2025", "Feb 05, 2025", "4,200.00", "0.00", "4,200.00", "Overdue");
            dgv.Rows.Add("INV-2025-003", "Office Supplies Co.", "Payable", "Jan 08, 2025", "Jan 22, 2025", "12,500.00", "12,500.00", "0.00", "Paid");
            dgv.Rows.Add("INV-2025-004", "Ana Lim", "Receivable", "Jan 10, 2025", "Feb 10, 2025", "3,500.00", "2,000.00", "1,500.00", "Partial");
            dgv.Rows.Add("INV-2025-005", "IT Services Inc.", "Payable", "Jan 10, 2025", "Feb 10, 2025", "45,000.00", "0.00", "45,000.00", "Pending");
            dgv.Rows.Add("INV-2025-006", "Carlos Mendoza", "Receivable", "Dec 20, 2024", "Jan 20, 2025", "6,800.00", "0.00", "6,800.00", "Overdue");
            dgv.Rows.Add("INV-2025-007", "Building Lease Corp.", "Payable", "Jan 01, 2025", "Jan 31, 2025", "35,000.00", "35,000.00", "0.00", "Paid");
            dgv.Rows.Add("INV-2025-008", "Luisa Fernandez", "Receivable", "Jan 03, 2025", "Feb 03, 2025", "2,100.00", "2,100.00", "0.00", "Paid");

            contentPanel.Controls.Add(dgv);
        }
        // ─── CASH MANAGEMENT ─────────────────────────────────────────────────────────

        private void LoadCashManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Cash Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Monitor cash flow, fund transfers, and bank account balances.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Cash on Hand",  Value = "₱ 1.2M",   Color = Color.FromArgb(37, 99, 235)   },
        new { Title = "Total Bank Balance",  Value = "₱ 4.8M",   Color = Color.FromArgb(16, 185, 129)  },
        new { Title = "Cash In Today",       Value = "₱ 98,200", Color = Color.FromArgb(99, 102, 241)  },
        new { Title = "Cash Out Today",      Value = "₱ 45,000", Color = Color.FromArgb(239, 68, 68)   },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Transaction", 10, Color.FromArgb(37, 99, 235));
            Button btnTransfer = MakeToolbarButton("Fund Transfer", 145, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 255, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search transactions...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnTransfer, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("TxnID", "Txn #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("Type", "Type");
            dgv.Columns.Add("Account", "Account");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("CashIn", "Cash In (₱)");
            dgv.Columns.Add("CashOut", "Cash Out (₱)");
            dgv.Columns.Add("Balance", "Running Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("TXN-001", "Jan 01, 2025", "Cash In", "Cash on Hand", "Loan repayment - Juan dela Cruz", "2,500.00", "—", "1,202,500.00", "Posted");
            dgv.Rows.Add("TXN-002", "Jan 05, 2025", "Cash Out", "BDO Savings", "Loan disbursement - Maria Santos", "—", "120,000.00", "1,082,500.00", "Posted");
            dgv.Rows.Add("TXN-003", "Jan 08, 2025", "Cash In", "BPI Current", "Loan repayment - Ana Lim", "3,500.00", "—", "1,086,000.00", "Posted");
            dgv.Rows.Add("TXN-004", "Jan 10, 2025", "Cash Out", "Cash on Hand", "Office supplies payment", "—", "12,500.00", "1,073,500.00", "Posted");
            dgv.Rows.Add("TXN-005", "Jan 12, 2025", "Fund Transfer", "BDO to BPI", "Inter-account transfer", "50,000.00", "50,000.00", "1,073,500.00", "Posted");
            dgv.Rows.Add("TXN-006", "Jan 14, 2025", "Cash In", "Cash on Hand", "Loan repayment - Luisa Fernandez", "2,100.00", "—", "1,075,600.00", "Posted");
            dgv.Rows.Add("TXN-007", "Jan 15, 2025", "Cash Out", "BPI Current", "IT services payment", "—", "45,000.00", "1,030,600.00", "Posted");
            dgv.Rows.Add("TXN-008", "Jan 15, 2025", "Cash In", "BDO Savings", "Collections batch - Jan 15", "98,200.00", "—", "1,128,800.00", "Posted");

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

            // Stat cards
            var cards = new[]
            {
        new { Title = "Tax Due This Month", Value = "₱ 48,200",  Color = Color.FromArgb(239, 68, 68)   },
        new { Title = "Tax Paid YTD",       Value = "₱ 320,500", Color = Color.FromArgb(16, 185, 129)  },
        new { Title = "Pending Filings",    Value = "3",          Color = Color.FromArgb(245, 158, 11)  },
        new { Title = "Next Filing Due",    Value = "Jan 25",     Color = Color.FromArgb(37, 99, 235)   },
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

            // Toolbar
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

            // Grid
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

            // Report type cards
            var reports = new[]
            {
        new { Title = "Loan Portfolio Report",      Desc = "Summary of all active, closed, and overdue loans",   Color = Color.FromArgb(37, 99, 235)   },
        new { Title = "Collection Report",          Desc = "Daily, weekly, monthly collection summaries",        Color = Color.FromArgb(16, 185, 129)  },
        new { Title = "Financial Statement",        Desc = "Income statement, balance sheet, cash flow",         Color = Color.FromArgb(245, 158, 11)  },
        new { Title = "Borrower Report",            Desc = "Borrower profile and loan history summary",          Color = Color.FromArgb(99, 102, 241)  },
        new { Title = "Overdue & Delinquency",      Desc = "Accounts with missed or late payments",              Color = Color.FromArgb(239, 68, 68)   },
        new { Title = "Tax Summary Report",         Desc = "Taxable income, VAT, and withholding summaries",     Color = Color.FromArgb(20, 184, 166)  },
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

            // Date range and export section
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

            // Recent reports grid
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
            dgv.Rows.Add("RPT-002", "Collection Report", "Jan 2025", "Maria Santos", "Jan 14, 2025 04:30 PM", "Excel");
            dgv.Rows.Add("RPT-003", "Financial Statement", "Q4 2024", "Admin User", "Jan 10, 2025 10:15 AM", "PDF");
            dgv.Rows.Add("RPT-004", "Overdue & Delinquency", "Jan 1-15, 2025", "Roberto Reyes", "Jan 13, 2025 02:00 PM", "Excel");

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

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Submissions",  Value = "24",      Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Pending Submission", Value = "3",       Color = Color.FromArgb(245, 158, 11) },
        new { Title = "Overdue Filings",    Value = "1",       Color = Color.FromArgb(239, 68, 68)  },
        new { Title = "Next Deadline",      Value = "Jan 25",  Color = Color.FromArgb(16, 185, 129) },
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

            // Toolbar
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

            // Grid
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

            // Toolbar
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

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgv.Columns.Add("LogID", "Log #");
            dgv.Columns.Add("DateTime", "Date & Time");
            dgv.Columns.Add("User", "User");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("Module", "Module");
            dgv.Columns.Add("Action", "Action");
            dgv.Columns.Add("Details", "Details");
            dgv.Columns.Add("IPAddress", "IP Address");

            dgv.Rows.Add("LOG-001", "Jan 15, 2025 08:32 AM", "admin", "System Admin", "Login", "User Login", "Successful login", "192.168.1.10");
            dgv.Rows.Add("LOG-002", "Jan 15, 2025 08:35 AM", "admin", "System Admin", "Loan Management", "View Record", "Viewed LN-2024-005", "192.168.1.10");
            dgv.Rows.Add("LOG-003", "Jan 15, 2025 08:40 AM", "m.santos", "Loan Officer", "Login", "User Login", "Successful login", "192.168.1.12");
            dgv.Rows.Add("LOG-004", "Jan 15, 2025 09:00 AM", "admin", "System Admin", "Loan Management", "Status Update", "LN-2024-003 set to Approved", "192.168.1.10");
            dgv.Rows.Add("LOG-005", "Jan 15, 2025 09:15 AM", "m.santos", "Loan Officer", "Collections", "Record Payment", "Payment recorded for LN-2024-001", "192.168.1.12");
            dgv.Rows.Add("LOG-006", "Jan 15, 2025 09:30 AM", "r.reyes", "Credit Analyst", "Login", "User Login", "Successful login", "192.168.1.14");
            dgv.Rows.Add("LOG-007", "Jan 15, 2025 10:00 AM", "admin", "System Admin", "User Management", "Add Record", "New user a.lim created", "192.168.1.10");
            dgv.Rows.Add("LOG-008", "Jan 15, 2025 10:45 AM", "r.reyes", "Credit Analyst", "Borrower Management", "Edit Record", "Updated borrower profile BRW-002", "192.168.1.14");
            dgv.Rows.Add("LOG-009", "Jan 15, 2025 11:00 AM", "m.santos", "Loan Officer", "Loan Management", "Add Record", "New loan application LA-2024-009 created", "192.168.1.12");
            dgv.Rows.Add("LOG-010", "Jan 15, 2025 11:30 AM", "admin", "System Admin", "Generate Reports", "Export", "Loan Portfolio Report exported as PDF", "192.168.1.10");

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

            // Stat cards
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

            // Toolbar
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

            // Grid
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

            dgv.Rows.Add("EMP-001", "Admin User", "System Admin", "35,000.00", "5,000.00", "40,000.00", "1,350.00", "450.00", "200.00", "3,200.00", "34,800.00", "Processed");
            dgv.Rows.Add("EMP-002", "Maria Santos", "Loan Officer", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-003", "Roberto Reyes", "Credit Analyst", "20,000.00", "2,500.00", "22,500.00", "800.00", "281.25", "200.00", "950.00", "20,268.75", "Processed");
            dgv.Rows.Add("EMP-004", "Ana Lim", "Cashier", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "Processed");
            dgv.Rows.Add("EMP-005", "Carlos Mendoza", "Collections", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "On Hold");
            dgv.Rows.Add("EMP-006", "Luisa Fernandez", "Loan Officer", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-007", "Jose Bautista", "Accountant", "25,000.00", "3,500.00", "28,500.00", "1,000.00", "375.00", "200.00", "1,500.00", "25,425.00", "Processed");
            dgv.Rows.Add("EMP-008", "Patricia Cruz", "HR Officer", "20,000.00", "2,500.00", "22,500.00", "800.00", "281.25", "200.00", "950.00", "20,268.75", "Processed");

            contentPanel.Controls.Add(dgv);
        }

        // ─── DOCUMENT MANAGEMENT ─────────────────────────────────────────────────────

        private void LoadDocumentManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Document Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Upload, organize, and manage business and loan documents.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Documents", Value = "284",   Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Pending Review",  Value = "12",    Color = Color.FromArgb(245, 158, 11) },
        new { Title = "Expiring Soon",   Value = "5",     Color = Color.FromArgb(239, 68, 68)  },
        new { Title = "Storage Used",    Value = "2.4 GB",Color = Color.FromArgb(99, 102, 241) },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnUpload = MakeToolbarButton("+ Upload", 10, Color.FromArgb(37, 99, 235));
            Button btnDownload = MakeToolbarButton("Download", 110, Color.FromArgb(16, 185, 129));
            Button btnDelete = MakeToolbarButton("Delete", 205, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 285, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search documents...";

            toolbar.Controls.AddRange(new Control[] { btnUpload, btnDownload, btnDelete, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("DocID", "Document #");
            dgv.Columns.Add("DocName", "Document Name");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("RelatedTo", "Related To");
            dgv.Columns.Add("UploadedBy", "Uploaded By");
            dgv.Columns.Add("UploadDate", "Upload Date");
            dgv.Columns.Add("ExpiryDate", "Expiry Date");
            dgv.Columns.Add("FileType", "File Type");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("DOC-001", "Business Permit 2025", "Compliance", "TechStart Solutions", "Admin User", "Jan 02, 2025", "Dec 31, 2025", "PDF", "Active");
            dgv.Rows.Add("DOC-002", "Loan Agreement - Juan dela Cruz", "Loan", "LN-2024-001", "Maria Santos", "Jan 01, 2025", "Jan 01, 2027", "PDF", "Active");
            dgv.Rows.Add("DOC-003", "BIR Certificate of Registration", "Tax", "TechStart Solutions", "Admin User", "Jan 05, 2025", "N/A", "PDF", "Active");
            dgv.Rows.Add("DOC-004", "Promissory Note - Maria Santos", "Loan", "LN-2024-002", "Maria Santos", "Jan 10, 2025", "Jan 10, 2028", "PDF", "Active");
            dgv.Rows.Add("DOC-005", "Employee Contract - R. Reyes", "HR", "EMP-003", "Patricia Cruz", "Jan 03, 2025", "Dec 31, 2025", "DOCX", "Expiring Soon");
            dgv.Rows.Add("DOC-006", "Collateral Deed - Ana Lim", "Loan", "LN-2024-004", "Roberto Reyes", "Jan 10, 2025", "N/A", "PDF", "Pending Review");
            dgv.Rows.Add("DOC-007", "SEC Registration Certificate", "Compliance", "TechStart Solutions", "Admin User", "Jan 02, 2025", "N/A", "PDF", "Active");
            dgv.Rows.Add("DOC-008", "Payroll Summary - Dec 2024", "Payroll", "Payroll", "Jose Bautista", "Jan 05, 2025", "N/A", "XLSX", "Active");

            contentPanel.Controls.Add(dgv);
        }

        // ─── BORROWER MANAGEMENT ─────────────────────────────────────────────────────

        private void LoadBorrowerManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Borrower Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage borrower profiles, credit scores, and loan history.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Borrowers",   Value = "1,284", Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Active Borrowers",  Value = "847",   Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Delinquent",        Value = "63",    Color = Color.FromArgb(239, 68, 68)  },
        new { Title = "New This Month",    Value = "12",    Color = Color.FromArgb(245, 158, 11) },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 135, Color.FromArgb(245, 158, 11));
            Button btnView = MakeToolbarButton("View Profile", 210, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 310, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrower...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnView, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("FullName", "Full Name");
            dgv.Columns.Add("Contact", "Contact");
            dgv.Columns.Add("Address", "Address");
            dgv.Columns.Add("TotalLoans", "Total Loans");
            dgv.Columns.Add("ActiveLoans", "Active Loans");
            dgv.Columns.Add("TotalBalance", "Outstanding (₱)");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("PaymentStatus", "Payment Status");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "09171234567", "Davao City", "3", "1", "32,500.00", "820", "Good", "Active");
            dgv.Rows.Add("BRW-002", "Maria Santos", "09181234567", "Tagum City", "2", "1", "98,000.00", "740", "Good", "Active");
            dgv.Rows.Add("BRW-003", "Roberto Reyes", "09191234567", "Davao City", "1", "1", "30,000.00", "680", "Fair", "Active");
            dgv.Rows.Add("BRW-004", "Ana Lim", "09201234567", "Digos City", "2", "1", "60,000.00", "790", "Good", "Active");
            dgv.Rows.Add("BRW-005", "Carlos Mendoza", "09211234567", "Davao City", "3", "1", "185,000.00", "520", "Poor", "Delinquent");
            dgv.Rows.Add("BRW-006", "Luisa Fernandez", "09221234567", "Panabo City", "2", "1", "15,200.00", "810", "Good", "Active");
            dgv.Rows.Add("BRW-007", "Jose Bautista", "09231234567", "Davao City", "1", "1", "25,000.00", "660", "Fair", "Active");
            dgv.Rows.Add("BRW-008", "Patricia Cruz", "09241234567", "Tagum City", "1", "0", "0.00", "870", "Excellent", "Inactive");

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

            // Stat cards
            var cards = new[]
            {
        new { Title = "Portfolio Growth",   Value = "+18.4%", Color = Color.FromArgb(16, 185, 129)  },
        new { Title = "Collection Rate",    Value = "92.3%",  Color = Color.FromArgb(37, 99, 235)   },
        new { Title = "Default Rate",       Value = "4.9%",   Color = Color.FromArgb(239, 68, 68)   },
        new { Title = "Avg Credit Score",   Value = "724",    Color = Color.FromArgb(245, 158, 11)  },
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

            // Loan Status Breakdown panel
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

            // Bar chart simulation
            var bars = new[]
            {
        new { Label = "Active",       Value = 847, Max = 1284, Color = Color.FromArgb(37, 99, 235)   },
        new { Label = "Overdue",      Value = 63,  Max = 1284, Color = Color.FromArgb(239, 68, 68)   },
        new { Label = "Closed",       Value = 320, Max = 1284, Color = Color.FromArgb(16, 185, 129)  },
        new { Label = "Pending",      Value = 54,  Max = 1284, Color = Color.FromArgb(245, 158, 11)  },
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

            // Monthly Collections panel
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
        new { Month = "Aug",  Value = 820000  },
        new { Month = "Sep",  Value = 950000  },
        new { Month = "Oct",  Value = 880000  },
        new { Month = "Nov",  Value = 1050000 },
        new { Month = "Dec",  Value = 1200000 },
        new { Month = "Jan",  Value = 980000  },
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

            // Borrower Risk Distribution
            Panel riskPanel = new Panel();
            riskPanel.Size = new Size(1080, 160);
            riskPanel.Location = new Point(30, 480);
            riskPanel.BackColor = Color.White;
            riskPanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 1080, 160, 10, 10));

            Label lblRiskTitle = new Label();
            lblRiskTitle.Text = "Borrower Credit Score Distribution";
            lblRiskTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRiskTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblRiskTitle.AutoSize = true;
            lblRiskTitle.Location = new Point(16, 14);
            riskPanel.Controls.Add(lblRiskTitle);

            var risks = new[]
            {
        new { Label = "Excellent (800+)", Value = "18%",  Count = "231",  Color = Color.FromArgb(16, 185, 129)  },
        new { Label = "Good (700-799)",   Value = "42%",  Count = "539",  Color = Color.FromArgb(37, 99, 235)   },
        new { Label = "Fair (600-699)",   Value = "28%",  Count = "360",  Color = Color.FromArgb(245, 158, 11)  },
        new { Label = "Poor (Below 600)", Value = "12%",  Count = "154",  Color = Color.FromArgb(239, 68, 68)   },
    };

            int riskX = 30;
            foreach (var risk in risks)
            {
                Panel riskCard = new Panel();
                riskCard.Size = new Size(240, 90);
                riskCard.Location = new Point(riskX, 45);
                riskCard.BackColor = Color.FromArgb(248, 249, 250);
                riskPanel.Controls.Add(riskCard);

                Panel riskAccent = new Panel();
                riskAccent.Size = new Size(5, 90);
                riskAccent.Location = new Point(0, 0);
                riskAccent.BackColor = risk.Color;
                riskCard.Controls.Add(riskAccent);

                Label lblRiskPct = new Label();
                lblRiskPct.Text = risk.Value;
                lblRiskPct.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblRiskPct.ForeColor = risk.Color;
                lblRiskPct.AutoSize = true;
                lblRiskPct.Location = new Point(16, 10);
                riskCard.Controls.Add(lblRiskPct);

                Label lblRiskLabel = new Label();
                lblRiskLabel.Text = risk.Label;
                lblRiskLabel.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblRiskLabel.ForeColor = Color.FromArgb(80, 80, 80);
                lblRiskLabel.AutoSize = true;
                lblRiskLabel.Location = new Point(16, 48);
                riskCard.Controls.Add(lblRiskLabel);

                Label lblRiskCount = new Label();
                lblRiskCount.Text = risk.Count + " borrowers";
                lblRiskCount.Font = new Font("Segoe UI", 8);
                lblRiskCount.ForeColor = Color.FromArgb(140, 140, 140);
                lblRiskCount.AutoSize = true;
                lblRiskCount.Location = new Point(16, 66);
                riskCard.Controls.Add(lblRiskCount);

                riskPanel.Controls.Add(riskCard);
                riskX += 260;
            }

            contentPanel.Controls.Add(riskPanel);
        }
        // ─── BUDGET & FORECASTING ────────────────────────────────────────────────────
        private void LoadBudgetForecasting()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Budget & Forecasting";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Plan, monitor, and forecast financial performance and budgets.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Annual Budget",     Value = "₱ 8.5M",   Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Budget Used",       Value = "₱ 2.1M",   Color = Color.FromArgb(245, 158, 11) },
        new { Title = "Remaining Budget",  Value = "₱ 6.4M",   Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Projected Revenue", Value = "₱ 12.3M",  Color = Color.FromArgb(99, 102, 241) },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Budget", 10, Color.FromArgb(37, 99, 235));
            Button btnForecast = MakeToolbarButton("Run Forecast", 120, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 230, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnForecast, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BudgetID", "Budget #");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("AnnualBudget", "Annual Budget (₱)");
            dgv.Columns.Add("Q1", "Q1 (₱)");
            dgv.Columns.Add("Q2", "Q2 (₱)");
            dgv.Columns.Add("Q3", "Q3 (₱)");
            dgv.Columns.Add("Q4", "Q4 (₱)");
            dgv.Columns.Add("ActualSpent", "Actual Spent (₱)");
            dgv.Columns.Add("Variance", "Variance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BDG-001", "Loan Disbursements", "Capital for loan releases", "5,000,000.00", "1,250,000.00", "1,250,000.00", "1,250,000.00", "1,250,000.00", "1,820,000.00", "+3,180,000.00", "On Track");
            dgv.Rows.Add("BDG-002", "Operating Expenses", "Salaries and utilities", "1,800,000.00", "450,000.00", "450,000.00", "450,000.00", "450,000.00", "85,000.00", "+1,715,000.00", "On Track");
            dgv.Rows.Add("BDG-003", "Marketing", "Promotions and campaigns", "300,000.00", "75,000.00", "75,000.00", "75,000.00", "75,000.00", "42,000.00", "+258,000.00", "On Track");
            dgv.Rows.Add("BDG-004", "Technology", "Software and IT infrastructure", "500,000.00", "125,000.00", "125,000.00", "125,000.00", "125,000.00", "145,000.00", "+355,000.00", "On Track");
            dgv.Rows.Add("BDG-005", "Compliance & Legal", "Regulatory fees and legal costs", "200,000.00", "50,000.00", "50,000.00", "50,000.00", "50,000.00", "18,000.00", "+182,000.00", "On Track");
            dgv.Rows.Add("BDG-006", "Training & Development", "Staff training programs", "150,000.00", "37,500.00", "37,500.00", "37,500.00", "37,500.00", "0.00", "+150,000.00", "Not Started");
            dgv.Rows.Add("BDG-007", "Contingency Fund", "Emergency and unforeseen expenses", "550,000.00", "137,500.00", "137,500.00", "137,500.00", "137,500.00", "0.00", "+550,000.00", "On Track");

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
            lblSub.Text = "Define and manage loan products, interest rates, and terms.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Products",  Value = "8",  Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Active Products", Value = "6",  Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Inactive",        Value = "2",  Color = Color.FromArgb(107, 114, 128)},
        new { Title = "Avg Interest",    Value = "2.8%",Color = Color.FromArgb(245, 158, 11)},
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

            // Toolbar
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

            // Grid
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

        // ─── CREDIT SCORING ──────────────────────────────────────────────────────────

        private void LoadCreditScoring()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Credit Scoring";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Automated borrower credit scores based on repayment behavior.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Excellent (800+)", Value = "231",  Color = Color.FromArgb(16, 185, 129)  },
        new { Title = "Good (700-799)",   Value = "539",  Color = Color.FromArgb(37, 99, 235)   },
        new { Title = "Fair (600-699)",   Value = "360",  Color = Color.FromArgb(245, 158, 11)  },
        new { Title = "Poor (Below 600)", Value = "154",  Color = Color.FromArgb(239, 68, 68)   },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnRecalculate = MakeToolbarButton("Recalculate All", 10, Color.FromArgb(37, 99, 235));
            Button btnExport = MakeToolbarButton("Export", 135, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrower...";

            toolbar.Controls.AddRange(new Control[] { btnRecalculate, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("FullName", "Full Name");
            dgv.Columns.Add("TotalLoans", "Total Loans");
            dgv.Columns.Add("OnTime", "On-Time Payments");
            dgv.Columns.Add("Late", "Late Payments");
            dgv.Columns.Add("Missed", "Missed Payments");
            dgv.Columns.Add("PaymentRate", "Payment Rate");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("ScoreRating", "Rating");
            dgv.Columns.Add("LastUpdated", "Last Updated");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "3", "28", "2", "0", "98.3%", "820", "Excellent", "Jan 15, 2025");
            dgv.Rows.Add("BRW-002", "Maria Santos", "2", "18", "4", "0", "92.5%", "740", "Good", "Jan 15, 2025");
            dgv.Rows.Add("BRW-003", "Roberto Reyes", "1", "10", "5", "1", "83.2%", "680", "Fair", "Jan 15, 2025");
            dgv.Rows.Add("BRW-004", "Ana Lim", "2", "22", "2", "0", "96.4%", "790", "Good", "Jan 15, 2025");
            dgv.Rows.Add("BRW-005", "Carlos Mendoza", "3", "14", "8", "5", "62.1%", "520", "Poor", "Jan 15, 2025");
            dgv.Rows.Add("BRW-006", "Luisa Fernandez", "2", "24", "1", "0", "98.8%", "810", "Excellent", "Jan 15, 2025");
            dgv.Rows.Add("BRW-007", "Jose Bautista", "1", "8", "4", "0", "88.5%", "660", "Fair", "Jan 15, 2025");
            dgv.Rows.Add("BRW-008", "Patricia Cruz", "1", "36", "0", "0", "100%", "870", "Excellent", "Jan 15, 2025");

            contentPanel.Controls.Add(dgv);
        }

        // ─── LOAN RESTRUCTURING ──────────────────────────────────────────────────────

        private void LoadLoanRestructuring()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Loan Restructuring";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage loan restructuring requests and modified repayment terms.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // Stat cards
            var cards = new[]
            {
        new { Title = "Total Requests",   Value = "18",  Color = Color.FromArgb(37, 99, 235)  },
        new { Title = "Pending Approval", Value = "5",   Color = Color.FromArgb(245, 158, 11) },
        new { Title = "Approved",         Value = "11",  Color = Color.FromArgb(16, 185, 129) },
        new { Title = "Rejected",         Value = "2",   Color = Color.FromArgb(239, 68, 68)  },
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

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Request", 10, Color.FromArgb(37, 99, 235));
            Button btnApprove = MakeToolbarButton("Approve", 125, Color.FromArgb(16, 185, 129));
            Button btnReject = MakeToolbarButton("Reject", 210, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 285, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnApprove, btnReject, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // Grid
            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("RequestID", "Request #");
            dgv.Columns.Add("LoanID", "Loan ID");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("OriginalTerm", "Original Term");
            dgv.Columns.Add("NewTerm", "New Term");
            dgv.Columns.Add("OriginalRate", "Original Rate");
            dgv.Columns.Add("NewRate", "New Rate");
            dgv.Columns.Add("Balance", "Outstanding (₱)");
            dgv.Columns.Add("Reason", "Reason");
            dgv.Columns.Add("RequestDate", "Request Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("RST-001", "LN-2024-005", "Carlos Mendoza", "48 mos", "60 mos", "3.0%", "2.5%", "185,000.00", "Financial Difficulty", "Jan 05, 2025", "Approved");
            dgv.Rows.Add("RST-002", "LN-2024-002", "Maria Santos", "36 mos", "48 mos", "3.0%", "2.8%", "98,000.00", "Business Expansion", "Jan 08, 2025", "Pending");
            dgv.Rows.Add("RST-003", "LN-2024-007", "Jose Bautista", "12 mos", "24 mos", "2.0%", "2.0%", "25,000.00", "Financial Difficulty", "Jan 10, 2025", "Pending");
            dgv.Rows.Add("RST-004", "LN-2024-001", "Juan dela Cruz", "24 mos", "36 mos", "2.5%", "2.3%", "32,500.00", "Medical Emergency", "Jan 03, 2025", "Approved");
            dgv.Rows.Add("RST-005", "LN-2024-004", "Ana Lim", "24 mos", "30 mos", "2.5%", "2.5%", "60,000.00", "Business Slowdown", "Jan 12, 2025", "Pending");
            dgv.Rows.Add("RST-006", "LN-2024-006", "Luisa Fernandez", "24 mos", "36 mos", "2.5%", "2.0%", "15,200.00", "Financial Difficulty", "Dec 28, 2024", "Approved");
            dgv.Rows.Add("RST-007", "LN-2024-003", "Roberto Reyes", "12 mos", "18 mos", "2.0%", "2.0%", "30,000.00", "Insufficient Income", "Jan 11, 2025", "Rejected");
            dgv.Rows.Add("RST-008", "LN-2024-008", "Patricia Cruz", "36 mos", "48 mos", "3.0%", "2.5%", "0.00", "Loan Already Closed", "Jan 14, 2025", "Rejected");

            contentPanel.Controls.Add(dgv);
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