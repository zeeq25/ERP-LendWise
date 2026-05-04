using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm
    {
        // ── Module-level refs ──────────────────────────────────────────────────────
        private DataGridView dgvAR;
        private DataGridView dgvAP;

        // ═══════════════════════════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadARAP()
        {
            AddPageTitle("Accounts Receivable / Accounts Payable",
                "Record borrower payments and view outstanding payables.");

            // ── Summary cards ──────────────────────────────────────────────────────
            Label[] cards = BuildSummaryCards(
                new[] { "Total AR", "Total AP", "Overdue AR", "AP Due This Wk" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(16, 185, 129)
                }, 85);

            // ── AR Section ─────────────────────────────────────────────────────────
            contentPanel.Controls.Add(new Label
            {
                Text = "Accounts Receivable",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, 180)
            });

            Panel toolbarAR = new Panel();
            toolbarAR.Size = new Size(1080, 40);
            toolbarAR.Location = new Point(30, 205);
            toolbarAR.BackColor = Color.White;

            Button btnRecordAR = MakeToolbarButton("Record Payment", 10, Color.FromArgb(16, 185, 129));
            btnRecordAR.Size = new Size(120, 30);
            Button btnExportAR = MakeToolbarButton("Export", 140, Color.FromArgb(107, 114, 128));
            toolbarAR.Controls.AddRange(new Control[] { btnRecordAR, btnExportAR });
            contentPanel.Controls.Add(toolbarAR);

            dgvAR = BuildDataGrid(new Point(30, 250), new Size(1080, 195));
            dgvAR.Columns.Add("ARID", "AR #");
            dgvAR.Columns.Add("Borrower", "Borrower");
            dgvAR.Columns.Add("LoanID", "Loan #");
            dgvAR.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAR.Columns.Add("DueDate", "Due Date");
            dgvAR.Columns.Add("AmountPaid", "Amount Paid (₱)");
            dgvAR.Columns.Add("Balance", "Balance (₱)");
            dgvAR.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgvAR);

            // ── AP Section (read-only for Employee) ────────────────────────────────
            contentPanel.Controls.Add(new Label
            {
                Text = "Accounts Payable  (View Only)",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, 460)
            });

            Panel toolbarAP = new Panel();
            toolbarAP.Size = new Size(1080, 40);
            toolbarAP.Location = new Point(30, 485);
            toolbarAP.BackColor = Color.White;

            Button btnExportAP = MakeToolbarButton("Export", 10, Color.FromArgb(107, 114, 128));
            toolbarAP.Controls.Add(btnExportAP);
            contentPanel.Controls.Add(toolbarAP);

            dgvAP = BuildDataGrid(new Point(30, 530), new Size(1080, 160));
            dgvAP.Columns.Add("APID", "AP #");
            dgvAP.Columns.Add("Supplier", "Supplier / Creditor");
            dgvAP.Columns.Add("Description", "Description");
            dgvAP.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAP.Columns.Add("DueDate", "Due Date");
            dgvAP.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgvAP);

            // ── Wire events ───────────────────────────────────────────────────────
            btnRecordAR.Click += (s, e) => OpenRecordPaymentDialog(cards);

            RefreshARAPGrids(cards);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshARAPGrids(Label[] cards)
        {
            if (dgvAR == null || dgvAP == null) return;
            dgvAR.Rows.Clear();
            dgvAP.Rows.Clear();

            decimal totalAR = 0, totalAP = 0, overdueAR = 0, apDueThisWeek = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── AR ─────────────────────────────────────────────────────────
                    string qAR = @"
                        SELECT
                            'AR-' + RIGHT('0000' + CAST(ar.ARID AS VARCHAR), 8) AS ARID,
                            b.FirstName + ' ' + b.LastName                       AS Borrower,
                            'LN-' + RIGHT('0000' + CAST(ar.LoanID AS VARCHAR), 7) AS LoanID,
                            ar.AmountDue,
                            CONVERT(varchar, ar.DueDate, 107)                    AS DueDate,
                            ar.AmountPaid,
                            ar.AmountDue - ar.AmountPaid                         AS Balance,
                            ar.Status
                        FROM   AccountsReceivable ar
                        INNER JOIN Loans     l ON ar.LoanID     = l.LoanID
                        INNER JOIN Borrowers b ON l.BorrowerID  = b.BorrowerID
                        WHERE  l.MSMEID = @MID
                        ORDER  BY ar.DueDate";

                    using (SqlCommand cmd = new SqlCommand(qAR, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                            {
                                decimal due = Convert.ToDecimal(r["AmountDue"]);
                                decimal paid = Convert.ToDecimal(r["AmountPaid"]);
                                string status = r["Status"].ToString();

                                dgvAR.Rows.Add(
                                    r["ARID"].ToString(),
                                    r["Borrower"].ToString(),
                                    r["LoanID"].ToString(),
                                    string.Format("{0:N2}", due),
                                    r["DueDate"].ToString(),
                                    string.Format("{0:N2}", paid),
                                    string.Format("{0:N2}", due - paid),
                                    status);

                                totalAR += due - paid;
                                if (status == "Overdue") overdueAR += due - paid;
                            }
                    }

                    // ── AP ─────────────────────────────────────────────────────────
                    string qAP = @"
                        SELECT
                            'AP-' + RIGHT('0000' + CAST(ap.APID AS VARCHAR), 8) AS APID,
                            ap.Supplier, ap.Description, ap.AmountDue,
                            CONVERT(varchar, ap.DueDate, 107)                   AS DueDate,
                            ap.Status
                        FROM   AccountsPayable ap
                        WHERE  ap.MSMEID = @MID
                        ORDER  BY ap.DueDate";

                    using (SqlCommand cmd = new SqlCommand(qAP, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                            {
                                decimal due = Convert.ToDecimal(r["AmountDue"]);
                                DateTime dDate = DateTime.Parse(r["DueDate"].ToString());
                                string status = r["Status"].ToString();

                                dgvAP.Rows.Add(
                                    r["APID"].ToString(),
                                    r["Supplier"].ToString(),
                                    r["Description"].ToString(),
                                    string.Format("{0:N2}", due),
                                    r["DueDate"].ToString(),
                                    status);

                                if (status != "Paid") totalAP += due;
                                if (status == "Pending" &&
                                    dDate <= DateTime.Today.AddDays(7)) apDueThisWeek += due;
                            }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (cards != null)
            {
                cards[0].Text = FormatAmount(totalAR);
                cards[1].Text = FormatAmount(totalAP);
                cards[2].Text = FormatAmount(overdueAR);
                cards[3].Text = FormatAmount(apDueThisWeek);
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // RECORD PAYMENT DIALOG
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenRecordPaymentDialog(Label[] cards)
        {
            if (dgvAR == null || dgvAR.CurrentRow == null)
            { ShowSelectWarning("an AR record to record payment against"); return; }

            string arIDStr = dgvAR.CurrentRow.Cells["ARID"].Value.ToString();
            string borrower = dgvAR.CurrentRow.Cells["Borrower"].Value.ToString();
            string loanID = dgvAR.CurrentRow.Cells["LoanID"].Value.ToString();
            string balance = dgvAR.CurrentRow.Cells["Balance"].Value.ToString();
            string status = dgvAR.CurrentRow.Cells["Status"].Value.ToString();

            if (status == "Paid")
            {
                MessageBox.Show("This AR record is already fully paid.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int arID = int.Parse(arIDStr.Replace("AR-", "").TrimStart('0').PadLeft(1, '0'));

            Form dlg = new Form();
            dlg.Text = "Record Payment — " + borrower;
            dlg.Size = new Size(420, 400);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 360;

            DlgAddField(dlg, "Loan #", ref ly, lw, loanID, readOnly: true);
            DlgAddField(dlg, "Borrower", ref ly, lw, borrower, readOnly: true);
            DlgAddField(dlg, "Outstanding Balance (₱)", ref ly, lw, balance, readOnly: true);

            var txtAmount = DlgAddField(dlg, "Amount Paid (₱)", ref ly, lw);
            var cmbMode = DlgAddCombo(dlg, "Payment Mode", ref ly, lw,
                new[] { "Cash", "Bank Transfer", "GCash", "Maya", "Check" }, "Cash");
            var txtRef = DlgAddField(dlg, "Reference / Check No. (optional)", ref ly, lw);
            var dtPayment = DlgAddDatePicker(dlg, "Payment Date", ref ly, lw, DateTime.Today);

            DlgAddSaveCancel(dlg, "Post Payment", ly, (s, e) =>
            {
                if (!decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid payment amount.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlTransaction txn = conn.BeginTransaction())
                        {
                            try
                            {
                                // Update AR record
                                using (SqlCommand cmd = new SqlCommand(@"
                                    UPDATE AccountsReceivable
                                    SET    AmountPaid = AmountPaid + @Amt,
                                           Status     = CASE
                                               WHEN AmountPaid + @Amt >= AmountDue THEN 'Paid'
                                               ELSE 'Partial'
                                           END
                                    WHERE  ARID = @ID", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@Amt", amount);
                                    cmd.Parameters.AddWithValue("@ID", arID);
                                    cmd.ExecuteNonQuery();
                                }

                                // Insert payment record
                                using (SqlCommand cmd = new SqlCommand(@"
                                    INSERT INTO Payments
                                        (MSMEID, ARID, AmountPaid, PaymentMode,
                                         ReferenceNo, PaymentDate, CollectedByUserID)
                                    VALUES
                                        (@MID, @ARID, @Amt, @Mode,
                                         @Ref, @Date, @UID)", conn, txn))
                                {
                                    cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                    cmd.Parameters.AddWithValue("@ARID", arID);
                                    cmd.Parameters.AddWithValue("@Amt", amount);
                                    cmd.Parameters.AddWithValue("@Mode", cmbMode.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@Ref", txtRef.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Date", dtPayment.Value.Date);
                                    cmd.Parameters.AddWithValue("@UID", userID);
                                    cmd.ExecuteNonQuery();
                                }

                                txn.Commit();
                                MessageBox.Show("Payment recorded successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dlg.DialogResult = DialogResult.OK;
                                dlg.Close();
                                RefreshARAPGrids(cards);
                            }
                            catch
                            {
                                txn.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
        }

        // ── Amount formatter ───────────────────────────────────────────────────────

        private static string FormatAmount(decimal v) =>
            v >= 1_000_000 ? "₱ " + (v / 1_000_000m).ToString("F1") + "M"
            : v >= 1_000 ? "₱ " + (v / 1_000m).ToString("F1") + "K"
            : "₱ " + v.ToString("N0");
    }
}