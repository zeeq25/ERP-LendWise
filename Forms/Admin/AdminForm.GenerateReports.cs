using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Linq;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ── Module-level state ─────────────────────────────────────────────────────
        private string _selectedReportType = null;
        private Panel _selectedReportCard = null;
        private DateTimePicker _dtFrom, _dtTo;
        private DataGridView _dgvRecentReports;

        // ═══════════════════════════════════════════════════════════════════════════
        // ENTRY POINT
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadGenerateReports()
        {
            AddPageTitle("Generate Reports",
                "Select a report type, choose a date range, then export or preview.");

            var reports = new[]
            {
                new { Title = "Loan Portfolio Report", Desc = "Summary of all active, closed, and overdue loans",  Color = Color.FromArgb(37,  99,  235), Query = "LoanPortfolio" },
                new { Title = "Collection Report",     Desc = "Daily, weekly, monthly collection summaries",       Color = Color.FromArgb(16,  185, 129), Query = "Collection"     },
                new { Title = "Financial Statement",   Desc = "Derived income from loans and payments collected",  Color = Color.FromArgb(245, 158, 11),  Query = "Financial"      },
                new { Title = "Borrower Report",       Desc = "Borrower profile and loan history summary",         Color = Color.FromArgb(99,  102, 241), Query = "Borrower"       },
                new { Title = "Overdue & Delinquency", Desc = "Accounts with missed or late payments",             Color = Color.FromArgb(239, 68,  68),  Query = "Overdue"        },
                new { Title = "Tax Summary Report",    Desc = "Tax filings, dues, penalties, and status",          Color = Color.FromArgb(20,  184, 166), Query = "TaxSummary"     },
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

                Label lblTitle = new Label();
                lblTitle.Text = report.Title;
                lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblTitle.ForeColor = report.Color;
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 18);
                pCard.Controls.Add(lblTitle);

                Label lblDesc = new Label();
                lblDesc.Text = report.Desc;
                lblDesc.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                lblDesc.ForeColor = Color.FromArgb(120, 120, 120);
                lblDesc.Size = new Size(300, 30);
                lblDesc.Location = new Point(20, 45);
                pCard.Controls.Add(lblDesc);

                string queryKey = report.Query;
                Color accentColor = report.Color;

                pCard.Click += (s, e) => SelectReportCard(pCard, queryKey, accentColor);
                foreach (Control child in pCard.Controls)
                    child.Click += (s, e) => SelectReportCard(pCard, queryKey, accentColor);

                contentPanel.Controls.Add(pCard);
                col++;
                if (col >= 3) { col = 0; row++; }
            }

            // ── Filter / toolbar panel ─────────────────────────────────────────────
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

            _dtFrom = new DateTimePicker();
            _dtFrom.Size = new Size(130, 28);
            _dtFrom.Location = new Point(85, 14);
            _dtFrom.Font = new Font("Segoe UI", 9);
            _dtFrom.Format = DateTimePickerFormat.Short;
            _dtFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            Label lblTo = new Label();
            lblTo.Text = "Date To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(230, 18);

            _dtTo = new DateTimePicker();
            _dtTo.Size = new Size(130, 28);
            _dtTo.Location = new Point(285, 14);
            _dtTo.Font = new Font("Segoe UI", 9);
            _dtTo.Format = DateTimePickerFormat.Short;
            _dtTo.Value = DateTime.Today;

            Button btnPDF = MakeToolbarButton("Export PDF", 440, Color.FromArgb(239, 68, 68));
            btnPDF.Location = new Point(440, 14);
            btnPDF.Click += (s, e) => ExportReport("PDF");

            Button btnExcel = MakeToolbarButton("Export Excel", 550, Color.FromArgb(16, 185, 129));
            btnExcel.Location = new Point(550, 14);
            btnExcel.Click += (s, e) => ExportReport("Excel");

            Button btnPreview = MakeToolbarButton("Preview", 660, Color.FromArgb(37, 99, 235));
            btnPreview.Location = new Point(660, 14);
            btnPreview.Click += (s, e) => PreviewReport();

            filterPanel.Controls.AddRange(new Control[]
                { lblFrom, _dtFrom, lblTo, _dtTo, btnPDF, btnExcel, btnPreview });
            contentPanel.Controls.Add(filterPanel);

            // ── Recently Generated Reports grid ────────────────────────────────────
            int gridY = sectionY + 75;

            Label lblRecent = new Label();
            lblRecent.Text = "Recently Generated Reports";
            lblRecent.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(45, 45, 45);
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, gridY);
            contentPanel.Controls.Add(lblRecent);

            _dgvRecentReports = BuildDataGrid(new Point(30, gridY + 28), new Size(1080, 200));
            _dgvRecentReports.Columns.Add("ReportID", "Report #");
            _dgvRecentReports.Columns.Add("ReportType", "Report Type");
            _dgvRecentReports.Columns.Add("Period", "Period");
            _dgvRecentReports.Columns.Add("GeneratedBy", "Generated By");
            _dgvRecentReports.Columns.Add("GeneratedOn", "Generated On");
            _dgvRecentReports.Columns.Add("Format", "Format");

            _dgvRecentReports.Columns["ReportID"].FillWeight = 6;
            _dgvRecentReports.Columns["ReportType"].FillWeight = 22;
            _dgvRecentReports.Columns["Period"].FillWeight = 24;
            _dgvRecentReports.Columns["GeneratedBy"].FillWeight = 18;
            _dgvRecentReports.Columns["GeneratedOn"].FillWeight = 20;
            _dgvRecentReports.Columns["Format"].FillWeight = 8;

            contentPanel.Controls.Add(_dgvRecentReports);
            RefreshRecentReports();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // CARD SELECTION
        // ═══════════════════════════════════════════════════════════════════════════

        private void SelectReportCard(Panel card, string queryKey, Color accentColor)
        {
            if (_selectedReportCard != null)
            {
                _selectedReportCard.Paint -= HighlightCard;
                _selectedReportCard.Invalidate();
            }

            _selectedReportType = queryKey;
            _selectedReportCard = card;
            card.Paint += HighlightCard;
            card.Invalidate();
        }

        private void HighlightCard(object sender, PaintEventArgs e)
        {
            Panel card = (Panel)sender;
            using (Pen pen = new Pen(Color.FromArgb(37, 99, 235), 2))
                e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 3, card.Height - 3);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // VALIDATION GUARD
        // ═══════════════════════════════════════════════════════════════════════════

        private bool ValidateReportInputs()
        {
            if (string.IsNullOrEmpty(_selectedReportType))
            {
                MessageBox.Show("Please select a report type by clicking one of the cards above.",
                    "No Report Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_dtFrom.Value > _dtTo.Value)
            {
                MessageBox.Show("\"Date From\" cannot be later than \"Date To\".",
                    "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DATA FETCH
        // ═══════════════════════════════════════════════════════════════════════════

        private DataTable FetchReportData(string reportType, DateTime from, DateTime to)
        {
            string sql = BuildReportSql(reportType);
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.Parameters.AddWithValue("@DateFrom", from.Date);
                        cmd.Parameters.AddWithValue("@DateTo", to.Date);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
            return dt;
        }

        private string BuildReportSql(string reportType)
        {
            switch (reportType)
            {
                case "LoanPortfolio":
                    return @"
                        SELECT
                            
                            b.FirstName + ' ' + b.LastName              AS [Borrower],
                            b.BorrowerType                              AS [Type],
                            lp.ProductName                              AS [Product],
                            l.LoanAmount                                AS [Loan Amount],
                            l.RemainingBalance                          AS [Balance],
                            l.TotalPaid                                 AS [Total Paid],
                            l.TermMonths                                AS [Term (Months)],
                            l.DateFiled                                 AS [Date Filed],
                            l.DateApproved                              AS [Date Approved],
                            l.DateDisbursed                             AS [Date Disbursed],
                            l.MaturityDate                              AS [Maturity Date],
                            l.NextDueDate                               AS [Next Due Date],
                            
                            u.FirstName + ' ' + u.LastName              AS [Filed By]
                        FROM  Loans l
                        JOIN  Borrowers   b  ON b.BorrowerID    = l.BorrowerID
                        JOIN  LoanProduct lp ON lp.LoanProductID = l.LoanProductID
                        JOIN  Users       u  ON u.UserID         = l.FiledByUserID
                        WHERE l.MSMEID    = @MSMEID
                          AND l.DateFiled BETWEEN @DateFrom AND @DateTo
                        ORDER BY l.DateFiled DESC";

                case "Collection":
                    return @"
                        SELECT
                            
                            
                            b.FirstName + ' ' + b.LastName              AS [Borrower],
                            lp.PaymentDate                              AS [Payment Date],
                            lp.AmountPaid                               AS [Amount Paid],
                            lp.PrincipalPaid                            AS [Principal],
                            lp.InterestPaid                             AS [Interest],
                            lp.PenaltyPaid                              AS [Penalty],
                            lp.PaymentMethod                            AS [Method],
                            lp.ORNumber                                 AS [OR Number],
                            u.FirstName + ' ' + u.LastName              AS [Received By]
                            
                        FROM  LoanPayments lp
                        JOIN  Loans     l  ON l.LoanID      = lp.LoanID
                        JOIN  Borrowers b  ON b.BorrowerID  = l.BorrowerID
                        LEFT JOIN Users u  ON u.UserID      = lp.ReceivedByUserID
                        WHERE lp.MSMEID      = @MSMEID
                          AND lp.PaymentDate BETWEEN @DateFrom AND @DateTo
                        ORDER BY lp.PaymentDate DESC";

                case "Financial":
                    return @"
                        SELECT [Entry Date], [Category], [Description], [Amount]
                        FROM (
                            SELECT
                                CAST(lp.PaymentDate AS DATE)            AS [Entry Date],
                                'Income'                                AS [Category],
                                'Payment received — Loan #' +
                                    CAST(l.LoanID AS VARCHAR)           AS [Description],
                                lp.AmountPaid                           AS [Amount]
                            FROM  LoanPayments lp
                            JOIN  Loans l ON l.LoanID = lp.LoanID
                            WHERE lp.MSMEID      = @MSMEID
                              AND lp.PaymentDate BETWEEN @DateFrom AND @DateTo
                            UNION ALL
                            SELECT
                                CAST(l.DateDisbursed AS DATE)           AS [Entry Date],
                                'Disbursement'                          AS [Category],
                                'Loan disbursed — Loan #' +
                                    CAST(l.LoanID AS VARCHAR) +
                                    ' to ' + b.FirstName + ' ' + b.LastName AS [Description],
                                l.LoanAmount                            AS [Amount]
                            FROM  Loans     l
                            JOIN  Borrowers b ON b.BorrowerID = l.BorrowerID
                            WHERE l.MSMEID        = @MSMEID
                              AND l.DateDisbursed BETWEEN @DateFrom AND @DateTo
                              AND l.DateDisbursed IS NOT NULL
                        ) AS Combined
                        ORDER BY [Entry Date] DESC, [Category]";

                case "Borrower":
                    return @"
                        SELECT
                            
                            b.FirstName + ' ' + b.LastName              AS [Full Name],
                            b.BorrowerType                              AS [Type],
                            b.ContactNo                                 AS [Contact No.],
                            b.Address                                   AS [Address],
                            b.CreditScore                               AS [Credit Score],
                            b.Status                                    AS [Status],
                            COUNT(l.LoanID)                             AS [Total Loans],
                            ISNULL(SUM(l.LoanAmount),      0)           AS [Total Borrowed],
                            ISNULL(SUM(l.TotalPaid),       0)           AS [Total Paid],
                            ISNULL(SUM(l.RemainingBalance),0)           AS [Total Balance],
                            SUM(CASE WHEN l.Status='Active'  THEN 1 ELSE 0 END) AS [Active Loans],
                            SUM(CASE WHEN l.Status='Overdue' THEN 1 ELSE 0 END) AS [Overdue Loans],
                            b.CreatedAt                                 AS [Enrolled On]
                        FROM  Borrowers b
                        LEFT JOIN Loans l
                              ON  l.BorrowerID = b.BorrowerID
                              AND l.MSMEID     = @MSMEID
                              AND l.DateFiled  BETWEEN @DateFrom AND @DateTo
                        WHERE b.MSMEID = @MSMEID
                        GROUP BY
                            b.BorrowerID, b.FirstName, b.LastName,
                            b.BorrowerType, b.ContactNo, b.Address,
                            b.CreditScore, b.Status, b.CreatedAt
                        ORDER BY [Total Borrowed] DESC";

                case "Overdue":
                    return @"
                        SELECT
                            
                            b.FirstName + ' ' + b.LastName              AS [Borrower],
                            b.ContactNo                                 AS [Contact No.],
                            ls.InstallmentNo                            AS [Installment #],
                            ls.DueDate                                  AS [Due Date],
                            DATEDIFF(DAY, ls.DueDate, GETDATE())        AS [Days Overdue],
                            ls.AmountDue                                AS [Amount Due],
                            ISNULL(ls.PenaltyAmount, 0)                 AS [Penalty],
                            ls.AmountDue + ISNULL(ls.PenaltyAmount, 0)  AS [Total Due],
                            ls.Status                                   AS [Schedule Status],
                            l.PenaltyBalance                            AS [Loan Penalty Balance]
                        FROM  LoanSchedule ls
                        JOIN  Loans     l  ON l.LoanID     = ls.LoanID
                        JOIN  Borrowers b  ON b.BorrowerID = l.BorrowerID
                        WHERE ls.MSMEID  = @MSMEID
                          AND ls.IsPaid  = 0
                          AND ls.DueDate BETWEEN @DateFrom AND @DateTo
                          AND ls.DueDate < GETDATE()
                        ORDER BY [Days Overdue] DESC";

                case "TaxSummary":
                    return @"
                        SELECT
                            
                            tf.TaxType                                  AS [Tax Type],
                            tf.Period                                   AS [Period],
                            tf.DueDate                                  AS [Due Date],
                            tf.TaxBase                                  AS [Tax Base],
                            tf.TaxDue                                   AS [Tax Due],
                            tf.Penalty                                  AS [Penalty],
                            tf.TotalDue                                 AS [Total Due],
                            tf.Status                                   AS [Status],
                            tf.FiledDate                                AS [Filed Date]
                        FROM  TaxFilings tf
                        WHERE tf.MSMEID  = @MSMEID
                          AND tf.DueDate BETWEEN @DateFrom AND @DateTo
                        ORDER BY tf.DueDate DESC";

                default:
                    return "SELECT 'No query defined for this report type.' AS [Info]";
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // PREVIEW MODAL
        // ═══════════════════════════════════════════════════════════════════════════

        private void PreviewReport()
        {
            if (!ValidateReportInputs()) return;

            DataTable dt = FetchReportData(_selectedReportType, _dtFrom.Value, _dtTo.Value);
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data found for the selected report type and date range.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form preview = new Form();
            preview.Text = FriendlyReportName(_selectedReportType) + "  —  Preview";
            preview.Size = new Size(1100, 600);
            preview.StartPosition = FormStartPosition.CenterParent;
            preview.BackColor = Color.FromArgb(245, 245, 245);
            preview.Font = new Font("Segoe UI", 9);

            Label lblTitle = new Label();
            lblTitle.Text = FriendlyReportName(_selectedReportType);
            lblTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 16);

            Label lblRange = new Label();
            lblRange.Text = "Period: " + _dtFrom.Value.ToString("MMM d, yyyy") +
                                 "  –  " + _dtTo.Value.ToString("MMM d, yyyy") +
                                 "     |     Records: " + dt.Rows.Count;
            lblRange.Font = new Font("Segoe UI", 9);
            lblRange.ForeColor = Color.FromArgb(100, 100, 100);
            lblRange.AutoSize = true;
            lblRange.Location = new Point(22, 46);

            DataGridView dgvPrev = BuildDataGrid(new Point(20, 76), new Size(1044, 440));
            dgvPrev.DataSource = dt;

            Label lblCount = new Label();
            lblCount.Text = dt.Rows.Count + " record(s) returned.";
            lblCount.Font = new Font("Segoe UI", 8);
            lblCount.ForeColor = Color.FromArgb(130, 130, 130);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(22, 526);

            preview.Controls.AddRange(new Control[] { lblTitle, lblRange, dgvPrev, lblCount });
            preview.ShowDialog(this);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // EXPORT ORCHESTRATOR
        // ═══════════════════════════════════════════════════════════════════════════

        private void ExportReport(string format)
        {
            if (!ValidateReportInputs()) return;

            DataTable dt = FetchReportData(_selectedReportType, _dtFrom.Value, _dtTo.Value);
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data found for the selected report type and date range.",
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = _selectedReportType + "_" + DateTime.Today.ToString("yyyyMMdd");
            sfd.Title = "Save " + format + " Report";

            if (format == "PDF")
            {
                sfd.Filter = "PDF Files|*.pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                ExportToPdf(dt, sfd.FileName, FriendlyReportName(_selectedReportType));
            }
            else
            {
                sfd.Filter = "Excel Files|*.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                ExportToExcel(dt, sfd.FileName, FriendlyReportName(_selectedReportType));
            }

            LogGeneratedReport(format);
            RefreshRecentReports();

            MessageBox.Show(
                "Report exported successfully!\n\nSaved to: " + sfd.FileName,
                "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ───────────────────────────────────────────────────────────────────────────
        // PDF EXPORT  (PdfSharp + LendWiseFontResolver)
        // ───────────────────────────────────────────────────────────────────────────

        private void ExportToPdf(DataTable dt, string filePath, string reportTitle)
        {
            LendWiseFontResolver.Apply();

            PdfDocument doc = new PdfDocument();
            doc.Info.Title = reportTitle;

            string fam = LendWiseFontResolver.FamilySegoeUI;

            XFont fontTitle = new XFont(fam, 15, XFontStyleEx.Bold);
            XFont fontSubtitle = new XFont(fam, 8, XFontStyleEx.Regular);
            XFont fontHeader = new XFont(fam, 7.5, XFontStyleEx.Bold);
            XFont fontCell = new XFont(fam, 6.5, XFontStyleEx.Regular);

            XColor headerBg = XColor.FromArgb(37, 99, 235);
            XColor altRowBg = XColor.FromArgb(248, 250, 255);
            XColor borderClr = XColor.FromArgb(210, 215, 225);
            XColor subColor = XColor.FromArgb(100, 100, 100);
            XColor footerClr = XColor.FromArgb(160, 160, 160);

            const double pageW = 842;
            const double pageH = 595;

            const double marginL = 25;
            const double marginT = 25;

            const double rowH = 24;
            const double headerRowH = 24;

            int colCount = dt.Columns.Count;

            double usableW = pageW - marginL * 2;

            double[] colWidths = GetColumnWidths(dt, usableW);

            int rowsPerPage = (int)((pageH - 140) / rowH);

            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling((double)dt.Rows.Count / rowsPerPage));

            for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
            {
                PdfPage page = doc.AddPage();

                page.Width = XUnit.FromPoint(pageW);
                page.Height = XUnit.FromPoint(pageH);

                using (XGraphics gfx = XGraphics.FromPdfPage(page))
                {
                    double y = marginT;

                    // ───────────────── TITLE ─────────────────

                    gfx.DrawString(
                        reportTitle,
                        fontTitle,
                        XBrushes.Black,
                        new XRect(marginL, y, usableW, 20),
                        XStringFormats.TopLeft);

                    y += 22;

                    string sub =
                        userCompany +
                        "  |  " +
                        userTier +
                        " Tier  |  Period: " +
                        _dtFrom.Value.ToString("MMM d, yyyy") +
                        " - " +
                        _dtTo.Value.ToString("MMM d, yyyy") +
                        "  |  Generated by: " +
                        userFirstName +
                        " " +
                        userLastName +
                        "  |  " +
                        DateTime.Now.ToString("MMM d, yyyy h:mm tt");

                    gfx.DrawString(
                        sub,
                        fontSubtitle,
                        new XSolidBrush(subColor),
                        new XRect(marginL, y, usableW, 15),
                        XStringFormats.TopLeft);

                    y += 18;

                    gfx.DrawLine(
                        new XPen(headerBg, 1),
                        marginL,
                        y,
                        pageW - marginL,
                        y);

                    y += 10;

                    // ───────────────── HEADER ROW ─────────────────

                    double currentX = marginL;

                    for (int c = 0; c < colCount; c++)
                    {
                        gfx.DrawRectangle(
                            new XSolidBrush(headerBg),
                            currentX,
                            y,
                            colWidths[c],
                            headerRowH);

                        gfx.DrawRectangle(
                            new XPen(borderClr, 0.5),
                            currentX,
                            y,
                            colWidths[c],
                            headerRowH);

                        gfx.DrawString(
                            TrimPdfText(dt.Columns[c].ColumnName, 20),
                            fontHeader,
                            XBrushes.White,
                            new XRect(
                                currentX + 3,
                                y + 5,
                                colWidths[c] - 6,
                                headerRowH - 4),
                            XStringFormats.TopLeft);

                        currentX += colWidths[c];
                    }

                    y += headerRowH;

                    // ───────────────── DATA ROWS ─────────────────

                    int startRow = pageIndex * rowsPerPage;

                    int endRow = Math.Min(
                        startRow + rowsPerPage,
                        dt.Rows.Count);

                    for (int r = startRow; r < endRow; r++)
                    {
                        currentX = marginL;

                        bool alt = (r % 2 == 1);

                        for (int c = 0; c < colCount; c++)
                        {
                            if (alt)
                            {
                                gfx.DrawRectangle(
                                    new XSolidBrush(altRowBg),
                                    currentX,
                                    y,
                                    colWidths[c],
                                    rowH);
                            }

                            gfx.DrawRectangle(
                                new XPen(borderClr, 0.3),
                                currentX,
                                y,
                                colWidths[c],
                                rowH);

                            string cell =
                                TrimPdfText(
                                    FormatPdfCell(
                                        dt.Rows[r][c],
                                        dt.Columns[c].ColumnName),
                                    28);

                            gfx.DrawString(
                                cell,
                                fontCell,
                                XBrushes.Black,
                                new XRect(
                                    currentX + 2,
                                    y + 5,
                                    colWidths[c] - 4,
                                    rowH - 4),
                                XStringFormats.TopLeft);

                            currentX += colWidths[c];
                        }

                        y += rowH;
                    }

                    // ───────────────── FOOTER ─────────────────

                    string footer =
                        "LendWise ERP  |  " +
                        userCompany +
                        "  |  Page " +
                        (pageIndex + 1) +
                        " of " +
                        totalPages +
                        "  |  Confidential";

                    gfx.DrawString(
                        footer,
                        fontSubtitle,
                        new XSolidBrush(footerClr),
                        new XRect(
                            marginL,
                            pageH - 18,
                            usableW,
                            14),
                        XStringFormats.TopLeft);
                }
            }

            doc.Save(filePath);
        }

        private double[] GetColumnWidths(DataTable dt, double totalWidth)
        {
            int cols = dt.Columns.Count;

            double[] widths = new double[cols];

            for (int i = 0; i < cols; i++)
                widths[i] = 70;

            for (int i = 0; i < cols; i++)
            {
                string name = dt.Columns[i].ColumnName.ToLower();

                if (name.Contains("borrower") ||
                    name.Contains("description") ||
                    name.Contains("remarks"))
                {
                    widths[i] = 140;
                }
                else if (name.Contains("amount") ||
                         name.Contains("balance") ||
                         name.Contains("paid") ||
                         name.Contains("due") ||
                         name.Contains("penalty"))
                {
                    widths[i] = 95;
                }
                else if (name.Contains("date"))
                {
                    widths[i] = 95;
                }
                else if (name.Contains("status"))
                {
                    widths[i] = 80;
                }
                else if (name.Contains("contact"))
                {
                    widths[i] = 110;
                }
            }

            double total = widths.Sum();

            double scale = totalWidth / total;

            for (int i = 0; i < widths.Length; i++)
                widths[i] *= scale;

            return widths;
        }

        private string FormatPdfCell(object value, string columnName)
        {
            if (value == null || value == DBNull.Value)
                return "";

            string col = columnName.ToLower();

            // ── Date Formatting ─────────────────

            if (value is DateTime dt)
                return dt.ToString("MM/dd/yyyy");

            // ── Philippine Peso Formatting ─────────────────

            bool isMoney =
                col.Contains("amount") ||
                col.Contains("balance") ||
                col.Contains("paid") ||
                col.Contains("due") ||
                col.Contains("penalty") ||
                col.Contains("tax");

            if (decimal.TryParse(value.ToString(), out decimal money))
            {
                if (isMoney)
                    return "₱" + money.ToString("N2");

                return money.ToString("N0");
            }

            return value.ToString();
        }

        private string TrimPdfText(string text, int max)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            return text.Length <= max
                ? text
                : text.Substring(0, max - 3) + "...";
        }

        // ───────────────────────────────────────────────────────────────────────────
        // EXCEL EXPORT  (ClosedXML — unchanged)
        // ───────────────────────────────────────────────────────────────────────────

        private void ExportToExcel(DataTable dt, string filePath, string reportTitle)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                string sheetName = reportTitle.Length > 31
                    ? reportTitle.Substring(0, 31) : reportTitle;
                IXLWorksheet ws = wb.Worksheets.Add(sheetName);

                ws.Cell(1, 1).Value = reportTitle;
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromArgb(37, 99, 235);
                ws.Range(1, 1, 1, dt.Columns.Count).Merge();

                ws.Cell(2, 1).Value =
                    userCompany + "  |  " + userTier + " Tier" +
                    "  |  Period: " + _dtFrom.Value.ToString("MMM d, yyyy") +
                    " - " + _dtTo.Value.ToString("MMM d, yyyy");
                ws.Cell(2, 1).Style.Font.FontSize = 9;
                ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(80, 80, 80);
                ws.Range(2, 1, 2, dt.Columns.Count).Merge();

                ws.Cell(3, 1).Value =
                    "Generated by: " + userFirstName + " " + userLastName +
                    "  |  " + DateTime.Now.ToString("MMM d, yyyy h:mm tt");
                ws.Cell(3, 1).Style.Font.FontSize = 9;
                ws.Cell(3, 1).Style.Font.FontColor = XLColor.FromArgb(130, 130, 130);
                ws.Cell(3, 1).Style.Font.Italic = true;
                ws.Range(3, 1, 3, dt.Columns.Count).Merge();

                int dataStart = 5;
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    IXLCell hdr = ws.Cell(dataStart, c + 1);
                    hdr.Value = dt.Columns[c].ColumnName;
                    hdr.Style.Font.Bold = true;
                    hdr.Style.Font.FontColor = XLColor.White;
                    hdr.Style.Fill.BackgroundColor = XLColor.FromArgb(37, 99, 235);
                    hdr.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    hdr.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    hdr.Style.Border.BottomBorderColor = XLColor.FromArgb(29, 78, 216);
                }

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        IXLCell cell = ws.Cell(dataStart + 1 + r, c + 1);
                        cell.Value = dt.Rows[r][c]?.ToString() ?? "";
                        if (r % 2 == 1)
                            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(245, 248, 255);
                        cell.Style.Border.BottomBorder = XLBorderStyleValues.Hair;
                        cell.Style.Border.BottomBorderColor = XLColor.FromArgb(220, 225, 235);
                    }
                }

                var tbl = ws.Range(dataStart, 1, dataStart + dt.Rows.Count, dt.Columns.Count);
                tbl.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                tbl.Style.Border.OutsideBorderColor = XLColor.FromArgb(180, 185, 200);
                ws.Columns().AdjustToContents();

                int summaryRow = dataStart + dt.Rows.Count + 2;
                ws.Cell(summaryRow, 1).Value = "Total records: " + dt.Rows.Count;
                ws.Cell(summaryRow, 1).Style.Font.Italic = true;
                ws.Cell(summaryRow, 1).Style.Font.FontColor = XLColor.FromArgb(130, 130, 130);

                wb.SaveAs(filePath);
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DB: LOG + REFRESH
        // ═══════════════════════════════════════════════════════════════════════════

        private void LogGeneratedReport(string format)
        {
            const string sql = @"
                INSERT INTO GeneratedReports
                    (MSMEID, ReportType, PeriodFrom, PeriodTo, GeneratedBy, GeneratedOn, Format)
                VALUES
                    (@MSMEID,@ReportType,@PeriodFrom,@PeriodTo,@GeneratedBy,@GeneratedOn,@Format)";
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.Parameters.AddWithValue("@ReportType", FriendlyReportName(_selectedReportType));
                        cmd.Parameters.AddWithValue("@PeriodFrom", _dtFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@PeriodTo", _dtTo.Value.Date);
                        cmd.Parameters.AddWithValue("@GeneratedBy", userFirstName + " " + userLastName);
                        cmd.Parameters.AddWithValue("@GeneratedOn", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Format", format);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void RefreshRecentReports()
        {
            if (_dgvRecentReports == null) return;
            _dgvRecentReports.Rows.Clear();

            const string sql = @"
                SELECT TOP 50
                    ReportID,
                    ReportType,
                    CONVERT(VARCHAR, PeriodFrom, 107) + ' - ' +
                    CONVERT(VARCHAR, PeriodTo,   107)           AS Period,
                    GeneratedBy,
                    FORMAT(GeneratedOn,'MMM d, yyyy  h:mm tt')  AS GeneratedOn,
                    Format
                FROM  GeneratedReports
                WHERE MSMEID = @MSMEID
                ORDER BY GeneratedOn DESC";
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                            while (rdr.Read())
                                _dgvRecentReports.Rows.Add(
                                    rdr["ReportID"].ToString(),
                                    rdr["ReportType"].ToString(),
                                    rdr["Period"].ToString(),
                                    rdr["GeneratedBy"].ToString(),
                                    rdr["GeneratedOn"].ToString(),
                                    rdr["Format"].ToString());
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════════════════════════════════════

        private static string FriendlyReportName(string key)
        {
            switch (key)
            {
                case "LoanPortfolio": return "Loan Portfolio Report";
                case "Collection": return "Collection Report";
                case "Financial": return "Financial Statement";
                case "Borrower": return "Borrower Report";
                case "Overdue": return "Overdue & Delinquency Report";
                case "TaxSummary": return "Tax Summary Report";
                default: return key ?? "Unknown Report";
            }
        }
    }
}