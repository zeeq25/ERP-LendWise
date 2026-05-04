using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadBudgetForecasting()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Budget & Forecasting";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Plan, manage, and forecast budgets and financial performance.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Annual Budget",   Value = "₱ 18.5M", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "YTD Actual",      Value = "₱ 1.2M",  Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Budget Variance", Value = "₱ 320K",  Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Projected Q1",    Value = "₱ 4.6M",  Color = Color.FromArgb(99, 102, 241) },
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

            Button btnNew = MakeToolbarButton("+ New Budget", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnForecast = MakeToolbarButton("Run Forecast", 200, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 305, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search budget items...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnEdit, btnForecast, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BudgetID", "Budget #");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("BudgetAmt", "Budget Amount (₱)");
            dgv.Columns.Add("ActualAmt", "Actual Amount (₱)");
            dgv.Columns.Add("Variance", "Variance (₱)");
            dgv.Columns.Add("Utilization", "Utilization %");
            dgv.Columns.Add("Forecast", "Q2 Forecast (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BDG-001", "Loan Disbursements", "Q1 2025", "5,000,000.00", "75,000.00", "-4,925,000.00", "1.5%", "5,200,000.00", "On Track");
            dgv.Rows.Add("BDG-002", "Operating Expenses", "Q1 2025", "800,000.00", "55,900.00", "-744,100.00", "6.9%", "810,000.00", "On Track");
            dgv.Rows.Add("BDG-003", "Personnel Costs", "Q1 2025", "1,155,000.00", "96,250.00", "-1,058,750.00", "8.3%", "1,155,000.00", "On Track");
            dgv.Rows.Add("BDG-004", "Marketing", "Q1 2025", "150,000.00", "22,000.00", "-128,000.00", "14.6%", "160,000.00", "On Track");
            dgv.Rows.Add("BDG-005", "Technology & Systems", "Q1 2025", "200,000.00", "85,000.00", "-115,000.00", "42.5%", "210,000.00", "Watch");
            dgv.Rows.Add("BDG-006", "Compliance & Legal", "Q1 2025", "100,000.00", "48,000.00", "-52,000.00", "48.0%", "105,000.00", "Watch");
            dgv.Rows.Add("BDG-007", "Contingency Reserve", "Q1 2025", "300,000.00", "0.00", "-300,000.00", "0.0%", "300,000.00", "On Track");
            dgv.Rows.Add("BDG-008", "Interest Income Target", "Q1 2025", "2,500,000.00", "320,500.00", "-2,179,500.00", "12.8%", "2,600,000.00", "On Track");

            contentPanel.Controls.Add(dgv);
        }
    }
}