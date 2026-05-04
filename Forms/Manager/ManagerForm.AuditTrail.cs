using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadAuditTrail()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Audit Trail";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Track all system activities, changes, and user actions.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 80);
            toolbar.BackColor = Color.White;

            Label lblFrom = new Label();
            lblFrom.Text = "From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 13);

            DateTimePicker dtFrom = new DateTimePicker();
            dtFrom.Size = new Size(130, 28);
            dtFrom.Location = new Point(50, 8);
            dtFrom.Font = new Font("Segoe UI", 9);
            dtFrom.Format = DateTimePickerFormat.Short;

            Label lblTo = new Label();
            lblTo.Text = "To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(195, 13);

            DateTimePicker dtTo = new DateTimePicker();
            dtTo.Size = new Size(130, 28);
            dtTo.Location = new Point(215, 8);
            dtTo.Font = new Font("Segoe UI", 9);
            dtTo.Format = DateTimePickerFormat.Short;

            Button btnFilter = MakeToolbarButton("Filter", 360, Color.FromArgb(37, 99, 235));
            btnFilter.Location = new Point(360, 8);

            Button btnExport = MakeToolbarButton("Export", 450, Color.FromArgb(107, 114, 128));
            btnExport.Location = new Point(450, 8);

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search logs...";

            toolbar.Controls.AddRange(new Control[] { lblFrom, dtFrom, lblTo, dtTo, btnFilter, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgv.Columns.Add("LogID", "Log #");
            dgv.Columns.Add("DateTime", "Date & Time");
            dgv.Columns.Add("User", "User");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("Module", "Module");
            dgv.Columns.Add("Action", "Action");
            dgv.Columns.Add("Details", "Details");
            dgv.Columns.Add("IPAddress", "IP Address");

            dgv.Rows.Add("LOG-001", "Jan 15, 2025 08:32 AM", "m.santos", "Manager", "Login", "User Login", "Successful login", "192.168.1.12");
            dgv.Rows.Add("LOG-002", "Jan 15, 2025 09:00 AM", "m.santos", "Manager", "Loan Management", "Status Update", "LN-2025-003 set to Approved", "192.168.1.12");
            dgv.Rows.Add("LOG-003", "Jan 15, 2025 09:30 AM", "m.santos", "Manager", "Cash Management", "Disbursement", "Disbursed ₱25,000 for LN-2025-001", "192.168.1.12");
            dgv.Rows.Add("LOG-004", "Jan 15, 2025 10:00 AM", "m.santos", "Manager", "Borrower Management", "Edit Record", "Updated borrower profile BRW-002", "192.168.1.12");
            dgv.Rows.Add("LOG-005", "Jan 15, 2025 10:45 AM", "m.santos", "Manager", "Generate Reports", "Export", "Collection Report exported as PDF", "192.168.1.12");
            dgv.Rows.Add("LOG-006", "Jan 15, 2025 11:00 AM", "m.santos", "Manager", "General Ledger", "Journal Entry", "JE-2025-006 created", "192.168.1.12");
            dgv.Rows.Add("LOG-007", "Jan 15, 2025 11:30 AM", "m.santos", "Manager", "Payroll", "Process Payroll", "January 2025 payroll processed", "192.168.1.12");
            dgv.Rows.Add("LOG-008", "Jan 15, 2025 01:15 PM", "m.santos", "Manager", "Logout", "User Logout", "Session ended", "192.168.1.12");

            contentPanel.Controls.Add(dgv);
        }
    }
}