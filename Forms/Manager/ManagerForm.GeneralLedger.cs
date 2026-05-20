using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        // ── state ─────────────────────────────────────────────────────────────────────
        private DataGridView _glDgv;
        private DataGridView _glPendingDgv;

        private Label _glLblTotalAccounts;
        private Label _glLblTotalDebits;
        private Label _glLblTotalCredits;
        private Label _glLblNetBalance;

        // ── entry point ───────────────────────────────────────────────────────────────
        private void LoadGeneralLedger()
        {
            contentPanel.Controls.Clear();

            AddPageTitle(
                "General Ledger",
                "View and manage chart of accounts and journal entries."
            );

            // ── summary cards ─────────────────────────────────────────────────────────
            var titles = new[] { "Total Accounts", "Total Debits", "Total Credits", "Net Balance" };
            var colors = new[]
            {
                Color.FromArgb(37,  99,  235),
                Color.FromArgb(239, 68,  68),
                Color.FromArgb(16,  185, 129),
                Color.FromArgb(245, 158, 11)
            };

            Label[] cards = BuildSummaryCards(titles, colors, 85);
            _glLblTotalAccounts = cards[0];
            _glLblTotalDebits = cards[1];
            _glLblTotalCredits = cards[2];
            _glLblNetBalance = cards[3];

            // ── PENDING TRANSACTIONS section ──────────────────────────────────────────
            Label lblPending = new Label
            {
                Text = "Unjournalised Transactions",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 180),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblPending);

            Label lblPendingHint = new Label
            {
                Text = "Transactions from Loans, Payments, and AP that have not yet been posted to the ledger.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(140, 140, 140),
                Location = new Point(30, 203),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblPendingHint);

            Panel pendingToolbar = new Panel
            {
                Size = new Size(1080, 40),
                Location = new Point(30, 225),
                BackColor = Color.White
            };

            Button btnGenerateAll = MakeToolbarButton("Generate All", 10, Color.FromArgb(37, 99, 235));
            Button btnGenerateSel = MakeToolbarButton("Generate Selected", 150, Color.FromArgb(16, 185, 129));
            btnGenerateAll.Size = new Size(130, 30);
            btnGenerateSel.Size = new Size(160, 30);

            pendingToolbar.Controls.AddRange(new Control[] { btnGenerateAll, btnGenerateSel });
            contentPanel.Controls.Add(pendingToolbar);

            _glPendingDgv = BuildDataGrid(new Point(30, 270), new Size(1080, 160));
            _glPendingDgv.Columns.Add("PendingKey", "PendingKey");  // hidden
            _glPendingDgv.Columns.Add("SourceType", "Source Type");
            _glPendingDgv.Columns.Add("SourceID", "Source ID");
            _glPendingDgv.Columns.Add("SourceRef", "Reference");
            _glPendingDgv.Columns.Add("TxDate", "Date");
            _glPendingDgv.Columns.Add("Amount", "Amount (₱)");
            _glPendingDgv.Columns.Add("TxDesc", "Description");
            _glPendingDgv.Columns["PendingKey"].Visible = false;
            _glPendingDgv.MultiSelect = true;
            contentPanel.Controls.Add(_glPendingDgv);

            // ── JOURNAL ENTRIES section ───────────────────────────────────────────────
            Label lblPosted = new Label
            {
                Text = "Journal Entries",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 445),
                AutoSize = true
            };
            contentPanel.Controls.Add(lblPosted);

            Panel glToolbar = new Panel
            {
                Size = new Size(1080, 40),
                Location = new Point(30, 468),
                BackColor = Color.White
            };

            Button btnPost = MakeToolbarButton("Post Selected", 10, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 150, Color.FromArgb(107, 114, 128));
            btnPost.Size = new Size(130, 30);

            TextBox txtSearch = new TextBox
            {
                Size = new Size(200, 28),
                Location = new Point(860, 6),
                Font = new Font("Segoe UI", 9),
                Text = "Search entries..."
            };

            glToolbar.Controls.AddRange(new Control[] { btnPost, btnExport, txtSearch });
            contentPanel.Controls.Add(glToolbar);

            _glDgv = BuildDataGrid(new Point(30, 513), new Size(1080, 220));
            _glDgv.Columns.Add("JournalEntryID", "JournalEntryID"); // hidden
            _glDgv.Columns.Add("JENumber", "JE #");
            _glDgv.Columns.Add("EntryDate", "Date");
            _glDgv.Columns.Add("AccountCode", "Account Code");
            _glDgv.Columns.Add("AccountName", "Account Name");
            _glDgv.Columns.Add("Description", "Description");
            _glDgv.Columns.Add("Debit", "Debit (₱)");
            _glDgv.Columns.Add("Credit", "Credit (₱)");
            _glDgv.Columns.Add("Status", "Status");
            _glDgv.Columns["JournalEntryID"].Visible = false;
            contentPanel.Controls.Add(_glDgv);

            // ── events ────────────────────────────────────────────────────────────────
            btnGenerateAll.Click += (s, e) => GenerateJournalEntries(all: true);
            btnGenerateSel.Click += (s, e) => GenerateJournalEntries(all: false);
            btnPost.Click += BtnGLPost_Click;
            btnExport.Click += (s2, e2) => ExportGrid(_glDgv, "GL");

            WirePlaceholderSearch(txtSearch, "Search entries...",
                () => FilterGrid(_glDgv, txtSearch.Text));

            RefreshGLData();
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // DATA LOADERS
        // ─────────────────────────────────────────────────────────────────────────────
        private void RefreshGLData()
        {
            LoadGLSummary();
            LoadPendingTransactions();
            LoadGLGrid();
        }

        private void LoadPendingTransactions()
        {
            _glPendingDgv.Rows.Clear();

            string sql = @"
                SELECT
                    'LoanDisbursement' AS SourceType,
                    l.LoanID AS SourceID,
                    'LN-' + RIGHT('0000'+CAST(l.LoanID AS VARCHAR),4) AS SourceRef,
                    l.DateDisbursed AS TxDate,
                    l.LoanAmount AS Amount,
                    'Loan disbursement – ' + b.FirstName + ' ' + b.LastName AS TxDesc
                FROM Loans l
                INNER JOIN Borrowers b ON b.BorrowerID = l.BorrowerID
                WHERE l.MSMEID = @MSMEID
                  AND l.DateDisbursed IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM JournalEntries je
                      WHERE je.SourceType='LoanDisbursement' AND je.SourceID=l.LoanID AND je.MSMEID=@MSMEID)

                UNION ALL

                SELECT
                    'LoanPayment' AS SourceType,
                    lp.PaymentID AS SourceID,
                    'PMT-' + CAST(lp.PaymentID AS VARCHAR) AS SourceRef,
                    lp.PaymentDate AS TxDate,
                    lp.AmountPaid AS Amount,
                    'Loan payment – LN-' + RIGHT('0000'+CAST(lp.LoanID AS VARCHAR),4)
                        + ' (' + b.FirstName + ' ' + b.LastName + ')' AS TxDesc
                FROM LoanPayments lp
                INNER JOIN Loans l ON l.LoanID = lp.LoanID
                INNER JOIN Borrowers b ON b.BorrowerID = l.BorrowerID
                WHERE lp.MSMEID = @MSMEID
                  AND NOT EXISTS (
                      SELECT 1 FROM JournalEntries je
                      WHERE je.SourceType='LoanPayment' AND je.SourceID=lp.PaymentID AND je.MSMEID=@MSMEID)

                UNION ALL

                SELECT
                    'APEntry' AS SourceType,
                    ap.APID AS SourceID,
                    ap.APNumber AS SourceRef,
                    CAST(ap.CreatedAt AS DATE) AS TxDate,
                    ap.AmountDue AS Amount,
                    'AP entry – ' + ap.Supplier + ': ' + ap.Description AS TxDesc
                FROM AccountsPayable ap
                WHERE ap.MSMEID = @MSMEID
                  AND NOT EXISTS (
                      SELECT 1 FROM JournalEntries je
                      WHERE je.SourceType='APEntry' AND je.SourceID=ap.APID AND je.MSMEID=@MSMEID)

                UNION ALL

                SELECT
                    'APPayment' AS SourceType,
                    ap.APID AS SourceID,
                    ap.APNumber AS SourceRef,
                    ap.PaidDate AS TxDate,
                    ap.AmountPaid AS Amount,
                    'AP payment – ' + ap.Supplier AS TxDesc
                FROM AccountsPayable ap
                WHERE ap.MSMEID = @MSMEID
                  AND ap.AmountPaid > 0
                  AND ap.PaidDate IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM JournalEntries je
                      WHERE je.SourceType='APPayment' AND je.SourceID=ap.APID AND je.MSMEID=@MSMEID)

                ORDER BY TxDate";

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
                            string sourceType = r["SourceType"].ToString();
                            int sourceID = Convert.ToInt32(r["SourceID"]);
                            string txDate = r["TxDate"] == DBNull.Value
                                ? "—"
                                : Convert.ToDateTime(r["TxDate"]).ToString("yyyy-MM-dd");

                            _glPendingDgv.Rows.Add(
                                $"{sourceType}|{sourceID}",
                                sourceType,
                                sourceID,
                                r["SourceRef"],
                                txDate,
                                "₱" + Convert.ToDecimal(r["Amount"]).ToString("N2"),
                                r["TxDesc"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void LoadGLGrid()
        {
            _glDgv.Rows.Clear();

            string sql = @"
                SELECT
                    je.JournalEntryID,
                    je.JENumber,
                    je.EntryDate,
                    coa.AccountCode,
                    coa.AccountName,
                    ISNULL(jel.Description, je.Description) AS Description,
                    jel.Debit,
                    jel.Credit,
                    je.Status
                FROM JournalEntries je
                INNER JOIN JournalEntryLines jel ON jel.JournalEntryID = je.JournalEntryID
                INNER JOIN ChartOfAccounts   coa ON coa.AccountID      = jel.AccountID
                WHERE je.MSMEID = @MSMEID
                ORDER BY je.EntryDate DESC, je.JENumber, jel.LineID";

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
                            var row = _glDgv.Rows[_glDgv.Rows.Add()];
                            row.Cells["JournalEntryID"].Value = r["JournalEntryID"];
                            row.Cells["JENumber"].Value = r["JENumber"];
                            row.Cells["EntryDate"].Value = Convert.ToDateTime(r["EntryDate"]).ToString("yyyy-MM-dd");
                            row.Cells["AccountCode"].Value = r["AccountCode"];
                            row.Cells["AccountName"].Value = r["AccountName"];
                            row.Cells["Description"].Value = r["Description"];
                            row.Cells["Debit"].Value = Convert.ToDecimal(r["Debit"]) > 0
                                ? "₱" + Convert.ToDecimal(r["Debit"]).ToString("N2") : "—";
                            row.Cells["Credit"].Value = Convert.ToDecimal(r["Credit"]) > 0
                                ? "₱" + Convert.ToDecimal(r["Credit"]).ToString("N2") : "—";
                            row.Cells["Status"].Value = r["Status"];

                            row.DefaultCellStyle.ForeColor = r["Status"].ToString() == "Posted"
                                ? Color.FromArgb(16, 185, 129)
                                : Color.FromArgb(245, 158, 11);
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void LoadGLSummary()
        {
            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();

                    _glLblTotalAccounts.Text = new SqlCommand(
                        "SELECT COUNT(*) FROM ChartOfAccounts WHERE MSMEID=@m AND IsActive=1", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar().ToString();

                    decimal debits = Convert.ToDecimal(new SqlCommand(@"
                        SELECT ISNULL(SUM(jel.Debit),0)
                        FROM JournalEntryLines jel
                        INNER JOIN JournalEntries je ON je.JournalEntryID=jel.JournalEntryID
                        WHERE je.MSMEID=@m AND je.Status='Posted'", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar());

                    decimal credits = Convert.ToDecimal(new SqlCommand(@"
                        SELECT ISNULL(SUM(jel.Credit),0)
                        FROM JournalEntryLines jel
                        INNER JOIN JournalEntries je ON je.JournalEntryID=jel.JournalEntryID
                        WHERE je.MSMEID=@m AND je.Status='Posted'", con)
                    { Parameters = { new SqlParameter("@m", userMSMEID) } }
                        .ExecuteScalar());

                    _glLblTotalDebits.Text = "₱" + debits.ToString("N2");
                    _glLblTotalCredits.Text = "₱" + credits.ToString("N2");
                    _glLblNetBalance.Text = "₱" + (debits - credits).ToString("N2");
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // GENERATE JOURNAL ENTRIES
        // ─────────────────────────────────────────────────────────────────────────────
        private void GenerateJournalEntries(bool all)
        {
            var rowsToProcess = new List<DataGridViewRow>();

            if (all)
            {
                foreach (DataGridViewRow r in _glPendingDgv.Rows)
                    rowsToProcess.Add(r);
            }
            else
            {
                foreach (DataGridViewRow r in _glPendingDgv.SelectedRows)
                    rowsToProcess.Add(r);
            }

            if (rowsToProcess.Count == 0)
            {
                MessageBox.Show(
                    all ? "No pending transactions found." : "Please select at least one row.",
                    "Nothing to Generate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int success = 0, skipped = 0;

            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();

                    foreach (var row in rowsToProcess)
                    {
                        string sourceType = row.Cells["SourceType"].Value.ToString();
                        int sourceID = Convert.ToInt32(row.Cells["SourceID"].Value);
                        string txDesc = row.Cells["TxDesc"].Value.ToString();

                        List<(int accountCode, decimal debit, decimal credit, string desc)> lines;

                        switch (sourceType)
                        {
                            case "LoanDisbursement":
                                lines = BuildLoanDisbursementLines(con, sourceID, txDesc);
                                break;
                            case "LoanPayment":
                                lines = BuildLoanPaymentLines(con, sourceID, txDesc);
                                break;
                            case "APEntry":
                                lines = BuildAPEntryLines(con, sourceID, txDesc);
                                break;
                            case "APPayment":
                                lines = BuildAPPaymentLines(con, sourceID, txDesc);
                                break;
                            default:
                                skipped++;
                                continue;
                        }

                        if (lines == null || lines.Count == 0)
                        {
                            skipped++;
                            continue;
                        }

                        string jeNumber = GenerateJENumber(con);

                        using (var tr = con.BeginTransaction())
                        {
                            var cmdHdr = new SqlCommand(@"
                                INSERT INTO JournalEntries
                                    (MSMEID, JENumber, EntryDate, Description,
                                     SourceType, SourceID, Status, CreatedByUserID)
                                OUTPUT INSERTED.JournalEntryID
                                VALUES
                                    (@MSMEID, @JENum, GETDATE(), @Desc,
                                     @SourceType, @SourceID, 'Draft', @UserID)", con, tr);

                            cmdHdr.Parameters.AddWithValue("@MSMEID", userMSMEID);
                            cmdHdr.Parameters.AddWithValue("@JENum", jeNumber);
                            cmdHdr.Parameters.AddWithValue("@Desc", txDesc);
                            cmdHdr.Parameters.AddWithValue("@SourceType", sourceType);
                            cmdHdr.Parameters.AddWithValue("@SourceID", sourceID);
                            cmdHdr.Parameters.AddWithValue("@UserID", userID);
                            int newJEID = (int)cmdHdr.ExecuteScalar();

                            foreach (var (accountCode, debit, credit, desc) in lines)
                            {
                                var cmdAcct = new SqlCommand(@"
                                    SELECT AccountID FROM ChartOfAccounts
                                    WHERE MSMEID=@m AND AccountCode=@code AND IsActive=1", con, tr);
                                cmdAcct.Parameters.AddWithValue("@m", userMSMEID);
                                cmdAcct.Parameters.AddWithValue("@code", accountCode.ToString());
                                object acctObj = cmdAcct.ExecuteScalar();

                                if (acctObj == null || acctObj == DBNull.Value)
                                    continue;

                                var cmdLine = new SqlCommand(@"
                                    INSERT INTO JournalEntryLines
                                        (JournalEntryID, MSMEID, AccountID, Description, Debit, Credit)
                                    VALUES
                                        (@JEID, @MSMEID, @AcctID, @Desc, @Debit, @Credit)", con, tr);

                                cmdLine.Parameters.AddWithValue("@JEID", newJEID);
                                cmdLine.Parameters.AddWithValue("@MSMEID", userMSMEID);
                                cmdLine.Parameters.AddWithValue("@AcctID", (int)acctObj);
                                cmdLine.Parameters.AddWithValue("@Desc", desc);
                                cmdLine.Parameters.AddWithValue("@Debit", debit);
                                cmdLine.Parameters.AddWithValue("@Credit", credit);
                                cmdLine.ExecuteNonQuery();
                            }

                            tr.Commit();
                            success++;
                        }
                    }
                }

                string msg = $"{success} journal entr{(success == 1 ? "y" : "ies")} generated as Draft.";
                if (skipped > 0) msg += $"\n{skipped} skipped (no data found or already journalised).";

                MessageBox.Show(msg, "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGLData();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // POST
        // ─────────────────────────────────────────────────────────────────────────────
        private void BtnGLPost_Click(object sender, EventArgs e)
        {
            if (_glDgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a journal entry row to post.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = _glDgv.SelectedRows[0];
            int journalEntryID = Convert.ToInt32(selectedRow.Cells["JournalEntryID"].Value);
            string status = selectedRow.Cells["Status"].Value.ToString();

            if (status == "Posted")
            {
                MessageBox.Show("This entry is already posted.", "Already Posted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Post journal entry {selectedRow.Cells["JENumber"].Value}?\nThis cannot be undone.",
                "Confirm Post", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var con = new SqlConnection(Program.ConnectionString))
                using (var cmd = new SqlCommand(@"
                    UPDATE JournalEntries
                    SET Status         = 'Posted',
                        PostedByUserID = @UserID,
                        PostedAt       = GETDATE()
                    WHERE JournalEntryID = @JEID
                      AND MSMEID         = @MSMEID
                      AND Status         = 'Draft'", con))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@JEID", journalEntryID);
                    cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Journal entry posted successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGLData();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // LINE BUILDERS
        // ─────────────────────────────────────────────────────────────────────────────
        private List<(int, decimal, decimal, string)> BuildLoanDisbursementLines(
            SqlConnection con, int loanID, string desc)
        {
            var lines = new List<(int, decimal, decimal, string)>();
            var cmd = new SqlCommand(
                "SELECT LoanAmount FROM Loans WHERE LoanID=@id AND MSMEID=@m", con);
            cmd.Parameters.AddWithValue("@id", loanID);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            object result = cmd.ExecuteScalar();
            if (result == null) return lines;
            decimal amount = Convert.ToDecimal(result);
            lines.Add((1200, amount, 0, desc)); // DR Loans Receivable
            lines.Add((1010, 0, amount, desc)); // CR Cash on Hand
            return lines;
        }

        private List<(int, decimal, decimal, string)> BuildLoanPaymentLines(
            SqlConnection con, int paymentID, string desc)
        {
            var lines = new List<(int, decimal, decimal, string)>();
            var cmd = new SqlCommand(
                "SELECT AmountPaid, PrincipalPaid, InterestPaid FROM LoanPayments WHERE PaymentID=@id AND MSMEID=@m", con);
            cmd.Parameters.AddWithValue("@id", paymentID);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            using (var r = cmd.ExecuteReader())
            {
                if (!r.Read()) return lines;
                decimal total = Convert.ToDecimal(r["AmountPaid"]);
                decimal principal = Convert.ToDecimal(r["PrincipalPaid"]);
                decimal interest = Convert.ToDecimal(r["InterestPaid"]);
                lines.Add((1010, total, 0, desc));                        // DR Cash on Hand
                if (principal > 0) lines.Add((1200, 0, principal, desc)); // CR Loans Receivable
                if (interest > 0) lines.Add((4010, 0, interest, desc)); // CR Interest Income
                if (principal == 0 && interest == 0)
                    lines.Add((1200, 0, total, desc));                    // CR Loans Receivable (full)
            }
            return lines;
        }

        private List<(int, decimal, decimal, string)> BuildAPEntryLines(
            SqlConnection con, int apID, string desc)
        {
            var lines = new List<(int, decimal, decimal, string)>();
            var cmd = new SqlCommand(
                "SELECT AmountDue FROM AccountsPayable WHERE APID=@id AND MSMEID=@m", con);
            cmd.Parameters.AddWithValue("@id", apID);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            object result = cmd.ExecuteScalar();
            if (result == null) return lines;
            decimal amount = Convert.ToDecimal(result);
            lines.Add((5010, amount, 0, desc)); // DR Operating Expenses
            lines.Add((2010, 0, amount, desc)); // CR Accounts Payable
            return lines;
        }

        private List<(int, decimal, decimal, string)> BuildAPPaymentLines(
            SqlConnection con, int apID, string desc)
        {
            var lines = new List<(int, decimal, decimal, string)>();
            var cmd = new SqlCommand(
                "SELECT AmountPaid FROM AccountsPayable WHERE APID=@id AND MSMEID=@m AND AmountPaid>0", con);
            cmd.Parameters.AddWithValue("@id", apID);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            object result = cmd.ExecuteScalar();
            if (result == null) return lines;
            decimal amount = Convert.ToDecimal(result);
            lines.Add((2010, amount, 0, desc)); // DR Accounts Payable
            lines.Add((1010, 0, amount, desc)); // CR Cash on Hand
            return lines;
        }

        // ─────────────────────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────────────────────
        private string GenerateJENumber(SqlConnection con)
        {
            int year = DateTime.Today.Year;
            var cmd = new SqlCommand(@"
                SELECT COUNT(*) + 1 FROM JournalEntries
                WHERE MSMEID=@m AND YEAR(EntryDate)=@yr", con);
            cmd.Parameters.AddWithValue("@m", userMSMEID);
            cmd.Parameters.AddWithValue("@yr", year);
            int seq = Convert.ToInt32(cmd.ExecuteScalar());
            return $"JE-{year}-{seq:D3}";
        }
    }
}