using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private DataGridView dgvBorrowers;
        private TextBox txtBorrowerSearch;
        private Label[] borrowerCardLabels;

        // ═══════════════════════════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadBorrowerManagement()
        {
            AddPageTitle("Borrower Management",
                "Manage borrower profiles, KYC documents, and credit history.");

            borrowerCardLabels = BuildSummaryCards(
                new[] { "Total Borrowers", "Active Borrowers", "New This Month", "Blacklisted" },
                new[]
                {
                    Color.FromArgb(37,  99,  235),
                    Color.FromArgb(16,  185, 129),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(239, 68,  68)
                }, 85);

            // ── Toolbar ───────────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnView = MakeToolbarButton("View Profile", 120, Color.FromArgb(99, 102, 241));
            Button btnEdit = MakeToolbarButton("Edit", 225, Color.FromArgb(245, 158, 11));
            Button btnBlacklist = MakeToolbarButton("Blacklist", 310, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 400, Color.FromArgb(107, 114, 128));

            txtBorrowerSearch = new TextBox();
            txtBorrowerSearch.Size = new Size(200, 28);
            txtBorrowerSearch.Location = new Point(860, 8);
            txtBorrowerSearch.Font = new Font("Segoe UI", 9);
            txtBorrowerSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[]
            {
                btnAdd, btnView, btnEdit, btnBlacklist, btnExport, txtBorrowerSearch
            });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────────────
            dgvBorrowers = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgvBorrowers.Columns.Add("BorrowerID", "Borrower ID");
            dgvBorrowers.Columns.Add("Name", "Full Name");
            dgvBorrowers.Columns.Add("Type", "Borrower Type");
            dgvBorrowers.Columns.Add("Contact", "Contact No.");
            dgvBorrowers.Columns.Add("Address", "Address");
            dgvBorrowers.Columns.Add("ActiveLoans", "Active Loans");
            dgvBorrowers.Columns.Add("Exposure", "Total Exposure (₱)");
            dgvBorrowers.Columns.Add("CreditScore", "Credit Score");
            dgvBorrowers.Columns.Add("RiskLevel", "Risk Level");
            dgvBorrowers.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvBorrowers);

            // ── Wire buttons ──────────────────────────────────────────────────────
            btnAdd.Click += (s, e) => OpenBorrowerDialog("Add Borrower", null);
            btnEdit.Click += (s, e) => OpenEditBorrowerDialog();
            btnView.Click += (s, e) => OpenBorrowerProfileDialog();
            btnBlacklist.Click += (s, e) => BlacklistSelectedBorrower();
            btnExport.Click += (s, e) => ExportGrid(dgvBorrowers, "Borrowers");

            WirePlaceholderSearch(txtBorrowerSearch, "Search borrowers...",
                () => FilterGrid(dgvBorrowers, txtBorrowerSearch.Text));

            RefreshBorrowerGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshBorrowerGrid()
        {
            if (dgvBorrowers == null) return;
            dgvBorrowers.Rows.Clear();

            int total = 0, active = 0, newThisMonth = 0, blacklisted = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    const string q = @"
                        SELECT
                            b.BorrowerID,
                            b.FirstName + ' ' + b.LastName          AS FullName,
                            b.BorrowerType,
                            b.ContactNo,
                            b.Address,
                            COUNT(CASE WHEN l.Status = 'Active' THEN 1 END) AS ActiveLoans,
                            ISNULL(SUM(CASE WHEN l.Status = 'Active'
                                THEN l.LoanAmount ELSE 0 END), 0)   AS Exposure,
                            ISNULL(b.CreditScore, 600)              AS CreditScore,
                            b.Status,
                            b.CreatedAt
                        FROM  Borrowers b
                        LEFT JOIN Loans l
                               ON b.BorrowerID = l.BorrowerID
                              AND l.MSMEID     = @MID
                        WHERE b.MSMEID = @MID
                        GROUP BY
                            b.BorrowerID, b.FirstName, b.LastName,
                            b.BorrowerType, b.ContactNo, b.Address,
                            b.CreditScore, b.Status, b.CreatedAt
                        ORDER BY b.BorrowerID DESC";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int credit = Convert.ToInt32(r["CreditScore"]);
                                decimal exposure = Convert.ToDecimal(r["Exposure"]);
                                string status = r["Status"].ToString();

                                string risk =
                                    (credit < 500 || exposure > 50000) ? "HIGH" :
                                    (credit < 650 || exposure > 20000) ? "MEDIUM" : "LOW";

                                DateTime created = r["CreatedAt"] == DBNull.Value
                                    ? DateTime.MinValue
                                    : Convert.ToDateTime(r["CreatedAt"]);

                                if (created.Month == DateTime.Today.Month &&
                                    created.Year == DateTime.Today.Year)
                                    newThisMonth++;

                                if (status == "Active") active++;
                                if (status == "Blacklisted") blacklisted++;

                                dgvBorrowers.Rows.Add(
                                    "BRW-" + r["BorrowerID"].ToString().PadLeft(3, '0'),
                                    r["FullName"].ToString(),
                                    r["BorrowerType"].ToString(),
                                    r["ContactNo"].ToString(),
                                    r["Address"].ToString(),
                                    r["ActiveLoans"].ToString(),
                                    exposure.ToString("N2"),
                                    credit,
                                    risk,
                                    status
                                );

                                total++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            borrowerCardLabels[0].Text = total.ToString();
            borrowerCardLabels[1].Text = active.ToString();
            borrowerCardLabels[2].Text = newThisMonth.ToString();
            borrowerCardLabels[3].Text = blacklisted.ToString();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // ADD / EDIT DIALOG
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenBorrowerDialog(string title, int? id)
        {
            string fn = "", ln = "", type = "Individual",
                   contact = "", address = "", status = "Active";
            int credit = 600;

            if (id.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT * FROM Borrowers WHERE BorrowerID=@ID AND MSMEID=@MID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", id.Value);
                            cmd.Parameters.AddWithValue("@MID", userMSMEID);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    fn = r["FirstName"].ToString();
                                    ln = r["LastName"].ToString();
                                    type = r["BorrowerType"].ToString();
                                    contact = r["ContactNo"].ToString();
                                    address = r["Address"].ToString();
                                    status = r["Status"].ToString();
                                    credit = r["CreditScore"] == DBNull.Value
                                                ? 600 : Convert.ToInt32(r["CreditScore"]);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return; }
            }

            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(440, 560);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.BackColor = Color.FromArgb(245, 245, 245);

            int ly = 20;
            var txtFN = DlgAddField(dlg, "First Name", ref ly, 380, fn);
            var txtLN = DlgAddField(dlg, "Last Name", ref ly, 380, ln);
            var cmbType = DlgAddCombo(dlg, "Type", ref ly, 380,
                                new[] { "Individual", "Business" }, type);
            var txtContact = DlgAddField(dlg, "Contact", ref ly, 380, contact);
            var txtAddress = DlgAddField(dlg, "Address", ref ly, 380, address);
            var txtCredit = DlgAddField(dlg, "Credit Score (300–850)", ref ly, 380, credit.ToString());
            var cmbStatus = DlgAddCombo(dlg, "Status", ref ly, 380,
                                new[] { "Active", "Inactive" }, status);

            DlgAddSaveCancel(dlg, title, ly, (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFN.Text) ||
                    string.IsNullOrWhiteSpace(txtLN.Text))
                {
                    MessageBox.Show("First Name and Last Name are required.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtCredit.Text, out int cs) || cs < 300 || cs > 850)
                {
                    MessageBox.Show("Credit Score must be a number between 300 and 850.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        if (!id.HasValue)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO Borrowers
                                    (MSMEID, FirstName, LastName, BorrowerType,
                                     ContactNo, Address, CreditScore, Status, CreatedAt)
                                VALUES
                                    (@MID, @FN, @LN, @T, @C, @A, @CS, @S, GETDATE())", conn))
                            {
                                cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                cmd.Parameters.AddWithValue("@FN", txtFN.Text.Trim());
                                cmd.Parameters.AddWithValue("@LN", txtLN.Text.Trim());
                                cmd.Parameters.AddWithValue("@T", cmbType.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@C", txtContact.Text.Trim());
                                cmd.Parameters.AddWithValue("@A", txtAddress.Text.Trim());
                                cmd.Parameters.AddWithValue("@CS", cs);
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE Borrowers SET
                                    FirstName   = @FN,
                                    LastName    = @LN,
                                    BorrowerType = @T,
                                    ContactNo   = @C,
                                    Address     = @A,
                                    CreditScore = @CS,
                                    Status      = @S
                                WHERE BorrowerID = @ID AND MSMEID = @MID", conn))
                            {
                                cmd.Parameters.AddWithValue("@ID", id.Value);
                                cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                cmd.Parameters.AddWithValue("@FN", txtFN.Text.Trim());
                                cmd.Parameters.AddWithValue("@LN", txtLN.Text.Trim());
                                cmd.Parameters.AddWithValue("@T", cmbType.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@C", txtContact.Text.Trim());
                                cmd.Parameters.AddWithValue("@A", txtAddress.Text.Trim());
                                cmd.Parameters.AddWithValue("@CS", cs);
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    dlg.Close();
                    RefreshBorrowerGrid();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog(this);
        }

        private void OpenEditBorrowerDialog()
        {
            if (dgvBorrowers.CurrentRow == null)
            {
                ShowSelectWarning("a borrower to edit");
                return;
            }

            string raw = dgvBorrowers.CurrentRow.Cells["BorrowerID"].Value.ToString();
            if (int.TryParse(raw.Replace("BRW-", ""), out int id))
                OpenBorrowerDialog("Edit Borrower", id);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // BLACKLIST  (Manager-only action)
        // ═══════════════════════════════════════════════════════════════════════════

        private void BlacklistSelectedBorrower()
        {
            if (dgvBorrowers.CurrentRow == null)
            {
                ShowSelectWarning("a borrower to blacklist");
                return;
            }

            string name = dgvBorrowers.CurrentRow.Cells["Name"].Value.ToString();
            string status = dgvBorrowers.CurrentRow.Cells["Status"].Value.ToString();

            if (status == "Blacklisted")
            {
                // Offer to lift the blacklist
                var lift = MessageBox.Show(
                    $"{name} is already blacklisted.\n\nDo you want to restore this borrower to Active?",
                    "Lift Blacklist", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (lift != DialogResult.Yes) return;

                SetBorrowerStatus(dgvBorrowers.CurrentRow, "Active");
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to blacklist {name}?\n\n" +
                "This will prevent them from receiving new loans.",
                "Confirm Blacklist", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            SetBorrowerStatus(dgvBorrowers.CurrentRow, "Blacklisted");
        }

        private void SetBorrowerStatus(DataGridViewRow row, string newStatus)
        {
            string raw = row.Cells["BorrowerID"].Value.ToString();
            if (!int.TryParse(raw.Replace("BRW-", ""), out int id)) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Borrowers SET Status = @S WHERE BorrowerID = @ID AND MSMEID = @MID",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@S", newStatus);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.ExecuteNonQuery();
                    }
                }

                RefreshBorrowerGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // VIEW PROFILE
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenBorrowerProfileDialog()
        {
            if (dgvBorrowers.CurrentRow == null)
            {
                ShowSelectWarning("a borrower to view");
                return;
            }

            string raw = dgvBorrowers.CurrentRow.Cells["BorrowerID"].Value.ToString();
            if (!int.TryParse(raw.Replace("BRW-", ""), out int id)) return;

            DataTable dtLoans = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT
                            l.LoanID                                    AS [Loan ID],
                            lp.ProductName                              AS [Product],
                            l.LoanAmount                                AS [Amount],
                            l.RemainingBalance                          AS [Balance],
                            l.TotalPaid                                 AS [Paid],
                            l.Status                                    AS [Status],
                            l.DateFiled                                 AS [Filed],
                            l.MaturityDate                              AS [Maturity]
                        FROM  Loans l
                        JOIN  LoanProduct lp ON lp.LoanProductID = l.LoanProductID
                        WHERE l.BorrowerID = @ID AND l.MSMEID = @MID
                        ORDER BY l.DateFiled DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dtLoans);
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); return; }

            // ── Build profile modal ────────────────────────────────────────────────
            string name = dgvBorrowers.CurrentRow.Cells["Name"].Value.ToString();
            string type = dgvBorrowers.CurrentRow.Cells["Type"].Value.ToString();
            string contact = dgvBorrowers.CurrentRow.Cells["Contact"].Value.ToString();
            string address = dgvBorrowers.CurrentRow.Cells["Address"].Value.ToString();
            string creditScore = dgvBorrowers.CurrentRow.Cells["CreditScore"].Value.ToString();
            string risk = dgvBorrowers.CurrentRow.Cells["RiskLevel"].Value.ToString();
            string status = dgvBorrowers.CurrentRow.Cells["Status"].Value.ToString();

            Form profile = new Form();
            profile.Text = "Borrower Profile  —  " + name;
            profile.Size = new Size(900, 560);
            profile.StartPosition = FormStartPosition.CenterParent;
            profile.BackColor = Color.FromArgb(245, 245, 245);
            profile.Font = new Font("Segoe UI", 9);

            // Header card
            Panel hdr = new Panel();
            hdr.Size = new Size(860, 80);
            hdr.Location = new Point(20, 16);
            hdr.BackColor = Color.White;

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(37, 99, 235);
            lblName.AutoSize = true;
            lblName.Location = new Point(16, 12);

            Label lblMeta = new Label();
            lblMeta.Text =
                type + "  |  " + contact + "  |  " + address +
                "  |  Credit Score: " + creditScore +
                "  |  Risk: " + risk +
                "  |  Status: " + status;
            lblMeta.Font = new Font("Segoe UI", 8);
            lblMeta.ForeColor = Color.FromArgb(100, 100, 100);
            lblMeta.AutoSize = true;
            lblMeta.Location = new Point(16, 44);

            hdr.Controls.Add(lblName);
            hdr.Controls.Add(lblMeta);

            // Loan history grid
            Label lblLoans = new Label();
            lblLoans.Text = "Loan History";
            lblLoans.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblLoans.ForeColor = Color.FromArgb(45, 45, 45);
            lblLoans.AutoSize = true;
            lblLoans.Location = new Point(20, 110);

            DataGridView dgvLoans = BuildDataGrid(new Point(20, 134), new Size(856, 360));
            dgvLoans.DataSource = dtLoans;

            profile.Controls.Add(hdr);
            profile.Controls.Add(lblLoans);
            profile.Controls.Add(dgvLoans);
            profile.ShowDialog(this);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════════════════════════════════════

        private void ShowSelectWarning(string subject)
        {
            MessageBox.Show($"Please select {subject} first.",
                "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}