using System;
using System.Drawing;
using System.Windows.Forms;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        // ─── SUMMARY CARD ─────────────────────────────────────────────────────────────

        private void AddSummaryCard(string title, string value, Color color, int x, int y)
        {
            Panel pCard = new Panel();
            pCard.Size = new Size(255, 80);
            pCard.Location = new Point(x, y);
            pCard.BackColor = Color.White;
            pCard.Region = System.Drawing.Region.FromHrgn(
                                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

            Panel accent = new Panel();
            accent.Size = new Size(5, 80);
            accent.Location = new Point(0, 0);
            accent.BackColor = color;
            pCard.Controls.Add(accent);

            Label lblVal = new Label();
            lblVal.Text = value;
            lblVal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblVal.ForeColor = color;
            lblVal.AutoSize = true;
            lblVal.Location = new Point(20, 12);
            pCard.Controls.Add(lblVal);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 50);
            pCard.Controls.Add(lblTitle);

            contentPanel.Controls.Add(pCard);
        }

        // ─── EXPORT GRID (CSV) ────────────────────────────────────────────────────────

        private void ExportGrid(DataGridView dgv, string prefix)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = $"{prefix}_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (var sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        var headers = new System.Collections.Generic.List<string>();
                        foreach (DataGridViewColumn col in dgv.Columns)
                            if (col.Visible) headers.Add(col.HeaderText);
                        sw.WriteLine(string.Join(",", headers));

                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            var values = new System.Collections.Generic.List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                                if (dgv.Columns[cell.ColumnIndex].Visible)
                                    values.Add(cell.Value?.ToString());
                            sw.WriteLine(string.Join(",", values));
                        }
                    }

                    MessageBox.Show("Export successful!",
                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { ShowDbError(ex); }
            }
        }

        // ─── DATA GRID ────────────────────────────────────────────────────────────────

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

        // ─── TOOLBAR BUTTON ───────────────────────────────────────────────────────────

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

        // ─── PAGE TITLE ───────────────────────────────────────────────────────────────

        private void AddPageTitle(string title, string subtitle)
        {
            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);

            Label lblSub = new Label();
            lblSub.Text = subtitle;
            lblSub.Font = new Font("Segoe UI", 9);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);

            contentPanel.Controls.Add(lblTitle);
            contentPanel.Controls.Add(lblSub);
        }

        // ─── SUMMARY CARDS (DYNAMIC) ──────────────────────────────────────────────────

        private Label[] BuildSummaryCards(string[] titles, Color[] colors, int y)
        {
            Label[] valueLabels = new Label[titles.Length];
            int x = 30;

            for (int i = 0; i < titles.Length; i++)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(x, y);
                pCard.BackColor = Color.White;

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = colors[i];

                Label lblValue = new Label();
                lblValue.Text = "0";
                lblValue.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblValue.ForeColor = colors[i];
                lblValue.AutoSize = true;
                lblValue.Location = new Point(20, 12);

                Label lblTitle = new Label();
                lblTitle.Text = titles[i];
                lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblTitle.AutoSize = true;
                lblTitle.Location = new Point(20, 50);

                pCard.Controls.Add(accent);
                pCard.Controls.Add(lblValue);
                pCard.Controls.Add(lblTitle);
                contentPanel.Controls.Add(pCard);

                valueLabels[i] = lblValue;
                x += 275;
            }

            return valueLabels;
        }

        // ─── SEARCH / FILTER ──────────────────────────────────────────────────────────

        private void WirePlaceholderSearch(TextBox txt, string placeholder, Action onSearch)
        {
            txt.ForeColor = Color.Gray;

            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };

            txt.TextChanged += (s, e) =>
            {
                if (txt.Text != placeholder)
                    onSearch();
            };
        }

        private void FilterGrid(DataGridView dgv, string keyword)
        {
            keyword = keyword.ToLower();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                bool visible = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().ToLower().Contains(keyword))
                    {
                        visible = true;
                        break;
                    }
                }
                row.Visible = visible;
            }
        }

        // ─── ERROR HELPER ─────────────────────────────────────────────────────────────

        private void ShowDbError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ─── DIALOG FIELD BUILDERS ────────────────────────────────────────────────────

        /// <summary>
        /// Adds a label + single-line TextBox to a dialog form.
        /// Advances <paramref name="y"/> by the combined height so the next
        /// field stacks automatically below this one.
        /// </summary>
        private TextBox DlgAddField(Form dlg, string label, ref int y, int width, string value = "")
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            lbl.AutoSize = true;
            lbl.Location = new Point(20, y);
            dlg.Controls.Add(lbl);
            y += 20;

            TextBox txt = new TextBox();
            txt.Size = new Size(width, 28);
            txt.Location = new Point(20, y);
            txt.Font = new Font("Segoe UI", 9);
            txt.Text = value;
            dlg.Controls.Add(txt);
            y += 38;

            return txt;
        }

        /// <summary>
        /// Adds a label + ComboBox (DropDownList) to a dialog form.
        /// Advances <paramref name="y"/> automatically.
        /// </summary>
        private ComboBox DlgAddCombo(Form dlg, string label, ref int y, int width,
                                     string[] items, string selected = "")
        {
            Label lbl = new Label();
            lbl.Text = label;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            lbl.AutoSize = true;
            lbl.Location = new Point(20, y);
            dlg.Controls.Add(lbl);
            y += 20;

            ComboBox cmb = new ComboBox();
            cmb.Size = new Size(width, 28);
            cmb.Location = new Point(20, y);
            cmb.Font = new Font("Segoe UI", 9);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Items.AddRange(items);

            int idx = cmb.FindStringExact(selected);
            cmb.SelectedIndex = idx >= 0 ? idx : 0;

            dlg.Controls.Add(cmb);
            y += 38;

            return cmb;
        }

        /// <summary>
        /// Adds a Save and Cancel button pair at the bottom of a dialog form.
        /// <paramref name="saveHandler"/> is invoked when Save is clicked.
        /// </summary>
        private void DlgAddSaveCancel(Form dlg, string saveLabel, int y,
                                      EventHandler saveHandler)
        {
            Button btnSave = new Button();
            btnSave.Text = saveLabel.StartsWith("Edit") ? "Save Changes" : "Save";
            btnSave.Size = new Size(120, 34);
            btnSave.Location = new Point(20, y + 10);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += saveHandler;
            dlg.Controls.Add(btnSave);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.Location = new Point(150, y + 10);
            btnCancel.BackColor = Color.FromArgb(229, 231, 235);
            btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);
        }

        // ─── WIN32 ────────────────────────────────────────────────────────────────────

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);
    }
}