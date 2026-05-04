using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadCashManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Cash Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Monitor cash positions, fund transfers, and bank reconciliation.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Cash on Hand",  Value = "₱ 480,200",   Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Bank Balance",  Value = "₱ 2,140,500", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Cash",    Value = "₱ 2,620,700", Color = Color.FromArgb(99, 102, 241) },
                new { Title = "Cash Out Today",Value = "₱ 75,000",    Color = Color.FromArgb(239, 68, 68)  },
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

            Button btnTransfer = MakeToolbarButton("Fund Transfer", 10, Color.FromArgb(37, 99, 235));
            Button btnReconcile = MakeToolbarButton("Reconcile", 130, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 220, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search transactions...";

            toolbar.Controls.AddRange(new Control[] { btnTransfer, btnReconcile, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("TxnID", "Transaction #");
            dgv.Columns.Add("Date", "Date");
            dgv.Columns.Add("Type", "Type");
            dgv.Columns.Add("Description", "Description");
            dgv.Columns.Add("Bank", "Bank / Account");
            dgv.Columns.Add("CashIn", "Cash In (₱)");
            dgv.Columns.Add("CashOut", "Cash Out (₱)");
            dgv.Columns.Add("Balance", "Running Balance (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("CSH-2025-001", "Jan 05, 2025", "Disbursement", "Loan disbursement – LN-2025-001", "BDO Savings", "0.00", "25,000.00", "2,595,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-002", "Jan 06, 2025", "Disbursement", "Loan disbursement – LN-2025-002", "BDO Savings", "0.00", "10,000.00", "2,585,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-003", "Jan 11, 2025", "Disbursement", "Loan disbursement – LN-2025-004", "BDO Savings", "0.00", "40,000.00", "2,545,700.00", "Posted");
            dgv.Rows.Add("CSH-2025-004", "Jan 12, 2025", "Collection", "Payment received – LN-2025-002", "Cash on Hand", "2,300.00", "0.00", "2,548,000.00", "Posted");
            dgv.Rows.Add("CSH-2025-005", "Jan 13, 2025", "Transfer", "Transfer – Cash on Hand to BDO", "BDO Savings", "50,000.00", "50,000.00", "2,548,000.00", "Posted");
            dgv.Rows.Add("CSH-2025-006", "Jan 14, 2025", "Payment", "Supplier payment – AP-2025-001", "BDO Savings", "0.00", "12,500.00", "2,535,500.00", "Posted");
            dgv.Rows.Add("CSH-2025-007", "Jan 15, 2025", "Collection", "Payment received – LN-2024-098", "Cash on Hand", "12,040.00", "0.00", "2,547,540.00", "Draft");

            contentPanel.Controls.Add(dgv);
        }
    }
}