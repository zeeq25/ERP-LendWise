using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadPayroll()
        {
            AddPageTitle("Payroll",
                "Manage employee salaries, deductions, and payroll processing.");

            BuildSummaryCards(
                new[] { "Total Employees", "Total Payroll", "Total Deductions", "Net Pay This Month" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnProcess = MakeToolbarButton("Process Payroll", 10, Color.FromArgb(37, 99, 235));
            btnProcess.Size = new Size(120, 30);
            Button btnSlip = MakeToolbarButton("Pay Slip", 140, Color.FromArgb(16, 185, 129));
            Button btnExport = MakeToolbarButton("Export", 230, Color.FromArgb(107, 114, 128));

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
            contentPanel.Controls.Add(dgv);

            // TODO: Load from DB scoped to userMSMEID
        }
    }
}