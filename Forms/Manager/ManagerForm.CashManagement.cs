using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private DataGridView dgvCash;
        private TextBox txtCashSearch;
        private Label[] cashCardLabels;
        private DateTimePicker _cashDtFrom, _cashDtTo;

        // ═══════════════════════════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadCashManagement()
        {
            AddPageTitle("Cash Management",
                "Monitor cash positions from loan disbursements, collections, and payables.");

            cashCardLabels = BuildSummaryCards(
                new[] { "Total Collections", "Total Disbursed", "Total AP Paid", "Net Cash Flow" },
                new[]
                {
                    Color.FromArgb(16,  185, 129),
                    Color.FromArgb(239, 68,  68),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(37,  99,  235)
                }, 85);

            // ── Date filter + toolbar ──────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 50);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Label lblFrom = new Label();
            lblFrom.Text = "From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(10, 15);

            _cashDtFrom = new DateTimePicker();
            _cashDtFrom.Size = new Size(120, 28);
            _cashDtFrom.Location = new Point(48, 11);
            _cashDtFrom.Font = new Font("Segoe UI", 9);
            _cashDtFrom.Format = DateTimePickerFormat.Short;
            _cashDtFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            Label lblTo = new Label();
            lblTo.Text = "To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(178, 15);

            _cashDtTo = new DateTimePicker();
            _cashDtTo.Size = new Size(120, 28);
            _cashDtTo.Location = new Point(200, 11);
            _cashDtTo.Font = new Font("Segoe UI", 9);
            _cashDtTo.Format = DateTimePickerFormat.Short;
            _cashDtTo.Value = DateTime.Today;

            Button btnFilter = MakeToolbarButton("Apply", 330, Color.FromArgb(37, 99, 235));
            Button btnExport = MakeToolbarButton("Export", 438, Color.FromArgb(107, 114, 128));

            btnFilter.Location = new Point(330, 10);
            btnExport.Location = new Point(438, 10);

            txtCashSearch = new TextBox();
            txtCashSearch.Size = new Size(200, 28);
            txtCashSearch.Location = new Point(860, 11);
            txtCashSearch.Font = new Font("Segoe UI", 9);
            txtCashSearch.Text = "Search transactions...";

            toolbar.Controls.AddRange(new Control[]
            {
                lblFrom, _cashDtFrom, lblTo, _cashDtTo,
                btnFilter, btnExport, txtCashSearch
            });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────────────
            dgvCash = BuildDataGrid(new Point(30, 240), new Size(1080, 420));
            dgvCash.Columns.Add("TxnID", "Transaction #");
            dgvCash.Columns.Add("TxnDate", "Date");
            dgvCash.Columns.Add("Type", "Type");
            dgvCash.Columns.Add("Description", "Description");
            dgvCash.Columns.Add("CashIn", "Cash In (₱)");
            dgvCash.Columns.Add("CashOut", "Cash Out (₱)");
            dgvCash.Columns.Add("Status", "Status");

            dgvCash.Columns["TxnID"].FillWeight = 10;
            dgvCash.Columns["TxnDate"].FillWeight = 10;
            dgvCash.Columns["Type"].FillWeight = 10;
            dgvCash.Columns["Description"].FillWeight = 38;
            dgvCash.Columns["CashIn"].FillWeight = 12;
            dgvCash.Columns["CashOut"].FillWeight = 12;
            dgvCash.Columns["Status"].FillWeight = 8;

            contentPanel.Controls.Add(dgvCash);

            // ── Wire ──────────────────────────────────────────────────────────────
            btnFilter.Click += (s, e) => RefreshCashGrid();
            btnExport.Click += (s, e) => ExportGrid(dgvCash, "CashManagement");

            WirePlaceholderSearch(txtCashSearch, "Search transactions...",
                () => FilterGrid(dgvCash, txtCashSearch.Text));

            RefreshCashGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshCashGrid()
        {
            if (dgvCash == null) return;
            dgvCash.Rows.Clear();

            decimal totalCollections = 0, totalDisbursed = 0, totalAPPaid = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── UNION of all three cash sources ────────────────────────────
                    const string q = @"
                        SELECT
                            TxnID, TxnDate, Type, Description,
                            CashIn, CashOut, Status
                        FROM (

                            -- ① Collections from LoanPayments
                            SELECT
                                'COL-' + CAST(lp.PaymentID AS VARCHAR)          AS TxnID,
                                lp.PaymentDate                                  AS TxnDate,
                                'Collection'                                    AS Type,
                                'Payment received — Loan #' +
                                    CAST(l.LoanID AS VARCHAR) +
                                    ' (' + b.FirstName + ' ' + b.LastName + ')' AS Description,
                                lp.AmountPaid                                   AS CashIn,
                                CAST(0 AS DECIMAL(18,2))                        AS CashOut,
                                'Posted'                                        AS Status
                            FROM  LoanPayments lp
                            JOIN  Loans     l ON l.LoanID     = lp.LoanID
                            JOIN  Borrowers b ON b.BorrowerID = l.BorrowerID
                            WHERE lp.MSMEID      = @MID
                              AND lp.PaymentDate BETWEEN @From AND @To

                            UNION ALL

                            -- ② Disbursements from Loans
                            SELECT
                                'DIS-' + CAST(l.LoanID AS VARCHAR)              AS TxnID,
                                l.DateDisbursed                                 AS TxnDate,
                                'Disbursement'                                  AS Type,
                                'Loan disbursed — Loan #' +
                                    CAST(l.LoanID AS VARCHAR) +
                                    ' to ' + b.FirstName + ' ' + b.LastName     AS Description,
                                CAST(0 AS DECIMAL(18,2))                        AS CashIn,
                                l.LoanAmount                                    AS CashOut,
                                'Posted'                                        AS Status
                            FROM  Loans     l
                            JOIN  Borrowers b ON b.BorrowerID = l.BorrowerID
                            WHERE l.MSMEID        = @MID
                              AND l.DateDisbursed IS NOT NULL
                              AND l.DateDisbursed BETWEEN @From AND @To

                            UNION ALL

                            -- ③ Supplier payments from AccountsPayable
                            SELECT
                                'AP-'  + CAST(ap.APID AS VARCHAR)               AS TxnID,
                                ap.PaidDate                                     AS TxnDate,
                                'AP Payment'                                    AS Type,
                                'Supplier payment — ' + ap.Supplier +
                                    ' (' + ap.APNumber + ')'                    AS Description,
                                CAST(0 AS DECIMAL(18,2))                        AS CashIn,
                                ap.AmountPaid                                   AS CashOut,
                                ap.Status                                       AS Status
                            FROM  AccountsPayable ap
                            WHERE ap.MSMEID   = @MID
                              AND ap.PaidDate IS NOT NULL
                              AND ap.PaidDate BETWEEN @From AND @To

                        ) AS Combined
                        ORDER BY TxnDate DESC, TxnID DESC";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.Parameters.AddWithValue("@From", _cashDtFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@To", _cashDtTo.Value.Date);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                decimal cashIn = Convert.ToDecimal(r["CashIn"]);
                                decimal cashOut = Convert.ToDecimal(r["CashOut"]);
                                string type = r["Type"].ToString();

                                if (type == "Collection") totalCollections += cashIn;
                                if (type == "Disbursement") totalDisbursed += cashOut;
                                if (type == "AP Payment") totalAPPaid += cashOut;

                                dgvCash.Rows.Add(
                                    r["TxnID"].ToString(),
                                    Convert.ToDateTime(r["TxnDate"]).ToString("MMM d, yyyy"),
                                    type,
                                    r["Description"].ToString(),
                                    cashIn > 0 ? cashIn.ToString("N2") : "—",
                                    cashOut > 0 ? cashOut.ToString("N2") : "—",
                                    r["Status"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            decimal netCashFlow = totalCollections - totalDisbursed - totalAPPaid;

            cashCardLabels[0].Text = "₱ " + totalCollections.ToString("N2");
            cashCardLabels[1].Text = "₱ " + totalDisbursed.ToString("N2");
            cashCardLabels[2].Text = "₱ " + totalAPPaid.ToString("N2");
            cashCardLabels[3].Text = "₱ " + netCashFlow.ToString("N2");

            // Colour the Net Cash Flow card red if negative
            cashCardLabels[3].ForeColor = netCashFlow < 0
                ? Color.FromArgb(239, 68, 68)
                : Color.FromArgb(37, 99, 235);
        }
    }
}