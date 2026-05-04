using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm
    {
        // ── Module-level refs ─────────────────────────────────────────────
        private DataGridView dgvLoans;
        private TextBox txtLoanSearch;
        private Label[] loanCardLabels;

        // ───────────────────────────────────────────────────────────────────
        // LOAD LOAN MANAGEMENT
        // ───────────────────────────────────────────────────────────────────
        private void LoadLoanManagement()
        {
            AddPageTitle("Loan Management",
                "View loan applications and submit new loan requests.");

            loanCardLabels = BuildSummaryCards(
                new[] { "Total Loans", "Active Loans", "Pending Approval", "Total Portfolio" },
                new[]
                {
                    Color.FromArgb(37,  99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158,  11),
                    Color.FromArgb(99,  102, 241)
                }, 85);

            // ── Toolbar ───────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Application", 10, Color.FromArgb(37, 99, 235));
            btnNew.Size = new Size(150, 30);

            Button btnView = MakeToolbarButton("View Details", 170, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 300, Color.FromArgb(107, 114, 128));

            txtLoanSearch = new TextBox();
            txtLoanSearch.Size = new Size(200, 28);
            txtLoanSearch.Location = new Point(860, 8);
            txtLoanSearch.Font = new Font("Segoe UI", 9);
            txtLoanSearch.Text = "Search loans...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnView, btnExport, txtLoanSearch });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────
            dgvLoans = BuildDataGrid(new Point(30, 235), new Size(1080, 430));

            dgvLoans.Columns.Add("LoanID", "LoanID");
            dgvLoans.Columns["LoanID"].Visible = false;

            dgvLoans.Columns.Add("LoanRef", "Loan #");
            dgvLoans.Columns.Add("Borrower", "Borrower");
            dgvLoans.Columns.Add("Product", "Product");
            dgvLoans.Columns.Add("Amount", "Amount (₱)");
            dgvLoans.Columns.Add("Term", "Term");
            dgvLoans.Columns.Add("Rate", "Rate");
            dgvLoans.Columns.Add("DateFiled", "Date Filed");
            dgvLoans.Columns.Add("DateApproved", "Date Approved");
            dgvLoans.Columns.Add("Maturity", "Maturity Date");
            dgvLoans.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvLoans);

            // ── Events ────────────────────────────────────────────────────
            btnNew.Click += (s, e) => OpenNewLoanApplicationDialog();
            btnView.Click += (s, e) => OpenLoanDetailsDialog();

            WirePlaceholderSearch(txtLoanSearch, "Search loans...",
                () => FilterGrid(dgvLoans, txtLoanSearch.Text));

            RefreshLoanGrid();
        }

        // ───────────────────────────────────────────────────────────────────
        // REFRESH GRID
        // ───────────────────────────────────────────────────────────────────
        private void RefreshLoanGrid()
        {
            if (dgvLoans == null) return;
            dgvLoans.Rows.Clear();

            int total = 0, active = 0, pending = 0;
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
                            l.DateFiled,
                            l.DateApproved,
                            l.MaturityDate,
                            l.Status
                        FROM   Loans       l
                        INNER JOIN Borrowers   b  ON l.BorrowerID    = b.BorrowerID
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
                                int loanId = Convert.ToInt32(r["LoanID"]);
                                string status = r["Status"].ToString();
                                decimal amount = Convert.ToDecimal(r["LoanAmount"]);

                                dgvLoans.Rows.Add(
                                    loanId,
                                    r["LoanRef"].ToString(),
                                    r["Borrower"].ToString(),
                                    r["ProductName"].ToString(),
                                    amount.ToString("N2"),
                                    r["TermMonths"] + " mos",
                                    r["InterestRate"] + "%/mo",
                                    Convert.ToDateTime(r["DateFiled"]).ToString("MMM dd yyyy"),
                                    r["DateApproved"] == DBNull.Value ? "—" : Convert.ToDateTime(r["DateApproved"]).ToString("MMM dd yyyy"),
                                    r["MaturityDate"] == DBNull.Value ? "—" : Convert.ToDateTime(r["MaturityDate"]).ToString("MMM dd yyyy"),
                                    status);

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

        // ───────────────────────────────────────────────────────────────────
        // NEW LOAN APPLICATION
        // ───────────────────────────────────────────────────────────────────
        private void OpenNewLoanApplicationDialog()
        {
            // ══════════════════════════════════════════════════════════════════
            //  STEP 1 — BORROWER INFO MODAL
            // ══════════════════════════════════════════════════════════════════

            int newBorrowerID = 0;
            string newBorrowerName = "";

            Form borrowerDlg = new Form();
            borrowerDlg.Text = "Step 1 of 2  —  Borrower Information";
            borrowerDlg.Size = new Size(420, 560);  // taller
            borrowerDlg.StartPosition = FormStartPosition.CenterParent;
            borrowerDlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            borrowerDlg.MaximizeBox = false;
            borrowerDlg.MinimizeBox = false;
            borrowerDlg.BackColor = Color.White;

            int by = 20;

            TextBox txtFirst = DlgAddField(borrowerDlg, "First Name *", ref by, 360, "");
            TextBox txtLast = DlgAddField(borrowerDlg, "Last Name *", ref by, 360, "");
            ComboBox cboBorrowerType = DlgAddCombo(borrowerDlg, "Borrower Type *", ref by, 360,
                new[] { "Individual", "Business" }, "Individual");
            TextBox txtContactNo = DlgAddField(borrowerDlg, "Contact No", ref by, 360, "");
            TextBox txtAddress = DlgAddField(borrowerDlg, "Address", ref by, 360, "");

            // ── Note ──────────────────────────────────────────────────────────
            Label lblNote = new Label();
            lblNote.Text = "* Required fields. Credit score and other details can be updated later.";
            lblNote.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblNote.ForeColor = Color.FromArgb(140, 140, 140);
            lblNote.Size = new Size(360, 32);
            lblNote.Location = new Point(30, by);
            borrowerDlg.Controls.Add(lblNote);
            by += 42;

            // ── Divider ───────────────────────────────────────────────────────
            Panel divider = new Panel();
            divider.Size = new Size(360, 1);
            divider.Location = new Point(30, by);
            divider.BackColor = Color.FromArgb(220, 220, 220);
            borrowerDlg.Controls.Add(divider);
            by += 14;

            // ── "Or select existing" label ─────────────────────────────────────
            Label lblOr = new Label();
            lblOr.Text = "Already have a borrower on record?";
            lblOr.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblOr.ForeColor = Color.FromArgb(140, 140, 140);
            lblOr.AutoSize = true;
            lblOr.Location = new Point(30, by);
            borrowerDlg.Controls.Add(lblOr);
            by += 24;

            // ── Select Existing Borrower button ───────────────────────────────
            Button btnSelectExisting = new Button();
            btnSelectExisting.Text = "Select Existing Borrower →";
            btnSelectExisting.Size = new Size(360, 34);
            btnSelectExisting.Location = new Point(30, by);
            btnSelectExisting.BackColor = Color.FromArgb(245, 245, 245);
            btnSelectExisting.ForeColor = Color.FromArgb(60, 60, 60);
            btnSelectExisting.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btnSelectExisting.FlatStyle = FlatStyle.Flat;
            btnSelectExisting.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnSelectExisting.FlatAppearance.BorderSize = 1;
            btnSelectExisting.Cursor = Cursors.Hand;
            borrowerDlg.Controls.Add(btnSelectExisting);
            by += 46;

            // ── Next + Cancel buttons ─────────────────────────────────────────
            DlgAddSaveCancel(borrowerDlg, "Next: Loan Details →", by, (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFirst.Text) ||
                    string.IsNullOrWhiteSpace(txtLast.Text))
                {
                    MessageBox.Show("First Name and Last Name are required.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboBorrowerType.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a Borrower Type.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        // ── Duplicate check ────────────────────────────────────
                        using (SqlCommand chk = new SqlCommand(@"
                    SELECT COUNT(*)
                    FROM   Borrowers
                    WHERE  MSMEID    = @MID
                      AND  FirstName = @FN
                      AND  LastName  = @LN", conn))
                        {
                            chk.Parameters.AddWithValue("@MID", userMSMEID);
                            chk.Parameters.AddWithValue("@FN", txtFirst.Text.Trim());
                            chk.Parameters.AddWithValue("@LN", txtLast.Text.Trim());

                            if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                            {
                                var confirm = MessageBox.Show(
                                    $"A borrower named \"{txtFirst.Text.Trim()} {txtLast.Text.Trim()}\" " +
                                    $"already exists.\n\nCreate a new record anyway?",
                                    "Possible Duplicate",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                                if (confirm != DialogResult.Yes) return;
                            }
                        }

                        // ── Insert borrower ────────────────────────────────────
                        using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Borrowers
                        (MSMEID, FirstName, LastName, BorrowerType,
                         ContactNo, Address, Status, CreatedAt)
                    VALUES
                        (@MID, @FN, @LN, @BType,
                         @ContactNo, @Address, 'Active', GETDATE());
                    SELECT SCOPE_IDENTITY();", conn))
                        {
                            cmd.Parameters.AddWithValue("@MID", userMSMEID);
                            cmd.Parameters.AddWithValue("@FN", txtFirst.Text.Trim());
                            cmd.Parameters.AddWithValue("@LN", txtLast.Text.Trim());
                            cmd.Parameters.AddWithValue("@BType", cboBorrowerType.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@ContactNo", string.IsNullOrWhiteSpace(txtContactNo.Text)
                                ? (object)DBNull.Value : txtContactNo.Text.Trim());
                            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text)
                                ? (object)DBNull.Value : txtAddress.Text.Trim());

                            newBorrowerID = Convert.ToInt32(cmd.ExecuteScalar());
                            newBorrowerName = txtFirst.Text.Trim() + " " + txtLast.Text.Trim();
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return; }

                borrowerDlg.DialogResult = DialogResult.OK;
                borrowerDlg.Close();
            });

            // ── Select Existing Borrower — opens picker ────────────────────────
            btnSelectExisting.Click += (s, e) =>
            {
                // Load existing borrowers for this MSME
                DataTable dtExisting = new DataTable();
                dtExisting.Columns.Add("BorrowerID", typeof(int));
                dtExisting.Columns.Add("FullName");
                dtExisting.Columns.Add("BorrowerType");
                dtExisting.Columns.Add("ContactNo");

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(@"
                    SELECT BorrowerID,
                           FirstName + ' ' + LastName AS FullName,
                           BorrowerType,
                           ISNULL(ContactNo, '—')     AS ContactNo
                    FROM   Borrowers
                    WHERE  MSMEID = @MID AND Status = 'Active'
                    ORDER  BY FirstName", conn))
                        {
                            cmd.Parameters.AddWithValue("@MID", userMSMEID);
                            using (SqlDataReader r = cmd.ExecuteReader())
                                while (r.Read())
                                    dtExisting.Rows.Add(
                                        r["BorrowerID"],
                                        r["FullName"].ToString(),
                                        r["BorrowerType"].ToString(),
                                        r["ContactNo"].ToString());
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return; }

                if (dtExisting.Rows.Count == 0)
                {
                    MessageBox.Show("No existing borrowers found for your MSME.\nPlease fill in the form above to add a new one.",
                        "No Borrowers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ── Picker dialog ──────────────────────────────────────────────
                Form picker = new Form();
                picker.Text = "Select Existing Borrower";
                picker.Size = new Size(480, 400);
                picker.StartPosition = FormStartPosition.CenterParent;
                picker.FormBorderStyle = FormBorderStyle.FixedDialog;
                picker.MaximizeBox = false;
                picker.BackColor = Color.White;

                // Search box
                TextBox txtPickerSearch = new TextBox();
                txtPickerSearch.Size = new Size(420, 28);
                txtPickerSearch.Location = new Point(20, 15);
                txtPickerSearch.Font = new Font("Segoe UI", 9);
                txtPickerSearch.Text = "Search borrower...";
                txtPickerSearch.ForeColor = Color.FromArgb(120, 120, 120);
                picker.Controls.Add(txtPickerSearch);

                // Borrower list grid
                DataGridView dgvPicker = new DataGridView();
                dgvPicker.Location = new Point(20, 52);
                dgvPicker.Size = new Size(420, 250);
                dgvPicker.BackgroundColor = Color.White;
                dgvPicker.BorderStyle = BorderStyle.None;
                dgvPicker.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvPicker.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvPicker.EnableHeadersVisualStyles = false;
                dgvPicker.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                dgvPicker.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
                dgvPicker.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                dgvPicker.ColumnHeadersHeight = 34;
                dgvPicker.RowTemplate.Height = 32;
                dgvPicker.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dgvPicker.GridColor = Color.FromArgb(230, 230, 230);
                dgvPicker.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPicker.MultiSelect = false;
                dgvPicker.ReadOnly = true;
                dgvPicker.AllowUserToAddRows = false;
                dgvPicker.RowHeadersVisible = false;
                dgvPicker.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPicker.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                dgvPicker.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 99, 235);
                picker.Controls.Add(dgvPicker);

                dgvPicker.Columns.Add("BorrowerID", "ID");
                dgvPicker.Columns.Add("FullName", "Name");
                dgvPicker.Columns.Add("BorrowerType", "Type");
                dgvPicker.Columns.Add("ContactNo", "Contact No");
                dgvPicker.Columns["BorrowerID"].Visible = false;

                // Populate grid
                Action<string> populatePicker = (keyword) =>
                {
                    dgvPicker.Rows.Clear();
                    foreach (DataRow row in dtExisting.Rows)
                    {
                        string full = row["FullName"].ToString();
                        string type = row["BorrowerType"].ToString();
                        if (string.IsNullOrEmpty(keyword) ||
                            full.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            type.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            dgvPicker.Rows.Add(
                                row["BorrowerID"],
                                full,
                                type,
                                row["ContactNo"]);
                        }
                    }
                };

                populatePicker("");

                // Wire search
                WirePlaceholderSearch(txtPickerSearch, "Search borrower...",
                    () => populatePicker(txtPickerSearch.ForeColor == Color.FromArgb(120, 120, 120)
                        ? "" : txtPickerSearch.Text));

                // Select button
                Button btnConfirmPick = new Button();
                btnConfirmPick.Text = "Select Borrower";
                btnConfirmPick.Size = new Size(160, 34);
                btnConfirmPick.Location = new Point(20, 314);
                btnConfirmPick.BackColor = Color.FromArgb(37, 99, 235);
                btnConfirmPick.ForeColor = Color.White;
                btnConfirmPick.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnConfirmPick.FlatStyle = FlatStyle.Flat;
                btnConfirmPick.FlatAppearance.BorderSize = 0;
                btnConfirmPick.Cursor = Cursors.Hand;
                picker.Controls.Add(btnConfirmPick);

                Button btnClosePicker = new Button();
                btnClosePicker.Text = "Cancel";
                btnClosePicker.Size = new Size(100, 34);
                btnClosePicker.Location = new Point(190, 314);
                btnClosePicker.BackColor = Color.FromArgb(230, 230, 230);
                btnClosePicker.ForeColor = Color.FromArgb(60, 60, 60);
                btnClosePicker.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btnClosePicker.FlatStyle = FlatStyle.Flat;
                btnClosePicker.FlatAppearance.BorderSize = 0;
                btnClosePicker.Cursor = Cursors.Hand;
                btnClosePicker.Click += (ps, pe) => picker.Close();
                picker.Controls.Add(btnClosePicker);

                // Confirm selection — also triggers on double-click
                Action confirmSelection = () =>
                {
                    if (dgvPicker.CurrentRow == null)
                    {
                        ShowSelectWarning("a borrower from the list");
                        return;
                    }

                    newBorrowerID = Convert.ToInt32(dgvPicker.CurrentRow.Cells["BorrowerID"].Value);
                    newBorrowerName = dgvPicker.CurrentRow.Cells["FullName"].Value.ToString();

                    picker.DialogResult = DialogResult.OK;
                    picker.Close();
                };

                btnConfirmPick.Click += (ps, pe) => confirmSelection();
                dgvPicker.CellDoubleClick += (ps, pe) => { if (pe.RowIndex >= 0) confirmSelection(); };

                // If borrower was picked, skip Step 1 entirely and go to Step 2
                if (picker.ShowDialog() == DialogResult.OK)
                {
                    borrowerDlg.DialogResult = DialogResult.OK;
                    borrowerDlg.Close();
                }
            };

            if (borrowerDlg.ShowDialog() != DialogResult.OK) return;

            // ══════════════════════════════════════════════════════════════════
            //  STEP 2 — LOAN APPLICATION MODAL
            // ══════════════════════════════════════════════════════════════════

            DataTable dtProducts = new DataTable();
            dtProducts.Columns.Add("LoanProductID", typeof(int));
            dtProducts.Columns.Add("Display");
            dtProducts.Columns.Add("MinAmount", typeof(decimal));
            dtProducts.Columns.Add("MaxAmount", typeof(decimal));
            dtProducts.Columns.Add("MinTermMonths", typeof(int));
            dtProducts.Columns.Add("MaxTermMonths", typeof(int));
            dtProducts.Columns.Add("InterestRate", typeof(decimal));

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                SELECT LoanProductID,
                       ProductName + ' (' + CAST(InterestRate AS VARCHAR) + '%)' AS Display,
                       MinAmount, MaxAmount,
                       MinTermMonths, MaxTermMonths,
                       InterestRate
                FROM   LoanProduct
                WHERE  Tier = @Tier AND Status = 'Active'
                ORDER  BY ProductName", conn))
                    {
                        cmd.Parameters.AddWithValue("@Tier", userTier);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                                dtProducts.Rows.Add(
                                    r["LoanProductID"], r["Display"].ToString(),
                                    r["MinAmount"], r["MaxAmount"],
                                    r["MinTermMonths"], r["MaxTermMonths"],
                                    r["InterestRate"]);
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            if (dtProducts.Rows.Count == 0)
            {
                MessageBox.Show("No active loan products found for your tier.",
                    "No Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form dlg = new Form();
            dlg.Text = "Step 2 of 2  —  Loan Application";
            dlg.Size = new Size(460, 560);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 400;

            // ── Borrower badge ─────────────────────────────────────────────────
            dlg.Controls.Add(new Label
            {
                Text = "Borrower",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                Location = new Point(30, ly),
                AutoSize = true
            });
            ly += 22;

            Panel borrowerBadge = new Panel();
            borrowerBadge.Size = new Size(lw, 32);
            borrowerBadge.Location = new Point(30, ly);
            borrowerBadge.BackColor = Color.FromArgb(219, 234, 254);
            borrowerBadge.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, lw, 32, 6, 6));
            borrowerBadge.Controls.Add(new Label
            {
                Text = "✓  " + newBorrowerName,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                AutoSize = true,
                Location = new Point(10, 7)
            });
            dlg.Controls.Add(borrowerBadge);
            ly += 44;

            // ── Loan Product ───────────────────────────────────────────────────
            ComboBox cmbProduct = CreateCombo(dlg, "Loan Product", dtProducts, "Display", "LoanProductID", ref ly);

            Label lblProductHint = new Label();
            lblProductHint.Location = new Point(30, ly);
            lblProductHint.Size = new Size(lw, 36);
            lblProductHint.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblProductHint.ForeColor = Color.FromArgb(80, 80, 80);
            dlg.Controls.Add(lblProductHint);
            ly += 42;

            TextBox txtAmount = AddTextBox(dlg, "Loan Amount (₱)", ref ly);
            TextBox txtTerm = AddTextBox(dlg, "Term (months)", ref ly);
            TextBox txtPurpose = AddTextBox(dlg, "Purpose", ref ly);
            TextBox txtNotes = AddTextBox(dlg, "Notes (optional)", ref ly);

            Label lblPreview = new Label();
            lblPreview.Location = new Point(30, ly);
            lblPreview.Size = new Size(lw, 18);
            lblPreview.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblPreview.ForeColor = Color.FromArgb(37, 99, 235);
            dlg.Controls.Add(lblPreview);
            ly += 28;

            Action updateHint = () =>
            {
                if (cmbProduct.SelectedItem == null) return;
                var r = ((DataRowView)cmbProduct.SelectedItem).Row;
                lblProductHint.Text =
                    $"Amount: ₱{(decimal)r["MinAmount"]:N0} – ₱{(decimal)r["MaxAmount"]:N0}   |   " +
                    $"Term: {(int)r["MinTermMonths"]} – {(int)r["MaxTermMonths"]} months   |   " +
                    $"Rate: {(decimal)r["InterestRate"]}%/mo";
            };

            Action updatePreview = () =>
            {
                if (cmbProduct.SelectedItem == null) return;
                var r = ((DataRowView)cmbProduct.SelectedItem).Row;
                decimal rate = (decimal)r["InterestRate"];
                if (decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amt) &&
                    int.TryParse(txtTerm.Text, out int trm) && amt > 0 && trm > 0)
                {
                    decimal principal = Math.Round(amt / trm, 2);
                    decimal interest = Math.Round(amt * (rate / 100m), 2);
                    lblPreview.Text =
                        $"Est. Monthly Due: ₱{(principal + interest):N2}  " +
                        $"(Principal ₱{principal:N2} + Interest ₱{interest:N2})";
                }
                else lblPreview.Text = "";
            };

            cmbProduct.SelectedIndexChanged += (s, e) => { updateHint(); updatePreview(); };
            txtAmount.TextChanged += (s, e) => updatePreview();
            txtTerm.TextChanged += (s, e) => updatePreview();
            updateHint();

            Button btnSave = new Button();
            btnSave.Text = "Submit Application";
            btnSave.Size = new Size(170, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.Location = new Point(210, ly);
            btnCancel.BackColor = Color.LightGray;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();

            dlg.Controls.Add(btnSave);
            dlg.Controls.Add(btnCancel);

            btnSave.Click += (s, e) =>
            {
                if (cmbProduct.SelectedItem == null)
                {
                    MessageBox.Show("Please select a loan product.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }

                var productRow = ((DataRowView)cmbProduct.SelectedItem).Row;
                decimal minAmt = (decimal)productRow["MinAmount"];
                decimal maxAmt = (decimal)productRow["MaxAmount"];
                int minTerm = (int)productRow["MinTermMonths"];
                int maxTerm = (int)productRow["MaxTermMonths"];

                if (!decimal.TryParse(txtAmount.Text.Replace(",", ""), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid loan amount.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus(); return;
                }
                if (amount < minAmt || amount > maxAmt)
                {
                    MessageBox.Show($"Loan amount must be between ₱{minAmt:N2} and ₱{maxAmt:N2}.",
                        "Amount Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus(); return;
                }
                if (!int.TryParse(txtTerm.Text, out int term) || term <= 0)
                {
                    MessageBox.Show("Please enter a valid term in whole months.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTerm.Focus(); return;
                }
                if (term < minTerm || term > maxTerm)
                {
                    MessageBox.Show($"Term must be between {minTerm} and {maxTerm} months.",
                        "Term Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTerm.Focus(); return;
                }
                if (string.IsNullOrWhiteSpace(txtPurpose.Text))
                {
                    MessageBox.Show("Please enter the purpose of the loan.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPurpose.Focus(); return;
                }

                int productID = (int)((DataRowView)cmbProduct.SelectedItem)["LoanProductID"];

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Loans
                        (MSMEID, BorrowerID, LoanProductID, LoanAmount, TermMonths,
                         Purpose, Notes, DateFiled, FiledByUserID, Status, CreatedAt)
                    VALUES
                        (@MID, @BID, @PID, @Amt, @Term,
                         @Purpose, @Notes, GETDATE(), @UID, 'Pending', GETDATE())", conn))
                        {
                            cmd.Parameters.AddWithValue("@MID", userMSMEID);
                            cmd.Parameters.AddWithValue("@BID", newBorrowerID);
                            cmd.Parameters.AddWithValue("@PID", productID);
                            cmd.Parameters.AddWithValue("@Amt", amount);
                            cmd.Parameters.AddWithValue("@Term", term);
                            cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text.Trim());
                            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text)
                                ? (object)DBNull.Value : txtNotes.Text.Trim());
                            cmd.Parameters.AddWithValue("@UID", userID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Loan application submitted successfully!\n" +
                        "It will be reviewed by a manager for approval.",
                        "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                    RefreshLoanGrid();
                }
                catch (Exception ex) { ShowDbError(ex); }
            };

            dlg.ShowDialog();
        }

        // ───────────────────────────────────────────────────────────────────
        // VIEW LOAN DETAILS
        // ───────────────────────────────────────────────────────────────────
        private void OpenLoanDetailsDialog()
        {
            if (dgvLoans.CurrentRow == null)
            {
                ShowSelectWarning("a loan to view details for");
                return;
            }

            int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                        SELECT
                            l.*,
                            b.FirstName + ' ' + b.LastName AS Borrower,
                            lp.ProductName,
                            lp.InterestRate,
                            ROUND(l.LoanAmount / l.TermMonths, 2) +
                            ROUND(l.LoanAmount * (lp.InterestRate / 100.0), 2) AS MonthlyDue
                        FROM   Loans       l
                        INNER JOIN Borrowers   b  ON l.BorrowerID    = b.BorrowerID
                        INNER JOIN LoanProduct lp ON l.LoanProductID = lp.LoanProductID
                        WHERE  l.LoanID = @ID", conn);

                    cmd.Parameters.AddWithValue("@ID", loanID);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];

            Form dlg = new Form();
            dlg.Text = "Loan Details — " + dgvLoans.CurrentRow.Cells["LoanRef"].Value;
            dlg.Size = new Size(420, 520);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 360;

            AddReadOnly(dlg, "Borrower", row["Borrower"].ToString(), ref ly);
            AddReadOnly(dlg, "Product", row["ProductName"].ToString(), ref ly);
            AddReadOnly(dlg, "Loan Amount", "₱" + Convert.ToDecimal(row["LoanAmount"]).ToString("N2"), ref ly);
            AddReadOnly(dlg, "Term", row["TermMonths"] + " months", ref ly);
            AddReadOnly(dlg, "Interest Rate", row["InterestRate"] + "%/mo", ref ly);
            AddReadOnly(dlg, "Monthly Due", "₱" + Convert.ToDecimal(row["MonthlyDue"]).ToString("N2"), ref ly);
            AddReadOnly(dlg, "Purpose", row["Purpose"].ToString(), ref ly);
            AddReadOnly(dlg, "Status", row["Status"].ToString(), ref ly);
            AddReadOnly(dlg, "Date Filed", Convert.ToDateTime(row["DateFiled"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["DateApproved"] != DBNull.Value)
                AddReadOnly(dlg, "Date Approved",
                    Convert.ToDateTime(row["DateApproved"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["DateDisbursed"] != DBNull.Value)
                AddReadOnly(dlg, "Date Disbursed",
                    Convert.ToDateTime(row["DateDisbursed"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["MaturityDate"] != DBNull.Value)
                AddReadOnly(dlg, "Maturity Date",
                    Convert.ToDateTime(row["MaturityDate"]).ToString("MMM dd, yyyy"), ref ly);

            if (row["RemainingBalance"] != DBNull.Value)
                AddReadOnly(dlg, "Remaining Balance",
                    "₱" + Convert.ToDecimal(row["RemainingBalance"]).ToString("N2"), ref ly);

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