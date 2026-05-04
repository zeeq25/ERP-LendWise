using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private void LoadDocumentManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Document Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage loan-related documents, borrower files, and compliance records.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Documents",    Value = "348", Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Pending Review",     Value = "12",  Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Expiring (30 days)", Value = "7",   Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Verified",           Value = "329", Color = Color.FromArgb(16, 185, 129) },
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

            Button btnUpload = MakeToolbarButton("Upload Doc", 10, Color.FromArgb(37, 99, 235));
            Button btnVerify = MakeToolbarButton("Verify", 120, Color.FromArgb(16, 185, 129));
            Button btnDownload = MakeToolbarButton("Download", 200, Color.FromArgb(99, 102, 241));
            Button btnDelete = MakeToolbarButton("Delete", 290, Color.FromArgb(239, 68, 68));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search documents...";

            toolbar.Controls.AddRange(new Control[] { btnUpload, btnVerify, btnDownload, btnDelete, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("DocID", "Document #");
            dgv.Columns.Add("DocType", "Document Type");
            dgv.Columns.Add("LinkedTo", "Linked To");
            dgv.Columns.Add("Borrower", "Borrower / Entity");
            dgv.Columns.Add("UploadedBy", "Uploaded By");
            dgv.Columns.Add("UploadDate", "Upload Date");
            dgv.Columns.Add("Expiry", "Expiry Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("DOC-001", "Promissory Note", "LN-2025-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "Jan 05, 2026", "Verified");
            dgv.Rows.Add("DOC-002", "Government ID (Front)", "BRW-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "N/A", "Verified");
            dgv.Rows.Add("DOC-003", "Business Permit", "BRW-001", "Juan dela Cruz", "m.santos", "Jan 05, 2025", "Dec 31, 2025", "Verified");
            dgv.Rows.Add("DOC-004", "Loan Application Form", "LN-2025-003", "Pedro Santos", "m.santos", "Jan 08, 2025", "N/A", "Pending Review");
            dgv.Rows.Add("DOC-005", "Income Statement (2024)", "BRW-003", "Pedro Santos", "m.santos", "Jan 08, 2025", "N/A", "Pending Review");
            dgv.Rows.Add("DOC-006", "Collateral Appraisal", "LN-2024-098", "Rosa Garcia", "m.santos", "Oct 01, 2024", "Oct 01, 2025", "Verified");
            dgv.Rows.Add("DOC-007", "DTI Certificate", "BRW-006", "Rosa Garcia", "m.santos", "Oct 01, 2024", "Feb 10, 2025", "Expiring Soon");
            dgv.Rows.Add("DOC-008", "Promissory Note", "LN-2025-002", "Maria Reyes", "m.santos", "Jan 06, 2025", "Jan 06, 2026", "Verified");

            contentPanel.Controls.Add(dgv);
        }
    }
}