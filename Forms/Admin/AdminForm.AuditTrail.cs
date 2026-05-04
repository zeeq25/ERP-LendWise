using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadAuditTrail()
        {
            AddPageTitle("Audit Trail",
                "Track all system activities, changes, and user actions.");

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

            toolbar.Controls.AddRange(new Control[]
                { lblFrom, dtFrom, lblTo, dtTo, btnFilter, btnExport, txtSearch });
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
            contentPanel.Controls.Add(dgv);

            // TODO: Load from DB scoped to userMSMEID
        }
    }
}