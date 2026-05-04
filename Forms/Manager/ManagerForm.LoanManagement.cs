using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        // ─────────────────────────────────────────────────────────────
        // MODULE REFS
        // ─────────────────────────────────────────────────────────────
        private DataGridView dgvLoans;
        private TextBox txtLoanSearch;
        private Label[] loanCardLabels;

        // ─────────────────────────────────────────────────────────────
        // LOAD LOAN MANAGEMENT
        // ─────────────────────────────────────────────────────────────
        private void LoadLoanManagement()
        {
            AddPageTitle(
                "Loan Management",
                "Manage loan applications, approvals, and disbursements.");

            loanCardLabels = BuildSummaryCards(
                new[] {
                    "Total Loans",
                    "Active Loans",
                    "Pending Approval",
                    "Total Portfolio"
                },
                new[]
                {
                    Color.FromArgb(37,  99,  235),
                    Color.FromArgb(16,  185, 129),
                    Color.FromArgb(245, 158,  11),
                    Color.FromArgb(99,  102, 241)
                },
                85);

            // ── Toolbar ──────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnApprove = MakeToolbarButton("Approve", 10, Color.FromArgb(16, 185, 129));
            Button btnReject = MakeToolbarButton("Reject", 110, Color.FromArgb(239, 68, 68));
            Button btnDisburse = MakeToolbarButton("Disburse", 200, Color.FromArgb(245, 158, 11));
            Button btnRefresh = MakeToolbarButton("Refresh", 310, Color.FromArgb(107, 114, 128));

            txtLoanSearch = new TextBox();
            txtLoanSearch.Size = new Size(220, 28);
            txtLoanSearch.Location = new Point(840, 8);
            txtLoanSearch.Font = new Font("Segoe UI", 9);
            txtLoanSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[]
            {
                btnApprove, btnReject, btnDisburse, btnRefresh, txtLoanSearch
            });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ─────────────────────────────────────────────────
            dgvLoans = BuildDataGrid(new Point(30, 235), new Size(1080, 430));

            dgvLoans.Columns.Add("LoanID", "LoanID");
            dgvLoans.Columns["LoanID"].Visible = false;

            dgvLoans.Columns.Add("LoanRef", "Loan #");
            dgvLoans.Columns.Add("Borrower", "Borrower");
            dgvLoans.Columns.Add("Product", "Product");
            dgvLoans.Columns.Add("Amount", "Amount (₱)");
            dgvLoans.Columns.Add("Term", "Term");
            dgvLoans.Columns.Add("Rate", "Rate");
            dgvLoans.Columns.Add("MonthlyDue", "Monthly Due (₱)");
            dgvLoans.Columns.Add("DateFiled", "Date Filed");
            dgvLoans.Columns.Add("DateApproved", "Date Approved");
            dgvLoans.Columns.Add("DateDisbursed", "Date Disbursed");
            dgvLoans.Columns.Add("Maturity", "Maturity Date");
            dgvLoans.Columns.Add("Remaining", "Remaining (₱)");
            dgvLoans.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvLoans);

            // ── Events ───────────────────────────────────────────────
            btnApprove.Click += (s, e) => ApproveLoan();
            btnReject.Click += (s, e) => RejectLoan();
            btnDisburse.Click += (s, e) => DisburseLoan();
            btnRefresh.Click += (s, e) => RefreshLoanGrid();

            WirePlaceholderSearch(
                txtLoanSearch,
                "Search loans...",
                () => FilterGrid(dgvLoans, txtLoanSearch.Text));

            RefreshLoanGrid();
        }

        // ─────────────────────────────────────────────────────────────
        // REFRESH GRID
        // ─────────────────────────────────────────────────────────────
        private void RefreshLoanGrid()
        {
            if (dgvLoans == null) return;
            dgvLoans.Rows.Clear();

            int total = 0;
            int active = 0;
            int pending = 0;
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
                            -- Monthly due preview (principal + interest)
                            ROUND(l.LoanAmount / l.TermMonths, 2) +
                            ROUND(l.LoanAmount * (lp.InterestRate / 100.0), 2)     AS MonthlyDue,
                            l.DateFiled,
                            l.DateApproved,
                            l.DateDisbursed,
                            l.MaturityDate,
                            l.RemainingBalance,
                            l.Status
                        FROM   Loans       l
                        INNER JOIN Borrowers   b  ON l.BorrowerID   = b.BorrowerID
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
                                int loanID = Convert.ToInt32(r["LoanID"]);
                                string status = r["Status"].ToString();
                                decimal amount = Convert.ToDecimal(r["LoanAmount"]);

                                dgvLoans.Rows.Add(
                                    loanID,
                                    r["LoanRef"].ToString(),
                                    r["Borrower"].ToString(),
                                    r["ProductName"].ToString(),
                                    amount.ToString("N2"),
                                    r["TermMonths"] + " mos",
                                    r["InterestRate"] + "%/mo",
                                    Convert.ToDecimal(r["MonthlyDue"]).ToString("N2"),
                                    Convert.ToDateTime(r["DateFiled"]).ToString("MMM dd yyyy"),
                                    r["DateApproved"] == DBNull.Value ? "—" : Convert.ToDateTime(r["DateApproved"]).ToString("MMM dd yyyy"),
                                    r["DateDisbursed"] == DBNull.Value ? "—" : Convert.ToDateTime(r["DateDisbursed"]).ToString("MMM dd yyyy"),
                                    r["MaturityDate"] == DBNull.Value ? "—" : Convert.ToDateTime(r["MaturityDate"]).ToString("MMM dd yyyy"),
                                    r["RemainingBalance"] == DBNull.Value ? "—" : Convert.ToDecimal(r["RemainingBalance"]).ToString("N2"),
                                    status
                                );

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

        // ─────────────────────────────────────────────────────────────
        // APPROVE
        // ─────────────────────────────────────────────────────────────
        private void ApproveLoan()
        {
            if (dgvLoans.CurrentRow == null) return;

            int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);
            string status = dgvLoans.CurrentRow.Cells["Status"].Value.ToString();

            if (status != "Pending")
            {
                MessageBox.Show("Only pending loans can be approved.",
                    "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Approve this loan application?",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE Loans
                        SET    Status           = 'Approved',
                               DateApproved     = GETDATE(),
                               ApprovedByUserID = @UID,
                               UpdatedAt        = GETDATE()
                        WHERE  LoanID = @ID", conn);

                    cmd.Parameters.AddWithValue("@UID", Program.LoggedInUserID);
                    cmd.Parameters.AddWithValue("@ID", loanID);
                    cmd.ExecuteNonQuery();
                }

                RefreshLoanGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // REJECT
        // ─────────────────────────────────────────────────────────────
        private void RejectLoan()
        {
            if (dgvLoans.CurrentRow == null) return;

            int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);
            string status = dgvLoans.CurrentRow.Cells["Status"].Value.ToString();

            if (status != "Pending" && status != "Approved")
            {
                MessageBox.Show("Only pending or approved loans can be rejected.",
                    "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Reject this loan application? This cannot be undone.",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE Loans
                        SET    Status    = 'Rejected',
                               UpdatedAt = GETDATE()
                        WHERE  LoanID = @ID", conn);

                    cmd.Parameters.AddWithValue("@ID", loanID);
                    cmd.ExecuteNonQuery();
                }

                RefreshLoanGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────
        // DISBURSE + GENERATE SCHEDULE (with correct interest)
        // ─────────────────────────────────────────────────────────────
        private void DisburseLoan()
        {
            if (dgvLoans.CurrentRow == null) return;

            int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);
            string status = dgvLoans.CurrentRow.Cells["Status"].Value.ToString();

            if (status != "Approved")
            {
                MessageBox.Show("Only approved loans can be disbursed.",
                    "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Disburse this loan? A payment schedule will be generated.",
                "Confirm Disbursement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── Fetch loan details including interest rate ─────────────
                    int term = 0;
                    decimal loanAmount = 0;
                    decimal interestRate = 0;   // stored as e.g. 2.00 (percent)
                    int msmeID = 0;

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT l.TermMonths,
                               l.LoanAmount,
                               l.MSMEID,
                               lp.InterestRate
                        FROM   Loans       l
                        INNER JOIN LoanProduct lp ON l.LoanProductID = lp.LoanProductID
                        WHERE  l.LoanID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", loanID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                term = Convert.ToInt32(r["TermMonths"]);
                                loanAmount = Convert.ToDecimal(r["LoanAmount"]);
                                msmeID = Convert.ToInt32(r["MSMEID"]);
                                interestRate = Convert.ToDecimal(r["InterestRate"]); // e.g. 2.00
                            }
                        }
                    }

                    if (term == 0 || loanAmount == 0)
                    {
                        MessageBox.Show("Could not retrieve loan details. Please try again.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ── Calculate schedule amounts ────────────────────────────
                    //    Flat-rate method (standard for microfinance):
                    //      Monthly Principal = LoanAmount / TermMonths
                    //      Monthly Interest  = LoanAmount × (InterestRate / 100)
                    //      Monthly AmountDue = Principal + Interest
                    decimal monthlyPrincipal = Math.Round(loanAmount / term, 2);
                    decimal monthlyInterest = Math.Round(loanAmount * (interestRate / 100m), 2);
                    decimal monthlyAmountDue = monthlyPrincipal + monthlyInterest;

                    // Absorb rounding difference in last installment
                    decimal totalPrincipalScheduled = monthlyPrincipal * term;
                    decimal principalRoundingAdj = loanAmount - totalPrincipalScheduled;

                    DateTime disburseDate = DateTime.Now;
                    DateTime maturityDate = disburseDate.AddMonths(term);

                    using (SqlTransaction txn = conn.BeginTransaction())
                    {
                        try
                        {
                            // ── Update Loan record ────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE Loans
                                SET    Status            = 'Active',
                                       DateDisbursed     = @D,
                                       MaturityDate      = @M,
                                       DisbursedByUserID = @UID,
                                       RemainingBalance  = @RB,
                                       NextDueDate       = @NextDue,
                                       UpdatedAt         = GETDATE()
                                WHERE  LoanID = @ID", conn, txn))
                            {
                                cmd.Parameters.AddWithValue("@D", disburseDate);
                                cmd.Parameters.AddWithValue("@M", maturityDate);
                                cmd.Parameters.AddWithValue("@UID", Program.LoggedInUserID);
                                cmd.Parameters.AddWithValue("@RB", loanAmount);          // full principal
                                cmd.Parameters.AddWithValue("@NextDue", disburseDate.AddMonths(1));
                                cmd.Parameters.AddWithValue("@ID", loanID);
                                cmd.ExecuteNonQuery();
                            }

                            // ── Generate LoanSchedule installments ────────────
                            for (int i = 1; i <= term; i++)
                            {
                                // Last installment absorbs any rounding difference
                                decimal thisPrincipal = (i == term)
                                    ? monthlyPrincipal + principalRoundingAdj
                                    : monthlyPrincipal;

                                decimal thisAmountDue = thisPrincipal + monthlyInterest;

                                // Running balance after this installment
                                decimal remainingAfter = loanAmount - (thisPrincipal * i) - principalRoundingAdj * (i == term ? 1 : 0);
                                if (remainingAfter < 0) remainingAfter = 0;

                                using (SqlCommand cmd = new SqlCommand(@"
                                    INSERT INTO LoanSchedule
                                    (
                                        MSMEID,
                                        LoanID,
                                        InstallmentNo,
                                        DueDate,
                                        AmountDue,
                                        PrincipalAmount,
                                        InterestAmount,
                                        RemainingBalance,
                                        IsPaid,
                                        Status,
                                        PenaltyAmount,
                                        CreatedAt
                                    )
                                    VALUES
                                    (
                                        @MSMEID,
                                        @LoanID,
                                        @No,
                                        @Due,
                                        @AmountDue,
                                        @Principal,
                                        @Interest,
                                        @Remaining,
                                        0,
                                        'Pending',
                                        0,
                                        GETDATE()
                                    )", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@MSMEID", msmeID);
                                    cmd.Parameters.AddWithValue("@LoanID", loanID);
                                    cmd.Parameters.AddWithValue("@No", i);
                                    cmd.Parameters.AddWithValue("@Due", disburseDate.AddMonths(i));
                                    cmd.Parameters.AddWithValue("@AmountDue", thisAmountDue);
                                    cmd.Parameters.AddWithValue("@Principal", thisPrincipal);
                                    cmd.Parameters.AddWithValue("@Interest", monthlyInterest);
                                    cmd.Parameters.AddWithValue("@Remaining", remainingAfter);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            txn.Commit();
                            MessageBox.Show(
                                $"Loan disbursed successfully!\n\n" +
                                $"Monthly Due: ₱{monthlyAmountDue:N2}\n" +
                                $"  Principal: ₱{monthlyPrincipal:N2}/mo\n" +
                                $"  Interest:  ₱{monthlyInterest:N2}/mo  ({interestRate}%)\n" +
                                $"Maturity:    {maturityDate:MMM dd, yyyy}",
                                "Disbursement Successful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        catch
                        {
                            txn.Rollback();
                            throw;
                        }
                    }
                }

                RefreshLoanGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }
    }
}