using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadLoanRestructuring()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Loan Restructuring";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Process loan restructuring requests for borrowers with repayment difficulties.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Requests",   Value = "14", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Approval", Value = "4",  Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Approved",         Value = "9",  Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Denied",           Value = "1",  Color = Color.FromArgb(239, 68, 68)  },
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

            Button btnNew = MakeToolbarButton("+ New Request", 10, Color.FromArgb(37, 99, 235));
            Button btnApprove = MakeToolbarButton("Approve", 130, Color.FromArgb(16, 185, 129));
            Button btnDeny = MakeToolbarButton("Deny", 215, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 290, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search requests...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnApprove, btnDeny, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ReqID", "Request #");
            dgv.Columns.Add("LoanID", "Loan #");
            dgv.Columns.Add("Borrower", "Borrower");
            dgv.Columns.Add("OrigAmount", "Original Amount (₱)");
            dgv.Columns.Add("OutstandingBal", "Outstanding Bal. (₱)");
            dgv.Columns.Add("NewTerm", "Proposed Term");
            dgv.Columns.Add("NewRate", "Proposed Rate");
            dgv.Columns.Add("Reason", "Reason");
            dgv.Columns.Add("DateFiled", "Date Filed");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("RST-001", "LN-2024-045", "Ben Torres", "15,000.00", "12,500.00", "18 mos", "2.0%/mo", "Financial difficulty", "Jan 10, 2025", "Pending");
            dgv.Rows.Add("RST-002", "LN-2024-012", "Gloria Ramos", "80,000.00", "55,000.00", "36 mos", "1.8%/mo", "Business closure", "Jan 08, 2025", "Approved");
            dgv.Rows.Add("RST-003", "LN-2023-088", "Mario Cruz", "200,000.00", "140,000.00", "48 mos", "1.5%/mo", "Medical emergency", "Dec 20, 2024", "Approved");
            dgv.Rows.Add("RST-004", "LN-2024-067", "Nena Bautista", "50,000.00", "38,000.00", "24 mos", "2.0%/mo", "Financial difficulty", "Jan 12, 2025", "Pending");
            dgv.Rows.Add("RST-005", "LN-2023-055", "Felix Soriano", "30,000.00", "18,000.00", "12 mos", "2.5%/mo", "Financial difficulty", "Nov 15, 2024", "Denied");

            contentPanel.Controls.Add(dgv);
        }
    }
}