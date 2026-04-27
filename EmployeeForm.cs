using System;
using System.Drawing;
using System.Windows.Forms;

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

        public EmployeeForm(string firstName, string lastName, string tier, string company)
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
            this.Text = "LendWise ERP - Employee";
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

            // LOAN OPERATIONS — Micro, Small, Medium
            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Management", navY, "LoanManagement");

            // ACCOUNTING — Micro, Small, Medium
            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "AR / AP", navY, "ARAP");

            // COLLECTIONS — Micro, Small, Medium
            navY = AddCategoryHeader(navPanel, "COLLECTIONS", navY);
            navY = AddNavButton(navPanel, "Collections", navY, "Collections");

            // BORROWER & CREDIT — Small & Medium only
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "BORROWER & CREDIT", navY);
                navY = AddNavButton(navPanel, "Borrower Management", navY, "BorrowerManagement");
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
            lblUser.Text = userFirstName + " " + userLastName + "  |  Employee  |  " + userCompany + "  |  " + userTier;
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
                case "ARAP":
                    LoadARAP();
                    break;
                case "Collections":
                    LoadCollections();
                    break;
                case "BorrowerManagement":
                    LoadBorrowerManagement();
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
        // Employee view: read-only access; can view loan records and file new applications.
        // Cannot approve, reject, or disburse (those are Manager actions).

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
            lblSub.Text = "View loan applications and disbursements. Submit new loan applications for approval.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Loans",      Value = "1,284",    Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Active Loans",     Value = "847",      Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Pending Approval", Value = "54",       Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Total Portfolio",  Value = "₱ 12.4M",  Color = Color.FromArgb(99, 102, 241) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            // Employee toolbar: can submit new applications & export; no approve/reject/disburse
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Application", 10, Color.FromArgb(37, 99, 235));
            Button btnExport = MakeToolbarButton("Export", 155, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnExport, txtSearch });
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

        // ─── AR / AP ─────────────────────────────────────────────────────────────────
        // Employee view: can record payments on AR; AP is read-only for reference.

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
            lblSub.Text = "Record borrower payments and view outstanding payables.";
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

            // AP Section — read-only for employee (no payment button)
            Label lblAP = new Label();
            lblAP.Text = "Accounts Payable  (View Only)";
            lblAP.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAP.ForeColor = Color.FromArgb(45, 45, 45);
            lblAP.AutoSize = true;
            lblAP.Location = new Point(30, 460);
            contentPanel.Controls.Add(lblAP);

            Panel toolbarAP = new Panel();
            toolbarAP.Size = new Size(1080, 40);
            toolbarAP.Location = new Point(30, 485);
            toolbarAP.BackColor = Color.White;

            Button btnExportAP = MakeToolbarButton("Export", 10, Color.FromArgb(107, 114, 128));
            toolbarAP.Controls.Add(btnExportAP);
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

        // ─── COLLECTIONS ─────────────────────────────────────────────────────────────
        // Employee-exclusive module: record daily collections, mark payments, issue receipts.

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
            lblSub.Text = "Record and track daily loan repayment collections from borrowers.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Collected Today",   Value = "₱ 48,500",  Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Collected This Wk", Value = "₱ 212,300", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Today",     Value = "₱ 31,200",  Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Overdue Accounts",  Value = "8",          Color = Color.FromArgb(239, 68, 68)  },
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

            Button btnRecord = MakeToolbarButton("+ Record Collection", 10, Color.FromArgb(16, 185, 129));
            Button btnReceipt = MakeToolbarButton("Issue Receipt", 175, Color.FromArgb(37, 99, 235));
            Button btnExport = MakeToolbarButton("Export", 295, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search collections...";

            toolbar.Controls.AddRange(new Control[] { btnRecord, btnReceipt, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("CollID", "Collection #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("LoanID", "Loan #");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("AmountDue", "Amount Due (₱)");
            dgv.Columns.Add("AmountPaid", "Amount Paid (₱)");
            dgv.Columns.Add("PaymentMode", "Payment Mode");
            dgv.Columns.Add("CollectedBy", "Collected By");
            dgv.Columns.Add("ReceiptNo", "Receipt #");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("COL-2025-001", "Jan 15, 2025", "LN-2025-002", "Maria Reyes", "2,300.00", "2,300.00", "Cash", "e.garcia", "RCT-001", "Posted");
            dgv.Rows.Add("COL-2025-002", "Jan 15, 2025", "LN-2024-098", "Rosa Garcia", "12,040.00", "12,040.00", "Bank Transfer", "e.garcia", "RCT-002", "Posted");
            dgv.Rows.Add("COL-2025-003", "Jan 15, 2025", "LN-2025-001", "Juan dela Cruz", "3,125.00", "0.00", "—", "—", "—", "Pending");
            dgv.Rows.Add("COL-2025-004", "Jan 14, 2025", "LN-2025-004", "Ana Lim", "3,200.00", "3,200.00", "Cash", "e.garcia", "RCT-003", "Posted");
            dgv.Rows.Add("COL-2025-005", "Jan 14, 2025", "LN-2025-005", "Carlos Tan", "1,040.00", "1,040.00", "GCash", "e.garcia", "RCT-004", "Posted");
            dgv.Rows.Add("COL-2024-088", "Jan 12, 2025", "LN-2024-045", "Ben Torres", "2,875.00", "0.00", "—", "—", "—", "Overdue");
            dgv.Rows.Add("COL-2025-006", "Jan 13, 2025", "LN-2024-098", "Rosa Garcia", "12,040.00", "12,040.00", "Bank Transfer", "e.garcia", "RCT-005", "Posted");
            dgv.Rows.Add("COL-2025-007", "Jan 13, 2025", "LN-2025-002", "Maria Reyes", "2,300.00", "2,300.00", "Cash", "e.garcia", "RCT-006", "Posted");

            contentPanel.Controls.Add(dgv);
        }

        // ─── BORROWER MANAGEMENT ─────────────────────────────────────────────────────
        // Small & Medium only. Employee can add and view borrower profiles;
        // cannot blacklist (Manager action).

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
            lblSub.Text = "Add and view borrower profiles, KYC documents, and loan history.";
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

            // Employee toolbar: can add borrowers and view profiles; no blacklist action
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnView = MakeToolbarButton("View Profile", 135, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 235, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnView, btnExport, txtSearch });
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