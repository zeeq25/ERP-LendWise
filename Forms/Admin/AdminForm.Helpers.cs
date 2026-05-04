using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ═══════════════════════════════════════════════════════════════════════════
        // SHARED UI BUILDERS
        // ═══════════════════════════════════════════════════════════════════════════

        private DataGridView BuildDataGrid(Point location, Size size)
        {
            DataGridView dgv = new DataGridView();
            dgv.Location = location;
            dgv.Size = size;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 34;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 99, 235);
            dgv.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;
            return dgv;
        }
        private DateTimePicker DlgAddDatePicker(Form dlg, string label, ref int y, int width)
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.Location = new Point(20, y);
            lbl.Size = new Size(width, 18);
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            y += 20;

            DateTimePicker dtp = new DateTimePicker();
            dtp.Location = new Point(20, y);
            dtp.Size = new Size(width, 28);
            dtp.Font = new Font("Segoe UI", 9);
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Value = DateTime.Today;
            y += 40;

            dlg.Controls.AddRange(new Control[] { lbl, dtp });
            return dtp;
        }

        private Button MakeToolbarButton(string text, int x, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(100, 30);
            btn.Location = new Point(x, 7);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private Label[] BuildSummaryCards(string[] titles, Color[] colors, int y)
        {
            Label[] labels = new Label[titles.Length];
            int cx = 30;
            for (int i = 0; i < titles.Length; i++)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, y);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = colors[i];
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = "—";
                lblVal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                lblVal.ForeColor = colors[i];
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);
                labels[i] = lblVal;

                Label lblTitle = new Label();
                lblTitle.Text = titles[i];
                lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }
            return labels;
        }

        private void AddPageTitle(string title, string subtitle)
        {
            contentPanel.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                AutoSize = true,
                Location = new Point(30, 25)
            });
            contentPanel.Controls.Add(new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, 140, 140),
                AutoSize = true,
                Location = new Point(32, 55)
            });
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // GRID HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private static void FilterGrid(DataGridView dgv, string keyword)
        {
            if (dgv == null) return;
            keyword = keyword.Trim().ToLower();
            bool showAll = string.IsNullOrEmpty(keyword);
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (showAll) { row.Visible = true; continue; }
                bool match = false;
                foreach (DataGridViewCell cell in row.Cells)
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(keyword))
                    { match = true; break; }
                row.Visible = match;
            }
        }

        private static void WirePlaceholderSearch(TextBox tb, string placeholder, Action onChanged)
        {
            tb.GotFocus += (s, e) =>
            {
                if (tb.ForeColor == Color.FromArgb(120, 120, 120))
                { tb.Text = ""; tb.ForeColor = Color.Black; }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                { tb.Text = placeholder; tb.ForeColor = Color.FromArgb(120, 120, 120); }
            };
            tb.TextChanged += (s, e) =>
            {
                if (tb.ForeColor != Color.FromArgb(120, 120, 120)) onChanged?.Invoke();
            };
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DIALOG BUILDER HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private static void DlgAddLabel(Form dlg, string text, ref int ly)
        {
            dlg.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                Location = new Point(30, ly),
                AutoSize = true
            });
            ly += 22;
        }

        private static TextBox DlgAddField(Form dlg, string label, ref int ly,
            int width, string value, bool password = false)
        {
            DlgAddLabel(dlg, label, ref ly);
            TextBox tb = new TextBox();
            tb.Size = new Size(width, 28);
            tb.Location = new Point(30, ly);
            tb.Font = new Font("Segoe UI", 9);
            tb.Text = value;
            if (password) tb.PasswordChar = '●';
            dlg.Controls.Add(tb);
            ly += 38;
            return tb;
        }

        private static ComboBox DlgAddCombo(Form dlg, string label, ref int ly,
            int width, string[] items, string selected)
        {
            DlgAddLabel(dlg, label, ref ly);
            ComboBox cmb = new ComboBox();
            cmb.Size = new Size(width, 28);
            cmb.Location = new Point(30, ly);
            cmb.Font = new Font("Segoe UI", 9);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Items.AddRange(items);
            cmb.SelectedItem = selected;
            if (cmb.SelectedIndex < 0 && cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            dlg.Controls.Add(cmb);
            ly += 38;
            return cmb;
        }

        private static void DlgAddSaveCancel(Form dlg, string saveText, int ly, EventHandler onSave)
        {
            Button btnSave = new Button();
            btnSave.Text = saveText;
            btnSave.Size = new Size(160, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += onSave;
            dlg.Controls.Add(btnSave);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.Location = new Point(200, ly);
            btnCancel.BackColor = Color.FromArgb(230, 230, 230);
            btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
            btnCancel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // UTILITY HELPERS
        // ═══════════════════════════════════════════════════════════════════════════

        private static string HashSHA256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static void ShowDbError(Exception ex) =>
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void ShowSelectWarning(string what) =>
            MessageBox.Show("Please select " + what + ".", "Selection Required",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
    }
}