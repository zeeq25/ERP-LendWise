using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadPayroll()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Payroll";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage employee salaries, deductions, and payroll processing.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Employees",    Value = "22",        Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Total Payroll",      Value = "₱ 385,000", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Total Deductions",   Value = "₱ 48,200",  Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Net Pay This Month", Value = "₱ 336,800", Color = Color.FromArgb(245, 158, 11) },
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

            Button btnProcess = MakeToolbarButton("Process Payroll", 10, Color.FromArgb(37, 99, 235));
            Button btnSlip = MakeToolbarButton("Pay Slip", 135, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 220, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search employee...";

            toolbar.Controls.AddRange(new Control[] { btnProcess, btnSlip, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("EmpID", "Employee ID");
            dgv.Columns.Add("Name", "Full Name");
            dgv.Columns.Add("Position", "Position");
            dgv.Columns.Add("BasicPay", "Basic Pay (₱)");
            dgv.Columns.Add("Allowance", "Allowance (₱)");
            dgv.Columns.Add("GrossPay", "Gross Pay (₱)");
            dgv.Columns.Add("SSS", "SSS (₱)");
            dgv.Columns.Add("PhilHealth", "PhilHealth (₱)");
            dgv.Columns.Add("Pagibig", "Pag-IBIG (₱)");
            dgv.Columns.Add("Tax", "Tax (₱)");
            dgv.Columns.Add("NetPay", "Net Pay (₱)");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("EMP-001", "Maria Santos", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-002", "Roberto Reyes", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");
            dgv.Rows.Add("EMP-003", "Ana Lim", "Employee", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "Processed");
            dgv.Rows.Add("EMP-004", "Carlos Mendoza", "Employee", "18,000.00", "2,000.00", "20,000.00", "700.00", "225.00", "200.00", "750.00", "18,125.00", "On Hold");
            dgv.Rows.Add("EMP-005", "Luisa Fernandez", "Manager", "22,000.00", "3,000.00", "25,000.00", "900.00", "337.50", "200.00", "1,200.00", "22,362.50", "Processed");

            contentPanel.Controls.Add(dgv);
        }
    }
}