using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ── Module-scoped references ───────────────────────────────────────
        private DataGridView _taxDgv;
        private TextBox _taxSearch;
        private Label[] _taxCards;   // [0] Due This Month  [1] Paid YTD  [2] Pending  [3] Next Due

        // ══════════════════════════════════════════════════════════════════
        //  ENTRY POINT
        // ══════════════════════════════════════════════════════════════════

        private void LoadTaxManagement()
        {
            AddPageTitle("Tax Management",
                "Manage tax filings, computations, and compliance records.");

            // ── Summary Cards ──────────────────────────────────────────────
            _taxCards = BuildSummaryCards(
                new[] { "Tax Due This Month", "Tax Paid YTD", "Pending Filings", "Next Filing Due" },
                new[]
                {
                    Color.FromArgb(239, 68,  68),
                    Color.FromArgb(16,  185, 129),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(37,  99,  235)
                }, 85);

            // ── Toolbar ────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ New Filing", 10, Color.FromArgb(37, 99, 235));
            Button btnMark = MakeToolbarButton("Mark Filed", 120, Color.FromArgb(16, 185, 129));
            Button btnDelete = MakeToolbarButton("Delete", 230, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export CSV", 340, Color.FromArgb(107, 114, 128));

            _taxSearch = new TextBox();
            _taxSearch.Size = new Size(200, 28);
            _taxSearch.Location = new Point(860, 8);
            _taxSearch.Font = new Font("Segoe UI", 9);
            _taxSearch.Text = "Search filings...";
            _taxSearch.ForeColor = Color.FromArgb(120, 120, 120);
            WirePlaceholderSearch(_taxSearch, "Search filings...",
                () => FilterGrid(_taxDgv,
                    _taxSearch.ForeColor == Color.FromArgb(120, 120, 120) ? "" : _taxSearch.Text));

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnMark, btnDelete, btnExport, _taxSearch });
            contentPanel.Controls.Add(toolbar);

            // ── Data Grid ─────────────────────────────────────────────────
            _taxDgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            _taxDgv.Columns.Add("FilingID", "Filing #");
            _taxDgv.Columns.Add("TaxType", "Tax Type");
            _taxDgv.Columns.Add("Period", "Period");
            _taxDgv.Columns.Add("DueDate", "Due Date");
            _taxDgv.Columns.Add("TaxBase", "Tax Base (₱)");
            _taxDgv.Columns.Add("TaxDue", "Tax Due (₱)");
            _taxDgv.Columns.Add("Penalty", "Penalty (₱)");
            _taxDgv.Columns.Add("TotalDue", "Total Due (₱)");
            _taxDgv.Columns.Add("Status", "Status");

            // Right-align money columns
            foreach (string col in new[] { "TaxBase", "TaxDue", "Penalty", "TotalDue" })
                _taxDgv.Columns[col].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

            // Double-click to edit
            _taxDgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0 || _taxDgv.Rows[e.RowIndex].Cells["Status"].Value?.ToString() == "Filed") return;
                int id = Convert.ToInt32(_taxDgv.Rows[e.RowIndex].Cells["FilingID"].Value);
                OpenTaxFilingDialog(id);
            };

            contentPanel.Controls.Add(_taxDgv);

            // ── Wire toolbar buttons ───────────────────────────────────────
            btnAdd.Click += (s, e) => OpenTaxFilingDialog();
            btnMark.Click += (s, e) => MarkSelectedFiled();
            btnDelete.Click += (s, e) => DeleteSelectedFiling();
            btnExport.Click += (s, e) => ExportTaxGrid();

            // ── Initial data load ──────────────────────────────────────────
            RefreshTaxGrid();
            RefreshTaxCards();
        }

        // ══════════════════════════════════════════════════════════════════
        //  DATA LOADING
        // ══════════════════════════════════════════════════════════════════

        private void RefreshTaxGrid()
        {
            _taxDgv.Rows.Clear();
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    const string sql = @"
                        SELECT
                            FilingID,
                            TaxType,
                            Period,
                            CONVERT(varchar, DueDate, 107)  AS DueDate,
                            FORMAT(TaxBase,  'N2')          AS TaxBase,
                            FORMAT(TaxDue,   'N2')          AS TaxDue,
                            FORMAT(Penalty,  'N2')          AS Penalty,
                            FORMAT(TotalDue, 'N2')          AS TotalDue,
                            Status
                        FROM TaxFilings
                        WHERE MSMEID = @MSMEID
                        ORDER BY DueDate DESC";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int rowIdx = _taxDgv.Rows.Add(
                                    rdr["FilingID"],
                                    rdr["TaxType"],
                                    rdr["Period"],
                                    rdr["DueDate"],
                                    rdr["TaxBase"],
                                    rdr["TaxDue"],
                                    rdr["Penalty"],
                                    rdr["TotalDue"],
                                    rdr["Status"]
                                );
                                ApplyStatusStyle(_taxDgv.Rows[rowIdx].Cells["Status"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void RefreshTaxCards()
        {
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    const string sql = @"
                        SELECT
                            ISNULL(SUM(CASE
                                WHEN Status IN ('Pending','Overdue')
                                 AND MONTH(DueDate) = MONTH(GETDATE())
                                 AND YEAR(DueDate)  = YEAR(GETDATE())
                                THEN TotalDue END), 0)                         AS DueMonth,

                            ISNULL(SUM(CASE
                                WHEN Status = 'Filed'
                                 AND YEAR(FiledDate) = YEAR(GETDATE())
                                THEN TotalDue END), 0)                         AS PaidYTD,

                            COUNT(CASE WHEN Status = 'Pending' THEN 1 END)     AS PendingCount,

                            MIN(CASE WHEN Status = 'Pending' THEN DueDate END) AS NextDue

                        FROM TaxFilings
                        WHERE MSMEID = @MSMEID";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read()) return;
                            _taxCards[0].Text = $"₱{Convert.ToDecimal(rdr["DueMonth"]):N2}";
                            _taxCards[1].Text = $"₱{Convert.ToDecimal(rdr["PaidYTD"]):N2}";
                            _taxCards[2].Text = rdr["PendingCount"].ToString();
                            _taxCards[3].Text = rdr["NextDue"] == DBNull.Value
                                ? "None"
                                : Convert.ToDateTime(rdr["NextDue"]).ToString("MMM dd, yyyy");
                        }
                    }
                }
            }
            catch { /* Cards fail silently — grid errors are enough */ }
        }

        // ══════════════════════════════════════════════════════════════════
        //  TOOLBAR ACTIONS
        // ══════════════════════════════════════════════════════════════════

        private void MarkSelectedFiled()
        {
            if (_taxDgv.SelectedRows.Count == 0)
            { ShowSelectWarning("a filing to mark as Filed"); return; }

            var row = _taxDgv.SelectedRows[0];
            string status = row.Cells["Status"].Value?.ToString();

            if (status == "Filed")
            {
                MessageBox.Show("This filing is already marked as Filed.",
                    "Mark Filed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Mark this filing as Filed?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int id = Convert.ToInt32(row.Cells["FilingID"].Value);
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE TaxFilings SET Status='Filed', FiledDate=GETDATE() WHERE FilingID=@ID AND MSMEID=@MSMEID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshTaxGrid();
                RefreshTaxCards();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void DeleteSelectedFiling()
        {
            if (_taxDgv.SelectedRows.Count == 0)
            { ShowSelectWarning("a filing to delete"); return; }

            var row = _taxDgv.SelectedRows[0];
            if (row.Cells["Status"].Value?.ToString() == "Filed")
            {
                MessageBox.Show("Filed records cannot be deleted.",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this filing? This cannot be undone.", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            int id = Convert.ToInt32(row.Cells["FilingID"].Value);
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "DELETE FROM TaxFilings WHERE FilingID=@ID AND MSMEID=@MSMEID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshTaxGrid();
                RefreshTaxCards();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void ExportTaxGrid()
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV Files (*.csv)|*.csv";
                dlg.FileName = $"TaxFilings_{DateTime.Now:yyyyMMdd}";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var sw = new System.IO.StreamWriter(dlg.FileName, false, System.Text.Encoding.UTF8))
                    {
                        var headers = new System.Collections.Generic.List<string>();
                        foreach (DataGridViewColumn col in _taxDgv.Columns)
                            headers.Add($"\"{col.HeaderText}\"");
                        sw.WriteLine(string.Join(",", headers));

                        foreach (DataGridViewRow row in _taxDgv.Rows)
                        {
                            if (row.IsNewRow || !row.Visible) continue;
                            var cells = new System.Collections.Generic.List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                                cells.Add($"\"{cell.Value}\"");
                            sw.WriteLine(string.Join(",", cells));
                        }
                    }
                    MessageBox.Show("Exported successfully.", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { ShowDbError(ex); }
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  NEW / EDIT DIALOG
        // ══════════════════════════════════════════════════════════════════

        private void OpenTaxFilingDialog(int filingID = 0)
        {
            Form dlg = new Form();
            dlg.Text = filingID == 0 ? "New Tax Filing" : "Edit Tax Filing";
            dlg.Size = new Size(420, 520);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.BackColor = Color.White;

            int y = 20;

            // ── Tax Type ──────────────────────────────────────────────────
            ComboBox cboType = DlgAddCombo(dlg, "Tax Type", ref y, 360,
                new[] { "VAT", "Income Tax", "Withholding Tax", "Percentage Tax", "Documentary Stamp Tax", "Other" },
                "VAT");

            // ── Period ────────────────────────────────────────────────────
            TextBox txtPeriod = DlgAddField(dlg, "Period  (e.g. Q1 2025, Jan 2025)", ref y, 360, "");

            // ── Due Date ──────────────────────────────────────────────────
            DateTimePicker dtpDue = DlgAddDatePicker(dlg, "Due Date", ref y, 360);

            // ── Tax Base ──────────────────────────────────────────────────
            TextBox txtBase = DlgAddField(dlg, "Tax Base (₱)", ref y, 360, "0.00");

            // ── Tax Due (auto-computed, read-only) ────────────────────────
            TextBox txtDue = DlgAddField(dlg, "Tax Due (₱)  — auto-computed", ref y, 360, "0.00");
            txtDue.ReadOnly = true;
            txtDue.BackColor = Color.FromArgb(245, 245, 245);

            // ── Penalty ───────────────────────────────────────────────────
            TextBox txtPenalty = DlgAddField(dlg, "Penalty (₱)", ref y, 360, "0.00");

            // ── Total Due (auto-computed, read-only) ──────────────────────
            TextBox txtTotal = DlgAddField(dlg, "Total Due (₱)  — auto-computed", ref y, 360, "0.00");
            txtTotal.ReadOnly = true;
            txtTotal.BackColor = Color.FromArgb(230, 244, 255);
            txtTotal.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // ── Auto-compute wiring ───────────────────────────────────────
            Action recalc = () =>
            {
                decimal.TryParse(txtBase.Text, out decimal baseAmt);
                decimal.TryParse(txtPenalty.Text, out decimal penalty);
                decimal rate = GetTaxRate(cboType.SelectedItem?.ToString());
                decimal due = Math.Round(baseAmt * rate, 2);
                txtDue.Text = due.ToString("N2");
                txtTotal.Text = (due + penalty).ToString("N2");
            };
            cboType.SelectedIndexChanged += (s, e) => recalc();
            txtBase.TextChanged += (s, e) => recalc();
            txtPenalty.TextChanged += (s, e) => recalc();

            // ── Prefill for edit ──────────────────────────────────────────
            if (filingID > 0)
                PrefillTaxDialog(filingID, cboType, txtPeriod, dtpDue, txtBase, txtDue, txtPenalty, txtTotal);

            // ── Save / Cancel ─────────────────────────────────────────────
            DlgAddSaveCancel(dlg, filingID == 0 ? "Save Filing" : "Update Filing", y, (s, e) =>
            {
                if (cboType.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtPeriod.Text))
                {
                    MessageBox.Show("Tax Type and Period are required.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtBase.Text, out decimal taxBase) ||
                    !decimal.TryParse(txtDue.Text, out decimal taxDue) ||
                    !decimal.TryParse(txtTotal.Text, out decimal total))
                {
                    MessageBox.Show("Enter valid numeric amounts.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                decimal.TryParse(txtPenalty.Text, out decimal pen);
                SaveTaxFiling(filingID, cboType.Text, txtPeriod.Text.Trim(),
                              dtpDue.Value, taxBase, taxDue, pen, total);
                dlg.Close();
            });

            dlg.ShowDialog();
        }

        // ── Prefill existing record into dialog fields ─────────────────────

        private void PrefillTaxDialog(int filingID, ComboBox cboType, TextBox txtPeriod,
            DateTimePicker dtpDue, TextBox txtBase, TextBox txtDue, TextBox txtPenalty, TextBox txtTotal)
        {
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT * FROM TaxFilings WHERE FilingID=@ID AND MSMEID=@MSMEID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", filingID);
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (!rdr.Read()) return;
                            cboType.SelectedItem = rdr["TaxType"].ToString();
                            txtPeriod.Text = rdr["Period"].ToString();
                            dtpDue.Value = Convert.ToDateTime(rdr["DueDate"]);
                            txtBase.Text = Convert.ToDecimal(rdr["TaxBase"]).ToString("N2");
                            txtDue.Text = Convert.ToDecimal(rdr["TaxDue"]).ToString("N2");
                            txtPenalty.Text = Convert.ToDecimal(rdr["Penalty"]).ToString("N2");
                            txtTotal.Text = Convert.ToDecimal(rdr["TotalDue"]).ToString("N2");
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ══════════════════════════════════════════════════════════════════
        //  SAVE / UPDATE
        // ══════════════════════════════════════════════════════════════════

        private void SaveTaxFiling(int filingID, string taxType, string period,
            DateTime dueDate, decimal taxBase, decimal taxDue, decimal penalty, decimal total)
        {
            try
            {
                using (var conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string sql = filingID == 0
                        ? @"INSERT INTO TaxFilings
                              (MSMEID, TaxType, Period, DueDate, TaxBase, TaxDue, Penalty, TotalDue, Status, CreatedAt)
                            VALUES
                              (@MSMEID,@TaxType,@Period,@DueDate,@TaxBase,@TaxDue,@Penalty,@TotalDue,'Pending',GETDATE())"
                        : @"UPDATE TaxFilings SET
                              TaxType=@TaxType, Period=@Period, DueDate=@DueDate,
                              TaxBase=@TaxBase, TaxDue=@TaxDue, Penalty=@Penalty, TotalDue=@TotalDue
                            WHERE FilingID=@FilingID AND MSMEID=@MSMEID";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MSMEID", userMSMEID);
                        cmd.Parameters.AddWithValue("@TaxType", taxType);
                        cmd.Parameters.AddWithValue("@Period", period);
                        cmd.Parameters.AddWithValue("@DueDate", dueDate.Date);
                        cmd.Parameters.AddWithValue("@TaxBase", taxBase);
                        cmd.Parameters.AddWithValue("@TaxDue", taxDue);
                        cmd.Parameters.AddWithValue("@Penalty", penalty);
                        cmd.Parameters.AddWithValue("@TotalDue", total);
                        if (filingID > 0)
                            cmd.Parameters.AddWithValue("@FilingID", filingID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshTaxGrid();
                RefreshTaxCards();
                MessageBox.Show(filingID == 0 ? "Filing saved." : "Filing updated.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ══════════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════════

        private static decimal GetTaxRate(string taxType) => taxType switch
        {
            "VAT" => 0.12m,
            "Income Tax" => 0.30m,
            "Withholding Tax" => 0.02m,
            "Percentage Tax" => 0.03m,
            "Documentary Stamp Tax" => 0.015m,
            _ => 0m
        };

        private static void ApplyStatusStyle(DataGridViewCell cell)
        {
            switch (cell.Value?.ToString())
            {
                case "Filed":
                    cell.Style.BackColor = Color.FromArgb(209, 250, 229);
                    cell.Style.ForeColor = Color.FromArgb(6, 95, 70);
                    break;
                case "Overdue":
                    cell.Style.BackColor = Color.FromArgb(254, 226, 226);
                    cell.Style.ForeColor = Color.FromArgb(153, 27, 27);
                    break;
                case "Pending":
                    cell.Style.BackColor = Color.FromArgb(254, 243, 199);
                    cell.Style.ForeColor = Color.FromArgb(146, 64, 14);
                    break;
            }
        }
    }
}