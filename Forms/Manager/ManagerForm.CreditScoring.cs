using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadCreditScoring()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Credit Scoring";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Evaluate and manage borrower creditworthiness and scoring records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Avg Credit Score", Value = "696", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Excellent (750+)", Value = "112", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Fair (600–749)",   Value = "368", Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Poor (<600)",      Value = "44",  Color = Color.FromArgb(239, 68, 68)  },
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

            Button btnEvaluate = MakeToolbarButton("Evaluate", 10, Color.FromArgb(37, 99, 235));
            Button btnUpdate = MakeToolbarButton("Update Score", 100, Color.FromArgb(245, 158, 11));
            Button btnExport = MakeToolbarButton("Export", 205, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[] { btnEvaluate, btnUpdate, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("Name", "Borrower Name");
            dgv.Columns.Add("PaymentHistory", "Payment History");
            dgv.Columns.Add("CreditUtil", "Credit Utilization");
            dgv.Columns.Add("LoanHistory", "Loan History");
            dgv.Columns.Add("BusinessStability", "Business Stability");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("ScoreCategory", "Category");
            dgv.Columns.Add("LastEvaluated", "Last Evaluated");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "95%", "40%", "Good", "Stable", "720", "Fair", "Jan 05, 2025");
            dgv.Rows.Add("BRW-002", "Maria Reyes", "98%", "35%", "Good", "Stable", "710", "Fair", "Jan 06, 2025");
            dgv.Rows.Add("BRW-003", "Pedro Santos", "80%", "65%", "Average", "Growing", "680", "Fair", "Jan 08, 2025");
            dgv.Rows.Add("BRW-004", "Ana Lim", "99%", "30%", "Excellent", "Stable", "735", "Fair", "Jan 11, 2025");
            dgv.Rows.Add("BRW-005", "Carlos Tan", "70%", "55%", "Limited", "New", "650", "Fair", "Jan 12, 2025");
            dgv.Rows.Add("BRW-006", "Rosa Garcia", "99%", "20%", "Excellent", "Growing", "760", "Excellent", "Jan 03, 2025");
            dgv.Rows.Add("BRW-007", "Ben Torres", "45%", "90%", "Poor", "Declining", "580", "Poor", "Jan 10, 2025");
            dgv.Rows.Add("BRW-008", "Lily Cruz", "20%", "100%", "Very Poor", "Closed", "500", "Poor", "Dec 16, 2024");

            contentPanel.Controls.Add(dgv);
        }
    }
}