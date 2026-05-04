using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class EmployeeForm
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
                "Manage borrower profiles and credit scoring system.");

            borrowerCardLabels = BuildSummaryCards(
                new[] { "Total Borrowers", "Active Borrowers", "New This Month", "High Risk" },
                new[]
                {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(239, 68, 68)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnView = MakeToolbarButton("View Profile", 120, Color.FromArgb(99, 102, 241));
            Button btnEdit = MakeToolbarButton("Edit", 225, Color.FromArgb(245, 158, 11));
            Button btnExport = MakeToolbarButton("Export", 310, Color.FromArgb(107, 114, 128));

            txtBorrowerSearch = new TextBox();
            txtBorrowerSearch.Size = new Size(200, 28);
            txtBorrowerSearch.Location = new Point(860, 8);
            txtBorrowerSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[]
            {
                btnAdd, btnView, btnEdit, btnExport, txtBorrowerSearch
            });

            contentPanel.Controls.Add(toolbar);

            dgvBorrowers = BuildDataGrid(new Point(30, 235), new Size(1080, 430));

            dgvBorrowers.Columns.Add("BorrowerID", "Borrower ID");
            dgvBorrowers.Columns.Add("Name", "Full Name");
            dgvBorrowers.Columns.Add("Type", "Borrower Type");
            dgvBorrowers.Columns.Add("Contact", "Contact");
            dgvBorrowers.Columns.Add("Address", "Address");
            dgvBorrowers.Columns.Add("ActiveLoans", "Active Loans");
            dgvBorrowers.Columns.Add("Exposure", "Total Exposure (₱)");
            dgvBorrowers.Columns.Add("CreditScore", "Credit Score");
            dgvBorrowers.Columns.Add("RiskLevel", "Risk Level");
            dgvBorrowers.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvBorrowers);

            btnAdd.Click += (s, e) => OpenBorrowerDialog("Add Borrower", null);
            btnEdit.Click += (s, e) => OpenEditBorrowerDialog();
            btnView.Click += (s, e) => OpenBorrowerProfileDialog();

            WirePlaceholderSearch(txtBorrowerSearch, "Search borrowers...",
                () => FilterGrid(dgvBorrowers, txtBorrowerSearch.Text));

            RefreshBorrowerGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH (WITH CREDIT SCORE + RISK ENGINE)
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshBorrowerGrid()
        {
            if (dgvBorrowers == null) return;
            dgvBorrowers.Rows.Clear();

            int total = 0, active = 0, newThisMonth = 0, highRisk = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    string q = @"
                        SELECT
                            b.BorrowerID,
                            b.FirstName + ' ' + b.LastName AS FullName,
                            b.BorrowerType,
                            b.ContactNo,
                            b.Address,
                            COUNT(CASE WHEN l.Status = 'Active' THEN 1 END) AS ActiveLoans,
                            ISNULL(SUM(CASE WHEN l.Status = 'Active'
                                THEN l.LoanAmount ELSE 0 END), 0) AS Exposure,
                            ISNULL(b.CreditScore, 600) AS CreditScore,
                            b.Status,
                            b.CreatedAt
                        FROM Borrowers b
                        LEFT JOIN Loans l
                            ON b.BorrowerID = l.BorrowerID
                            AND l.MSMEID = @MID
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

                                string risk =
                                    (credit < 500 || exposure > 50000) ? "HIGH" :
                                    (credit < 650 || exposure > 20000) ? "MEDIUM" :
                                    "LOW";

                                if (risk == "HIGH") highRisk++;

                                DateTime created = r["CreatedAt"] == DBNull.Value
                                    ? DateTime.MinValue
                                    : Convert.ToDateTime(r["CreatedAt"]);

                                if (created.Month == DateTime.Today.Month &&
                                    created.Year == DateTime.Today.Year)
                                    newThisMonth++;

                                if (r["Status"].ToString() == "Active")
                                    active++;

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
                                    r["Status"].ToString()
                                );

                                total++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }

            borrowerCardLabels[0].Text = total.ToString();
            borrowerCardLabels[1].Text = active.ToString();
            borrowerCardLabels[2].Text = newThisMonth.ToString();
            borrowerCardLabels[3].Text = highRisk.ToString();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // ADD / EDIT (NOW WITH CREDIT SCORE)
        // ═══════════════════════════════════════════════════════════════════════════

        private void OpenBorrowerDialog(string title, int? id)
        {
            string fn = "", ln = "", type = "Individual",
                   contact = "", address = "", status = "Active";
            int credit = 600;

            if (id.HasValue)
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT * FROM Borrowers
                        WHERE BorrowerID=@ID AND MSMEID=@MID", conn))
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
                                credit = r["CreditScore"] == DBNull.Value ? 600 : Convert.ToInt32(r["CreditScore"]);
                            }
                        }
                    }
                }
            }

            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(440, 560);
            dlg.StartPosition = FormStartPosition.CenterParent;

            int ly = 20;

            var txtFN = DlgAddField(dlg, "First Name", ref ly, 380, fn);
            var txtLN = DlgAddField(dlg, "Last Name", ref ly, 380, ln);
            var cmbType = DlgAddCombo(dlg, "Type", ref ly, 380,
                new[] { "Individual", "Business" }, type);
            var txtContact = DlgAddField(dlg, "Contact", ref ly, 380, contact);
            var txtAddress = DlgAddField(dlg, "Address", ref ly, 380, address);
            var txtCredit = DlgAddField(dlg, "Credit Score (300-850)", ref ly, 380, credit.ToString());
            var cmbStatus = DlgAddCombo(dlg, "Status", ref ly, 380,
                new[] { "Active", "Inactive" }, status);

            DlgAddSaveCancel(dlg, title, ly, (s, e) =>
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    if (!id.HasValue)
                    {
                        SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO Borrowers
                            (MSMEID,FirstName,LastName,BorrowerType,
                             ContactNo,Address,CreditScore,Status,CreatedAt)
                            VALUES
                            (@MID,@FN,@LN,@T,@C,@A,@CS,@S,GETDATE())", conn);

                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.Parameters.AddWithValue("@FN", txtFN.Text);
                        cmd.Parameters.AddWithValue("@LN", txtLN.Text);
                        cmd.Parameters.AddWithValue("@T", cmbType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@C", txtContact.Text);
                        cmd.Parameters.AddWithValue("@A", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@CS", txtCredit.Text);
                        cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        SqlCommand cmd = new SqlCommand(@"
                            UPDATE Borrowers SET
                            FirstName=@FN,LastName=@LN,
                            BorrowerType=@T,ContactNo=@C,
                            Address=@A,CreditScore=@CS,Status=@S
                            WHERE BorrowerID=@ID", conn);

                        cmd.Parameters.AddWithValue("@ID", id.Value);
                        cmd.Parameters.AddWithValue("@FN", txtFN.Text);
                        cmd.Parameters.AddWithValue("@LN", txtLN.Text);
                        cmd.Parameters.AddWithValue("@T", cmbType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@C", txtContact.Text);
                        cmd.Parameters.AddWithValue("@A", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@CS", txtCredit.Text);
                        cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());

                        cmd.ExecuteNonQuery();
                    }
                }

                dlg.Close();
                RefreshBorrowerGrid();
            });

            dlg.ShowDialog();
        }

        private void OpenEditBorrowerDialog()
        {
            if (dgvBorrowers.CurrentRow == null)
            {
                ShowSelectWarning("a borrower to edit");
                return;
            }

            string raw = dgvBorrowers.CurrentRow.Cells["BorrowerID"].Value.ToString();
            int id = int.Parse(raw.Replace("BRW-", ""));
            OpenBorrowerDialog("Edit Borrower", id);
        }

        private void OpenBorrowerProfileDialog()
        {
            MessageBox.Show("Profile ready for next upgrade.");
        }
    }
}