using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ── Labels for summary cards (kept as fields so we can populate them) ──────
        private Label _lblPortfolioGrowth;
        private Label _lblCollectionRate;
        private Label _lblDefaultRate;
        private Label _lblAvgCreditScore;

        // ── Bar fill panels (keyed by status) ─────────────────────────────────────
        private Panel _barActive, _barOverdue, _barClosed, _barPending;
        private Label _lblBarActiveVal, _lblBarOverdueVal, _lblBarClosedVal, _lblBarPendingVal;

        // ── Monthly collections chart panel ───────────────────────────────────────
        private Panel _monthlyChartPanel;
        private List<(string Month, decimal Amount)> _monthlyData = new();

        private void LoadAnalyticsDashboard()
        {
            AddPageTitle("Analytics Dashboard",
                "Visual overview of loan portfolio performance and borrower trends.");

            // ── Summary Cards ──────────────────────────────────────────────────────
            var cardLabels = BuildSummaryCards(
                new[] { "Portfolio Growth", "Collection Rate", "Default Rate", "Avg Credit Score" },
                new[]
                {
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            _lblPortfolioGrowth = cardLabels[0];
            _lblCollectionRate = cardLabels[1];
            _lblDefaultRate = cardLabels[2];
            _lblAvgCreditScore = cardLabels[3];

            // ── Loan Status Breakdown ──────────────────────────────────────────────
            Panel loanBreakdown = new Panel();
            loanBreakdown.Size = new Size(520, 290);
            loanBreakdown.Location = new Point(30, 185);
            loanBreakdown.BackColor = Color.White;
            loanBreakdown.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 520, 290, 10, 10));

            Label lblBreakdown = new Label();
            lblBreakdown.Text = "Loan Status Breakdown";
            lblBreakdown.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblBreakdown.ForeColor = Color.FromArgb(45, 45, 45);
            lblBreakdown.AutoSize = true;
            lblBreakdown.Location = new Point(16, 14);
            loanBreakdown.Controls.Add(lblBreakdown);

            var barDefs = new[]
            {
                new { Label = "Active",  Color = Color.FromArgb(37,  99,  235) },
                new { Label = "Overdue", Color = Color.FromArgb(239, 68,  68)  },
                new { Label = "Closed",  Color = Color.FromArgb(16,  185, 129) },
                new { Label = "Pending", Color = Color.FromArgb(245, 158, 11)  },
            };

            int barY = 52, maxBarWidth = 330;
            var barFillPanels = new Panel[4];
            var barValLabels = new Label[4];

            for (int i = 0; i < barDefs.Length; i++)
            {
                var bd = barDefs[i];

                Label lblBarLabel = new Label();
                lblBarLabel.Text = bd.Label;
                lblBarLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                lblBarLabel.ForeColor = Color.FromArgb(80, 80, 80);
                lblBarLabel.Size = new Size(70, 20);
                lblBarLabel.Location = new Point(16, barY + 6);
                loanBreakdown.Controls.Add(lblBarLabel);

                // Track panel
                Panel barTrack = new Panel();
                barTrack.Size = new Size(maxBarWidth, 24);
                barTrack.Location = new Point(90, barY);
                barTrack.BackColor = Color.FromArgb(240, 240, 240);
                loanBreakdown.Controls.Add(barTrack);

                // Fill panel (animated later)
                Panel barFill = new Panel();
                barFill.Size = new Size(0, 24);
                barFill.Location = new Point(0, 0);
                barFill.BackColor = bd.Color;
                barTrack.Controls.Add(barFill);
                barFillPanels[i] = barFill;

                // Value label
                Label lblVal = new Label();
                lblVal.Text = "0";
                lblVal.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblVal.ForeColor = Color.FromArgb(80, 80, 80);
                lblVal.AutoSize = true;
                lblVal.Location = new Point(maxBarWidth + 96, barY + 5);
                loanBreakdown.Controls.Add(lblVal);
                barValLabels[i] = lblVal;

                barY += 48;
            }

            _barActive = barFillPanels[0]; _lblBarActiveVal = barValLabels[0];
            _barOverdue = barFillPanels[1]; _lblBarOverdueVal = barValLabels[1];
            _barClosed = barFillPanels[2]; _lblBarClosedVal = barValLabels[2];
            _barPending = barFillPanels[3]; _lblBarPendingVal = barValLabels[3];

            contentPanel.Controls.Add(loanBreakdown);

            // ── Monthly Collections ────────────────────────────────────────────────
            Panel monthlyPanel = new Panel();
            monthlyPanel.Size = new Size(530, 290);
            monthlyPanel.Location = new Point(570, 185);
            monthlyPanel.BackColor = Color.White;
            monthlyPanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 530, 290, 10, 10));

            Label lblMonthly = new Label();
            lblMonthly.Text = "Monthly Collections (₱)";
            lblMonthly.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMonthly.ForeColor = Color.FromArgb(45, 45, 45);
            lblMonthly.AutoSize = true;
            lblMonthly.Location = new Point(16, 14);
            monthlyPanel.Controls.Add(lblMonthly);

            // Canvas for custom-drawn bar chart
            _monthlyChartPanel = new Panel();
            _monthlyChartPanel.Size = new Size(500, 230);
            _monthlyChartPanel.Location = new Point(14, 44);
            _monthlyChartPanel.BackColor = Color.White;
            _monthlyChartPanel.Paint += MonthlyChart_Paint;
            monthlyPanel.Controls.Add(_monthlyChartPanel);

            contentPanel.Controls.Add(monthlyPanel);

            // ── Top Borrowers ──────────────────────────────────────────────────────
            Panel topBorrowersPanel = new Panel();
            topBorrowersPanel.Size = new Size(520, 260);
            topBorrowersPanel.Location = new Point(30, 495);
            topBorrowersPanel.BackColor = Color.White;
            topBorrowersPanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 520, 260, 10, 10));

            Label lblTopBorrowers = new Label();
            lblTopBorrowers.Text = "Top 5 Borrowers by Loan Amount";
            lblTopBorrowers.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTopBorrowers.ForeColor = Color.FromArgb(45, 45, 45);
            lblTopBorrowers.AutoSize = true;
            lblTopBorrowers.Location = new Point(16, 14);
            topBorrowersPanel.Controls.Add(lblTopBorrowers);

            DataGridView dgvTop = BuildDataGrid(new Point(10, 44), new Size(500, 200));
            dgvTop.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Borrower", Name = "Borrower", FillWeight = 40 });
            dgvTop.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loan Amount", Name = "LoanAmount", FillWeight = 30 });
            dgvTop.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status", Name = "Status", FillWeight = 30 });
            topBorrowersPanel.Controls.Add(dgvTop);
            contentPanel.Controls.Add(topBorrowersPanel);

            // ── Overdue Loans ──────────────────────────────────────────────────────
            Panel overduePanel = new Panel();
            overduePanel.Size = new Size(530, 260);
            overduePanel.Location = new Point(570, 495);
            overduePanel.BackColor = Color.White;
            overduePanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 530, 260, 10, 10));

            Label lblOverdue = new Label();
            lblOverdue.Text = "Overdue Loans";
            lblOverdue.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblOverdue.ForeColor = Color.FromArgb(45, 45, 45);
            lblOverdue.AutoSize = true;
            lblOverdue.Location = new Point(16, 14);
            overduePanel.Controls.Add(lblOverdue);

            DataGridView dgvOverdue = BuildDataGrid(new Point(10, 44), new Size(510, 200));
            dgvOverdue.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Borrower", Name = "Borrower", FillWeight = 35 });
            dgvOverdue.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Balance (₱)", Name = "Balance", FillWeight = 30 });
            dgvOverdue.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Next Due", Name = "NextDue", FillWeight = 35 });
            overduePanel.Controls.Add(dgvOverdue);
            contentPanel.Controls.Add(overduePanel);

            // ── Load all data from DB ──────────────────────────────────────────────
            LoadAnalyticsData(dgvTop, dgvOverdue);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DATA LOADING
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadAnalyticsData(DataGridView dgvTop, DataGridView dgvOverdue)
        {
            try
            {
                using var con = new SqlConnection(Program.ConnectionString);
                con.Open();

                // 1. Resolve MSME ID for the logged-in user
                int msmeId = 0;
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 MSMEID FROM UserMSME WHERE UserID = @uid", con))
                {
                    cmd.Parameters.AddWithValue("@uid", Program.LoggedInUserID);
                    var result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("No MSME linked to this user.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    msmeId = Convert.ToInt32(result);
                }

                // 2. Loan status counts
                int cntActive = 0, cntOverdue = 0, cntClosed = 0, cntPending = 0;
                using (var cmd = new SqlCommand(@"
                    SELECT Status, COUNT(*) AS Cnt
                    FROM   Loans
                    WHERE  MSMEID = @msme
                    GROUP  BY Status", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        string s = rdr["Status"].ToString() ?? "";
                        int cnt = Convert.ToInt32(rdr["Cnt"]);
                        if (s.Equals("Active", StringComparison.OrdinalIgnoreCase)) cntActive = cnt;
                        else if (s.Equals("Overdue", StringComparison.OrdinalIgnoreCase)) cntOverdue = cnt;
                        else if (s.Equals("Closed", StringComparison.OrdinalIgnoreCase)) cntClosed = cnt;
                        else if (s.Equals("Pending", StringComparison.OrdinalIgnoreCase)) cntPending = cnt;
                    }
                }

                int totalLoans = cntActive + cntOverdue + cntClosed + cntPending;
                SetStatusBar(_barActive, _lblBarActiveVal, cntActive, totalLoans);
                SetStatusBar(_barOverdue, _lblBarOverdueVal, cntOverdue, totalLoans);
                SetStatusBar(_barClosed, _lblBarClosedVal, cntClosed, totalLoans);
                SetStatusBar(_barPending, _lblBarPendingVal, cntPending, totalLoans);

                // 3. Summary card metrics
                // Portfolio Growth = total outstanding principal (RemainingBalance on Active loans)
                decimal portfolioTotal = 0;
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(RemainingBalance), 0)
                    FROM   Loans
                    WHERE  MSMEID = @msme AND Status IN ('Active','Overdue')", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    portfolioTotal = Convert.ToDecimal(cmd.ExecuteScalar());
                }
                _lblPortfolioGrowth.Text = "₱" + FormatShort(portfolioTotal);

                // Collection Rate = TotalPaid / (TotalPaid + RemainingBalance) on all loans
                decimal totalPaid = 0, totalDisbursed = 0;
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(TotalPaid), 0)        AS Paid,
                           ISNULL(SUM(LoanAmount), 0)       AS Disbursed
                    FROM   Loans
                    WHERE  MSMEID = @msme AND Status <> 'Pending'", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        totalPaid = Convert.ToDecimal(rdr["Paid"]);
                        totalDisbursed = Convert.ToDecimal(rdr["Disbursed"]);
                    }
                }
                double collectionRate = totalDisbursed > 0
                    ? Math.Round((double)(totalPaid / totalDisbursed) * 100, 1) : 0;
                _lblCollectionRate.Text = collectionRate + "%";

                // Default Rate = Overdue / (Active + Overdue) active book
                double defaultRate = (cntActive + cntOverdue) > 0
                    ? Math.Round((double)cntOverdue / (cntActive + cntOverdue) * 100, 1) : 0;
                _lblDefaultRate.Text = defaultRate + "%";

                // Avg Credit Score
                object avgScore;
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(AVG(CAST(b.CreditScore AS FLOAT)), 0)
                    FROM   Borrowers b
                    WHERE  b.MSMEID = @msme AND b.CreditScore IS NOT NULL", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    avgScore = cmd.ExecuteScalar();
                }
                _lblAvgCreditScore.Text = avgScore != null && avgScore != DBNull.Value
                    ? Math.Round(Convert.ToDouble(avgScore), 0).ToString()
                    : "N/A";

                // 4. Monthly Collections — last 12 months
                _monthlyData.Clear();
                using (var cmd = new SqlCommand(@"
                    SELECT FORMAT(PaymentDate, 'MMM yyyy') AS Mo,
                           YEAR(PaymentDate)               AS Yr,
                           MONTH(PaymentDate)              AS Mn,
                           ISNULL(SUM(AmountPaid), 0)      AS Total
                    FROM   LoanPayments
                    WHERE  MSMEID    = @msme
                      AND  PaymentDate >= DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                    GROUP  BY FORMAT(PaymentDate, 'MMM yyyy'),
                               YEAR(PaymentDate), MONTH(PaymentDate)
                    ORDER  BY Yr, Mn", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                        _monthlyData.Add((rdr["Mo"].ToString()!, Convert.ToDecimal(rdr["Total"])));
                }
                _monthlyChartPanel.Invalidate(); // trigger Paint

                // 5. Top 5 borrowers by loan amount
                dgvTop.Rows.Clear();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 5
                           b.FirstName + ' ' + b.LastName AS Borrower,
                           l.LoanAmount,
                           l.Status
                    FROM   Loans l
                    JOIN   Borrowers b ON b.BorrowerID = l.BorrowerID
                    WHERE  l.MSMEID = @msme
                    ORDER  BY l.LoanAmount DESC", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                        dgvTop.Rows.Add(
                            rdr["Borrower"],
                            "₱" + Convert.ToDecimal(rdr["LoanAmount"]).ToString("N2"),
                            rdr["Status"]);
                }

                // 6. Overdue loans
                dgvOverdue.Rows.Clear();
                using (var cmd = new SqlCommand(@"
                    SELECT b.FirstName + ' ' + b.LastName AS Borrower,
                           l.RemainingBalance,
                           l.NextDueDate
                    FROM   Loans l
                    JOIN   Borrowers b ON b.BorrowerID = l.BorrowerID
                    WHERE  l.MSMEID = @msme AND l.Status = 'Overdue'
                    ORDER  BY l.NextDueDate ASC", con))
                {
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                        dgvOverdue.Rows.Add(
                            rdr["Borrower"],
                            "₱" + Convert.ToDecimal(rdr["RemainingBalance"]).ToString("N2"),
                            rdr["NextDueDate"] != DBNull.Value
                                ? Convert.ToDateTime(rdr["NextDueDate"]).ToString("MMM dd, yyyy")
                                : "—");
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // CHART PAINT — Monthly Collections bar chart (GDI+)
        // ═══════════════════════════════════════════════════════════════════════════

        private void MonthlyChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_monthlyData == null || _monthlyData.Count == 0)
            {
                e.Graphics.DrawString("No payment data for the last 12 months.",
                    new Font("Segoe UI", 9), Brushes.Gray, new Point(10, 90));
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padL = 55, padR = 10, padT = 10, padB = 40;
            int chartW = _monthlyChartPanel.Width - padL - padR;
            int chartH = _monthlyChartPanel.Height - padT - padB;
            int count = _monthlyData.Count;
            decimal maxVal = 0;
            foreach (var d in _monthlyData) if (d.Amount > maxVal) maxVal = d.Amount;
            if (maxVal == 0) maxVal = 1;

            int barW = Math.Max(8, (chartW / count) - 6);
            int gap = (chartW - barW * count) / (count + 1);

            Color barColor = Color.FromArgb(37, 99, 235);
            Color gridColor = Color.FromArgb(230, 232, 235);
            var gridPen = new Pen(gridColor, 1) { DashStyle = DashStyle.Dash };
            var axisFont = new Font("Segoe UI", 7);
            var axisBrush = new SolidBrush(Color.FromArgb(120, 120, 120));

            // Horizontal grid lines (5 levels)
            for (int lvl = 0; lvl <= 4; lvl++)
            {
                int gridY = padT + (int)(chartH * (1 - lvl / 4.0));
                g.DrawLine(gridPen, padL, gridY, padL + chartW, gridY);

                decimal labelVal = maxVal * lvl / 4;
                string labelStr = "₱" + FormatShort(labelVal);
                g.DrawString(labelStr, axisFont, axisBrush, new Point(0, gridY - 8));
            }

            // Bars
            for (int i = 0; i < count; i++)
            {
                var (month, amount) = _monthlyData[i];
                int barH = (int)(chartH * (double)(amount / maxVal));
                int x = padL + gap + i * (barW + gap);
                int y = padT + chartH - barH;

                using var brush = new LinearGradientBrush(
                    new Rectangle(x, y, barW, barH > 0 ? barH : 1),
                    Color.FromArgb(99, 150, 255),
                    Color.FromArgb(37, 99, 235),
                    LinearGradientMode.Vertical);

                if (barH > 0)
                {
                    var path = RoundedRect(new Rectangle(x, y, barW, barH), 3);
                    g.FillPath(brush, path);
                }

                // Month label
                SizeF sz = g.MeasureString(month, axisFont);
                float lx = x + barW / 2f - sz.Width / 2f;
                float ly = padT + chartH + 4;
                g.DrawString(month, axisFont, axisBrush, lx, ly);
            }

            gridPen.Dispose();
            axisFont.Dispose();
            axisBrush.Dispose();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private static void SetStatusBar(Panel fillPanel, Label valLabel, int count, int total)
        {
            valLabel.Text = count.ToString();
            if (total == 0) return;

            // Max bar width is 330 (matches the track panel width)
            int maxBarWidth = 330;
            int fillW = (int)((double)count / total * maxBarWidth);
            fillPanel.Width = Math.Max(fillW, count > 0 ? 4 : 0);
        }

        private static string FormatShort(decimal value)
        {
            if (value >= 1_000_000) return (value / 1_000_000M).ToString("0.#") + "M";
            if (value >= 1_000) return (value / 1_000M).ToString("0.#") + "K";
            return value.ToString("N0");
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddLine(bounds.Right, bounds.Y + radius, bounds.Right, bounds.Bottom);
            path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}