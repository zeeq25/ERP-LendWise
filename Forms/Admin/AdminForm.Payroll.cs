using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ── Module-level references ────────────────────────────────────────────
        private DataGridView _dgvPayroll;
        private Label _lblTotalEmployees, _lblTotalPayroll, _lblTotalDeductions, _lblNetPay;

        // Holds the current grid's record IDs for pay-slip lookup
        private readonly List<int> _payrollRecordIDs = new();

        // ═══════════════════════════════════════════════════════════════════════
        // PAGE LOAD
        // ═══════════════════════════════════════════════════════════════════════

        private void LoadPayroll()
        {
            AddPageTitle("Payroll",
                "Manage employee salaries, deductions, and payroll processing.");

            var cardLabels = BuildSummaryCards(
                new[] { "Total Employees", "Total Payroll", "Total Deductions", "Net Pay This Month" },
                new[]
                {
                    Color.FromArgb(37,  99,  235),
                    Color.FromArgb(16,  185, 129),
                    Color.FromArgb(239, 68,  68),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            _lblTotalEmployees = cardLabels[0];
            _lblTotalPayroll = cardLabels[1];
            _lblTotalDeductions = cardLabels[2];
            _lblNetPay = cardLabels[3];

            // ── Toolbar ────────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnProcess = MakeToolbarButton("Process Payroll", 10, Color.FromArgb(37, 99, 235));
            btnProcess.Size = new Size(130, 30);

            Button btnSlip = MakeToolbarButton("Pay Slip", 150, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 240, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search employee...";

            btnProcess.Click += (s, e) => OpenProcessPayrollDialog();
            btnSlip.Click += (s, e) => GeneratePaySlipPdf();
            btnExport.Click += (s, e) => ExportPayrollCsv();

            WirePlaceholderSearch(txtSearch, "Search employee...",
                () => FilterGrid(_dgvPayroll, txtSearch.Text));

            toolbar.Controls.AddRange(new Control[] { btnProcess, btnSlip, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ───────────────────────────────────────────────────────────
            _dgvPayroll = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { Name = "RecordID", Visible = false });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Employee ID", Name = "EmpID", FillWeight = 8 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Full Name", Name = "Name", FillWeight = 16 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Position", Name = "Position", FillWeight = 12 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Basic Pay (₱)", Name = "BasicPay", FillWeight = 10 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Allowance (₱)", Name = "Allowance", FillWeight = 9 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Gross Pay (₱)", Name = "GrossPay", FillWeight = 10 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SSS (₱)", Name = "SSS", FillWeight = 7 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PhilHealth (₱)", Name = "PhilHealth", FillWeight = 8 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pag-IBIG (₱)", Name = "Pagibig", FillWeight = 8 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tax (₱)", Name = "Tax", FillWeight = 7 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Net Pay (₱)", Name = "NetPay", FillWeight = 10 });
            _dgvPayroll.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status", Name = "Status", FillWeight = 8 });

            // Color-code status column
            _dgvPayroll.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == _dgvPayroll.Columns["Status"]?.Index && e.Value != null)
                {
                    e.CellStyle.ForeColor = e.Value.ToString() == "Paid"
                        ? Color.FromArgb(16, 185, 129)
                        : Color.FromArgb(245, 158, 11);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            };

            contentPanel.Controls.Add(_dgvPayroll);
            RefreshPayrollGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // GRID REFRESH
        // ═══════════════════════════════════════════════════════════════════════

        private void RefreshPayrollGrid()
        {
            _dgvPayroll.Rows.Clear();
            _payrollRecordIDs.Clear();

            try
            {
                int msmeId = ResolveMsmeId();
                if (msmeId == 0) return;

                var periodStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                var periodEnd = periodStart.AddMonths(1).AddDays(-1);

                using var con = new SqlConnection(Program.ConnectionString);
                con.Open();

                // LEFT JOIN: all active employees always appear in the grid.
                // PayrollRecord columns are NULL when the month hasn't been processed yet —
                // in that case we fall back to the employee's default BasicPay/Allowance
                // and compute statutory deductions live so the grid shows a realistic preview.
                using var cmd = new SqlCommand(@"
                    SELECT e.EmployeeID,
                           u.FirstName + ' ' + u.LastName              AS FullName,
                           e.Position,
                           ISNULL(pr.RecordID,       0)                AS RecordID,
                           ISNULL(pr.BasicPay,   e.BasicPay)           AS BasicPay,
                           ISNULL(pr.Allowance,  e.Allowance)          AS Allowance,
                           ISNULL(pr.GrossPay,   e.BasicPay + e.Allowance) AS GrossPay,
                           ISNULL(pr.SSS,        0)                    AS SSS,
                           ISNULL(pr.PhilHealth, 0)                    AS PhilHealth,
                           ISNULL(pr.PagIbig,    0)                    AS PagIbig,
                           ISNULL(pr.Tax,        0)                    AS Tax,
                           ISNULL(pr.TotalDeductions, 0)               AS TotalDeductions,
                           ISNULL(pr.NetPay,     0)                    AS NetPay,
                           ISNULL(pr.Status,     'Not Processed')      AS Status
                    FROM   Employees e
                    JOIN   Users u ON u.UserID = e.UserID
                    LEFT JOIN PayrollRecords pr
                           ON  pr.EmployeeID = e.EmployeeID
                           AND pr.MSMEID     = e.MSMEID
                           AND pr.PeriodID IN (
                               SELECT PeriodID FROM PayrollPeriods
                               WHERE  MSMEID      = @msme
                                 AND  PeriodStart = @ps
                                 AND  PeriodEnd   = @pe
                           )
                    WHERE  e.MSMEID = @msme
                      AND  e.Status = 'Active'
                    ORDER  BY u.LastName, u.FirstName", con);

                cmd.Parameters.AddWithValue("@msme", msmeId);
                cmd.Parameters.AddWithValue("@ps", periodStart.Date);
                cmd.Parameters.AddWithValue("@pe", periodEnd.Date);

                decimal sumGross = 0, sumDed = 0, sumNet = 0;
                int empCount = 0;

                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    int rid = Convert.ToInt32(rdr["RecordID"]);
                    decimal basicPay = Convert.ToDecimal(rdr["BasicPay"]);
                    decimal allow = Convert.ToDecimal(rdr["Allowance"]);
                    decimal gross = Convert.ToDecimal(rdr["GrossPay"]);
                    string status = rdr["Status"].ToString()!;

                    // Not yet processed — compute deductions live as a preview
                    decimal sss, ph, pi, tx, ded, net;
                    if (rid == 0)
                    {
                        sss = ComputeSSS(basicPay);
                        ph = ComputePhilHealth(basicPay);
                        pi = ComputePagIbig(basicPay);
                        tx = ComputeWithholdingTax(gross - sss - ph - pi);
                        ded = sss + ph + pi + tx;
                        net = gross - ded;
                    }
                    else
                    {
                        sss = Convert.ToDecimal(rdr["SSS"]);
                        ph = Convert.ToDecimal(rdr["PhilHealth"]);
                        pi = Convert.ToDecimal(rdr["PagIbig"]);
                        tx = Convert.ToDecimal(rdr["Tax"]);
                        ded = Convert.ToDecimal(rdr["TotalDeductions"]);
                        net = Convert.ToDecimal(rdr["NetPay"]);
                    }

                    _payrollRecordIDs.Add(rid);
                    sumGross += gross; sumDed += ded; sumNet += net;
                    empCount++;

                    _dgvPayroll.Rows.Add(
                        rid == 0 ? (object)DBNull.Value : rid,
                        rdr["EmployeeID"],
                        rdr["FullName"],
                        rdr["Position"],
                        basicPay.ToString("N2"),
                        allow.ToString("N2"),
                        gross.ToString("N2"),
                        sss.ToString("N2"),
                        ph.ToString("N2"),
                        pi.ToString("N2"),
                        tx.ToString("N2"),
                        net.ToString("N2"),
                        status);
                }

                _lblTotalEmployees.Text = empCount.ToString();
                _lblTotalPayroll.Text = "₱" + FormatShort(sumGross);
                _lblTotalDeductions.Text = "₱" + FormatShort(sumDed);
                _lblNetPay.Text = "₱" + FormatShort(sumNet);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // PROCESS PAYROLL DIALOG
        // ═══════════════════════════════════════════════════════════════════════

        private void OpenProcessPayrollDialog()
        {
            try
            {
                int msmeId = ResolveMsmeId();
                if (msmeId == 0) return;

                // Load employees for this MSME
                var employees = new List<(int EmpId, string Name, string Position,
                                          decimal BasicPay, decimal Allowance)>();

                using (var con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();
                    using var cmd = new SqlCommand(@"
                        SELECT e.EmployeeID,
                               u.FirstName + ' ' + u.LastName AS FullName,
                               e.Position, e.BasicPay, e.Allowance
                        FROM   Employees e
                        JOIN   Users u ON u.UserID = e.UserID
                        WHERE  e.MSMEID = @msme AND e.Status = 'Active'
                        ORDER  BY u.LastName", con);
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                        employees.Add((
                            Convert.ToInt32(rdr["EmployeeID"]),
                            rdr["FullName"].ToString()!,
                            rdr["Position"].ToString()!,
                            Convert.ToDecimal(rdr["BasicPay"]),
                            Convert.ToDecimal(rdr["Allowance"])));
                }

                if (employees.Count == 0)
                {
                    MessageBox.Show("No active employees found for this MSME.",
                        "No Employees", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ── Build dialog ───────────────────────────────────────────────
                Form dlg = new Form();
                dlg.Text = "Process Payroll — " + DateTime.Today.ToString("MMMM yyyy");
                dlg.Size = new Size(820, 560);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.BackColor = Color.White;

                Label lblTitle = new Label();
                lblTitle.Text = "Enter / Edit Pay for " + DateTime.Today.ToString("MMMM yyyy");
                lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 16);
                dlg.Controls.Add(lblTitle);

                DataGridView dgvEdit = new DataGridView();
                dgvEdit.Location = new Point(16, 50);
                dgvEdit.Size = new Size(778, 400);
                dgvEdit.BackgroundColor = Color.White;
                dgvEdit.BorderStyle = BorderStyle.None;
                dgvEdit.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvEdit.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                dgvEdit.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                dgvEdit.EnableHeadersVisualStyles = false;
                dgvEdit.RowTemplate.Height = 32;
                dgvEdit.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dgvEdit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvEdit.RowHeadersVisible = false;
                dgvEdit.AllowUserToAddRows = false;

                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { Name = "EmpID", Visible = false });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Employee", Name = "Name", ReadOnly = true, FillWeight = 20 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Position", Name = "Position", ReadOnly = true, FillWeight = 15 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Basic Pay", Name = "BasicPay", FillWeight = 13 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Allowance", Name = "Allowance", FillWeight = 12 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SSS", Name = "SSS", FillWeight = 9 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PhilHealth", Name = "PhilHealth", FillWeight = 10 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pag-IBIG", Name = "PagIbig", FillWeight = 9 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tax", Name = "Tax", FillWeight = 9 });
                dgvEdit.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Net Pay", Name = "NetPay", ReadOnly = true, FillWeight = 12, DefaultCellStyle = { Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129) } });

                // Populate rows
                foreach (var emp in employees)
                {
                    decimal sss = ComputeSSS(emp.BasicPay);
                    decimal philHealth = ComputePhilHealth(emp.BasicPay);
                    decimal pagIbig = ComputePagIbig(emp.BasicPay);
                    decimal gross = emp.BasicPay + emp.Allowance;
                    decimal tax = ComputeWithholdingTax(gross - sss - philHealth - pagIbig);
                    decimal net = gross - sss - philHealth - pagIbig - tax;

                    dgvEdit.Rows.Add(
                        emp.EmpId, emp.Name, emp.Position,
                        emp.BasicPay.ToString("N2"),
                        emp.Allowance.ToString("N2"),
                        sss.ToString("N2"),
                        philHealth.ToString("N2"),
                        pagIbig.ToString("N2"),
                        tax.ToString("N2"),
                        net.ToString("N2"));
                }

                // Auto-recompute Net Pay when any deduction cell changes
                dgvEdit.CellEndEdit += (s, e) =>
                {
                    if (e.RowIndex < 0) return;
                    var row = dgvEdit.Rows[e.RowIndex];
                    if (TryParseCell(row, "BasicPay", out decimal bp) &&
                        TryParseCell(row, "Allowance", out decimal al) &&
                        TryParseCell(row, "SSS", out decimal ss) &&
                        TryParseCell(row, "PhilHealth", out decimal ph) &&
                        TryParseCell(row, "PagIbig", out decimal pi) &&
                        TryParseCell(row, "Tax", out decimal tx))
                    {
                        decimal net = (bp + al) - ss - ph - pi - tx;
                        row.Cells["NetPay"].Value = net.ToString("N2");
                    }
                };

                dlg.Controls.Add(dgvEdit);

                // Save button
                Button btnSave = new Button();
                btnSave.Text = "Save & Process";
                btnSave.Size = new Size(150, 36);
                btnSave.Location = new Point(16, 462);
                btnSave.BackColor = Color.FromArgb(37, 99, 235);
                btnSave.ForeColor = Color.White;
                btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnSave.FlatStyle = FlatStyle.Flat;
                btnSave.FlatAppearance.BorderSize = 0;
                btnSave.Cursor = Cursors.Hand;
                btnSave.Click += (s, e) =>
                {
                    SavePayrollRecords(dgvEdit, msmeId);
                    dlg.Close();
                    RefreshPayrollGrid();
                };

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Size = new Size(100, 36);
                btnCancel.Location = new Point(176, 462);
                btnCancel.BackColor = Color.FromArgb(230, 230, 230);
                btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
                btnCancel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.Cursor = Cursors.Hand;
                btnCancel.Click += (s, e) => dlg.Close();

                dlg.Controls.AddRange(new Control[] { btnSave, btnCancel });
                dlg.ShowDialog(this);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // SAVE PAYROLL RECORDS
        // ═══════════════════════════════════════════════════════════════════════

        private void SavePayrollRecords(DataGridView dgvEdit, int msmeId)
        {
            try
            {
                var periodStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                var periodEnd = periodStart.AddMonths(1).AddDays(-1);

                using var con = new SqlConnection(Program.ConnectionString);
                con.Open();

                int periodId = EnsurePayrollPeriod(con, msmeId, periodStart, periodEnd);

                foreach (DataGridViewRow row in dgvEdit.Rows)
                {
                    if (!int.TryParse(row.Cells["EmpID"].Value?.ToString(), out int empId)) continue;

                    TryParseCell(row, "BasicPay", out decimal bp);
                    TryParseCell(row, "Allowance", out decimal al);
                    TryParseCell(row, "SSS", out decimal ss);
                    TryParseCell(row, "PhilHealth", out decimal ph);
                    TryParseCell(row, "PagIbig", out decimal pi);
                    TryParseCell(row, "Tax", out decimal tx);

                    decimal gross = bp + al;
                    decimal ded = ss + ph + pi + tx;
                    decimal net = gross - ded;

                    // Upsert: update if exists, insert if not
                    using var cmd = new SqlCommand(@"
                        IF EXISTS (
                            SELECT 1 FROM PayrollRecords
                            WHERE PeriodID = @pid AND EmployeeID = @eid
                        )
                        BEGIN
                            UPDATE PayrollRecords SET
                                BasicPay = @bp, Allowance = @al, GrossPay = @gr,
                                SSS = @ss, PhilHealth = @ph, PagIbig = @pi, Tax = @tx,
                                TotalDeductions = @ded, NetPay = @net,
                                Status = 'Pending', UpdatedAt = GETDATE()
                            WHERE PeriodID = @pid AND EmployeeID = @eid
                        END
                        ELSE
                        BEGIN
                            INSERT INTO PayrollRecords
                                (PeriodID, EmployeeID, MSMEID, BasicPay, Allowance, GrossPay,
                                 SSS, PhilHealth, PagIbig, Tax, TotalDeductions, NetPay, Status)
                            VALUES
                                (@pid, @eid, @msme, @bp, @al, @gr,
                                 @ss, @ph, @pi, @tx, @ded, @net, 'Pending')
                        END", con);

                    cmd.Parameters.AddWithValue("@pid", periodId);
                    cmd.Parameters.AddWithValue("@eid", empId);
                    cmd.Parameters.AddWithValue("@msme", msmeId);
                    cmd.Parameters.AddWithValue("@bp", bp);
                    cmd.Parameters.AddWithValue("@al", al);
                    cmd.Parameters.AddWithValue("@gr", gross);
                    cmd.Parameters.AddWithValue("@ss", ss);
                    cmd.Parameters.AddWithValue("@ph", ph);
                    cmd.Parameters.AddWithValue("@pi", pi);
                    cmd.Parameters.AddWithValue("@tx", tx);
                    cmd.Parameters.AddWithValue("@ded", ded);
                    cmd.Parameters.AddWithValue("@net", net);
                    cmd.ExecuteNonQuery();
                }

                // Mark period as Processed
                using var updPeriod = new SqlCommand(
                    "UPDATE PayrollPeriods SET Status='Processed', ProcessedByUserID=@uid, ProcessedAt=GETDATE() WHERE PeriodID=@pid",
                    con);
                updPeriod.Parameters.AddWithValue("@uid", Program.LoggedInUserID);
                updPeriod.Parameters.AddWithValue("@pid", periodId);
                updPeriod.ExecuteNonQuery();

                MessageBox.Show("Payroll processed successfully for " + periodStart.ToString("MMMM yyyy") + ".",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // PAY SLIP — PdfSharp
        // ═══════════════════════════════════════════════════════════════════════

        private void GeneratePaySlipPdf()
        {
            if (_dgvPayroll.SelectedRows.Count == 0)
            {
                ShowSelectWarning("an employee row first");
                return;
            }

            var row = _dgvPayroll.SelectedRows[0];

            // Collect values from grid
            string empName = row.Cells["Name"].Value?.ToString() ?? "";
            string position = row.Cells["Position"].Value?.ToString() ?? "";
            string empId = row.Cells["EmpID"].Value?.ToString() ?? "";
            string basicPay = row.Cells["BasicPay"].Value?.ToString() ?? "0.00";
            string allowance = row.Cells["Allowance"].Value?.ToString() ?? "0.00";
            string grossPay = row.Cells["GrossPay"].Value?.ToString() ?? "0.00";
            string sss = row.Cells["SSS"].Value?.ToString() ?? "0.00";
            string philH = row.Cells["PhilHealth"].Value?.ToString() ?? "0.00";
            string pagIbig = row.Cells["Pagibig"].Value?.ToString() ?? "0.00";
            string tax = row.Cells["Tax"].Value?.ToString() ?? "0.00";
            string netPay = row.Cells["NetPay"].Value?.ToString() ?? "0.00";
            string period = DateTime.Today.ToString("MMMM yyyy");

            // Save dialog
            using var sfd = new SaveFileDialog();
            sfd.Title = "Save Pay Slip";
            sfd.Filter = "PDF Files|*.pdf";
            sfd.FileName = $"PaySlip_{empName.Replace(" ", "_")}_{DateTime.Today:yyyyMM}.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var doc = new PdfDocument();
                doc.Info.Title = "Pay Slip";
                var page = doc.AddPage();
                page.Width = XUnit.FromMillimeter(210); // A4
                page.Height = XUnit.FromMillimeter(297);

                using var gfx = XGraphics.FromPdfPage(page);

                // ── Fonts ──────────────────────────────────────────────────────
                var fntTitle = new XFont("Segoe UI", 18, XFontStyleEx.Bold);
                var fntSubtitle = new XFont("Segoe UI", 10, XFontStyleEx.Regular);
                var fntLabel = new XFont("Segoe UI", 9, XFontStyleEx.Bold);
                var fntValue = new XFont("Segoe UI", 9, XFontStyleEx.Regular);
                var fntSection = new XFont("Segoe UI", 10, XFontStyleEx.Bold);
                var fntNetPay = new XFont("Segoe UI", 16, XFontStyleEx.Bold);

                // ── Colors ─────────────────────────────────────────────────────
                var brandBlue = XColor.FromArgb(37, 99, 235);
                var green = XColor.FromArgb(16, 185, 129);
                var lightGray = XColor.FromArgb(248, 249, 250);
                var darkText = XColor.FromArgb(45, 45, 45);
                var mutedText = XColor.FromArgb(120, 120, 120);
                var lineColor = XColor.FromArgb(220, 220, 220);

                double mL = 40, mR = 555, pageW = page.Width.Point;

                // Header bar
                gfx.DrawRectangle(new XSolidBrush(brandBlue), 0, 0, pageW, 70);
                gfx.DrawString("PAY SLIP", fntTitle, XBrushes.White,
                    new XRect(0, 12, pageW, 40), XStringFormats.TopCenter);
                gfx.DrawString("Payroll Period: " + period, fntSubtitle, XBrushes.White,
                    new XRect(0, 46, pageW, 20), XStringFormats.TopCenter);

                double y = 90;

                // Employee info box
                gfx.DrawRectangle(new XSolidBrush(lightGray), mL, y, mR - mL, 56);
                DrawPdfLabelValue(gfx, fntLabel, fntValue, darkText, mutedText,
                    "Employee ID:", empId, mL + 10, y + 10);
                DrawPdfLabelValue(gfx, fntLabel, fntValue, darkText, mutedText,
                    "Full Name:", empName, mL + 10, y + 30);
                DrawPdfLabelValue(gfx, fntLabel, fntValue, darkText, mutedText,
                    "Position:", position, mL + 270, y + 10);
                DrawPdfLabelValue(gfx, fntLabel, fntValue, darkText, mutedText,
                    "Date Issued:", DateTime.Today.ToString("MMMM dd, yyyy"), mL + 270, y + 30);
                y += 72;

                // Earnings section
                y = DrawPdfSection(gfx, fntSection, brandBlue, lineColor, "EARNINGS", mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "Basic Pay", "₱ " + basicPay, mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "Allowance", "₱ " + allowance, mL, mR, y);
                y = DrawPdfTotalRow(gfx, fntLabel, green, lightGray,
                    "Gross Pay", "₱ " + grossPay, mL, mR, y);
                y += 12;

                // Deductions section
                y = DrawPdfSection(gfx, fntSection, brandBlue, lineColor, "DEDUCTIONS", mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "SSS Contribution", "₱ " + sss, mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "PhilHealth Contribution", "₱ " + philH, mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "Pag-IBIG Contribution", "₱ " + pagIbig, mL, mR, y);
                y = DrawPdfRow(gfx, fntLabel, fntValue, darkText, mutedText, lineColor,
                    "Withholding Tax", "₱ " + tax, mL, mR, y);
                y += 16;

                // Net Pay box
                gfx.DrawRectangle(new XSolidBrush(brandBlue), mL, y, mR - mL, 54);
                gfx.DrawString("NET PAY", fntLabel, XBrushes.White,
                    new XPoint(mL + 16, y + 18));
                gfx.DrawString("₱ " + netPay, fntNetPay, XBrushes.White,
                    new XRect(mL, y + 8, mR - mL - 16, 38), XStringFormats.CenterRight);
                y += 70;

                // Footer
                gfx.DrawLine(new XPen(lineColor), mL, y, mR, y);
                y += 8;
                gfx.DrawString("This is a system-generated pay slip. No signature required.",
                    fntSubtitle, new XSolidBrush(mutedText),
                    new XRect(0, y, pageW, 20), XStringFormats.TopCenter);

                doc.Save(sfd.FileName);
                MessageBox.Show("Pay slip saved to:\n" + sfd.FileName,
                    "Pay Slip Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF generation error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── PdfSharp drawing helpers ───────────────────────────────────────────

        private static void DrawPdfLabelValue(XGraphics gfx,
            XFont fntLabel, XFont fntValue,
            XColor darkText, XColor mutedText,
            string label, string value, double x, double y)
        {
            gfx.DrawString(label, fntLabel, new XSolidBrush(mutedText), new XPoint(x, y));
            gfx.DrawString(value, fntValue, new XSolidBrush(darkText), new XPoint(x + 80, y));
        }

        private static double DrawPdfSection(XGraphics gfx,
            XFont fntSection, XColor brandBlue, XColor lineColor,
            string title, double mL, double mR, double y)
        {
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(235, 242, 255)), mL, y, mR - mL, 22);
            gfx.DrawString(title, fntSection, new XSolidBrush(brandBlue), new XPoint(mL + 8, y + 15));
            return y + 26;
        }

        private static double DrawPdfRow(XGraphics gfx,
            XFont fntLabel, XFont fntValue,
            XColor darkText, XColor mutedText, XColor lineColor,
            string label, string value, double mL, double mR, double y)
        {
            gfx.DrawString(label, fntLabel, new XSolidBrush(mutedText), new XPoint(mL + 8, y + 14));
            gfx.DrawString(value, fntValue, new XSolidBrush(darkText),
                new XRect(mL, y + 4, mR - mL - 8, 18), XStringFormats.CenterRight);
            gfx.DrawLine(new XPen(lineColor, 0.5), mL, y + 22, mR, y + 22);
            return y + 24;
        }

        private static double DrawPdfTotalRow(XGraphics gfx,
            XFont fntLabel, XColor green, XColor lightGray,
            string label, string value, double mL, double mR, double y)
        {
            gfx.DrawRectangle(new XSolidBrush(lightGray), mL, y, mR - mL, 24);
            gfx.DrawString(label, fntLabel, new XSolidBrush(green), new XPoint(mL + 8, y + 16));
            gfx.DrawString(value, fntLabel, new XSolidBrush(green),
                new XRect(mL, y + 4, mR - mL - 8, 18), XStringFormats.CenterRight);
            return y + 28;
        }

        // ═══════════════════════════════════════════════════════════════════════
        // EXPORT CSV
        // ═══════════════════════════════════════════════════════════════════════

        private void ExportPayrollCsv()
        {
            if (_dgvPayroll.Rows.Count == 0)
            {
                MessageBox.Show("No payroll data to export.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog();
            sfd.Title = "Export Payroll";
            sfd.Filter = "CSV Files|*.csv";
            sfd.FileName = $"Payroll_{DateTime.Today:yyyyMM}.csv";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var sw = new StreamWriter(sfd.FileName);
                // Header (skip hidden RecordID col 0)
                var headers = new List<string>();
                for (int c = 1; c < _dgvPayroll.Columns.Count; c++)
                    headers.Add(_dgvPayroll.Columns[c].HeaderText);
                sw.WriteLine(string.Join(",", headers));

                foreach (DataGridViewRow row in _dgvPayroll.Rows)
                {
                    var cols = new List<string>();
                    for (int c = 1; c < _dgvPayroll.Columns.Count; c++)
                        cols.Add("\"" + (row.Cells[c].Value?.ToString() ?? "") + "\"");
                    sw.WriteLine(string.Join(",", cols));
                }

                MessageBox.Show("Exported to:\n" + sfd.FileName,
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // STATUTORY DEDUCTION CALCULATORS  (2024 Philippine rates)
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>SSS monthly contribution (employee share). 2024 table simplified.</summary>
        private static decimal ComputeSSS(decimal basicPay)
        {
            // Employee share = 4.5% of MSC, capped at ₱1,125
            decimal msc = Math.Min(Math.Max(Math.Ceiling(basicPay / 500) * 500, 4000), 30000);
            return Math.Round(msc * 0.045m, 2);
        }

        /// <summary>PhilHealth monthly premium (employee share). 5% of basic, split 50/50.</summary>
        private static decimal ComputePhilHealth(decimal basicPay)
        {
            decimal annual = basicPay * 12;
            decimal premium = Math.Min(annual * 0.05m, 5400m) / 12; // max ₱5,400/yr → ₱450/mo
            return Math.Round(premium, 2);
        }

        /// <summary>Pag-IBIG employee share: 1% ≤ ₱1,500 basic; 2% otherwise. Max ₱100.</summary>
        private static decimal ComputePagIbig(decimal basicPay) =>
            basicPay <= 1500 ? Math.Round(basicPay * 0.01m, 2)
                             : Math.Min(Math.Round(basicPay * 0.02m, 2), 100m);

        /// <summary>Simplified monthly withholding tax (TRAIN Law brackets).</summary>
        private static decimal ComputeWithholdingTax(decimal taxableMonthly)
        {
            decimal annual = taxableMonthly * 12;
            decimal tax;
            if (annual <= 250_000) tax = 0;
            else if (annual <= 400_000) tax = (annual - 250_000) * 0.15m;
            else if (annual <= 800_000) tax = 22_500 + (annual - 400_000) * 0.20m;
            else if (annual <= 2_000_000) tax = 102_500 + (annual - 800_000) * 0.25m;
            else if (annual <= 8_000_000) tax = 402_500 + (annual - 2_000_000) * 0.30m;
            else tax = 2_202_500 + (annual - 8_000_000) * 0.35m;
            return Math.Round(tax / 12, 2);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // SHARED HELPERS
        // ═══════════════════════════════════════════════════════════════════════

        private static int EnsurePayrollPeriod(SqlConnection con, int msmeId,
            DateTime start, DateTime end)
        {
            using var sel = new SqlCommand(@"
                SELECT PeriodID FROM PayrollPeriods
                WHERE MSMEID = @msme AND PeriodStart = @s AND PeriodEnd = @e", con);
            sel.Parameters.AddWithValue("@msme", msmeId);
            sel.Parameters.AddWithValue("@s", start.Date);
            sel.Parameters.AddWithValue("@e", end.Date);
            var result = sel.ExecuteScalar();
            if (result != null) return Convert.ToInt32(result);

            using var ins = new SqlCommand(@"
                INSERT INTO PayrollPeriods (MSMEID, PeriodStart, PeriodEnd, Status)
                OUTPUT INSERTED.PeriodID
                VALUES (@msme, @s, @e, 'Draft')", con);
            ins.Parameters.AddWithValue("@msme", msmeId);
            ins.Parameters.AddWithValue("@s", start.Date);
            ins.Parameters.AddWithValue("@e", end.Date);
            return Convert.ToInt32(ins.ExecuteScalar());
        }

        private static int ResolveMsmeId()
        {
            try
            {
                using var con = new SqlConnection(Program.ConnectionString);
                con.Open();
                using var cmd = new SqlCommand(
                    "SELECT TOP 1 MSMEID FROM UserMSME WHERE UserID = @uid", con);
                cmd.Parameters.AddWithValue("@uid", Program.LoggedInUserID);
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    return Convert.ToInt32(result);
            }
            catch { }
            return 0;
        }

        private static bool TryParseCell(DataGridViewRow row, string colName, out decimal value)
        {
            value = 0;
            var raw = row.Cells[colName].Value?.ToString()?.Replace(",", "") ?? "0";
            return decimal.TryParse(raw, out value);
        }
    }
}