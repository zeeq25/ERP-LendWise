using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadBorrowerManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Borrower Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage borrower profiles, KYC documents, and credit history.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Borrowers",  Value = "524", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Active Borrowers", Value = "410", Color = Color.FromArgb(16, 185, 129) },
                new { Title = "New This Month",   Value = "18",  Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Blacklisted",      Value = "6",   Color = Color.FromArgb(239, 68, 68)  },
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

            Button btnAdd = MakeToolbarButton("+ Add Borrower", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 135, Color.FromArgb(245, 158, 11));
            Button btnView = MakeToolbarButton("View Profile", 215, Color.FromArgb(99, 102, 241));
            Button btnBlacklist = MakeToolbarButton("Blacklist", 315, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 400, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search borrowers...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnView, btnBlacklist, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("BorrowerID", "Borrower ID");
            dgv.Columns.Add("Name", "Full Name");
            dgv.Columns.Add("Type", "Borrower Type");
            dgv.Columns.Add("Contact", "Contact No.");
            dgv.Columns.Add("Address", "Address");
            dgv.Columns.Add("ActiveLoans", "Active Loans");
            dgv.Columns.Add("TotalExposure", "Total Exposure (₱)");
            dgv.Columns.Add("CreditScore", "Credit Score");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("BRW-001", "Juan dela Cruz", "Individual", "09171234567", "Davao City", "1", "25,000.00", "720", "Active");
            dgv.Rows.Add("BRW-002", "Maria Reyes", "Individual", "09281234567", "Tagum City", "1", "10,000.00", "710", "Active");
            dgv.Rows.Add("BRW-003", "Pedro Santos", "Business", "09391234567", "Davao City", "1", "150,000.00", "680", "Active");
            dgv.Rows.Add("BRW-004", "Ana Lim", "Individual", "09451234567", "Digos City", "1", "40,000.00", "735", "Active");
            dgv.Rows.Add("BRW-005", "Carlos Tan", "Individual", "09561234567", "Davao City", "1", "8,000.00", "650", "Active");
            dgv.Rows.Add("BRW-006", "Rosa Garcia", "Business", "09671234567", "Davao City", "1", "280,000.00", "760", "Active");
            dgv.Rows.Add("BRW-007", "Ben Torres", "Individual", "09781234567", "Panabo City", "1", "15,000.00", "580", "Delinquent");
            dgv.Rows.Add("BRW-008", "Lily Cruz", "Individual", "09891234567", "Davao City", "0", "0.00", "500", "Blacklisted");

            contentPanel.Controls.Add(dgv);
        }
    }
}