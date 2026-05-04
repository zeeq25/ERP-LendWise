using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadAnalyticsDashboard()
        {
            AddPageTitle("Analytics Dashboard",
                "Visual overview of loan portfolio performance and borrower trends.");

            BuildSummaryCards(
                new[] { "Portfolio Growth", "Collection Rate", "Default Rate", "Avg Credit Score" },
                new[] {
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(245, 158, 11)
                }, 85);

            // ── Loan Status Breakdown ──────────────────────────────────────────────
            Panel loanBreakdown = new Panel();
            loanBreakdown.Size = new Size(520, 280);
            loanBreakdown.Location = new Point(30, 185);
            loanBreakdown.BackColor = Color.White;
            loanBreakdown.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 520, 280, 10, 10));

            Label lblBreakdown = new Label();
            lblBreakdown.Text = "Loan Status Breakdown";
            lblBreakdown.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblBreakdown.ForeColor = Color.FromArgb(45, 45, 45);
            lblBreakdown.AutoSize = true;
            lblBreakdown.Location = new Point(16, 14);
            loanBreakdown.Controls.Add(lblBreakdown);

            var bars = new[]
            {
                new { Label = "Active",  Value = 0, Max = 1, Color = Color.FromArgb(37, 99, 235)  },
                new { Label = "Overdue", Value = 0, Max = 1, Color = Color.FromArgb(239, 68, 68)  },
                new { Label = "Closed",  Value = 0, Max = 1, Color = Color.FromArgb(16, 185, 129) },
                new { Label = "Pending", Value = 0, Max = 1, Color = Color.FromArgb(245, 158, 11) },
            };

            int barY = 50, maxBarWidth = 360;
            foreach (var bar in bars)
            {
                Label lblBarLabel = new Label();
                lblBarLabel.Text = bar.Label;
                lblBarLabel.Font = new Font("Segoe UI", 9);
                lblBarLabel.ForeColor = Color.FromArgb(80, 80, 80);
                lblBarLabel.Size = new Size(80, 20);
                lblBarLabel.Location = new Point(16, barY + 5);
                loanBreakdown.Controls.Add(lblBarLabel);

                Panel barFill = new Panel();
                barFill.Size = new Size(10, 24);
                barFill.Location = new Point(100, barY);
                barFill.BackColor = bar.Color;
                loanBreakdown.Controls.Add(barFill);

                barY += 46;
            }
            contentPanel.Controls.Add(loanBreakdown);

            // ── Monthly Collections ────────────────────────────────────────────────
            Panel monthlyPanel = new Panel();
            monthlyPanel.Size = new Size(530, 280);
            monthlyPanel.Location = new Point(570, 185);
            monthlyPanel.BackColor = Color.White;
            monthlyPanel.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, 530, 280, 10, 10));

            Label lblMonthly = new Label();
            lblMonthly.Text = "Monthly Collections (₱)";
            lblMonthly.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblMonthly.ForeColor = Color.FromArgb(45, 45, 45);
            lblMonthly.AutoSize = true;
            lblMonthly.Location = new Point(16, 14);
            monthlyPanel.Controls.Add(lblMonthly);

            contentPanel.Controls.Add(monthlyPanel);

            // TODO: Load real data from DB scoped to userMSMEID
        }
    }
}