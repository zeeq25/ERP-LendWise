using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadGeneralLedger()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "General Ledger";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "View and manage chart of accounts and journal entries.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Accounts", Value = "48",     Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Debits",   Value = "₱ 8.2M", Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Total Credits",  Value = "₱ 7.9M", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Net Balance",    Value = "₱ 320K", Color = Color.FromArgb(245, 158, 11) },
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

            Button btnNew = MakeToolbarButton("+ Journal Entry", 10, Color.FromArgb(37, 99, 235));
            Button btnPost = MakeToolbarButton("Post", 130, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 210, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search entries...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnPost, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("JENo", "JE #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("AccountCode", "Account Code");
            dgv.Columns.Add("AccountName", "Account Name");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Debit", "Debit (₱)");
            dgv.Columns.Add("Credit", "Credit (₱)");
            dgv.Columns.Add("Balance", "Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("JE-2025-001", "Jan 05, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-001", "25,000.00", "0.00", "25,000.00", "Posted");
            dgv.Rows.Add("JE-2025-001", "Jan 05, 2025", "1200", "Loans Receivable", "Loan disbursement – LN-2025-001", "0.00", "25,000.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-002", "Jan 06, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-002", "10,000.00", "0.00", "10,000.00", "Posted");
            dgv.Rows.Add("JE-2025-003", "Jan 11, 2025", "1010", "Cash on Hand", "Loan disbursement – LN-2025-004", "40,000.00", "0.00", "40,000.00", "Posted");
            dgv.Rows.Add("JE-2025-004", "Jan 12, 2025", "4010", "Interest Income", "Interest collected – LN-2024-098", "0.00", "5,040.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-005", "Jan 13, 2025", "2010", "Accounts Payable", "Supplier payment – Office supplies", "0.00", "12,500.00", "—", "Posted");
            dgv.Rows.Add("JE-2025-006", "Jan 14, 2025", "5010", "Operating Expenses", "Utilities – January 2025", "8,200.00", "0.00", "8,200.00", "Draft");
            dgv.Rows.Add("JE-2025-007", "Jan 15, 2025", "1010", "Cash on Hand", "Collection – LN-2025-001 payment", "0.00", "3,125.00", "—", "Draft");

            contentPanel.Controls.Add(dgv);
        }
    }
}