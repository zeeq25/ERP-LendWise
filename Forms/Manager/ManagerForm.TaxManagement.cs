using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadTaxManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Tax Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage tax filings, computations, and compliance records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Tax Due This Month", Value = "₱ 48,200",  Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Tax Paid YTD",       Value = "₱ 320,500", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Pending Filings",    Value = "3",          Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Next Filing Due",    Value = "Jan 25",     Color = Color.FromArgb(37, 99, 235)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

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

            dgv.Rows.Add("TAX-2025-001", "Income Tax (CIT)", "Q4 2024", "Apr 15, 2025", "2,400,000.00", "720,000.00", "0.00", "720,000.00", "Pending");
            dgv.Rows.Add("TAX-2025-002", "VAT", "Dec 2024", "Jan 20, 2025", "820,000.00", "98,400.00", "0.00", "98,400.00", "Filed");
            dgv.Rows.Add("TAX-2025-003", "Withholding Tax", "Dec 2024", "Jan 10, 2025", "185,000.00", "18,500.00", "0.00", "18,500.00", "Filed");
            dgv.Rows.Add("TAX-2025-004", "DST", "Jan 2025", "Jan 25, 2025", "450,000.00", "4,500.00", "0.00", "4,500.00", "Pending");
            dgv.Rows.Add("TAX-2025-005", "VAT", "Jan 2025", "Feb 20, 2025", "—", "—", "0.00", "—", "Upcoming");
            dgv.Rows.Add("TAX-2025-006", "Withholding Tax", "Jan 2025", "Feb 10, 2025", "—", "—", "0.00", "—", "Upcoming");
            dgv.Rows.Add("TAX-2024-012", "VAT", "Nov 2024", "Dec 20, 2024", "760,000.00", "91,200.00", "2,280.00", "93,480.00", "Filed Late");
            dgv.Rows.Add("TAX-2024-011", "Withholding Tax", "Nov 2024", "Dec 10, 2024", "170,000.00", "17,000.00", "0.00", "17,000.00", "Filed");

            contentPanel.Controls.Add(dgv);
        }
    }
}