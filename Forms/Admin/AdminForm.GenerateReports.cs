using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadGenerateReports()
        {
            AddPageTitle("Generate Reports",
                "Generate and export financial and operational reports.");

            var reports = new[]
            {
                new { Title = "Loan Portfolio Report",  Desc = "Summary of all active, closed, and overdue loans",  Color = Color.FromArgb(37, 99, 235)  },
                new { Title = "Collection Report",      Desc = "Daily, weekly, monthly collection summaries",       Color = Color.FromArgb(16, 185, 129) },
                new { Title = "Financial Statement",    Desc = "Income statement, balance sheet, cash flow",        Color = Color.FromArgb(245, 158, 11) },
                new { Title = "Borrower Report",        Desc = "Borrower profile and loan history summary",         Color = Color.FromArgb(99, 102, 241) },
                new { Title = "Overdue & Delinquency",  Desc = "Accounts with missed or late payments",             Color = Color.FromArgb(239, 68, 68)  },
                new { Title = "Tax Summary Report",     Desc = "Taxable income, VAT, and withholding summaries",    Color = Color.FromArgb(20, 184, 166) },
            };

            int cardW = 330, cardH = 90, startX = 30, startY = 90, gapX = 20, gapY = 14;
            int col = 0, row = 0;

            foreach (var report in reports)
            {
                int x = startX + col * (cardW + gapX);
                int y = startY + row * (cardH + gapY);

                Panel pCard = new Panel();
                pCard.Size = new Size(cardW, cardH);
                pCard.Location = new Point(x, y);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, cardW, cardH, 10, 10));
                pCard.Cursor = Cursors.Hand;

                Panel accent = new Panel();
                accent.Size = new Size(5, cardH);
                accent.Location = new Point(0, 0);
                accent.BackColor = report.Color;
                pCard.Controls.Add(accent);

                Label lblTitle = new Label();
                lblTitle.Text = report.Title;
                lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblTitle.ForeColor = report.Color;
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 18);
                pCard.Controls.Add(lblTitle);

                Label lblDesc = new Label();
                lblDesc.Text = report.Desc;
                lblDesc.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                lblDesc.ForeColor = Color.FromArgb(120, 120, 120);
                lblDesc.Size = new Size(300, 30);
                lblDesc.Location = new Point(20, 45);
                pCard.Controls.Add(lblDesc);

                contentPanel.Controls.Add(pCard);
                col++;
                if (col >= 3) { col = 0; row++; }
            }

            int sectionY = startY + 2 * (cardH + gapY) + 20;

            Panel filterPanel = new Panel();
            filterPanel.Size = new Size(1080, 60);
            filterPanel.Location = new Point(30, sectionY);
            filterPanel.BackColor = Color.White;

            Label lblFrom = new Label();
            lblFrom.Text = "Date From:";
            lblFrom.Font = new Font("Segoe UI", 9);
            lblFrom.ForeColor = Color.FromArgb(80, 80, 80);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 18);

            DateTimePicker dtFrom = new DateTimePicker();
            dtFrom.Size = new Size(130, 28);
            dtFrom.Location = new Point(85, 14);
            dtFrom.Font = new Font("Segoe UI", 9);
            dtFrom.Format = DateTimePickerFormat.Short;

            Label lblTo = new Label();
            lblTo.Text = "Date To:";
            lblTo.Font = new Font("Segoe UI", 9);
            lblTo.ForeColor = Color.FromArgb(80, 80, 80);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(230, 18);

            DateTimePicker dtTo = new DateTimePicker();
            dtTo.Size = new Size(130, 28);
            dtTo.Location = new Point(285, 14);
            dtTo.Font = new Font("Segoe UI", 9);
            dtTo.Format = DateTimePickerFormat.Short;

            Button btnPDF = MakeToolbarButton("Export PDF", 440, Color.FromArgb(239, 68, 68));
            btnPDF.Location = new Point(440, 14);
            Button btnExcel = MakeToolbarButton("Export Excel", 550, Color.FromArgb(16, 185, 129));
            btnExcel.Location = new Point(550, 14);
            Button btnPreview = MakeToolbarButton("Preview", 660, Color.FromArgb(37, 99, 235));
            btnPreview.Location = new Point(660, 14);

            filterPanel.Controls.AddRange(new Control[]
                { lblFrom, dtFrom, lblTo, dtTo, btnPDF, btnExcel, btnPreview });
            contentPanel.Controls.Add(filterPanel);

            int gridY = sectionY + 75;

            Label lblRecent = new Label();
            lblRecent.Text = "Recently Generated Reports";
            lblRecent.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(45, 45, 45);
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, gridY);
            contentPanel.Controls.Add(lblRecent);

            DataGridView dgv = BuildDataGrid(new Point(30, gridY + 28), new Size(1080, 200));
            dgv.Columns.Add("ReportID", "Report #");
            dgv.Columns.Add("ReportType", "Report Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("GeneratedBy", "Generated By");
            dgv.Columns.Add("GeneratedOn", "Generated On");
            dgv.Columns.Add("Format", "Format");
            contentPanel.Controls.Add(dgv);

            // TODO: Load from DB scoped to userMSMEID
        }
    }
}