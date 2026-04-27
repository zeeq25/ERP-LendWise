using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;
        private string userLastName;
        private string userTier;
        private string userCompany;

        public ManagerForm(string firstName, string lastName, string tier, string company)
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
            this.Text = "LendWise ERP - Manager";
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

            // LOAN OPERATIONS (Micro, Small, Medium)
            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Management", navY, "LoanManagement");

            // ACCOUNTING (Micro, Small, Medium)
            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "General Ledger", navY, "GeneralLedger");
            navY = AddNavButton(navPanel, "AR / AP", navY, "ARAP");
            navY = AddNavButton(navPanel, "Tax Management", navY, "TaxManagement");
            navY = AddNavButton(navPanel, "Cash Management", navY, "CashManagement");

            // REPORTS & COMPLIANCE (Micro, Small, Medium)
            navY = AddCategoryHeader(navPanel, "REPORTS & COMPLIANCE", navY);
            navY = AddNavButton(navPanel, "Generate Reports", navY, "GenerateReports");

            // Audit Trail - Small & Medium only
            if (userTier == "Small" || userTier == "Medium")
                navY = AddNavButton(navPanel, "Audit Trail", navY, "AuditTrail");

            // Regulatory Reporting placeholder (not in manager scope but listed for reference — excluded per use case)

            // DOCUMENT MANAGEMENT (Micro, Small, Medium)
            navY = AddCategoryHeader(navPanel, "DOCUMENTS", navY);
            navY = AddNavButton(navPanel, "Document Management", navY, "DocumentManagement");

            // HR & ADMINISTRATION — Small & Medium only
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "HR & ADMINISTRATION", navY);
                navY = AddNavButton(navPanel, "Payroll", navY, "Payroll");
            }

            // BORROWER & CREDIT — Small & Medium only
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "BORROWER & CREDIT", navY);
                navY = AddNavButton(navPanel, "Borrower Management", navY, "BorrowerManagement");
                navY = AddNavButton(navPanel, "Loan Restructuring", navY, "LoanRestructuring");
                navY = AddNavButton(navPanel, "Credit Scoring", navY, "CreditScoring");
            }

            // ANALYTICS — Medium only
            if (userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "ANALYTICS", navY);
                navY = AddNavButton(navPanel, "Budget & Forecasting", navY, "BudgetForecasting");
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
            lblUser.Text = userFirstName + " " + userLastName + "  |  Manager  |  " + userCompany + "  |  " + userTier;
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
                case "LoanManagement":
                    LoadLoanManagement();
                    break;
                case "GeneralLedger":
                    LoadGeneralLedger();
                    break;
                case "ARAP":
                    LoadARAP();
                    break;
                case "TaxManagement":
                    LoadTaxManagement();
                    break;
                case "CashManagement":
                    LoadCashManagement();
                    break;
                case "GenerateReports":
                    LoadGenerateReports();
                    break;
                case "AuditTrail":
                    LoadAuditTrail();
                    break;
                case "DocumentManagement":
                    LoadDocumentManagement();
                    break;
                case "Payroll":
                    LoadPayroll();
                    break;
                case "BorrowerManagement":
                    LoadBorrowerManagement();
                    break;
                case "LoanRestructuring":
                    LoadLoanRestructuring();
                    break;
                case "CreditScoring":
                    LoadCreditScoring();
                    break;
                case "BudgetForecasting":
                    LoadBudgetForecasting();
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

            Label lblSub = new Label();
            lblSub.Text = "Manage loan applications, approvals, and disbursements.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Loans",      Value = "1,284",     Color = Color.FromArgb(37, 99, 235)   },
                new { Title = "Active Loans",     Value = "847",       Color = Color.FromArgb(16, 185, 129)  },
                new { Title = "Pending Approval", Value = "54",        Color = Color.FromArgb(245, 158, 11)  },
                new { Title = "Total Portfolio",  Value = "₱ 12.4M",   Color = Color.FromArgb(99, 102, 241)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Loan", 10, Color.FromArgb(37, 99, 235));
            Button btnApprove = MakeToolbarButton("Approve", 120, Color.FromArgb(16, 185, 129));
            Button btnReject = MakeToolbarButton("Reject", 205, Color.FromArgb(239, 68, 68));
            Button btnDisburse = MakeToolbarButton("Disburse", 285, Color.FromArgb(245, 158, 11));
            Button btnExport = MakeToolbarButton("Export", 375, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnApprove, btnReject, btnDisburse, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("LoanID", "Loan #");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("Product", "Product");
            dgv.Columns.Add("Amount", "Amount (₱)");
            dgv.Columns.Add("Term", "Term");
            dgv.Columns.Add("Rate", "Rate");
            dgv.Columns.Add("DateFiled", "Date Filed");
            dgv.Columns.Add("DateApproved", "Date Approved");
            dgv.Columns.Add("Maturity", "Maturity Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("LN-2025-001", "Juan dela Cruz", "Micro Business Loan", "25,000.00", "12 mos", "2.5%/mo", "Jan 03, 2025", "Jan 05, 2025", "Jan 05, 2026", "Active");
            dgv.Rows.Add("LN-2025-002", "Maria Reyes", "Quick Cash Loan", "10,000.00", "6 mos", "3.0%/mo", "Jan 05, 2025", "Jan 06, 2025", "Jul 06, 2025", "Active");
            dgv.Rows.Add("LN-2025-003", "Pedro Santos", "SME Growth Loan", "150,000.00", "24 mos", "2.0%/mo", "Jan 08, 2025", "—", "—", "Pending");
            dgv.Rows.Add("LN-2025-004", "Ana Lim", "Micro Business Loan", "40,000.00", "18 mos", "2.5%/mo", "Jan 10, 2025", "Jan 11, 2025", "Jul 11, 2026", "Active");
            dgv.Rows.Add("LN-2025-005", "Carlos Tan", "Quick Cash Loan", "8,000.00", "3 mos", "3.0%/mo", "Jan 12, 2025", "—", "—", "Pending");
            dgv.Rows.Add("LN-2024-098", "Rosa Garcia", "SME Expansion Loan", "280,000.00", "36 mos", "1.8%/mo", "Oct 01, 2024", "Oct 03, 2024", "Oct 03, 2027", "Active");
            dgv.Rows.Add("LN-2024-045", "Ben Torres", "Micro Business Loan", "15,000.00", "12 mos", "2.5%/mo", "Apr 10, 2024", "Apr 12, 2024", "Apr 12, 2025", "Overdue");
            dgv.Rows.Add("LN-2023-112", "Lily Cruz", "Quick Cash Loan", "5,000.00", "6 mos", "3.0%/mo", "Jun 15, 2023", "Jun 16, 2023", "Dec 16, 2023", "Closed");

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
            lblSub.Text = "View and manage chart of accounts and journal entries.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Accounts",  Value = "48",        Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Debits",    Value = "₱ 8.2M",    Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Total Credits",   Value = "₱ 7.9M",    Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Net Balance",     Value = "₱ 320K",    Color = Color.FromArgb(245, 158, 11) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ Journal Entry", 10, Color.FromArgb(37, 99, 235));
            Button btnPost = MakeToolbarButton("Post", 130, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 210, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search entries...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnPost, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("JENo", "JE #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("AccountCode", "Account Code");
            dgv.Columns.Add("AccountName", "Account Name");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Debit", "Debit (₱)");
            dgv.Columns.Add("Credit", "Credit (₱)");
            dgv.Columns.Add("Balance", "Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("JE-2025-001", "Jan 05, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-001", "25,000.00", "0.00", "25,000.00", "Posted");
            dgv.Rows.Add("JE-2025-001", "Jan 05, 2025", "1200", "Loans Receivable", "Loan disbursement – LN-2025-001", "0.00", "25,000.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-002", "Jan 06, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-002", "10,000.00", "0.00", "10,000.00", "Posted");
            dgv.Rows.Add("JE-2025-003", "Jan 11, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-004", "40,000.00", "0.00", "40,000.00", "Posted");
            dgv.Rows.Add("JE-2025-004", "Jan 12, 2025", "4010", "Interest Income", "Interest collected – LN-2024-098", "0.00", "5,040.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-005", "Jan 13, 2025", "2010", "Accounts Payable", "Supplier payment – Office supplies", "0.00", "12,500.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-006", "Jan 14, 2025", "5010", "Operating Expenses", "Utilities – January 2025", "8,200.00", "0.00", "8,200.00", "Draft");
            dgv.Rows.Add("JE-2025-007", "Jan 15, 2025", "1010", "Cash on Hand", "Collection – LN-2025-001 payment", "0.00", "3,125.00", "—", "Draft");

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

            Label lblSub = new Label();
            lblSub.Text = "Monitor receivables from borrowers and payables to suppliers and creditors.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total AR",        Value = "₱ 9.8M",   Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total AP",        Value = "₱ 1.2M",   Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Overdue AR",      Value = "₱ 480K",   Color = Color.FromArgb(245, 158, 11) },
                new { Title = "AP Due This Wk",  Value = "₱ 95K",    Color = Color.FromArgb(16, 185, 129) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            // AR Section
            Label lblAR = new Label();
            lblAR.Text = "Accounts Receivable";
            lblAR.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAR.ForeColor = Color.FromArgb(45, 45, 45);
            lblAR.AutoSize = true;
            lblAR.Location = new Point(30, 180);
            contentPanel.Controls.Add(lblAR);

            Panel toolbarAR = new Panel();
            toolbarAR.Size = new Size(1080, 40);
            toolbarAR.Location = new Point(30, 205);
            toolbarAR.BackColor = Color.White;

            Button btnRecordAR = MakeToolbarButton("Record Payment", 10, Color.FromArgb(16, 185, 129));
            Button btnExportAR = MakeToolbarButton("Export", 140, Color.FromArgb(107, 114, 128));
            toolbarAR.Controls.AddRange(new Control[] { btnRecordAR, btnExportAR });
            contentPanel.Controls.Add(toolbarAR);

            DataGridView dgvAR = BuildDataGrid(new Point(30, 250), new Size(1080, 195));
            dgvAR.Columns.Add("ARID", "AR #");
            dgvAR.Columns.Add("Borrower", "Borrower");
            dgvAR.Columns.Add("LoanID", "Loan #");
            dgvAR.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAR.Columns.Add("DueDate", "Due Date");
            dgvAR.Columns.Add("AmountPaid", "Amount Paid (₱)");
            dgvAR.Columns.Add("Balance", "Balance (₱)");
            dgvAR.Columns.Add("Status", "Status");

            dgvAR.Rows.Add("AR-2025-001", "Juan dela Cruz", "LN-2025-001", "3,125.00", "Feb 05, 2025", "0.00", "3,125.00", "Pending");
            dgvAR.Rows.Add("AR-2025-002", "Maria Reyes", "LN-2025-002", "2,300.00", "Feb 06, 2025", "2,300.00", "0.00", "Paid");
            dgvAR.Rows.Add("AR-2025-003", "Rosa Garcia", "LN-2024-098", "12,040.00", "Feb 03, 2025", "0.00", "12,040.00", "Pending");
            dgvAR.Rows.Add("AR-2024-045", "Ben Torres", "LN-2024-045", "2,875.00", "Jan 12, 2025", "0.00", "2,875.00", "Overdue");

            contentPanel.Controls.Add(dgvAR);

            // AP Section
            Label lblAP = new Label();
            lblAP.Text = "Accounts Payable";
            lblAP.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAP.ForeColor = Color.FromArgb(45, 45, 45);
            lblAP.AutoSize = true;
            lblAP.Location = new Point(30, 460);
            contentPanel.Controls.Add(lblAP);

            Panel toolbarAP = new Panel();
            toolbarAP.Size = new Size(1080, 40);
            toolbarAP.Location = new Point(30, 485);
            toolbarAP.BackColor = Color.White;

            Button btnPayAP = MakeToolbarButton("Record Payment", 10, Color.FromArgb(37, 99, 235));
            Button btnExportAP = MakeToolbarButton("Export", 140, Color.FromArgb(107, 114, 128));
            toolbarAP.Controls.AddRange(new Control[] { btnPayAP, btnExportAP });
            contentPanel.Controls.Add(toolbarAP);

            DataGridView dgvAP = BuildDataGrid(new Point(30, 530), new Size(1080, 160));
            dgvAP.Columns.Add("APID", "AP #");
            dgvAP.Columns.Add("Supplier", "Supplier / Creditor");
            dgvAP.Columns.Add("Description", "Description");
            dgvAP.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAP.Columns.Add("DueDate", "Due Date");
            dgvAP.Columns.Add("Status", "Status");

            dgvAP.Rows.Add("AP-2025-001", "ABC Office Supplies", "Office supplies – Jan 2025", "12,500.00", "Jan 20, 2025", "Paid");
            dgvAP.Rows.Add("AP-2025-002", "XYZ Utilities", "Electricity & Water – Jan 2025", "8,200.00", "Jan 25, 2025", "Pending");
            dgvAP.Rows.Add("AP-2025-003", "Metro Realty Corp", "Office rent – Feb 2025", "35,000.00", "Feb 01, 2025", "Pending");

            contentPanel.Controls.Add(dgvAP);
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
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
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
            lblSub.Text = "Monitor cash positions, fund transfers, and bank reconciliation.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Cash on Hand",     Value = "₱ 480,200",   Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Bank Balance",      Value = "₱ 2,140,500", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Cash",        Value = "₱ 2,620,700", Color = Color.FromArgb(99, 102, 241) },
                new { Title = "Cash Out Today",    Value = "₱ 75,000",    Color = Color.FromArgb(239, 68, 68)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnTransfer = MakeToolbarButton("Fund Transfer", 10, Color.FromArgb(37, 99, 235));
            Button btnReconcile = MakeToolbarButton("Reconcile", 130, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 220, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search transactions...";

            toolbar.Controls.AddRange(new Control[] { btnTransfer, btnReconcile, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("TxnID", "Transaction #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("Type", "Type");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Bank", "Bank / Account");
            dgv.Columns.Add("CashIn", "Cash In (₱)");
            dgv.Columns.Add("CashOut", "Cash Out (₱)");
            dgv.Columns.Add("Balance", "Running Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("CSH-2025-001", "Jan 05, 2025", "Disbursement", "Loan disbursement – LN-2025-001", "BDO Savings", "0.00", "25,000.00", "2,595,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-002", "Jan 06, 2025", "Disbursement", "Loan disbursement – LN-2025-002", "BDO Savings", "0.00", "10,000.00", "2,585,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-003", "Jan 11, 2025", "Disbursement", "Loan disbursement – LN-2025-004", "BDO Savings", "0.00", "40,000.00", "2,545,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-004", "Jan 12, 2025", "Collection", "Payment received – LN-2025-002", "Cash on Hand", "2,300.00", "0.00", "2,548,000.00", "Posted");
            dgv.Rows.Add("CSH-2025-005", "Jan 13, 2025", "Transfer", "Transfer – Cash on Hand to BDO", "BDO Savings", "50,000.00", "50,000.00", "2,548,000.00", "Posted");
            dgv.Rows.Add("CSH-2025-006", "Jan 14, 2025", "Payment", "Supplier payment – AP-2025-001", "BDO Savings", "0.00", "12,500.00", "2,535,500.00", "Posted");
            dgv.Rows.Add("CSH-2025-007", "Jan 15, 2025", "Collection", "Payment received – LN-2024-098", "Cash on Hand", "12,040.00", "0.00", "2,547,540.00", "Draft");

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

            dgv.Rows.Add("RPT-001", "Loan Portfolio Report", "Jan 1–15, 2025", "Manager", "Jan 15, 2025 09:00 AM", "PDF");
            dgv.Rows.Add("RPT-002", "Collection Report", "Jan 2025", "Manager", "Jan 14, 2025 04:30 PM", "Excel");
            dgv.Rows.Add("RPT-003", "Financial Statement", "Q4 2024", "Manager", "Jan 10, 2025 10:15 AM", "PDF");
            dgv.Rows.Add("RPT-004", "Overdue & Delinquency", "Jan 1–15, 2025", "Manager", "Jan 13, 2025 02:00 PM", "Excel");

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

            dgv.Rows.Add("LOG-001", "Jan 15, 2025 08:32 AM", "m.santos", "Manager", "Login", "User Login", "Successful login", "192.168.1.12");
            dgv.Rows.Add("LOG-002", "Jan 15, 2025 09:00 AM", "m.santos", "Manager", "Loan Management", "Status Update", "LN-2025-003 set to Approved", "192.168.1.12");
            dgv.Rows.Add("LOG-003", "Jan 15, 2025 09:30 AM", "m.santos", "Manager", "Cash Management", "Disbursement", "Disbursed ₱25,000 for LN-2025-001", "192.168.1.12");
            dgv.Rows.Add("LOG-004", "Jan 15, 2025 10:00 AM", "m.santos", "Manager", "Borrower Management", "Edit Record", "Updated borrower profile BRW-002", "192.168.1.12");
            dgv.Rows.Add("LOG-005", "Jan 15, 2025 10:45 AM", "m.santos", "Manager", "Generate Reports", "Export", "Collection Report exported as PDF", "192.168.1.12");
            dgv.Rows.Add("LOG-006", "Jan 15, 2025 11:00 AM", "m.santos", "Manager", "General Ledger", "Journal Entry", "JE-2025-006 created", "192.168.1.12");
            dgv.Rows.Add("LOG-007", "Jan 15, 2025 11:30 AM", "m.santos", "Manager", "Payroll", "Process Payroll", "January 2025 payroll processed", "192.168.1.12");
            dgv.Rows.Add("LOG-008", "Jan 15, 2025 01:15 PM", "m.santos", "Manager", "Logout", "User Logout", "Session ended", "192.168.1.12");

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
            lblSub.Text = "Manage loan-related documents, borrower files, and compliance records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Documents",   Value = "348",   Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Review",    Value = "12",    Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Expiring (30 days)",Value = "7",     Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Verified",          Value = "329",   Color = Color.FromArgb(16, 185, 129) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnUpload = MakeToolbarButton("Upload Doc", 10, Color.FromArgb(37, 99, 235));
            Button btnVerify = MakeToolbarButton("Verify", 120, Color.FromArgb(16, 185, 129));
            Button btnDownload = MakeToolbarButton("Download", 200, Color.FromArgb(99, 102, 241));
            Button btnDelete = MakeToolbarButton("Delete", 290, Color.FromArgb(239, 68, 68));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search documents...";

            toolbar.Controls.AddRange(new Control[] { btnUpload, btnVerify, btnDownload, btnDelete, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("DocID", "Document #");
            dgv.Columns.Add("DocType", "Document Type");
            dgv.Columns.Add("LinkedTo", "Linked To");
            dgv.Columns.Add("Borrower", "Borrower / Entity");
            dgv.Columns.Add("UploadedBy", "Uploaded By");
            dgv.Columns.Add("UploadDate", "Upload Date");
            dgv.Columns.Add("Expiry", "Expiry Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("DOC-001", "Promissory Note", "LN-2025-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "Jan 05, 2026", "Verified");
            dgv.Rows.Add("DOC-002", "Government ID (Front)", "BRW-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "N/A", "Verified");
            dgv.Rows.Add("DOC-003", "Business Permit", "BRW-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "Dec 31, 2025", "Verified");
            dgv.Rows.Add("DOC-004", "Loan Application Form", "LN-2025-003", "Pedro Santos", "m.santos", "Jan 08, 2025", "N/A", "Pending Review");
            dgv.Rows.Add("DOC-005", "Income Statement (2024)", "BRW-003", "Pedro Santos", "m.santos", "Jan 08, 2025", "N/A", "Pending Review");
            dgv.Rows.Add("DOC-006", "Collateral Appraisal", "LN-2024-098", "Rosa Garcia", "m.santos", "Oct 01, 2024", "Oct 01, 2025", "Verified");
            dgv.Rows.Add("DOC-007", "DTI Certificate", "BRW-006", "Rosa Garcia", "m.santos", "Oct 01, 2024", "Feb 10, 2025", "Expiring Soon");
            dgv.Rows.Add("DOC-008", "Promissory Note", "LN-2025-002", "Maria Reyes", "m.santos", "Jan 06, 2025", "Jan 06, 2026", "Verified");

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
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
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
            lblSub.Text = "Manage borrower profiles, KYC documents, and credit history.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Borrowers",  Value = "524",   Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Active Borrowers", Value = "410",   Color = Color.FromArgb(16, 185, 129) },
                new { Title = "New This Month",   Value = "18",    Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Blacklisted",      Value = "6",     Color = Color.FromArgb(239, 68, 68)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 135, Color.FromArgb(245, 158, 11));
            Button btnView = MakeToolbarButton("View Profile", 215, Color.FromArgb(99, 102, 241));
            Button btnBlacklist = MakeToolbarButton("Blacklist", 315, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 400, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnView, btnBlacklist, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("Name", "Full Name");
            dgv.Columns.Add("Type", "Borrower Type");
            dgv.Columns.Add("Contact", "Contact No.");
            dgv.Columns.Add("Address", "Address");
            dgv.Columns.Add("ActiveLoans", "Active Loans");
            dgv.Columns.Add("TotalExposure", "Total Exposure (₱)");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "Individual", "09171234567", "Davao City", "1", "25,000.00", "720", "Active");
            dgv.Rows.Add("BRW-002", "Maria Reyes", "Individual", "09281234567", "Tagum City", "1", "10,000.00", "710", "Active");
            dgv.Rows.Add("BRW-003", "Pedro Santos", "Business", "09391234567", "Davao City", "1", "150,000.00", "680", "Active");
            dgv.Rows.Add("BRW-004", "Ana Lim", "Individual", "09451234567", "Digos City", "1", "40,000.00", "735", "Active");
            dgv.Rows.Add("BRW-005", "Carlos Tan", "Individual", "09561234567", "Davao City", "1", "8,000.00", "650", "Active");
            dgv.Rows.Add("BRW-006", "Rosa Garcia", "Business", "09671234567", "Davao City", "1", "280,000.00", "760", "Active");
            dgv.Rows.Add("BRW-007", "Ben Torres", "Individual", "09781234567", "Panabo City", "1", "15,000.00", "580", "Delinquent");
            dgv.Rows.Add("BRW-008", "Lily Cruz", "Individual", "09891234567", "Davao City", "0", "0.00", "500", "Blacklisted");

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
            lblSub.Text = "Process loan restructuring requests for borrowers with repayment difficulties.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Requests",    Value = "14",   Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Approval",  Value = "4",    Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Approved",          Value = "9",    Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Denied",            Value = "1",    Color = Color.FromArgb(239, 68, 68)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Request", 10, Color.FromArgb(37, 99, 235));
            Button btnApprove = MakeToolbarButton("Approve", 130, Color.FromArgb(16, 185, 129));
            Button btnDeny = MakeToolbarButton("Deny", 215, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 290, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search requests...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnApprove, btnDeny, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ReqID", "Request #");
            dgv.Columns.Add("LoanID", "Loan #");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("OrigAmount", "Original Amount (₱)");
            dgv.Columns.Add("OutstandingBal", "Outstanding Bal. (₱)");
            dgv.Columns.Add("NewTerm", "Proposed Term");
            dgv.Columns.Add("NewRate", "Proposed Rate");
            dgv.Columns.Add("Reason", "Reason");
            dgv.Columns.Add("DateFiled", "Date Filed");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("RST-001", "LN-2024-045", "Ben Torres", "15,000.00", "12,500.00", "18 mos", "2.0%/mo", "Financial difficulty", "Jan 10, 2025", "Pending");
            dgv.Rows.Add("RST-002", "LN-2024-012", "Gloria Ramos", "80,000.00", "55,000.00", "36 mos", "1.8%/mo", "Business closure", "Jan 08, 2025", "Approved");
            dgv.Rows.Add("RST-003", "LN-2023-088", "Mario Cruz", "200,000.00", "140,000.00", "48 mos", "1.5%/mo", "Medical emergency", "Dec 20, 2024", "Approved");
            dgv.Rows.Add("RST-004", "LN-2024-067", "Nena Bautista", "50,000.00", "38,000.00", "24 mos", "2.0%/mo", "Financial difficulty", "Jan 12, 2025", "Pending");
            dgv.Rows.Add("RST-005", "LN-2023-055", "Felix Soriano", "30,000.00", "18,000.00", "12 mos", "2.5%/mo", "Financial difficulty", "Nov 15, 2024", "Denied");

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
            lblSub.Text = "Evaluate and manage borrower creditworthiness and scoring records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Avg Credit Score", Value = "696",    Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Excellent (750+)", Value = "112",    Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Fair (600–749)",   Value = "368",    Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Poor (<600)",       Value = "44",     Color = Color.FromArgb(239, 68, 68)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnEvaluate = MakeToolbarButton("Evaluate", 10, Color.FromArgb(37, 99, 235));
            Button btnUpdate = MakeToolbarButton("Update Score", 100, Color.FromArgb(245, 158, 11));
            Button btnExport = MakeToolbarButton("Export", 205, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[] { btnEvaluate, btnUpdate, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("Name", "Borrower Name");
            dgv.Columns.Add("PaymentHistory", "Payment History");
            dgv.Columns.Add("CreditUtil", "Credit Utilization");
            dgv.Columns.Add("LoanHistory", "Loan History");
            dgv.Columns.Add("BusinessStability", "Business Stability");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("ScoreCategory", "Category");
            dgv.Columns.Add("LastEvaluated", "Last Evaluated");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "95%", "40%", "Good", "Stable", "720", "Fair", "Jan 05, 2025");
            dgv.Rows.Add("BRW-002", "Maria Reyes", "98%", "35%", "Good", "Stable", "710", "Fair", "Jan 06, 2025");
            dgv.Rows.Add("BRW-003", "Pedro Santos", "80%", "65%", "Average", "Growing", "680", "Fair", "Jan 08, 2025");
            dgv.Rows.Add("BRW-004", "Ana Lim", "99%", "30%", "Excellent", "Stable", "735", "Fair", "Jan 11, 2025");
            dgv.Rows.Add("BRW-005", "Carlos Tan", "70%", "55%", "Limited", "New", "650", "Fair", "Jan 12, 2025");
            dgv.Rows.Add("BRW-006", "Rosa Garcia", "99%", "20%", "Excellent", "Growing", "760", "Excellent", "Jan 03, 2025");
            dgv.Rows.Add("BRW-007", "Ben Torres", "45%", "90%", "Poor", "Declining", "580", "Poor", "Jan 10, 2025");
            dgv.Rows.Add("BRW-008", "Lily Cruz", "20%", "100%", "Very Poor", "Closed", "500", "Poor", "Dec 16, 2024");

            contentPanel.Controls.Add(dgv);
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
            lblSub.Text = "Plan, manage, and forecast budgets and financial performance.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Annual Budget",      Value = "₱ 18.5M",  Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "YTD Actual",         Value = "₱ 1.2M",   Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Budget Variance",    Value = "₱ 320K",   Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Projected Q1",       Value = "₱ 4.6M",   Color = Color.FromArgb(99, 102, 241) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Budget", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnForecast = MakeToolbarButton("Run Forecast", 200, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 305, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search budget items...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnEdit, btnForecast, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BudgetID", "Budget #");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("BudgetAmt", "Budget Amount (₱)");
            dgv.Columns.Add("ActualAmt", "Actual Amount (₱)");
            dgv.Columns.Add("Variance", "Variance (₱)");
            dgv.Columns.Add("Utilization", "Utilization %");
            dgv.Columns.Add("Forecast", "Q2 Forecast (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BDG-001", "Loan Disbursements", "Q1 2025", "5,000,000.00", "75,000.00", "-4,925,000.00", "1.5%", "5,200,000.00", "On Track");
            dgv.Rows.Add("BDG-002", "Operating Expenses", "Q1 2025", "800,000.00", "55,900.00", "-744,100.00", "6.9%", "810,000.00", "On Track");
            dgv.Rows.Add("BDG-003", "Personnel Costs", "Q1 2025", "1,155,000.00", "96,250.00", "-1,058,750.00", "8.3%", "1,155,000.00", "On Track");
            dgv.Rows.Add("BDG-004", "Marketing", "Q1 2025", "150,000.00", "22,000.00", "-128,000.00", "14.6%", "160,000.00", "On Track");
            dgv.Rows.Add("BDG-005", "Technology & Systems", "Q1 2025", "200,000.00", "85,000.00", "-115,000.00", "42.5%", "210,000.00", "Watch");
            dgv.Rows.Add("BDG-006", "Compliance & Legal", "Q1 2025", "100,000.00", "48,000.00", "-52,000.00", "48.0%", "105,000.00", "Watch");
            dgv.Rows.Add("BDG-007", "Contingency Reserve", "Q1 2025", "300,000.00", "0.00", "-300,000.00", "0.0%", "300,000.00", "On Track");
            dgv.Rows.Add("BDG-008", "Interest Income Target", "Q1 2025", "2,500,000.00", "320,500.00", "-2,179,500.00", "12.8%", "2,600,000.00", "On Track");

            contentPanel.Controls.Add(dgv);
        }

        // ─── SHARED HELPERS ──────────────────────────────────────────────────────────

        private void AddSummaryCard(string title, string value, Color color, int x, int y)
        {
            Panel pCard = new Panel();
            pCard.Size = new Size(255, 80);
            pCard.Location = new Point(x, y);
            pCard.BackColor = Color.White;
            pCard.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

            Panel accent = new Panel();
            accent.Size = new Size(5, 80);
            accent.Location = new Point(0, 0);
            accent.BackColor = color;
            pCard.Controls.Add(accent);

            Label lblVal = new Label();
            lblVal.Text = value;
            lblVal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblVal.ForeColor = color;
            lblVal.AutoSize = true;
            lblVal.Location = new Point(20, 12);
            pCard.Controls.Add(lblVal);

            Label lblCardTitle = new Label();
            lblCardTitle.Text = title;
            lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblCardTitle.AutoSize = true;
            lblCardTitle.Location = new Point(20, 50);
            pCard.Controls.Add(lblCardTitle);

            contentPanel.Controls.Add(pCard);
        }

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