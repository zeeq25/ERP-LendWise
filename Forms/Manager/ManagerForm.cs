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
        private int userMSMEID;
        private int userID;
        private int MSMEID;

        public ManagerForm(
        string firstName,
        string lastName,
        string tier,
        string company,
        int msmeID = 0,
        int userID = 0)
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

        // ─── UI SHELL ────────────────────────────────────────────────────────────────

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

            // LOAN OPERATIONS (all tiers)
            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Management", navY, "LoanManagement");

            // ACCOUNTING (all tiers)
            navY = AddCategoryHeader(navPanel, "ACCOUNTING", navY);
            navY = AddNavButton(navPanel, "General Ledger", navY, "GeneralLedger");
            navY = AddNavButton(navPanel, "AR / AP", navY, "ARAP");
            navY = AddNavButton(navPanel, "Tax Management", navY, "TaxManagement");
            navY = AddNavButton(navPanel, "Cash Management", navY, "CashManagement");

            // REPORTS & COMPLIANCE (all tiers)
            navY = AddCategoryHeader(navPanel, "REPORTS & COMPLIANCE", navY);
            navY = AddNavButton(navPanel, "Generate Reports", navY, "GenerateReports");

            if (userTier == "Small" || userTier == "Medium")
                navY = AddNavButton(navPanel, "Audit Trail", navY, "AuditTrail");

            // DOCUMENTS (all tiers)
            navY = AddCategoryHeader(navPanel, "DOCUMENTS", navY);
            navY = AddNavButton(navPanel, "Document Management", navY, "DocumentManagement");

            // HR & ADMINISTRATION (Small & Medium only)
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "HR & ADMINISTRATION", navY);
                navY = AddNavButton(navPanel, "Payroll", navY, "Payroll");
            }

            // BORROWER & CREDIT (Small & Medium only)
            if (userTier == "Small" || userTier == "Medium")
            {
                navY = AddCategoryHeader(navPanel, "BORROWER & CREDIT", navY);
                navY = AddNavButton(navPanel, "Borrower Management", navY, "BorrowerManagement");
                navY = AddNavButton(navPanel, "Loan Restructuring", navY, "LoanRestructuring");
                navY = AddNavButton(navPanel, "Credit Scoring", navY, "CreditScoring");
            }

            // ANALYTICS (Medium only)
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
                                + "  |  Manager  |  " + userCompany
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

        // ─── NAVIGATION ──────────────────────────────────────────────────────────────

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
                case "LoanManagement": LoadLoanManagement(); break;
                case "GeneralLedger": LoadGeneralLedger(); break;
                case "ARAP": LoadARAP(); break;
                case "TaxManagement": LoadTaxManagement(); break;
                case "CashManagement": LoadCashManagement(); break;
                case "GenerateReports": LoadGenerateReports(); break;
                case "AuditTrail": LoadAuditTrail(); break;
                case "DocumentManagement": LoadDocumentManagement(); break;
                case "Payroll": LoadPayroll(); break;
                case "BorrowerManagement": LoadBorrowerManagement(); break;
                case "LoanRestructuring": LoadLoanRestructuring(); break;
                case "CreditScoring": LoadCreditScoring(); break;
                case "BudgetForecasting": LoadBudgetForecasting(); break;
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

        // ─── LOGOUT ──────────────────────────────────────────────────────────────────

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