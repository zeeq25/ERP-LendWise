using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm
    {
        // ── Module-level refs ──────────────────────────────────────────────────────
        private DataGridView dgvCollections;
        private TextBox txtCollSearch;
        private Label[] collectionCardLabels;

        // ═══════════════════════════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadCollections()
        {
            AddPageTitle("Collections",
                "Record and track daily loan repayment collections from borrowers.");

            collectionCardLabels = BuildSummaryCards(
                new[] { "Collected Today", "Collected This Wk", "Pending Today", "Overdue Accounts" },
                new[] {
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(239, 68, 68)
                }, 85);

            // ── Toolbar ────────────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnRecord = MakeToolbarButton("+ Record Collection", 10, Color.FromArgb(16, 185, 129));
            btnRecord.Size = new Size(155, 30);
            Button btnReceipt = MakeToolbarButton("Issue Receipt", 175, Color.FromArgb(37, 99, 235));
            Button btnRefresh = MakeToolbarButton("Refresh", 280, Color.FromArgb(107, 114, 128));

            txtCollSearch = new TextBox();
            txtCollSearch.Size = new Size(200, 28);
            txtCollSearch.Location = new Point(860, 8);
            txtCollSearch.Font = new Font("Segoe UI", 9);
            txtCollSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtCollSearch.Text = "Search collections...";

            toolbar.Controls.AddRange(new Control[] { btnRecord, btnReceipt, btnRefresh, txtCollSearch });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────────────
            dgvCollections = BuildDataGrid(new Point(30, 235), new Size(1080, 430));

            dgvCollections.Columns.Add("PaymentID", "PaymentID");
            dgvCollections.Columns["PaymentID"].Visible = false;

            dgvCollections.Columns.Add("ORNumber", "OR #");
            dgvCollections.Columns.Add("PaymentDate", "Date");
            dgvCollections.Columns.Add("LoanRef", "Loan #");
            dgvCollections.Columns.Add("Borrower", "Borrower");
            dgvCollections.Columns.Add("AmountPaid", "Amount Paid (₱)");
            dgvCollections.Columns.Add("PrincipalPaid", "Principal (₱)");
            dgvCollections.Columns.Add("InterestPaid", "Interest (₱)");
            dgvCollections.Columns.Add("PenaltyPaid", "Penalty (₱)");
            dgvCollections.Columns.Add("PaymentMethod", "Method");
            dgvCollections.Columns.Add("ReceivedBy", "Received By");
            dgvCollections.Columns.Add("Remarks", "Remarks");

            contentPanel.Controls.Add(dgvCollections);

            // ── Wire events ───────────────────────────────────────────────────────
            btnRecord.Click += (s, e) => OpenRecordCollectionDialog();
            btnReceipt.Click += (s, e) => OpenIssueReceiptDialog();
            btnRefresh.Click += (s, e) => RefreshCollectionsGrid();

            WirePlaceholderSearch(txtCollSearch, "Search collections...",
                () => FilterGrid(dgvCollections, txtCollSearch.Text));

            RefreshCollectionsGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH GRID + SUMMARY CARDS
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshCollectionsGrid()
        {
            if (dgvCollections == null) return;
            dgvCollections.Rows.Clear();

            decimal today = 0;
            decimal thisWeek = 0;
            decimal pendingToday = 0;
            int overdue = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── Payment history ───────────────────────────────────────────
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT
                            p.PaymentID,
                            ISNULL(p.ORNumber, '—')                                     AS ORNumber,
                            CONVERT(varchar, p.PaymentDate, 107)                        AS PayDate,
                            'LN-' + RIGHT('000000' + CAST(p.LoanID AS VARCHAR), 6)      AS LoanRef,
                            b.FirstName + ' ' + b.LastName                              AS Borrower,
                            p.AmountPaid,
                            p.PrincipalPaid,
                            p.InterestPaid,
                            p.PenaltyPaid,
                            p.PaymentMethod,
                            ISNULL(u.Username, '—')                                     AS ReceivedBy,
                            ISNULL(p.Remarks, '')                                       AS Remarks
                        FROM   LoanPayments p
                        INNER JOIN Loans     l ON p.LoanID     = l.LoanID
                        INNER JOIN Borrowers b ON l.BorrowerID = b.BorrowerID
                        LEFT  JOIN Users     u ON p.ReceivedByUserID = u.UserID
                        WHERE  p.MSMEID = @MID
                        ORDER  BY p.PaymentDate DESC, p.PaymentID DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                decimal paid = Convert.ToDecimal(r["AmountPaid"]);
                                DateTime pd = DateTime.Parse(r["PayDate"].ToString());

                                dgvCollections.Rows.Add(
                                    r["PaymentID"],
                                    r["ORNumber"].ToString(),
                                    r["PayDate"].ToString(),
                                    r["LoanRef"].ToString(),
                                    r["Borrower"].ToString(),
                                    string.Format("{0:N2}", paid),
                                    string.Format("{0:N2}", r["PrincipalPaid"]),
                                    string.Format("{0:N2}", r["InterestPaid"]),
                                    string.Format("{0:N2}", r["PenaltyPaid"]),
                                    r["PaymentMethod"].ToString(),
                                    r["ReceivedBy"].ToString(),
                                    r["Remarks"].ToString());

                                if (pd.Date == DateTime.Today) today += paid;
                                if (pd.Date >= DateTime.Today.AddDays(-6)) thisWeek += paid;
                            }
                        }
                    }

                    // ── Pending today (sum of unpaid AmountDue due today) ─────────
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(SUM(AmountDue), 0)
                        FROM   LoanSchedule
                        WHERE  MSMEID = @MID
                          AND  IsPaid = 0
                          AND  CAST(DueDate AS DATE) = CAST(GETDATE() AS DATE)", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        var res = cmd.ExecuteScalar();
                        pendingToday = res != DBNull.Value ? Convert.ToDecimal(res) : 0;
                    }

                    // ── Overdue: distinct loans with at least one overdue installment
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT COUNT(DISTINCT LoanID)
                        FROM   LoanSchedule
                        WHERE  MSMEID = @MID
                          AND  IsPaid = 0
                          AND  Status = 'Overdue'", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        var res = cmd.ExecuteScalar();
                        overdue = res != DBNull.Value ? Convert.ToInt32(res) : 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (collectionCardLabels != null)
            {
                collectionCardLabels[0].Text = "₱ " + today.ToString("N0");
                collectionCardLabels[1].Text = "₱ " + thisWeek.ToString("N0");
                collectionCardLabels[2].Text = "₱ " + pendingToday.ToString("N0");
                collectionCardLabels[3].Text = overdue.ToString();
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // RECORD COLLECTION DIALOG
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenRecordCollectionDialog()
        {
            // Load unpaid installments for this MSME
            System.Data.DataTable dtSchedule = new System.Data.DataTable();
            dtSchedule.Columns.Add("ScheduleID", typeof(int));
            dtSchedule.Columns.Add("LoanID", typeof(int));
            dtSchedule.Columns.Add("Display");
            dtSchedule.Columns.Add("AmountDue", typeof(decimal));
            dtSchedule.Columns.Add("Principal", typeof(decimal));
            dtSchedule.Columns.Add("Interest", typeof(decimal));
            dtSchedule.Columns.Add("Penalty", typeof(decimal));
            dtSchedule.Columns.Add("RemainingBal", typeof(decimal));

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT
                            ls.ScheduleID,
                            ls.LoanID,
                            b.FirstName + ' ' + b.LastName + ' — LN-' +
                            RIGHT('000000' + CAST(ls.LoanID AS VARCHAR), 6) +
                            '  Inst #' + CAST(ls.InstallmentNo AS VARCHAR) +
                            '  (Due: ' + CONVERT(varchar, ls.DueDate, 107) +
                            ', ₱' + CAST(CAST(ls.AmountDue AS DECIMAL(18,2)) AS VARCHAR) + ')' AS Display,
                            ls.AmountDue,
                            ls.PrincipalAmount,
                            ls.InterestAmount,
                            ISNULL(ls.PenaltyAmount, 0) AS PenaltyAmount,
                            l.RemainingBalance
                        FROM   LoanSchedule ls
                        INNER JOIN Loans     l ON ls.LoanID    = l.LoanID
                        INNER JOIN Borrowers b ON l.BorrowerID = b.BorrowerID
                        WHERE  ls.MSMEID = @MID
                          AND  ls.IsPaid = 0
                          AND  ls.Status IN ('Pending', 'Overdue', 'Partial')
                        ORDER  BY ls.DueDate ASC, ls.InstallmentNo ASC", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                                dtSchedule.Rows.Add(
                                    r["ScheduleID"],
                                    r["LoanID"],
                                    r["Display"].ToString(),
                                    Convert.ToDecimal(r["AmountDue"]),
                                    Convert.ToDecimal(r["PrincipalAmount"]),
                                    Convert.ToDecimal(r["InterestAmount"]),
                                    Convert.ToDecimal(r["PenaltyAmount"]),
                                    Convert.ToDecimal(r["RemainingBalance"]));
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            if (dtSchedule.Rows.Count == 0)
            {
                MessageBox.Show("No pending installments found.", "No Records",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ── Dialog ────────────────────────────────────────────────────────────
            Form dlg = new Form();
            dlg.Text = "Record Collection";
            dlg.Size = new Size(460, 500);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 400;

            DlgAddLabel(dlg, "Select Installment", ref ly);
            ComboBox cmbSchedule = new ComboBox();
            cmbSchedule.Size = new Size(lw, 28);
            cmbSchedule.Location = new Point(30, ly);
            cmbSchedule.Font = new Font("Segoe UI", 9);
            cmbSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSchedule.DataSource = dtSchedule;
            cmbSchedule.DisplayMember = "Display";
            cmbSchedule.ValueMember = "ScheduleID";
            dlg.Controls.Add(cmbSchedule);
            ly += 38;

            // Breakdown hint
            Label lblBreakdown = new Label();
            lblBreakdown.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblBreakdown.ForeColor = Color.FromArgb(80, 80, 80);
            lblBreakdown.AutoSize = false;
            lblBreakdown.Size = new Size(lw, 36);
            lblBreakdown.Location = new Point(30, ly);
            dlg.Controls.Add(lblBreakdown);
            ly += 40;

            Action updateBreakdown = () =>
            {
                if (cmbSchedule.SelectedIndex < 0) return;
                var row = ((System.Data.DataRowView)cmbSchedule.SelectedItem).Row;
                lblBreakdown.Text =
                    $"Principal: ₱{(decimal)row["Principal"]:N2}   " +
                    $"Interest: ₱{(decimal)row["Interest"]:N2}   " +
                    $"Penalty: ₱{(decimal)row["Penalty"]:N2}   " +
                    $"Loan Balance: ₱{(decimal)row["RemainingBal"]:N2}";
            };
            cmbSchedule.SelectedIndexChanged += (s, e) => updateBreakdown();
            updateBreakdown();

            var txtAmount = DlgAddField(dlg, "Amount Collected (₱)", ref ly, lw);
            var cmbMethod = DlgAddCombo(dlg, "Payment Method", ref ly, lw,
                                 new[] { "Cash", "Bank Transfer", "GCash", "Maya", "Check" }, "Cash");
            var txtOR = DlgAddField(dlg, "OR Number (leave blank to auto-generate)", ref ly, lw);
            var txtRemarks = DlgAddField(dlg, "Remarks (optional)", ref ly, lw);
            var dtPayment = DlgAddDatePicker(dlg, "Collection Date", ref ly, lw, DateTime.Today);

            // ── Save ──────────────────────────────────────────────────────────────
            DlgAddSaveCancel(dlg, "Post Collection", ly, (s, e) =>
            {
                if (!decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = ((System.Data.DataRowView)cmbSchedule.SelectedItem).Row;
                int scheduleID = (int)row["ScheduleID"];
                int loanID = (int)row["LoanID"];
                decimal amountDue = (decimal)row["AmountDue"];
                decimal principal = (decimal)row["Principal"];
                decimal interest = (decimal)row["Interest"];
                decimal penalty = (decimal)row["Penalty"];

                if (amount > amountDue)
                {
                    MessageBox.Show(
                        $"Amount exceeds installment due of ₱{amountDue:N2}.",
                        "Over-payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pro-rate breakdown
                decimal ratio = amountDue > 0 ? amount / amountDue : 0;
                decimal principalPaid = Math.Round(principal * ratio, 2);
                decimal interestPaid = Math.Round(interest * ratio, 2);
                decimal penaltyPaid = Math.Round(penalty * ratio, 2);
                bool isFullPayment = (amount >= amountDue);

                string orNumber = string.IsNullOrWhiteSpace(txtOR.Text)
                    ? "OR-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                    : txtOR.Text.Trim();

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlTransaction txn = conn.BeginTransaction())
                        {
                            try
                            {
                                // 1. Insert LoanPayments
                                using (SqlCommand cmd = new SqlCommand(@"
                                    INSERT INTO LoanPayments
                                        (LoanID, MSMEID, PaymentDate,
                                         AmountPaid, PrincipalPaid, InterestPaid, PenaltyPaid,
                                         ORNumber, PaymentMethod, Remarks,
                                         ReceivedByUserID, CreatedAt)
                                    VALUES
                                        (@LoanID, @MID, @Date,
                                         @Amt, @PrinPaid, @IntPaid, @PenPaid,
                                         @OR, @Method, @Remarks,
                                         @UID, GETDATE())", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@LoanID", loanID);
                                    cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                    cmd.Parameters.AddWithValue("@Date", dtPayment.Value.Date);
                                    cmd.Parameters.AddWithValue("@Amt", amount);
                                    cmd.Parameters.AddWithValue("@PrinPaid", principalPaid);
                                    cmd.Parameters.AddWithValue("@IntPaid", interestPaid);
                                    cmd.Parameters.AddWithValue("@PenPaid", penaltyPaid);
                                    cmd.Parameters.AddWithValue("@OR", orNumber);
                                    cmd.Parameters.AddWithValue("@Method", cmbMethod.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(txtRemarks.Text)
                                        ? (object)DBNull.Value : txtRemarks.Text.Trim());
                                    cmd.Parameters.AddWithValue("@UID", userID);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2. Update LoanSchedule
                                using (SqlCommand cmd = new SqlCommand(@"
                                    UPDATE LoanSchedule
                                    SET    IsPaid   = @IsPaid,
                                           DatePaid = CASE WHEN @IsPaid = 1 THEN @Date ELSE NULL END,
                                           Status   = CASE WHEN @IsPaid = 1 THEN 'Paid' ELSE 'Partial' END
                                    WHERE  ScheduleID = @SID", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@IsPaid", isFullPayment ? 1 : 0);
                                    cmd.Parameters.AddWithValue("@Date", dtPayment.Value.Date);
                                    cmd.Parameters.AddWithValue("@SID", scheduleID);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3. Update Loans (RemainingBalance, TotalPaid, NextDueDate, Status)
                                using (SqlCommand cmd = new SqlCommand(@"
                                    UPDATE Loans
                                    SET    RemainingBalance = RemainingBalance - @PrinPaid,
                                           TotalPaid        = ISNULL(TotalPaid, 0) + @Amt,
                                           UpdatedAt        = GETDATE(),
                                           NextDueDate      = (
                                               SELECT MIN(DueDate)
                                               FROM   LoanSchedule
                                               WHERE  LoanID = @LoanID
                                                 AND  IsPaid = 0
                                           ),
                                           Status     = CASE
                                               WHEN (RemainingBalance - @PrinPaid) <= 0
                                               THEN 'Closed'
                                               ELSE Status
                                           END,
                                           ClosedDate = CASE
                                               WHEN (RemainingBalance - @PrinPaid) <= 0
                                               THEN @Date
                                               ELSE ClosedDate
                                           END
                                    WHERE  LoanID = @LoanID", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@PrinPaid", principalPaid);
                                    cmd.Parameters.AddWithValue("@Amt", amount);
                                    cmd.Parameters.AddWithValue("@Date", dtPayment.Value.Date);
                                    cmd.Parameters.AddWithValue("@LoanID", loanID);
                                    cmd.ExecuteNonQuery();
                                }

                                txn.Commit();

                                MessageBox.Show(
                                    $"Collection posted successfully!\nOR Number: {orNumber}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                dlg.DialogResult = DialogResult.OK;
                                dlg.Close();
                                RefreshCollectionsGrid();
                            }
                            catch { txn.Rollback(); throw; }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // ISSUE RECEIPT DIALOG
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenIssueReceiptDialog()
        {
            if (dgvCollections == null || dgvCollections.CurrentRow == null)
            {
                ShowSelectWarning("a collection to issue a receipt for");
                return;
            }

            string orNumber = dgvCollections.CurrentRow.Cells["ORNumber"].Value.ToString();
            string borrower = dgvCollections.CurrentRow.Cells["Borrower"].Value.ToString();
            string loanRef = dgvCollections.CurrentRow.Cells["LoanRef"].Value.ToString();
            string amountPaid = dgvCollections.CurrentRow.Cells["AmountPaid"].Value.ToString();
            string principal = dgvCollections.CurrentRow.Cells["PrincipalPaid"].Value.ToString();
            string interest = dgvCollections.CurrentRow.Cells["InterestPaid"].Value.ToString();
            string penalty = dgvCollections.CurrentRow.Cells["PenaltyPaid"].Value.ToString();
            string method = dgvCollections.CurrentRow.Cells["PaymentMethod"].Value.ToString();
            string date = dgvCollections.CurrentRow.Cells["PaymentDate"].Value.ToString();
            string receivedBy = dgvCollections.CurrentRow.Cells["ReceivedBy"].Value.ToString();
            string remarks = dgvCollections.CurrentRow.Cells["Remarks"].Value.ToString();

            Form dlg = new Form();
            dlg.Text = "Official Receipt — " + orNumber;
            dlg.Size = new Size(420, 480);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 360;

            DlgAddField(dlg, "OR Number", ref ly, lw, orNumber, readOnly: true);
            DlgAddField(dlg, "Borrower", ref ly, lw, borrower, readOnly: true);
            DlgAddField(dlg, "Loan #", ref ly, lw, loanRef, readOnly: true);
            DlgAddField(dlg, "Date", ref ly, lw, date, readOnly: true);
            DlgAddField(dlg, "Amount Paid (₱)", ref ly, lw, amountPaid, readOnly: true);
            DlgAddField(dlg, "Principal (₱)", ref ly, lw, principal, readOnly: true);
            DlgAddField(dlg, "Interest (₱)", ref ly, lw, interest, readOnly: true);
            DlgAddField(dlg, "Penalty (₱)", ref ly, lw, penalty, readOnly: true);
            DlgAddField(dlg, "Payment Method", ref ly, lw, method, readOnly: true);
            DlgAddField(dlg, "Received By", ref ly, lw,
                string.IsNullOrEmpty(receivedBy) || receivedBy == "—"
                    ? userFirstName + " " + userLastName
                    : receivedBy,
                readOnly: true);

            if (!string.IsNullOrWhiteSpace(remarks))
                DlgAddField(dlg, "Remarks", ref ly, lw, remarks, readOnly: true);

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