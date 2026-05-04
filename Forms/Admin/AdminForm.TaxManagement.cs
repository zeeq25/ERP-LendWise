using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadTaxManagement()
        {
            AddPageTitle("Tax Management",
                "Manage tax filings, computations, and compliance records.");

            BuildSummaryCards(
                new[] { "Tax Due This Month", "Tax Paid YTD", "Pending Filings", "Next Filing Due" },
                new[] {
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(37, 99, 235)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ New Filing", 10, Color.FromArgb(37, 99, 235));
            Button btnMark = MakeToolbarButton("Mark Filed", 120, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 210, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search filings...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnMark, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("FilingID", "Filing #");
            dgv.Columns.Add("TaxType", "Tax Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("DueDate", "Due Date");
            dgv.Columns.Add("TaxBase", "Tax Base (₱)");
            dgv.Columns.Add("TaxDue", "Tax Due (₱)");
            dgv.Columns.Add("Penalty", "Penalty (₱)");
            dgv.Columns.Add("TotalDue", "Total Due (₱)");
            dgv.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgv);

            // TODO: Load from DB scoped to userMSMEID
        }
    }
}