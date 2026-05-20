using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        // ── state ─────────────────────────────────────────────────────────────────────
        private DataGridView _arDgv;
        private DataGridView _apDgv;

        private Label _arapLblTotalAR;
        private Label _arapLblTotalAP;
        private Label _arapLblOverdueAR;
        private Label _arapLblAPDueWk;

        // ── entry point ───────────────────────────────────────────────────────────────
        private void LoadARAP()
        {
            contentPanel.Controls.Clear();

            AddPageTitle(
                "Accounts Receivable / Accounts Payable",
                "Monitor receivables and payables across loans and vendors."
            );

            // ── summary cards ─────────────────────────────────────────────────────────
            var titles = new[] { "Total AR", "Total AP", "Overdue AR", "AP Due This Week" };
            var colors = new[]
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(239, 68, 68),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(16, 185, 129)
            };

            Label[] cards = BuildSummaryCards(titles, colors, 85);
            _arapLblTotalAR = cards[0];
            _arapLblTotalAP = cards[1];
            _arapLblOverdueAR = cards[2];
            _arapLblAPDueWk = cards[3];

            // ─────────────────────────────────────────────────────────────────────────
            // AR SECTION
            // ─────────────────────────────────────────────────────────────────────────
            Label lblAR = new Label
            {
                Text = "Accounts Receivable",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 180),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblAR);

            Panel arToolbar = new Panel
            {
                Size = new Size(1080, 40),
                Location = new Point(30, 205),
                BackColor = Color.White
            };

            Button btnRecordAR = MakeToolbarButton("Record Payment", 10, Color.FromArgb(16, 185, 129));
            Button btnExportAR = MakeToolbarButton("Export", 150, Color.Gray);

            TextBox txtSearchAR = new TextBox
            {
                Size = new Size(200, 28),
                Location = new Point(860, 6),
                Text = "Search AR..."
            };

            arToolbar.Controls.AddRange(new Control[] { btnRecordAR, btnExportAR, txtSearchAR });
            contentPanel.Controls.Add(arToolbar);

            _arDgv = BuildDataGrid(new Point(30, 250), new Size(1080, 200));
            _arDgv.Columns.Add("ScheduleID", "AR #");
            _arDgv.Columns.Add("Borrower", "Borrower");
            _arDgv.Columns.Add("LoanID", "Loan #");
            _arDgv.Columns.Add("AmountDue", "Amount Due (₱)");
            _arDgv.Columns.Add("DueDate", "Due Date");
            _arDgv.Columns.Add("AmountPaid", "Amount Paid (₱)");
            _arDgv.Columns.Add("Balance", "Balance (₱)");
            _arDgv.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(_arDgv);

            // ─────────────────────────────────────────────────────────────────────────
            // AP SECTION
            // ─────────────────────────────────────────────────────────────────────────
            Label lblAP = new Label
            {
                Text = "Accounts Payable",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 470),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblAP);

            Panel apToolbar = new Panel
            {
                Size = new Size(1080, 40),
                Location = new Point(30, 495),
                BackColor = Color.White
            };

            Button btnAddAP = MakeToolbarButton("+ Add Payable", 10, Color.FromArgb(37, 99, 235));
            Button btnPayAP = MakeToolbarButton("Record Payment", 150, Color.FromArgb(16, 185, 129));
            Button btnExportAP = MakeToolbarButton("Export", 290, Color.Gray);

            TextBox txtSearchAP = new TextBox
            {
                Size = new Size(200, 28),
                Location = new Point(860, 6),
                Text = "Search AP..."
            };

            apToolbar.Controls.AddRange(new Control[] { btnAddAP, btnPayAP, btnExportAP, txtSearchAP });
            contentPanel.Controls.Add(apToolbar);

            _apDgv = BuildDataGrid(new Point(30, 540), new Size(1080, 170));
            _apDgv.Columns.Add("APNumber", "AP #");
            _apDgv.Columns.Add("Supplier", "Supplier");
            _apDgv.Columns.Add("Description", "Description");
            _apDgv.Columns.Add("AmountDue", "Amount Due (₱)");
            _apDgv.Columns.Add("AmountPaid", "Amount Paid (₱)");
            _apDgv.Columns.Add("DueDate", "Due Date");
            _apDgv.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(_apDgv);

            // ── events ────────────────────────────────────────────────────────────────
            btnRecordAR.Click += BtnRecordAR_Click;
            btnAddAP.Click += BtnAddAP_Click;
            btnPayAP.Click += BtnPayAP_Click;

            btnExportAR.Click += (s, e) => ExportGrid(_arDgv, "AR");
            btnExportAP.Click += (s, e) => ExportGrid(_apDgv, "AP");

            WirePlaceholderSearch(txtSearchAR, "Search AR...",
                () => FilterGrid(_arDgv, txtSearchAR.Text));

            WirePlaceholderSearch(txtSearchAP, "Search AP...",
                () => FilterGrid(_apDgv, txtSearchAP.Text));

            RefreshARAPData();
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // DATA LOADER
        // ─────────────────────────────────────────────────────────────────────────────
        private void RefreshARAPData()
        {
            LoadAR();
            LoadAP();
            LoadSummary();
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // AR
        // ─────────────────────────────────────────────────────────────────────────────
        private void LoadAR()
        {
            _arDgv.Rows.Clear();

            string sql = @"
                SELECT
                    ls.ScheduleID,
                    b.FirstName + ' ' + b.LastName AS Borrower,
                    l.LoanID,
                    ls.AmountDue,
                    ls.DueDate,
                    ISNULL((
                        SELECT SUM(lp.AmountPaid)
                        FROM LoanPayments lp
                        WHERE lp.LoanID  = ls.LoanID
                          AND lp.MSMEID  = ls.MSMEID
                    ), 0) AS AmountPaid,
                    ISNULL(ls.RemainingBalance, ls.AmountDue) AS Balance,
                    ls.Status
                FROM LoanSchedule ls
                INNER JOIN Loans     l ON l.LoanID      = ls.LoanID
                INNER JOIN Borrowers b ON b.BorrowerID  = l.BorrowerID
                WHERE ls.MSMEID = @MSMEID AND ls.IsPaid = 0
                ORDER BY ls.DueDate";

            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                    con.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _arDgv.Rows.Add(
                                r["ScheduleID"],
                                r["Borrower"],
                                r["LoanID"],
                                "₱" + Convert.ToDecimal(r["AmountDue"]).ToString("N2"),
                                Convert.ToDateTime(r["DueDate"]).ToString("yyyy-MM-dd"),
                                "₱" + Convert.ToDecimal(r["AmountPaid"]).ToString("N2"),
                                "₱" + Convert.ToDecimal(r["Balance"]).ToString("N2"),
                                r["Status"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // AP
        // ─────────────────────────────────────────────────────────────────────────────
        private void LoadAP()
        {
            _apDgv.Rows.Clear();

            string sql = @"
                SELECT APNumber, Supplier, Description,
                       AmountDue, AmountPaid, DueDate, Status
                FROM AccountsPayable
                WHERE MSMEID = @MSMEID
                ORDER BY DueDate";

            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                    con.Open();

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            _apDgv.Rows.Add(
                                r["APNumber"],
                                r["Supplier"],
                                r["Description"],
                                "₱" + Convert.ToDecimal(r["AmountDue"]).ToString("N2"),
                                "₱" + Convert.ToDecimal(r["AmountPaid"]).ToString("N2"),
                                Convert.ToDateTime(r["DueDate"]).ToString("yyyy-MM-dd"),
                                r["Status"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // SUMMARY
        // ─────────────────────────────────────────────────────────────────────────────
        private void LoadSummary()
        {
            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();

                    // Total AR — sum of RemainingBalance on unpaid schedules
                    _arapLblTotalAR.Text = "₱" + new SqlCommand(
                        @"SELECT ISNULL(SUM(RemainingBalance), 0)
                          FROM LoanSchedule
                          WHERE MSMEID = @m AND IsPaid = 0", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar().ToString();

                    // Total AP — outstanding balance across all payables
                    _arapLblTotalAP.Text = "₱" + new SqlCommand(
                        @"SELECT ISNULL(SUM(AmountDue - AmountPaid), 0)
                          FROM AccountsPayable
                          WHERE MSMEID = @m", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar().ToString();

                    // Overdue AR — unpaid schedules past due date
                    _arapLblOverdueAR.Text = "₱" + new SqlCommand(
                        @"SELECT ISNULL(SUM(RemainingBalance), 0)
                          FROM LoanSchedule
                          WHERE MSMEID = @m AND IsPaid = 0 AND DueDate < CAST(GETDATE() AS DATE)", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar().ToString();

                    // AP Due This Week
                    _arapLblAPDueWk.Text = "₱" + new SqlCommand(
                        @"SELECT ISNULL(SUM(AmountDue - AmountPaid), 0)
                          FROM AccountsPayable
                          WHERE MSMEID = @m
                            AND Status NOT IN ('Paid')
                            AND DueDate BETWEEN CAST(GETDATE() AS DATE)
                                            AND CAST(DATEADD(DAY, 7, GETDATE()) AS DATE)", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar().ToString();
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // BUTTON: Record AR Payment
        // ─────────────────────────────────────────────────────────────────────────────
        private void BtnRecordAR_Click(object sender, EventArgs e)
        {
            if (_arDgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an AR row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = _arDgv.SelectedRows[0];
            int scheduleID = Convert.ToInt32(row.Cells["ScheduleID"].Value);
            int loanID = Convert.ToInt32(row.Cells["LoanID"].Value);
            string borrower = row.Cells["Borrower"].Value.ToString();

            var dlg = new Form
            {
                Text = $"Record AR Payment — {borrower}",
                Size = new Size(380, 330),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            int y = 20;
            var txtAmount = DlgAddField(dlg, "Amount Paid (₱):", ref y, 320);
            var txtOR = DlgAddField(dlg, "OR Number:", ref y, 320);
            var cmbMethod = DlgAddCombo(dlg, "Payment Method:", ref y, 320,
                                new[] { "Cash", "Bank Transfer", "GCash", "Check" });
            var txtRemarks = DlgAddField(dlg, "Remarks (optional):", ref y, 320);

            DlgAddSaveCancel(dlg, "Save", y, (s2, e2) =>
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Enter a valid amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var con = new SqlConnection(Program.ConnectionString))
                    {
                        con.Open();
                        using (var tr = con.BeginTransaction())
                        {
                            // 1. Insert payment record
                            var cmdPay = new SqlCommand(@"
                                INSERT INTO LoanPayments
                                    (LoanID, MSMEID, PaymentDate, AmountPaid,
                                     ORNumber, PaymentMethod, Remarks, ReceivedByUserID)
                                VALUES
                                    (@LoanID, @MSMEID, GETDATE(), @Amount,
                                     @OR, @Method, @Remarks, @UserID)", con, tr);

                            cmdPay.Parameters.AddWithValue("@LoanID", loanID);
                            cmdPay.Parameters.AddWithValue("@MSMEID", userMSMEID);
                            cmdPay.Parameters.AddWithValue("@Amount", amount);
                            cmdPay.Parameters.AddWithValue("@OR", txtOR.Text.Trim());
                            cmdPay.Parameters.AddWithValue("@Method", cmbMethod.SelectedItem.ToString());
                            cmdPay.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                            cmdPay.Parameters.AddWithValue("@UserID", userID);
                            cmdPay.ExecuteNonQuery();

                            // 2. Mark schedule paid and reduce RemainingBalance
                            var cmdSched = new SqlCommand(@"
                                UPDATE LoanSchedule
                                SET IsPaid           = 1,
                                    DatePaid         = GETDATE(),
                                    Status           = 'Paid',
                                    RemainingBalance = ISNULL(RemainingBalance, AmountDue) - @Amount
                                WHERE ScheduleID = @ScheduleID", con, tr);

                            cmdSched.Parameters.AddWithValue("@Amount", amount);
                            cmdSched.Parameters.AddWithValue("@ScheduleID", scheduleID);
                            cmdSched.ExecuteNonQuery();

                            // 3. Update Loans totals
                            var cmdLoan = new SqlCommand(@"
                                UPDATE Loans
                                SET RemainingBalance = RemainingBalance - @Amount,
                                    TotalPaid        = TotalPaid + @Amount,
                                    UpdatedAt        = GETDATE()
                                WHERE LoanID = @LoanID", con, tr);

                            cmdLoan.Parameters.AddWithValue("@Amount", amount);
                            cmdLoan.Parameters.AddWithValue("@LoanID", loanID);
                            cmdLoan.ExecuteNonQuery();

                            tr.Commit();
                        }
                    }

                    MessageBox.Show("Payment recorded successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                    RefreshARAPData();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog(this);
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // BUTTON: Add AP
        // ─────────────────────────────────────────────────────────────────────────────
        private void BtnAddAP_Click(object sender, EventArgs e)
        {
            var dlg = new Form
            {
                Text = "Add Accounts Payable",
                Size = new Size(380, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            int y = 20;
            var txtAPNumber = DlgAddField(dlg, "AP Number (e.g. AP-2025-001):", ref y, 320);
            var txtSupplier = DlgAddField(dlg, "Supplier:", ref y, 320);
            var txtDesc = DlgAddField(dlg, "Description:", ref y, 320);
            var txtAmount = DlgAddField(dlg, "Amount Due (₱):", ref y, 320);
            var txtDueDate = DlgAddField(dlg, "Due Date (yyyy-MM-dd):", ref y, 320,
                                DateTime.Today.ToString("yyyy-MM-dd"));

            DlgAddSaveCancel(dlg, "Save", y, (s2, e2) =>
            {
                if (string.IsNullOrWhiteSpace(txtAPNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtSupplier.Text))
                {
                    MessageBox.Show("AP Number and Supplier are required.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Enter a valid amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!DateTime.TryParse(txtDueDate.Text, out DateTime dueDate))
                {
                    MessageBox.Show("Enter a valid due date (yyyy-MM-dd).", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var con = new SqlConnection(Program.ConnectionString))
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO AccountsPayable
                            (MSMEID, APNumber, Supplier, Description,
                             AmountDue, AmountPaid, DueDate, Status, CreatedByUserID)
                        VALUES
                            (@MSMEID, @APNum, @Supplier, @Desc,
                             @Amount, 0, @DueDate, 'Pending', @UserID)", con))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.Parameters.AddWithValue("@APNum", txtAPNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text.Trim());
                        cmd.Parameters.AddWithValue("@Desc", txtDesc.Text.Trim());
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@DueDate", dueDate.Date);
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Payable added successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                    RefreshARAPData();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog(this);
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // BUTTON: Record AP Payment
        // ─────────────────────────────────────────────────────────────────────────────
        private void BtnPayAP_Click(object sender, EventArgs e)
        {
            if (_apDgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an AP row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = _apDgv.SelectedRows[0];
            string apNumber = row.Cells["APNumber"].Value.ToString();
            string supplier = row.Cells["Supplier"].Value.ToString();

            var dlg = new Form
            {
                Text = $"Record AP Payment — {supplier}",
                Size = new Size(380, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            int y = 20;
            var txtAmount = DlgAddField(dlg, "Amount Paid (₱):", ref y, 320);
            var txtRemarks = DlgAddField(dlg, "Remarks (optional):", ref y, 320);

            DlgAddSaveCancel(dlg, "Save", y, (s2, e2) =>
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Enter a valid amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var con = new SqlConnection(Program.ConnectionString))
                    using (var cmd = new SqlCommand(@"
                        UPDATE AccountsPayable
                        SET AmountPaid = AmountPaid + @Amount,
                            PaidDate   = CASE WHEN (AmountPaid + @Amount) >= AmountDue
                                              THEN GETDATE() ELSE NULL END,
                            Status     = CASE WHEN (AmountPaid + @Amount) >= AmountDue
                                              THEN 'Paid'
                                              ELSE 'Partial' END,
                            UpdatedAt  = GETDATE()
                        WHERE MSMEID = @MSMEID AND APNumber = @APNumber", con))
                    {
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.Parameters.AddWithValue("@APNumber", apNumber);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("AP payment recorded successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                    RefreshARAPData();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog(this);
        }
    }
}