using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm
    {
        // ── Module-level refs ─────────────────────────────────────────────
        private DataGridView dgvLoans;
        private TextBox txtLoanSearch;
        private Label[] loanCardLabels;

        // ───────────────────────────────────────────────────────────────────
        // LOAD LOAN MANAGEMENT
        // ───────────────────────────────────────────────────────────────────
        private void LoadLoanManagement()
        {
            AddPageTitle("Loan Management",
                "View loan applications and submit new loan requests.");

            loanCardLabels = BuildSummaryCards(
                new[] { "Total Loans", "Active Loans", "Pending Approval", "Total Portfolio" },
                new[]
                {
                    Color.FromArgb(37,  99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158,  11),
                    Color.FromArgb(99,  102, 241)
                }, 85);

            // ── Toolbar ───────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Application", 10, Color.FromArgb(37, 99, 235));
            btnNew.Size = new Size(150, 30);

            Button btnView = MakeToolbarButton("View Details", 170, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 300, Color.FromArgb(107, 114, 128));

            txtLoanSearch = new TextBox();
            txtLoanSearch.Size = new Size(200, 28);
            txtLoanSearch.Location = new Point(860, 8);
            txtLoanSearch.Font = new Font("Segoe UI", 9);
            txtLoanSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnView, btnExport, txtLoanSearch });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────
            dgvLoans = BuildDataGrid(new Point(30, 235), new Size(1080, 430));

            dgvLoans.Columns.Add("LoanID", "LoanID");
            dgvLoans.Columns["LoanID"].Visible = false;

            dgvLoans.Columns.Add("LoanRef", "Loan #");
            dgvLoans.Columns.Add("Borrower", "Borrower");
            dgvLoans.Columns.Add("Product", "Product");
            dgvLoans.Columns.Add("Amount", "Amount (₱)");
            dgvLoans.Columns.Add("Term", "Term");
            dgvLoans.Columns.Add("Rate", "Rate");
            dgvLoans.Columns.Add("DateFiled", "Date Filed");
            dgvLoans.Columns.Add("DateApproved", "Date Approved");
            dgvLoans.Columns.Add("Maturity", "Maturity Date");
            dgvLoans.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvLoans);

            // ── Events ────────────────────────────────────────────────────
            btnNew.Click += (s, e) => OpenNewLoanApplicationDialog();
            btnView.Click += (s, e) => OpenLoanDetailsDialog();

            WirePlaceholderSearch(txtLoanSearch, "Search loans...",
                () => FilterGrid(dgvLoans, txtLoanSearch.Text));

            RefreshLoanGrid();
        }

        // ───────────────────────────────────────────────────────────────────
        // REFRESH GRID
        // ───────────────────────────────────────────────────────────────────
        private void RefreshLoanGrid()
        {
            if (dgvLoans == null) return;
            dgvLoans.Rows.Clear();

            int total = 0, active = 0, pending = 0;
            decimal portfolio = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    string q = @"
                        SELECT
                            l.LoanID,
                            'LN-' + RIGHT('000000' + CAST(l.LoanID AS VARCHAR), 6) AS LoanRef,
                            b.FirstName + ' ' + b.LastName                          AS Borrower,
                            lp.ProductName,
                            l.LoanAmount,
                            l.TermMonths,
                            lp.InterestRate,
                            l.DateFiled,
                            l.DateApproved,
                            l.MaturityDate,
                            l.Status
                        FROM   Loans       l
                        INNER JOIN Borrowers   b  ON l.BorrowerID    = b.BorrowerID
                        INNER JOIN LoanProduct lp ON l.LoanProductID = lp.LoanProductID
                        WHERE  l.MSMEID = @MID
                        ORDER  BY l.DateFiled DESC";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int loanId = Convert.ToInt32(r["LoanID"]);
                                string status = r["Status"].ToString();
                                decimal amount = Convert.ToDecimal(r["LoanAmount"]);

                                dgvLoans.Rows.Add(
                                    loanId,
                                    r["LoanRef"].ToString(),
                                    r["Borrower"].ToString(),
                                    r["ProductName"].ToString(),
                                    amount.ToString("N2"),
                                    r["TermMonths"] + " mos",
                                    r["InterestRate"] + "%/mo",
                                    Convert.ToDateTime(r["DateFiled"]).ToString("MMM dd yyyy"),
                                    r["DateApproved"] == DBNull.Value ? "—" : Convert.ToDateTime(r["DateApproved"]).ToString("MMM dd yyyy"),
                                    r["MaturityDate"] == DBNull.Value ? "—" : Convert.ToDateTime(r["MaturityDate"]).ToString("MMM dd yyyy"),
                                    status);

                                total++;
                                portfolio += amount;
                                if (status == "Active") active++;
                                if (status == "Pending") pending++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (loanCardLabels != null)
            {
                loanCardLabels[0].Text = total.ToString("N0");
                loanCardLabels[1].Text = active.ToString("N0");
                loanCardLabels[2].Text = pending.ToString("N0");
                loanCardLabels[3].Text = "₱ " + portfolio.ToString("N2");
            }
        }

        // ───────────────────────────────────────────────────────────────────
        // NEW LOAN APPLICATION
        // ───────────────────────────────────────────────────────────────────
        private void OpenNewLoanApplicationDialog()
        {
            DataTable dtBorrowers = new DataTable();
            dtBorrowers.Columns.Add("BorrowerID", typeof(int));
            dtBorrowers.Columns.Add("Display");

            DataTable dtProducts = new DataTable();
            dtProducts.Columns.Add("LoanProductID", typeof(int));
            dtProducts.Columns.Add("Display");
            dtProducts.Columns.Add("MinAmount", typeof(decimal));
            dtProducts.Columns.Add("MaxAmount", typeof(decimal));
            dtProducts.Columns.Add("MinTermMonths", typeof(int));
            dtProducts.Columns.Add("MaxTermMonths", typeof(int));
            dtProducts.Columns.Add("InterestRate", typeof(decimal));

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT BorrowerID,
                               FirstName + ' ' + LastName AS Display
                        FROM   Borrowers
                        WHERE  MSMEID = @MID AND Status = 'Active'
                        ORDER  BY FirstName", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                                dtBorrowers.Rows.Add(r["BorrowerID"], r["Display"].ToString());
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT LoanProductID,
                               ProductName + ' (' + CAST(InterestRate AS VARCHAR) + '%)' AS Display,
                               MinAmount, MaxAmount,
                               MinTermMonths, MaxTermMonths,
                               InterestRate
                        FROM   LoanProduct
                        WHERE  Tier = @Tier AND Status = 'Active'
                        ORDER  BY ProductName", conn))
                    {
                        cmd.Parameters.AddWithValue("@Tier", userTier);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                                dtProducts.Rows.Add(
                                    r["LoanProductID"],
                                    r["Display"].ToString(),
                                    r["MinAmount"],
                                    r["MaxAmount"],
                                    r["MinTermMonths"],
                                    r["MaxTermMonths"],
                                    r["InterestRate"]);
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            if (dtBorrowers.Rows.Count == 0)
            {
                MessageBox.Show("No active borrowers found. Please add a borrower first.",
                    "No Borrowers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dtProducts.Rows.Count == 0)
            {
                MessageBox.Show("No active loan products found for your tier.",
                    "No Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ── Dialog ────────────────────────────────────────────────────
            Form dlg = new Form();
            dlg.Text = "New Loan Application";
            dlg.Size = new Size(460, 560);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 400;

            ComboBox cmbBorrower = CreateCombo(dlg, "Borrower", dtBorrowers, "Display", "BorrowerID", ref ly);
            ComboBox cmbProduct = CreateCombo(dlg, "Loan Product", dtProducts, "Display", "LoanProductID", ref ly);

            // Product hint label (shows limits when product is selected)
            Label lblHint = new Label();
            lblHint.Location = new Point(30, ly);
            lblHint.Size = new Size(lw, 36);
            lblHint.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblHint.ForeColor = Color.FromArgb(80, 80, 80);
            dlg.Controls.Add(lblHint);
            ly += 42;

            TextBox txtAmount = AddTextBox(dlg, "Loan Amount (₱)", ref ly);
            TextBox txtTerm = AddTextBox(dlg, "Term (months)", ref ly);
            TextBox txtPurpose = AddTextBox(dlg, "Purpose", ref ly);

            // Monthly due preview label
            Label lblPreview = new Label();
            lblPreview.Location = new Point(30, ly);
            lblPreview.Size = new Size(lw, 18);
            lblPreview.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblPreview.ForeColor = Color.FromArgb(37, 99, 235);
            dlg.Controls.Add(lblPreview);
            ly += 28;

            // ── Update hint when product changes ──────────────────────────
            Action updateHint = () =>
            {
                if (cmbProduct.SelectedItem == null) return;
                var row = ((DataRowView)cmbProduct.SelectedItem).Row;
                decimal minAmt = (decimal)row["MinAmount"];
                decimal maxAmt = (decimal)row["MaxAmount"];
                int minTerm = (int)row["MinTermMonths"];
                int maxTerm = (int)row["MaxTermMonths"];
                decimal rate = (decimal)row["InterestRate"];

                lblHint.Text =
                    $"Amount: ₱{minAmt:N0} – ₱{maxAmt:N0}   |   " +
                    $"Term: {minTerm} – {maxTerm} months   |   " +
                    $"Rate: {rate}%/mo";
            };

            // ── Update monthly due preview when amount or term changes ─────
            Action updatePreview = () =>
            {
                if (cmbProduct.SelectedItem == null) return;
                var row = ((DataRowView)cmbProduct.SelectedItem).Row;
                decimal rate = (decimal)row["InterestRate"];

                if (decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amt) &&
                    int.TryParse(txtTerm.Text, out int trm) && amt > 0 && trm > 0)
                {
                    decimal principal = Math.Round(amt / trm, 2);
                    decimal interest = Math.Round(amt * (rate / 100m), 2);
                    lblPreview.Text = $"Est. Monthly Due: ₱{(principal + interest):N2}  " +
                                        $"(Principal ₱{principal:N2} + Interest ₱{interest:N2})";
                }
                else
                {
                    lblPreview.Text = "";
                }
            };

            cmbProduct.SelectedIndexChanged += (s, e) => { updateHint(); updatePreview(); };
            txtAmount.TextChanged += (s, e) => updatePreview();
            txtTerm.TextChanged += (s, e) => updatePreview();

            // Trigger once on load
            updateHint();

            // ── Buttons ───────────────────────────────────────────────────
            Button btnSave = new Button();
            btnSave.Text = "Submit Application";
            btnSave.Size = new Size(170, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.Location = new Point(210, ly);
            btnCancel.BackColor = Color.LightGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();

            dlg.Controls.Add(btnSave);
            dlg.Controls.Add(btnCancel);

            // ── Save / Validate ───────────────────────────────────────────
            btnSave.Click += (s, e) =>
            {
                // ── Guard: selections ─────────────────────────────────────
                if (cmbBorrower.SelectedItem == null)
                {
                    MessageBox.Show("Please select a borrower.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbProduct.SelectedItem == null)
                {
                    MessageBox.Show("Please select a loan product.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var productRow = ((DataRowView)cmbProduct.SelectedItem).Row;
                decimal minAmt = (decimal)productRow["MinAmount"];
                decimal maxAmt = (decimal)productRow["MaxAmount"];
                int minTerm = (int)productRow["MinTermMonths"];
                int maxTerm = (int)productRow["MaxTermMonths"];

                // ── Guard: amount is a valid number ───────────────────────
                if (!decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid loan amount.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus();
                    return;
                }

                // ── Guard: amount within product limits ───────────────────
                if (amount < minAmt || amount > maxAmt)
                {
                    MessageBox.Show(
                        $"Loan amount must be between ₱{minAmt:N2} and ₱{maxAmt:N2} " +
                        $"for the selected product.",
                        "Amount Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus();
                    return;
                }

                // ── Guard: term is a valid number ─────────────────────────
                if (!int.TryParse(txtTerm.Text, out int term) || term <= 0)
                {
                    MessageBox.Show("Please enter a valid term in whole months.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTerm.Focus();
                    return;
                }

                // ── Guard: term within product limits ─────────────────────
                if (term < minTerm || term > maxTerm)
                {
                    MessageBox.Show(
                        $"Term must be between {minTerm} and {maxTerm} months " +
                        $"for the selected product.",
                        "Term Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTerm.Focus();
                    return;
                }

                // ── Guard: purpose not empty ──────────────────────────────
                if (string.IsNullOrWhiteSpace(txtPurpose.Text))
                {
                    MessageBox.Show("Please enter the purpose of the loan.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPurpose.Focus();
                    return;
                }

                int borrowerID = (int)((DataRowView)cmbBorrower.SelectedItem)["BorrowerID"];
                int productID = (int)((DataRowView)cmbProduct.SelectedItem)["LoanProductID"];

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO Loans
                            (
                                MSMEID, BorrowerID, LoanProductID,
                                LoanAmount, TermMonths, Purpose,
                                DateFiled, FiledByUserID,
                                Status, CreatedAt
                            )
                            VALUES
                            (
                                @MID, @BID, @PID,
                                @Amt, @Term, @Purpose,
                                GETDATE(), @UID,
                                'Pending', GETDATE()
                            )", conn);

                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.Parameters.AddWithValue("@BID", borrowerID);
                        cmd.Parameters.AddWithValue("@PID", productID);
                        cmd.Parameters.AddWithValue("@Amt", amount);
                        cmd.Parameters.AddWithValue("@Term", term);
                        cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text.Trim());
                        cmd.Parameters.AddWithValue("@UID", userID);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Loan application submitted successfully!\n" +
                        "It will be reviewed by a manager for approval.",
                        "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                    RefreshLoanGrid();
                }
                catch (Exception ex) { ShowDbError(ex); }
            };

            dlg.ShowDialog();
        }

        // ───────────────────────────────────────────────────────────────────
        // VIEW LOAN DETAILS
        // ───────────────────────────────────────────────────────────────────
        private void OpenLoanDetailsDialog()
        {
            if (dgvLoans.CurrentRow == null)
            {
                ShowSelectWarning("a loan to view details for");
                return;
            }

            int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        SELECT
                            l.*,
                            b.FirstName + ' ' + b.LastName AS Borrower,
                            lp.ProductName,
                            lp.InterestRate,
                            ROUND(l.LoanAmount / l.TermMonths, 2) +
                            ROUND(l.LoanAmount * (lp.InterestRate / 100.0), 2) AS MonthlyDue
                        FROM   Loans       l
                        INNER JOIN Borrowers   b  ON l.BorrowerID    = b.BorrowerID
                        INNER JOIN LoanProduct lp ON l.LoanProductID = lp.LoanProductID
                        WHERE  l.LoanID = @ID", conn);

                    cmd.Parameters.AddWithValue("@ID", loanID);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];

            Form dlg = new Form();
            dlg.Text = "Loan Details — " + dgvLoans.CurrentRow.Cells["LoanRef"].Value;
            dlg.Size = new Size(420, 520);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 360;

            AddReadOnly(dlg, "Borrower", row["Borrower"].ToString(), ref ly);
            AddReadOnly(dlg, "Product", row["ProductName"].ToString(), ref ly);
            AddReadOnly(dlg, "Loan Amount", "₱" + Convert.ToDecimal(row["LoanAmount"]).ToString("N2"), ref ly);
            AddReadOnly(dlg, "Term", row["TermMonths"] + " months", ref ly);
            AddReadOnly(dlg, "Interest Rate", row["InterestRate"] + "%/mo", ref ly);
            AddReadOnly(dlg, "Monthly Due", "₱" + Convert.ToDecimal(row["MonthlyDue"]).ToString("N2"), ref ly);
            AddReadOnly(dlg, "Purpose", row["Purpose"].ToString(), ref ly);
            AddReadOnly(dlg, "Status", row["Status"].ToString(), ref ly);
            AddReadOnly(dlg, "Date Filed", Convert.ToDateTime(row["DateFiled"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["DateApproved"] != DBNull.Value)
                AddReadOnly(dlg, "Date Approved",
                    Convert.ToDateTime(row["DateApproved"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["DateDisbursed"] != DBNull.Value)
                AddReadOnly(dlg, "Date Disbursed",
                    Convert.ToDateTime(row["DateDisbursed"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["MaturityDate"] != DBNull.Value)
                AddReadOnly(dlg, "Maturity Date",
                    Convert.ToDateTime(row["MaturityDate"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["RemainingBalance"] != DBNull.Value)
                AddReadOnly(dlg, "Remaining Balance",
                    "₱" + Convert.ToDecimal(row["RemainingBalance"]).ToString("N2"), ref ly);

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(120, 36);
            btnClose.Location = new Point(30, ly + 8);
            btnClose.BackColor = Color.FromArgb(107, 114, 128);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnClose);

            dlg.ShowDialog();
        }
    }
}