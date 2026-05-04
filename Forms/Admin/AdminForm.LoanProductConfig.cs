using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadLoanProductConfig()
        {
            AddPageTitle("Loan Product Configuration",
                "View loan products available for your branch.");

            Label[] cardValueLabels = BuildSummaryCards(
                new[] { "Total Products", "Active Products", "Avg Interest" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnExport = MakeToolbarButton("Export", 10, Color.FromArgb(16, 185, 129));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search products...";

            toolbar.Controls.AddRange(new Control[] { btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.Columns.Add("LoanProductID", "Product ID");
            dgv.Columns.Add("ProductName", "Product Name");
            dgv.Columns.Add("Tier", "Tier");
            dgv.Columns.Add("MinAmount", "Min Amount (₱)");
            dgv.Columns.Add("MaxAmount", "Max Amount (₱)");
            dgv.Columns.Add("InterestRate", "Interest Rate");
            dgv.Columns.Add("MinTerm", "Min Term");
            dgv.Columns.Add("MaxTerm", "Max Term");
            dgv.Columns.Add("Penalty", "Penalty Rate");
            dgv.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgv);

            WirePlaceholderSearch(txtSearch, "Search products...",
                () => FilterGrid(dgv, txtSearch.Text));

            RefreshLoanGrid(dgv, cardValueLabels);
        }

        private void RefreshLoanGrid(DataGridView dgv, Label[] cardLabels)
        {
            if (dgv == null) return;
            dgv.Rows.Clear();

            int total = 0, active = 0;
            double totalRate = 0; int rateCount = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // ── Get tier from MSME via UserMSME junction table ────────────
                    string userTier = "";
                    using (SqlCommand tierCmd = new SqlCommand(@"
                        SELECT m.Tier
                        FROM   MSME m
                        INNER JOIN UserMSME um ON um.MSMEID = m.MSMEID
                        WHERE  um.UserID = @UID", conn))
                    {
                        tierCmd.Parameters.AddWithValue("@UID", Program.LoggedInUserID);
                        object result = tierCmd.ExecuteScalar();
                        userTier = result?.ToString() ?? "";
                    }

                    if (string.IsNullOrEmpty(userTier))
                    {
                        ShowDbError(new Exception("No MSME tier found for this account."));
                        return;
                    }

                    // ── Load loan products matching the MSME's tier ───────────────
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT LoanProductID, ProductName, Tier,
                               MinAmount, MaxAmount, InterestRate,
                               MinTermMonths, MaxTermMonths, PenaltyRate, Status
                        FROM   LoanProduct
                        WHERE  Tier = @Tier
                        ORDER  BY LoanProductID", conn))
                    {
                        cmd.Parameters.AddWithValue("@Tier", userTier);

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
                            }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (cardLabels != null)
            {
                cardLabels[0].Text = total.ToString();
                cardLabels[1].Text = active.ToString();
                cardLabels[2].Text = rateCount > 0
                    ? (totalRate / rateCount).ToString("F1") + "%" : "—";
            }
        }
    }
}