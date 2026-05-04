using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class SuperAdminForm
    {
        // ═══════════════════════════════════════════════════════════════════════════
        // LOAN PRODUCT CONFIGURATION
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadLoanProductConfig()
        {
            AddPageTitle("Loan Product Configuration",
                "Define and manage loan products, interest rates, and terms.");

            Label[] cardLabels = BuildSummaryCards(
                new[] { "Total Products", "Active Products", "Inactive", "Avg Interest" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(107, 114, 128),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Product", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDeactivate = MakeToolbarButton("Deactivate", 200, Color.FromArgb(107, 114, 128));
            btnDeactivate.Size = new Size(90, 30);

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search products...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgvLoan = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgvLoan.Columns.Add("LoanProductID", "Loan Product ID");
            dgvLoan.Columns.Add("ProductName", "Product Name");
            dgvLoan.Columns.Add("Tier", "Tier");
            dgvLoan.Columns.Add("MinAmount", "Min Amount (₱)");
            dgvLoan.Columns.Add("MaxAmount", "Max Amount (₱)");
            dgvLoan.Columns.Add("Interest", "Interest Rate");
            dgvLoan.Columns.Add("MinTerm", "Min Term");
            dgvLoan.Columns.Add("MaxTerm", "Max Term");
            dgvLoan.Columns.Add("Penalty", "Penalty Rate");
            dgvLoan.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgvLoan);

            btnAdd.Click += (s, e) => { if (OpenLoanProductDialog(null, dgvLoan)) RefreshLoanGrid(dgvLoan, cardLabels); };
            btnEdit.Click += (s, e) => { if (OpenEditLoanDialog(dgvLoan)) RefreshLoanGrid(dgvLoan, cardLabels); };
            btnDeactivate.Click += (s, e) => ToggleLoanProductStatus(dgvLoan, cardLabels);

            WirePlaceholderSearch(txtSearch, "Search products...",
                () => FilterGrid(dgvLoan, txtSearch.Text));

            RefreshLoanGrid(dgvLoan, cardLabels);
        }

        private void RefreshLoanGrid(DataGridView dgv, Label[] cardLabels)
        {
            if (dgv == null) return;
            dgv.Rows.Clear();
            int total = 0, active = 0, inactive = 0;
            double totalRate = 0; int rateCount = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string q = @"
                        SELECT LoanProductID, ProductName, Tier,
                               MinAmount, MaxAmount, InterestRate,
                               MinTermMonths, MaxTermMonths, PenaltyRate, Status
                        FROM   LoanProduct
                        ORDER  BY Tier, LoanProductID";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            string status = r["Status"].ToString();
                            double rate = Convert.ToDouble(r["InterestRate"]);
                            dgv.Rows.Add(
                                "PRD-" + r["LoanProductID"].ToString().PadLeft(3, '0'),
                                r["ProductName"].ToString(),
                                r["Tier"].ToString(),
                                string.Format("{0:N2}", r["MinAmount"]),
                                string.Format("{0:N2}", r["MaxAmount"]),
                                rate.ToString("F1") + "%/mo",
                                r["MinTermMonths"] + " mos",
                                r["MaxTermMonths"] + " mos",
                                Convert.ToDouble(r["PenaltyRate"]).ToString("F1") + "%",
                                status);
                            total++;
                            if (status == "Active") { active++; totalRate += rate; rateCount++; }
                            else inactive++;
                        }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (cardLabels != null)
            {
                cardLabels[0].Text = total.ToString();
                cardLabels[1].Text = active.ToString();
                cardLabels[2].Text = inactive.ToString();
                cardLabels[3].Text = rateCount > 0
                    ? (totalRate / rateCount).ToString("F1") + "%" : "—";
            }
        }

        private bool OpenEditLoanDialog(DataGridView dgv)
        {
            if (dgv == null || dgv.CurrentRow == null)
            { ShowSelectWarning("a product to edit"); return false; }
            int id = int.Parse(dgv.CurrentRow.Cells["LoanProductID"].Value
                .ToString().Replace("PRD-", ""));
            return OpenLoanProductDialog(id, dgv);
        }

        private bool OpenLoanProductDialog(int? editID, DataGridView dgv)
        {
            string prefName = "", prefTier = "Micro", prefStatus = "Active";
            decimal prefMin = 0, prefMax = 0, prefRate = 0, prefPenalty = 0;
            int prefMinTerm = 0, prefMaxTerm = 0;

            if (editID.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT * FROM LoanProduct WHERE LoanProductID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", editID.Value);
                            using (SqlDataReader r = cmd.ExecuteReader())
                                if (r.Read())
                                {
                                    prefName = r["ProductName"].ToString();
                                    prefTier = r["Tier"].ToString();
                                    prefMin = Convert.ToDecimal(r["MinAmount"]);
                                    prefMax = Convert.ToDecimal(r["MaxAmount"]);
                                    prefRate = Convert.ToDecimal(r["InterestRate"]);
                                    prefMinTerm = Convert.ToInt32(r["MinTermMonths"]);
                                    prefMaxTerm = Convert.ToInt32(r["MaxTermMonths"]);
                                    prefPenalty = Convert.ToDecimal(r["PenaltyRate"]);
                                    prefStatus = r["Status"].ToString();
                                }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return false; }
            }

            Form dlg = new Form();
            dlg.Text = editID.HasValue ? "Edit Loan Product" : "Add Loan Product";
            dlg.Size = new Size(440, 650);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 380;
            var txtName = DlgAddField(dlg, "Product Name", ref ly, lw, prefName);
            var cmbTier = DlgAddCombo(dlg, "Tier", ref ly, lw,
                new[] { "Micro", "Small", "Medium" }, prefTier);
            var txtMin = DlgAddField(dlg, "Min Amount (₱)", ref ly, lw, prefMin > 0 ? prefMin.ToString() : "");
            var txtMax = DlgAddField(dlg, "Max Amount (₱)", ref ly, lw, prefMax > 0 ? prefMax.ToString() : "");
            var txtRate = DlgAddField(dlg, "Interest Rate (%/mo)", ref ly, lw, prefRate > 0 ? prefRate.ToString() : "");
            var txtMinTerm = DlgAddField(dlg, "Min Term (months)", ref ly, lw, prefMinTerm > 0 ? prefMinTerm.ToString() : "");
            var txtMaxTerm = DlgAddField(dlg, "Max Term (months)", ref ly, lw, prefMaxTerm > 0 ? prefMaxTerm.ToString() : "");
            var txtPenalty = DlgAddField(dlg, "Penalty Rate (%)", ref ly, lw, prefPenalty > 0 ? prefPenalty.ToString() : "");
            var cmbStatus = DlgAddCombo(dlg, "Status", ref ly, lw,
                new[] { "Active", "Inactive" }, prefStatus);

            bool saved = false;
            DlgAddSaveCancel(dlg, editID.HasValue ? "Save Changes" : "Create Product", ly, (s, e) =>
            {
                if (!decimal.TryParse(txtMin.Text, out decimal min) ||
                    !decimal.TryParse(txtMax.Text, out decimal max) ||
                    !decimal.TryParse(txtRate.Text, out decimal rate) ||
                    !int.TryParse(txtMinTerm.Text, out int minT) ||
                    !int.TryParse(txtMaxTerm.Text, out int maxT) ||
                    !decimal.TryParse(txtPenalty.Text, out decimal pen) ||
                    string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please fill all fields with valid values.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        if (!editID.HasValue)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO LoanProduct
                                (ProductName, Tier, MinAmount, MaxAmount,
                                 InterestRate, MinTermMonths, MaxTermMonths,
                                 PenaltyRate, Status, CreatedByUserID, CreatedAt)
                            VALUES
                                (@N, @T, @Mn, @Mx,
                                 @R, @Mt, @XT,
                                 @P, @S, @CBy, GETDATE())", conn))
                            {
                                cmd.Parameters.AddWithValue("@N", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@T", cmbTier.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@Mn", min);
                                cmd.Parameters.AddWithValue("@Mx", max);
                                cmd.Parameters.AddWithValue("@R", rate);
                                cmd.Parameters.AddWithValue("@Mt", minT);
                                cmd.Parameters.AddWithValue("@XT", maxT);
                                cmd.Parameters.AddWithValue("@P", pen);
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@CBy", Program.LoggedInUserID);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Product created!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE LoanProduct SET
                                    ProductName     = @N,
                                    Tier            = @T,
                                    MinAmount       = @Mn,
                                    MaxAmount       = @Mx,
                                    InterestRate    = @R,
                                    MinTermMonths   = @Mt,
                                    MaxTermMonths   = @XT,
                                    PenaltyRate     = @P,
                                    Status          = @S,
                                    UpdatedByUserID = @UBy,
                                    UpdatedAt       = GETDATE()
                                WHERE LoanProductID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@N", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@T", cmbTier.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@Mn", min);
                                cmd.Parameters.AddWithValue("@Mx", max);
                                cmd.Parameters.AddWithValue("@R", rate);
                                cmd.Parameters.AddWithValue("@Mt", minT);
                                cmd.Parameters.AddWithValue("@XT", maxT);
                                cmd.Parameters.AddWithValue("@P", pen);
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@UBy", Program.LoggedInUserID);
                                cmd.Parameters.AddWithValue("@ID", editID.Value);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Product updated!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    saved = true;
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
            return saved;
        }

        private void ToggleLoanProductStatus(DataGridView dgv, Label[] cardLabels)
        {
            if (dgv == null || dgv.CurrentRow == null)
            { ShowSelectWarning("a product to deactivate/activate"); return; }

            int id = int.Parse(dgv.CurrentRow.Cells["LoanProductID"].Value
                                 .ToString().Replace("PRD-", ""));
            string name = dgv.CurrentRow.Cells["ProductName"].Value.ToString();
            string current = dgv.CurrentRow.Cells["Status"].Value.ToString();
            string next = current == "Active" ? "Inactive" : "Active";

            if (MessageBox.Show($"Set \"{name}\" to {next}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE LoanProduct SET Status = @S WHERE LoanProductID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", next);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshLoanGrid(dgv, cardLabels);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }
    }
}