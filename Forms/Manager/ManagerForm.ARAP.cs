using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadARAP()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Accounts Receivable / Accounts Payable";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Monitor receivables from borrowers and payables to suppliers and creditors.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total AR",       Value = "₱ 9.8M", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total AP",       Value = "₱ 1.2M", Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Overdue AR",     Value = "₱ 480K", Color = Color.FromArgb(245, 158, 11) },
                new { Title = "AP Due This Wk", Value = "₱ 95K",  Color = Color.FromArgb(16, 185, 129) },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                AddSummaryCard(card.Title, card.Value, card.Color, cx, 85);
                cx += 275;
            }

            // ── Accounts Receivable ───────────────────────────────────────────────────

            Label lblAR = new Label();
            lblAR.Text = "Accounts Receivable";
            lblAR.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAR.ForeColor = Color.FromArgb(45, 45, 45);
            lblAR.AutoSize = true;
            lblAR.Location = new Point(30, 180);
            contentPanel.Controls.Add(lblAR);

            Panel toolbarAR = new Panel();
            toolbarAR.Size = new Size(1080, 40);
            toolbarAR.Location = new Point(30, 205);
            toolbarAR.BackColor = Color.White;

            Button btnRecordAR = MakeToolbarButton("Record Payment", 10, Color.FromArgb(16, 185, 129));
            Button btnExportAR = MakeToolbarButton("Export", 140, Color.FromArgb(107, 114, 128));
            toolbarAR.Controls.AddRange(new Control[] { btnRecordAR, btnExportAR });
            contentPanel.Controls.Add(toolbarAR);

            DataGridView dgvAR = BuildDataGrid(new Point(30, 250), new Size(1080, 195));
            dgvAR.Columns.Add("ARID", "AR #");
            dgvAR.Columns.Add("Borrower", "Borrower");
            dgvAR.Columns.Add("LoanID", "Loan #");
            dgvAR.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAR.Columns.Add("DueDate", "Due Date");
            dgvAR.Columns.Add("AmountPaid", "Amount Paid (₱)");
            dgvAR.Columns.Add("Balance", "Balance (₱)");
            dgvAR.Columns.Add("Status", "Status");

            dgvAR.Rows.Add("AR-2025-001", "Juan dela Cruz", "LN-2025-001", "3,125.00", "Feb 05, 2025", "0.00", "3,125.00", "Pending");
            dgvAR.Rows.Add("AR-2025-002", "Maria Reyes", "LN-2025-002", "2,300.00", "Feb 06, 2025", "2,300.00", "0.00", "Paid");
            dgvAR.Rows.Add("AR-2025-003", "Rosa Garcia", "LN-2024-098", "12,040.00", "Feb 03, 2025", "0.00", "12,040.00", "Pending");
            dgvAR.Rows.Add("AR-2024-045", "Ben Torres", "LN-2024-045", "2,875.00", "Jan 12, 2025", "0.00", "2,875.00", "Overdue");

            contentPanel.Controls.Add(dgvAR);

            // ── Accounts Payable ──────────────────────────────────────────────────────

            Label lblAP = new Label();
            lblAP.Text = "Accounts Payable";
            lblAP.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAP.ForeColor = Color.FromArgb(45, 45, 45);
            lblAP.AutoSize = true;
            lblAP.Location = new Point(30, 460);
            contentPanel.Controls.Add(lblAP);

            Panel toolbarAP = new Panel();
            toolbarAP.Size = new Size(1080, 40);
            toolbarAP.Location = new Point(30, 485);
            toolbarAP.BackColor = Color.White;

            Button btnPayAP = MakeToolbarButton("Record Payment", 10, Color.FromArgb(37, 99, 235));
            Button btnExportAP = MakeToolbarButton("Export", 140, Color.FromArgb(107, 114, 128));
            toolbarAP.Controls.AddRange(new Control[] { btnPayAP, btnExportAP });
            contentPanel.Controls.Add(toolbarAP);

            DataGridView dgvAP = BuildDataGrid(new Point(30, 530), new Size(1080, 160));
            dgvAP.Columns.Add("APID", "AP #");
            dgvAP.Columns.Add("Supplier", "Supplier / Creditor");
            dgvAP.Columns.Add("Description", "Description");
            dgvAP.Columns.Add("AmountDue", "Amount Due (₱)");
            dgvAP.Columns.Add("DueDate", "Due Date");
            dgvAP.Columns.Add("Status", "Status");

            dgvAP.Rows.Add("AP-2025-001", "ABC Office Supplies", "Office supplies – Jan 2025", "12,500.00", "Jan 20, 2025", "Paid");
            dgvAP.Rows.Add("AP-2025-002", "XYZ Utilities", "Electricity & Water – Jan 2025", "8,200.00", "Jan 25, 2025", "Pending");
            dgvAP.Rows.Add("AP-2025-003", "Metro Realty Corp", "Office rent – Feb 2025", "35,000.00", "Feb 01, 2025", "Pending");

            contentPanel.Controls.Add(dgvAP);
        }
    }
}