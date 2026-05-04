using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class EmployeeForm
    {
        // ═══════════════════════════════════════════════════════════════════
        // NULL MODULE REFS
        // ═══════════════════════════════════════════════════════════════════

        partial void NullModuleRefs()
        {
            dgvLoans = null;
            txtLoanSearch = null;
            loanCardLabels = null;

            dgvAR = null;
            dgvAP = null;

            dgvCollections = null;
            txtCollSearch = null;
            collectionCardLabels = null;

            dgvBorrowers = null;
            txtBorrowerSearch = null;
            borrowerCardLabels = null;
        }

        // ═══════════════════════════════════════════════════════════════════
        // PAGE TITLE
        // ═══════════════════════════════════════════════════════════════════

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
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(140, 140, 140),
                AutoSize = true,
                Location = new Point(32, 55)
            });
        }

        // ═══════════════════════════════════════════════════════════════════
        // SUMMARY CARDS
        // ═══════════════════════════════════════════════════════════════════

        private Label[] BuildSummaryCards(string[] titles, Color[] colors, int y)
        {
            Label[] labels = new Label[titles.Length];
            int cx = 30;

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = new Panel();
                card.Size = new Size(255, 80);
                card.Location = new Point(cx, y);
                card.BackColor = Color.White;
                card.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = colors[i];
                card.Controls.Add(accent);

                Label value = new Label();
                value.Text = "—";
                value.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                value.ForeColor = colors[i];
                value.AutoSize = true;
                value.Location = new Point(20, 12);
                card.Controls.Add(value);
                labels[i] = value;

                Label title = new Label();
                title.Text = titles[i];
                title.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                title.ForeColor = Color.FromArgb(100, 100, 100);
                title.AutoSize = true;
                title.Location = new Point(20, 50);
                card.Controls.Add(title);

                contentPanel.Controls.Add(card);
                cx += 275;
            }

            return labels;
        }

        // ═══════════════════════════════════════════════════════════════════
        // DATA GRID
        // ═══════════════════════════════════════════════════════════════════

        private DataGridView BuildDataGrid(Point location, Size size)
        {
            DataGridView dgv = new DataGridView();
            dgv.Location = location;
            dgv.Size = size;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 34;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 99, 235);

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

        // ═══════════════════════════════════════════════════════════════════
        // TOOLBAR BUTTON
        // ═══════════════════════════════════════════════════════════════════

        private Button MakeToolbarButton(string text, int x, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(100, 30),
                Location = new Point(x, 7),
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
        }

        // ═══════════════════════════════════════════════════════════════════
        // SEARCH FILTER
        // ═══════════════════════════════════════════════════════════════════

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
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().ToLower().Contains(keyword))
                    {
                        match = true;
                        break;
                    }
                }

                row.Visible = match;
            }
        }

        private static void WirePlaceholderSearch(TextBox tb, string placeholder, Action onChanged)
        {
            tb.GotFocus += (s, e) =>
            {
                if (tb.ForeColor == Color.Gray)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.Black;
                }
            };

            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = placeholder;
                    tb.ForeColor = Color.Gray;
                }
            };

            tb.TextChanged += (s, e) =>
            {
                if (tb.ForeColor != Color.Gray)
                    onChanged?.Invoke();
            };
        }

        // ═══════════════════════════════════════════════════════════════════
        // MODAL UI HELPERS (FIXED + COMPLETE)
        // ═══════════════════════════════════════════════════════════════════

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
            int width, string value = "", bool password = false, bool readOnly = false)
        {
            DlgAddLabel(dlg, label, ref ly);

            TextBox tb = new TextBox();
            tb.Size = new Size(width, 28);
            tb.Location = new Point(30, ly);
            tb.Font = new Font("Segoe UI", 9);
            tb.Text = value;
            tb.ReadOnly = readOnly;
            tb.BackColor = readOnly ? Color.FromArgb(240, 240, 240) : Color.White;

            if (password) tb.PasswordChar = '●';

            dlg.Controls.Add(tb);
            ly += 38;

            return tb;
        }

        private static TextBox AddTextBox(Form dlg, string label, ref int ly)
        {
            return DlgAddField(dlg, label, ref ly, 400);
        }

        private static void AddReadOnly(Form dlg, string label, string value, ref int ly)
        {
            DlgAddField(dlg, label, ref ly, 360, value, false, true);
        }

        private static ComboBox CreateCombo(Form dlg, string label,
            DataTable source, string display, string value, ref int ly)
        {
            DlgAddLabel(dlg, label, ref ly);

            ComboBox cmb = new ComboBox();
            cmb.Size = new Size(400, 28);
            cmb.Location = new Point(30, ly);
            cmb.Font = new Font("Segoe UI", 9);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            cmb.DataSource = source;
            cmb.DisplayMember = display;
            cmb.ValueMember = value;

            dlg.Controls.Add(cmb);
            ly += 38;

            return cmb;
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
            if (!string.IsNullOrEmpty(selected))
                cmb.SelectedItem = selected;

            dlg.Controls.Add(cmb);
            ly += 38;

            return cmb;
        }

        private static DateTimePicker DlgAddDatePicker(Form dlg, string label,
            ref int ly, int width, DateTime value)
        {
            DlgAddLabel(dlg, label, ref ly);

            DateTimePicker dtp = new DateTimePicker();
            dtp.Size = new Size(width, 28);
            dtp.Location = new Point(30, ly);
            dtp.Font = new Font("Segoe UI", 9);
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Value = value;

            dlg.Controls.Add(dtp);
            ly += 38;

            return dtp;
        }

        private static void DlgAddSaveCancel(Form dlg, string saveText, int ly, EventHandler onSave)
        {
            Button btnSave = new Button();
            btnSave.Text = saveText;
            btnSave.Size = new Size(160, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235); // PRIMARY BLUE
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.UseVisualStyleBackColor = false;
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
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += (s, e) => dlg.Close();

            dlg.Controls.Add(btnCancel);
        }

        // ═══════════════════════════════════════════════════════════════════
        // UTILITIES
        // ═══════════════════════════════════════════════════════════════════

        private static void ShowDbError(Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ShowSelectWarning(string msg)
        {
            MessageBox.Show("Please select " + msg,
                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);
    }
}