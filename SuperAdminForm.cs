using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class SuperAdminForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Button activeButton;
        private string userFirstName;
        private string userLastName;

        // User Management references
        private DataGridView dgvUsers;
        private TextBox txtUserSearch;

        // MSME Management references
        private DataGridView dgvMSME;
        private TextBox txtMSMESearch;

        public SuperAdminForm(string firstName, string lastName)
        {
            InitializeComponent();
            userFirstName = firstName;
            userLastName = lastName;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Size = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "LendWise ERP - Super Admin";
            this.BackColor = Color.FromArgb(245, 245, 245);

            BuildSidebar();
            BuildContentPanel();
        }

        private void BuildSidebar()
        {
            sidebar = new Panel();
            sidebar.Size = new Size(220, 768);
            sidebar.Location = new Point(0, 0);
            sidebar.BackColor = Color.FromArgb(45, 45, 45);

            Panel logoPanel = new Panel();
            logoPanel.Size = new Size(220, 70);
            logoPanel.Location = new Point(0, 0);
            logoPanel.BackColor = Color.FromArgb(35, 35, 35);

            Label lblLogo = new Label();
            lblLogo.Text = "LendWise";
            lblLogo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(16, 14);

            Label lblTagline = new Label();
            lblTagline.Text = "MSME Financing";
            lblTagline.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            lblTagline.ForeColor = Color.FromArgb(180, 180, 180);
            lblTagline.AutoSize = true;
            lblTagline.Location = new Point(16, 38);

            logoPanel.Controls.Add(lblLogo);
            logoPanel.Controls.Add(lblTagline);
            sidebar.Controls.Add(logoPanel);

            Panel navClip = new Panel();
            navClip.Size = new Size(220, 698);
            navClip.Location = new Point(0, 70);
            navClip.BackColor = Color.FromArgb(45, 45, 45);
            navClip.AutoScroll = false;

            Panel navPanel = new Panel();
            navPanel.AutoSize = false;
            navPanel.BackColor = Color.FromArgb(45, 45, 45);
            navPanel.Location = new Point(0, 0);

            int navY = 10;

            navY = AddCategoryHeader(navPanel, "SYSTEM MANAGEMENT", navY);
            navY = AddNavButton(navPanel, "MSME Management", navY, "MSMEManagement");
            navY = AddNavButton(navPanel, "User Management", navY, "UserManagement");

            navY = AddCategoryHeader(navPanel, "LOAN OPERATIONS", navY);
            navY = AddNavButton(navPanel, "Loan Product Config", navY, "LoanProductConfig");

            navY = AddCategoryHeader(navPanel, "ACCOUNT", navY);
            navY = AddNavButton(navPanel, "Logout", navY, "Logout");

            int totalNavHeight = navY + 30;
            navPanel.Size = new Size(203, totalNavHeight);

            VScrollBar vScroll = new VScrollBar();
            vScroll.Size = new Size(17, 698);
            vScroll.Location = new Point(203, 0);
            vScroll.Minimum = 0;
            vScroll.Maximum = Math.Max(0, totalNavHeight - 698 + vScroll.LargeChange - 1);
            vScroll.SmallChange = 36;
            vScroll.LargeChange = 100;
            vScroll.Scroll += (s, e) => { navPanel.Location = new Point(0, -e.NewValue); };

            navClip.MouseWheel += (s, e) =>
            {
                int newVal = Math.Max(vScroll.Minimum,
                             Math.Min(vScroll.Maximum, vScroll.Value - e.Delta / 3));
                vScroll.Value = newVal;
                navPanel.Location = new Point(0, -newVal);
            };

            navClip.Controls.Add(navPanel);
            navClip.Controls.Add(vScroll);
            sidebar.Controls.Add(navClip);
            this.Controls.Add(sidebar);
        }

        private int AddCategoryHeader(Panel parent, string title, int y)
        {
            Label lbl = new Label();
            lbl.Text = title;
            lbl.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(140, 140, 140);
            lbl.AutoSize = false;
            lbl.Size = new Size(200, 24);
            lbl.Location = new Point(12, y + 8);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(lbl);
            return y + 34;
        }

        private int AddNavButton(Panel parent, string text, int y, string tag)
        {
            Button btn = new Button();
            btn.Text = "  " + text;
            btn.Size = new Size(203, 36);
            btn.Location = new Point(0, y);
            btn.BackColor = Color.FromArgb(45, 45, 45);
            btn.ForeColor = Color.FromArgb(210, 210, 210);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
            btn.Tag = tag;
            btn.Click += NavButton_Click;
            parent.Controls.Add(btn);
            return y + 36;
        }

        private void BuildContentPanel()
        {
            Panel header = new Panel();
            header.Size = new Size(1146, 50);
            header.Location = new Point(220, 0);
            header.BackColor = Color.White;

            Label lblHeader = new Label();
            lblHeader.Text = "LendWise Finance ERP System";
            lblHeader.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(45, 45, 45);
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 14);

            Label lblUser = new Label();
            lblUser.Text = userFirstName + " " + userLastName + "  |  Super Admin";
            lblUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(850, 16);

            header.Controls.Add(lblHeader);
            header.Controls.Add(lblUser);
            this.Controls.Add(header);

            contentPanel = new Panel();
            contentPanel.Size = new Size(1146, 718);
            contentPanel.Location = new Point(220, 50);
            contentPanel.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(contentPanel);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Tag.ToString() == "Logout")
            {
                BtnLogout_Click(sender, e);
                return;
            }

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(45, 45, 45);
                activeButton.ForeColor = Color.FromArgb(210, 210, 210);
            }

            btn.BackColor = Color.FromArgb(37, 99, 235);
            btn.ForeColor = Color.White;
            activeButton = btn;

            LoadContent(btn.Tag.ToString());
        }

        private void LoadContent(string module)
        {
            contentPanel.Controls.Clear();
            dgvUsers = null;
            txtUserSearch = null;
            dgvMSME = null;
            txtMSMESearch = null;

            switch (module)
            {
                case "MSMEManagement":
                    LoadMSMEManagement();
                    break;
                case "UserManagement":
                    LoadUserManagement();
                    break;
                case "LoanProductConfig":
                    LoadLoanProductConfig();
                    break;
                default:
                    Label lblPage = new Label();
                    lblPage.Text = module + " — coming soon";
                    lblPage.Font = new Font("Segoe UI", 14, FontStyle.Regular);
                    lblPage.ForeColor = Color.FromArgb(120, 120, 120);
                    lblPage.AutoSize = true;
                    lblPage.Location = new Point(40, 40);
                    contentPanel.Controls.Add(lblPage);
                    break;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // MSME MANAGEMENT — DYNAMIC
        // ═══════════════════════════════════════════════════════════════════════════════

        private void LoadMSMEManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "MSME Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage and monitor MSME enterprises in the system.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            // ── Summary cards (dynamic) ───────────────────────────────────────────────
            // We use Labels so we can update them after DB load
            var cardColors = new[]
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246),
            };
            string[] cardTitles = { "Total MSMEs", "Micro", "Small", "Medium" };
            Label[] cardValueLabels = new Label[4];

            int cx = 30;
            for (int i = 0; i < 4; i++)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = cardColors[i];
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = "—";
                lblVal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                lblVal.ForeColor = cardColors[i];
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);
                cardValueLabels[i] = lblVal;

                Label lblCardTitle = new Label();
                lblCardTitle.Text = cardTitles[i];
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            // ── Toolbar ───────────────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add MSME", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnToggle = MakeToolbarButton("Toggle Status", 200, Color.FromArgb(107, 114, 128));
            btnToggle.Size = new Size(110, 30);
            Button btnDelete = MakeToolbarButton("Delete", 320, Color.FromArgb(239, 68, 68));

            txtMSMESearch = new TextBox();
            txtMSMESearch.Size = new Size(200, 28);
            txtMSMESearch.Location = new Point(860, 8);
            txtMSMESearch.Font = new Font("Segoe UI", 9);
            txtMSMESearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtMSMESearch.Text = "Search by company name...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnToggle, btnDelete, txtMSMESearch });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────────────────
            dgvMSME = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgvMSME.Columns.Add("MSMEID", "MSME ID");
            dgvMSME.Columns.Add("CompanyName", "Company Name");
            dgvMSME.Columns.Add("Tier", "Tier");
            dgvMSME.Columns.Add("UserCount", "Assigned Users");
            dgvMSME.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgvMSME);

            // ── Wire events ───────────────────────────────────────────────────────────
            btnAdd.Click += (s, e) => { if (OpenMSMEDialog("Add New MSME", null)) { RefreshMSMEGrid(cardValueLabels); } };
            btnEdit.Click += (s, e) => { if (OpenEditMSMEDialog(cardValueLabels)) { } };
            btnToggle.Click += (s, e) => ToggleMSMEStatus(cardValueLabels);
            btnDelete.Click += (s, e) => DeleteSelectedMSME(cardValueLabels);

            txtMSMESearch.TextChanged += (s, e) => FilterMSMEGrid(txtMSMESearch.Text);
            txtMSMESearch.GotFocus += (s, e) =>
            {
                if (txtMSMESearch.ForeColor == Color.FromArgb(120, 120, 120))
                { txtMSMESearch.Text = ""; txtMSMESearch.ForeColor = Color.Black; }
            };
            txtMSMESearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtMSMESearch.Text))
                { txtMSMESearch.Text = "Search by company name..."; txtMSMESearch.ForeColor = Color.FromArgb(120, 120, 120); }
            };

            RefreshMSMEGrid(cardValueLabels);
        }

        // ── DB: Load all MSMEs ────────────────────────────────────────────────────────

        private void RefreshMSMEGrid(Label[] cardValueLabels)
        {
            if (dgvMSME == null) return;
            dgvMSME.Rows.Clear();

            int total = 0, micro = 0, small = 0, medium = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Load rows — include count of assigned users per MSME
                    string query = @"
                        SELECT
                            m.MSMEID,
                            m.CompanyName,
                            m.Tier,
                            m.Status,
                            COUNT(um.UserID) AS UserCount
                        FROM MSME m
                        LEFT JOIN UserMSME um ON m.MSMEID = um.MSMEID
                        GROUP BY m.MSMEID, m.CompanyName, m.Tier, m.Status
                        ORDER BY m.MSMEID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string tier = r["Tier"].ToString();
                            string status = r["Status"].ToString();

                            dgvMSME.Rows.Add(
                                r["MSMEID"].ToString(),
                                r["CompanyName"].ToString(),
                                tier,
                                r["UserCount"].ToString(),
                                status
                            );

                            // Only count Active MSMEs in tier cards
                            if (status == "Active")
                            {
                                total++;
                                if (tier == "Micro") micro++;
                                if (tier == "Small") small++;
                                if (tier == "Medium") medium++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading MSMEs:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Update summary cards
            if (cardValueLabels != null)
            {
                cardValueLabels[0].Text = total.ToString();
                cardValueLabels[1].Text = micro.ToString();
                cardValueLabels[2].Text = small.ToString();
                cardValueLabels[3].Text = medium.ToString();
            }
        }

        // ── Search / Filter ───────────────────────────────────────────────────────────

        private void FilterMSMEGrid(string keyword)
        {
            if (dgvMSME == null) return;
            keyword = keyword.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword) || keyword == "search by company name...")
            {
                foreach (DataGridViewRow row in dgvMSME.Rows) row.Visible = true;
                return;
            }

            foreach (DataGridViewRow row in dgvMSME.Rows)
            {
                bool match = false;
                foreach (DataGridViewCell cell in row.Cells)
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(keyword))
                    { match = true; break; }
                row.Visible = match;
            }
        }

        // ── ADD dialog shortcut ───────────────────────────────────────────────────────

        private bool OpenEditMSMEDialog(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            {
                MessageBox.Show("Please select an MSME to edit.", "Edit MSME",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            int msmeID = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            bool saved = OpenMSMEDialog("Edit MSME", msmeID);
            if (saved) RefreshMSMEGrid(cardValueLabels);
            return saved;
        }

        // ── ADD / EDIT dialog ─────────────────────────────────────────────────────────

        private bool OpenMSMEDialog(string title, int? editMSMEID)
        {
            string prefCompany = "";
            string prefTier = "Micro";
            string prefStatus = "Active";

            // Prefill for edit
            if (editMSMEID.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT CompanyName, Tier, Status FROM MSME WHERE MSMEID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", editMSMEID.Value);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    prefCompany = r["CompanyName"].ToString();
                                    prefTier = r["Tier"].ToString();
                                    prefStatus = r["Status"].ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading MSME data:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            // ── Build dialog ──────────────────────────────────────────────────────────
            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(420, 310);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 24;
            const int lw = 350;

            // Company Name
            Label lblCo = new Label();
            lblCo.Text = "Company Name";
            lblCo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblCo.ForeColor = Color.FromArgb(60, 60, 60);
            lblCo.Location = new Point(30, ly);
            lblCo.AutoSize = true;
            dlg.Controls.Add(lblCo);
            ly += 22;

            TextBox txtCompany = new TextBox();
            txtCompany.Size = new Size(lw, 28);
            txtCompany.Location = new Point(30, ly);
            txtCompany.Font = new Font("Segoe UI", 9);
            txtCompany.Text = prefCompany;
            dlg.Controls.Add(txtCompany);
            ly += 40;

            // Tier
            Label lblTier = new Label();
            lblTier.Text = "Tier";
            lblTier.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTier.ForeColor = Color.FromArgb(60, 60, 60);
            lblTier.Location = new Point(30, ly);
            lblTier.AutoSize = true;
            dlg.Controls.Add(lblTier);
            ly += 22;

            ComboBox cmbTier = new ComboBox();
            cmbTier.Size = new Size(lw, 28);
            cmbTier.Location = new Point(30, ly);
            cmbTier.Font = new Font("Segoe UI", 9);
            cmbTier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTier.Items.AddRange(new object[] { "Micro", "Small", "Medium" });
            cmbTier.SelectedItem = prefTier;
            if (cmbTier.SelectedIndex < 0) cmbTier.SelectedIndex = 0;
            dlg.Controls.Add(cmbTier);
            ly += 40;

            // Status
            Label lblStatus = new Label();
            lblStatus.Text = "Status";
            lblStatus.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(60, 60, 60);
            lblStatus.Location = new Point(30, ly);
            lblStatus.AutoSize = true;
            dlg.Controls.Add(lblStatus);
            ly += 22;

            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Size = new Size(lw, 28);
            cmbStatus.Location = new Point(30, ly);
            cmbStatus.Font = new Font("Segoe UI", 9);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedItem = prefStatus;
            if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;
            dlg.Controls.Add(cmbStatus);
            ly += 48;

            // Buttons
            Button btnSave = new Button();
            btnSave.Text = editMSMEID.HasValue ? "Save Changes" : "Create MSME";
            btnSave.Size = new Size(160, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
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

            // ── Save logic ────────────────────────────────────────────────────────────
            bool saved = false;

            btnSave.Click += (s, e) =>
            {
                string company = txtCompany.Text.Trim();
                string tier = cmbTier.SelectedItem.ToString();
                string status = cmbStatus.SelectedItem.ToString();

                if (string.IsNullOrEmpty(company))
                {
                    MessageBox.Show("Company name is required.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        if (!editMSMEID.HasValue)
                        {
                            // ── Check duplicate company name ──────────────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM MSME WHERE CompanyName = @N", conn))
                            {
                                chk.Parameters.AddWithValue("@N", company);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("A company with this name already exists.",
                                        "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── INSERT ────────────────────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO MSME (CompanyName, Tier, Status)
                                VALUES (@CompanyName, @Tier, @Status)", conn))
                            {
                                cmd.Parameters.AddWithValue("@CompanyName", company);
                                cmd.Parameters.AddWithValue("@Tier", tier);
                                cmd.Parameters.AddWithValue("@Status", status);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("MSME created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // ── Check duplicate name (exclude self) ───────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM MSME WHERE CompanyName = @N AND MSMEID <> @ID", conn))
                            {
                                chk.Parameters.AddWithValue("@N", company);
                                chk.Parameters.AddWithValue("@ID", editMSMEID.Value);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("A company with this name already exists.",
                                        "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── UPDATE ────────────────────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE MSME SET
                                    CompanyName = @CompanyName,
                                    Tier        = @Tier,
                                    Status      = @Status
                                WHERE MSMEID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@CompanyName", company);
                                cmd.Parameters.AddWithValue("@Tier", tier);
                                cmd.Parameters.AddWithValue("@Status", status);
                                cmd.Parameters.AddWithValue("@ID", editMSMEID.Value);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("MSME updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    saved = true;
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.ShowDialog();
            return saved;
        }

        // ── TOGGLE STATUS ─────────────────────────────────────────────────────────────

        private void ToggleMSMEStatus(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            {
                MessageBox.Show("Please select an MSME to toggle status.", "Toggle Status",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int msmeID = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            string companyName = dgvMSME.CurrentRow.Cells["CompanyName"].Value.ToString();
            string currentStatus = dgvMSME.CurrentRow.Cells["Status"].Value.ToString();
            string newStatus = currentStatus == "Active" ? "Inactive" : "Active";

            var confirm = MessageBox.Show(
                $"Set \"{companyName}\" to {newStatus}?",
                "Confirm Status Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE MSME SET Status = @S WHERE MSMEID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", newStatus);
                        cmd.Parameters.AddWithValue("@ID", msmeID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshMSMEGrid(cardValueLabels);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DELETE MSME ───────────────────────────────────────────────────────────────

        private void DeleteSelectedMSME(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            {
                MessageBox.Show("Please select an MSME to delete.", "Delete MSME",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int msmeID = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            string companyName = dgvMSME.CurrentRow.Cells["CompanyName"].Value.ToString();
            string userCount = dgvMSME.CurrentRow.Cells["UserCount"].Value.ToString();

            // Warn if users are still assigned
            if (int.TryParse(userCount, out int count) && count > 0)
            {
                MessageBox.Show(
                    $"\"{companyName}\" still has {count} assigned user(s).\n" +
                    "Please reassign or remove those users before deleting this MSME.",
                    "Cannot Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete \"{companyName}\"?\nThis action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Remove any UserMSME links first (safety net)
                    using (SqlCommand del1 = new SqlCommand(
                        "DELETE FROM UserMSME WHERE MSMEID = @ID", conn))
                    {
                        del1.Parameters.AddWithValue("@ID", msmeID);
                        del1.ExecuteNonQuery();
                    }

                    using (SqlCommand del2 = new SqlCommand(
                        "DELETE FROM MSME WHERE MSMEID = @ID", conn))
                    {
                        del2.Parameters.AddWithValue("@ID", msmeID);
                        del2.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("MSME deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshMSMEGrid(cardValueLabels);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting MSME:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // USER MANAGEMENT — DYNAMIC (unchanged from original)
        // ═══════════════════════════════════════════════════════════════════════════════

        private void LoadUserManagement()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "User Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Manage system users and their MSME assignments.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 80);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add User", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDelete = MakeToolbarButton("Delete", 200, Color.FromArgb(239, 68, 68));
            Button btnResetPw = MakeToolbarButton("Reset Password", 280, Color.FromArgb(99, 102, 241));
            Button btnToggle = MakeToolbarButton("Toggle Status", 400, Color.FromArgb(107, 114, 128));
            btnToggle.Size = new Size(110, 30);

            txtUserSearch = new TextBox();
            txtUserSearch.Size = new Size(200, 28);
            txtUserSearch.Location = new Point(860, 8);
            txtUserSearch.Font = new Font("Segoe UI", 9);
            txtUserSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtUserSearch.Text = "Search users...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnResetPw, btnToggle, txtUserSearch });
            contentPanel.Controls.Add(toolbar);

            dgvUsers = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgvUsers.Columns.Add("UserID", "User ID");
            dgvUsers.Columns.Add("FirstName", "First Name");
            dgvUsers.Columns.Add("LastName", "Last Name");
            dgvUsers.Columns.Add("Username", "Username");
            dgvUsers.Columns.Add("Role", "Role");
            dgvUsers.Columns.Add("Company", "MSME / Company");
            dgvUsers.Columns.Add("Tier", "Tier");
            dgvUsers.Columns.Add("Status", "Status");

            contentPanel.Controls.Add(dgvUsers);

            btnAdd.Click += (s, e) => OpenAddUserDialog();
            btnEdit.Click += (s, e) => OpenEditUserDialog();
            btnDelete.Click += (s, e) => DeleteSelectedUser();
            btnResetPw.Click += (s, e) => OpenResetPasswordDialog();
            btnToggle.Click += (s, e) => ToggleUserStatus();

            txtUserSearch.TextChanged += (s, e) => FilterUserGrid(txtUserSearch.Text);
            txtUserSearch.GotFocus += (s, e) =>
            {
                if (txtUserSearch.ForeColor == Color.FromArgb(120, 120, 120))
                { txtUserSearch.Text = ""; txtUserSearch.ForeColor = Color.Black; }
            };
            txtUserSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUserSearch.Text))
                { txtUserSearch.Text = "Search users..."; txtUserSearch.ForeColor = Color.FromArgb(120, 120, 120); }
            };

            RefreshUserGrid();
        }

        private void RefreshUserGrid()
        {
            if (dgvUsers == null) return;
            dgvUsers.Rows.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT
                            u.UserID, u.FirstName, u.LastName, u.Username, u.Role, u.Status,
                            ISNULL(m.CompanyName, '— No MSME —') AS CompanyName,
                            ISNULL(m.Tier, '—') AS Tier
                        FROM Users u
                        LEFT JOIN UserMSME um ON u.UserID = um.UserID
                        LEFT JOIN MSME m ON um.MSMEID = m.MSMEID
                        ORDER BY u.UserID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            dgvUsers.Rows.Add(
                                r["UserID"].ToString(), r["FirstName"].ToString(),
                                r["LastName"].ToString(), r["Username"].ToString(),
                                r["Role"].ToString(), r["CompanyName"].ToString(),
                                r["Tier"].ToString(), r["Status"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users:\n" + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterUserGrid(string keyword)
        {
            if (dgvUsers == null) return;
            keyword = keyword.Trim().ToLower();
            if (string.IsNullOrEmpty(keyword) || keyword == "search users...")
            { foreach (DataGridViewRow row in dgvUsers.Rows) row.Visible = true; return; }
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                bool match = false;
                foreach (DataGridViewCell cell in row.Cells)
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(keyword))
                    { match = true; break; }
                row.Visible = match;
            }
        }

        private void OpenAddUserDialog()
        {
            Form dlg = BuildUserDialog("Add New User", null);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshUserGrid();
        }

        private void OpenEditUserDialog()
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to edit.", "Edit User",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int userID = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            Form dlg = BuildUserDialog("Edit User", userID);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshUserGrid();
        }

        private Form BuildUserDialog(string title, int? editUserID)
        {
            DataTable dtMSME = new DataTable();
            dtMSME.Columns.Add("MSMEID", typeof(int));
            dtMSME.Columns.Add("Display");
            dtMSME.Rows.Add(0, "— No MSME Assignment —");

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string q = "SELECT MSMEID, CompanyName + ' (' + Tier + ')' AS Display FROM MSME WHERE Status = 'Active' ORDER BY CompanyName";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            dtMSME.Rows.Add(r["MSMEID"], r["Display"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading MSME list:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            string prefFirst = "", prefLast = "", prefUsername = "", prefRole = "Admin", prefStatus = "Active";
            int prefMSMEID = 0;

            if (editUserID.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        string q = @"
                            SELECT u.FirstName, u.LastName, u.Username, u.Role, u.Status,
                                   ISNULL(um.MSMEID, 0) AS MSMEID
                            FROM Users u
                            LEFT JOIN UserMSME um ON u.UserID = um.UserID
                            WHERE u.UserID = @ID";
                        using (SqlCommand cmd = new SqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", editUserID.Value);
                            using (SqlDataReader r = cmd.ExecuteReader())
                                if (r.Read())
                                {
                                    prefFirst = r["FirstName"].ToString();
                                    prefLast = r["LastName"].ToString();
                                    prefUsername = r["Username"].ToString();
                                    prefRole = r["Role"].ToString();
                                    prefStatus = r["Status"].ToString();
                                    prefMSMEID = int.Parse(r["MSMEID"].ToString());
                                }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user data:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(440, editUserID.HasValue ? 500 : 560);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20;
            const int lw = 380;

            Action<string> addLabel = (text) =>
            {
                Label lbl = new Label();
                lbl.Text = text;
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(60, 60, 60);
                lbl.Location = new Point(30, ly);
                lbl.AutoSize = true;
                dlg.Controls.Add(lbl);
                ly += 22;
            };

            Func<string, Control> addTextBox = (placeholder) =>
            {
                TextBox tb = new TextBox();
                tb.Size = new Size(lw, 28);
                tb.Location = new Point(30, ly);
                tb.Font = new Font("Segoe UI", 9);
                tb.Text = placeholder;
                dlg.Controls.Add(tb);
                ly += 38;
                return tb;
            };

            addLabel("First Name");
            TextBox txtFirst = (TextBox)addTextBox(prefFirst);

            addLabel("Last Name");
            TextBox txtLast = (TextBox)addTextBox(prefLast);

            addLabel("Username");
            TextBox txtUsername = (TextBox)addTextBox(prefUsername);

            TextBox txtPassword = null;
            if (!editUserID.HasValue)
            {
                addLabel("Password");
                txtPassword = new TextBox();
                txtPassword.Size = new Size(lw, 28);
                txtPassword.Location = new Point(30, ly);
                txtPassword.Font = new Font("Segoe UI", 9);
                txtPassword.PasswordChar = '●';
                dlg.Controls.Add(txtPassword);
                ly += 38;
            }

            addLabel("Role");
            ComboBox cmbRole = new ComboBox();
            cmbRole.Size = new Size(lw, 28);
            cmbRole.Location = new Point(30, ly);
            cmbRole.Font = new Font("Segoe UI", 9);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Admin", "Manager", "Employee" });
            cmbRole.SelectedItem = prefRole;
            if (cmbRole.SelectedIndex < 0) cmbRole.SelectedIndex = 0;
            dlg.Controls.Add(cmbRole);
            ly += 38;

            addLabel("Assign to MSME");
            ComboBox cmbMSME = new ComboBox();
            cmbMSME.Size = new Size(lw, 28);
            cmbMSME.Location = new Point(30, ly);
            cmbMSME.Font = new Font("Segoe UI", 9);
            cmbMSME.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMSME.DataSource = dtMSME;
            cmbMSME.DisplayMember = "Display";
            cmbMSME.ValueMember = "MSMEID";
            foreach (DataRowView drv in dtMSME.DefaultView)
                if ((int)drv["MSMEID"] == prefMSMEID) { cmbMSME.SelectedItem = drv; break; }
            dlg.Controls.Add(cmbMSME);
            ly += 38;

            addLabel("Status");
            ComboBox cmbStatus = new ComboBox();
            cmbStatus.Size = new Size(lw, 28);
            cmbStatus.Location = new Point(30, ly);
            cmbStatus.Font = new Font("Segoe UI", 9);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedItem = prefStatus;
            if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;
            dlg.Controls.Add(cmbStatus);
            ly += 48;

            Button btnSave = new Button();
            btnSave.Text = editUserID.HasValue ? "Save Changes" : "Create User";
            btnSave.Size = new Size(180, 36);
            btnSave.Location = new Point(30, ly);
            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            dlg.Controls.Add(btnSave);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.Location = new Point(220, ly);
            btnCancel.BackColor = Color.FromArgb(230, 230, 230);
            btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
            btnCancel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);

            btnSave.Click += (s, e) =>
            {
                string firstName = txtFirst.Text.Trim();
                string lastName = txtLast.Text.Trim();
                string username = txtUsername.Text.Trim();
                string role = cmbRole.SelectedItem.ToString();
                string status = cmbStatus.SelectedItem.ToString();
                int msmeID = (int)((DataRowView)cmbMSME.SelectedItem)["MSMEID"];

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("First name, last name, and username are required.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!editUserID.HasValue && (txtPassword == null || string.IsNullOrEmpty(txtPassword.Text)))
                {
                    MessageBox.Show("Password is required.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        if (!editUserID.HasValue)
                        {
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM Users WHERE Username = @U", conn))
                            {
                                chk.Parameters.AddWithValue("@U", username);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("Username already exists.", "Duplicate Username",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            string hashedPw = HashSHA256(txtPassword.Text);
                            int newUserID;
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO Users (Username, Password, FirstName, LastName, Role, Status)
                                OUTPUT INSERTED.UserID
                                VALUES (@Username, @Password, @FirstName, @LastName, @Role, @Status)", conn))
                            {
                                cmd.Parameters.AddWithValue("@Username", username);
                                cmd.Parameters.AddWithValue("@Password", hashedPw);
                                cmd.Parameters.AddWithValue("@FirstName", firstName);
                                cmd.Parameters.AddWithValue("@LastName", lastName);
                                cmd.Parameters.AddWithValue("@Role", role);
                                cmd.Parameters.AddWithValue("@Status", status);
                                newUserID = (int)cmd.ExecuteScalar();
                            }

                            if (msmeID > 0)
                                using (SqlCommand cmd = new SqlCommand(
                                    "INSERT INTO UserMSME (UserID, MSMEID) VALUES (@UID, @MID)", conn))
                                {
                                    cmd.Parameters.AddWithValue("@UID", newUserID);
                                    cmd.Parameters.AddWithValue("@MID", msmeID);
                                    cmd.ExecuteNonQuery();
                                }

                            MessageBox.Show("User created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM Users WHERE Username = @U AND UserID <> @ID", conn))
                            {
                                chk.Parameters.AddWithValue("@U", username);
                                chk.Parameters.AddWithValue("@ID", editUserID.Value);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("Username already exists.", "Duplicate Username",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE Users SET
                                    FirstName = @FirstName, LastName = @LastName,
                                    Username  = @Username,  Role     = @Role,
                                    Status    = @Status
                                WHERE UserID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@FirstName", firstName);
                                cmd.Parameters.AddWithValue("@LastName", lastName);
                                cmd.Parameters.AddWithValue("@Username", username);
                                cmd.Parameters.AddWithValue("@Role", role);
                                cmd.Parameters.AddWithValue("@Status", status);
                                cmd.Parameters.AddWithValue("@ID", editUserID.Value);
                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand del = new SqlCommand(
                                "DELETE FROM UserMSME WHERE UserID = @UID", conn))
                            {
                                del.Parameters.AddWithValue("@UID", editUserID.Value);
                                del.ExecuteNonQuery();
                            }

                            if (msmeID > 0)
                                using (SqlCommand ins = new SqlCommand(
                                    "INSERT INTO UserMSME (UserID, MSMEID) VALUES (@UID, @MID)", conn))
                                {
                                    ins.Parameters.AddWithValue("@UID", editUserID.Value);
                                    ins.Parameters.AddWithValue("@MID", msmeID);
                                    ins.ExecuteNonQuery();
                                }

                            MessageBox.Show("User updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            return dlg;
        }

        private void DeleteSelectedUser()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.", "Delete User",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userID = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string fullName = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " + dgvUsers.CurrentRow.Cells["LastName"].Value;
            string role = dgvUsers.CurrentRow.Cells["Role"].Value.ToString();

            if (role == "SuperAdmin")
            {
                MessageBox.Show("Super Admin accounts cannot be deleted.", "Restricted",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete user \"{fullName}\"?\nThis action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand del1 = new SqlCommand("DELETE FROM UserMSME WHERE UserID = @ID", conn))
                    {
                        del1.Parameters.AddWithValue("@ID", userID);
                        del1.ExecuteNonQuery();
                    }
                    using (SqlCommand del2 = new SqlCommand("DELETE FROM Users WHERE UserID = @ID", conn))
                    {
                        del2.Parameters.AddWithValue("@ID", userID);
                        del2.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("User deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshUserGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenResetPasswordDialog()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to reset the password.", "Reset Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userID = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string fullName = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " + dgvUsers.CurrentRow.Cells["LastName"].Value;

            Form dlg = new Form();
            dlg.Text = "Reset Password — " + fullName;
            dlg.Size = new Size(380, 240);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            Label lblInfo = new Label();
            lblInfo.Text = "Set a new password for: " + fullName;
            lblInfo.Font = new Font("Segoe UI", 9);
            lblInfo.ForeColor = Color.FromArgb(80, 80, 80);
            lblInfo.Location = new Point(30, 25);
            lblInfo.Size = new Size(310, 20);
            dlg.Controls.Add(lblInfo);

            Label lblNew = new Label();
            lblNew.Text = "New Password";
            lblNew.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblNew.ForeColor = Color.FromArgb(60, 60, 60);
            lblNew.Location = new Point(30, 60);
            lblNew.AutoSize = true;
            dlg.Controls.Add(lblNew);

            TextBox txtNew = new TextBox();
            txtNew.Size = new Size(310, 28);
            txtNew.Location = new Point(30, 82);
            txtNew.Font = new Font("Segoe UI", 9);
            txtNew.PasswordChar = '●';
            dlg.Controls.Add(txtNew);

            Label lblConfirm = new Label();
            lblConfirm.Text = "Confirm Password";
            lblConfirm.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblConfirm.ForeColor = Color.FromArgb(60, 60, 60);
            lblConfirm.Location = new Point(30, 118);
            lblConfirm.AutoSize = true;
            dlg.Controls.Add(lblConfirm);

            TextBox txtConfirm = new TextBox();
            txtConfirm.Size = new Size(310, 28);
            txtConfirm.Location = new Point(30, 140);
            txtConfirm.Font = new Font("Segoe UI", 9);
            txtConfirm.PasswordChar = '●';
            dlg.Controls.Add(txtConfirm);

            Button btnReset = new Button();
            btnReset.Text = "Reset Password";
            btnReset.Size = new Size(150, 34);
            btnReset.Location = new Point(30, 185);
            btnReset.BackColor = Color.FromArgb(99, 102, 241);
            btnReset.ForeColor = Color.White;
            btnReset.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Cursor = Cursors.Hand;
            dlg.Controls.Add(btnReset);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.Location = new Point(190, 185);
            btnCancel.BackColor = Color.FromArgb(230, 230, 230);
            btnCancel.ForeColor = Color.FromArgb(60, 60, 60);
            btnCancel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => dlg.Close();
            dlg.Controls.Add(btnCancel);

            btnReset.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNew.Text))
                {
                    MessageBox.Show("Password cannot be empty.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtNew.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string hashed = HashSHA256(txtNew.Text);
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Users SET Password = @P WHERE UserID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@P", hashed);
                            cmd.Parameters.AddWithValue("@ID", userID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Password reset successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error resetting password:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.ShowDialog();
        }

        private void ToggleUserStatus()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to toggle status.", "Toggle Status",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userID = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string currentStatus = dgvUsers.CurrentRow.Cells["Status"].Value.ToString();
            string newStatus = currentStatus == "Active" ? "Inactive" : "Active";
            string fullName = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " + dgvUsers.CurrentRow.Cells["LastName"].Value;

            var confirm = MessageBox.Show(
                $"Set user \"{fullName}\" to {newStatus}?",
                "Confirm Status Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET Status = @S WHERE UserID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", newStatus);
                        cmd.Parameters.AddWithValue("@ID", userID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshUserGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string HashSHA256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // LOAN PRODUCT CONFIGURATION — STATIC (unchanged)
        // ═══════════════════════════════════════════════════════════════════════════════

        private void LoadLoanProductConfig()
        {
            Label lblTitle = new Label();
            lblTitle.Text = "Loan Product Configuration";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 45, 45);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 25);
            contentPanel.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "Define and manage loan products, interest rates, and terms.";
            lblSub.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSub.ForeColor = Color.FromArgb(140, 140, 140);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(32, 55);
            contentPanel.Controls.Add(lblSub);

            var cards = new[]
            {
                new { Title = "Total Products",  Value = "8",    Color = Color.FromArgb(37, 99, 235)   },
                new { Title = "Active Products", Value = "6",    Color = Color.FromArgb(16, 185, 129)  },
                new { Title = "Inactive",        Value = "2",    Color = Color.FromArgb(107, 114, 128) },
                new { Title = "Avg Interest",    Value = "2.8%", Color = Color.FromArgb(245, 158, 11)  },
            };

            int cx = 30;
            foreach (var card in cards)
            {
                Panel pCard = new Panel();
                pCard.Size = new Size(255, 80);
                pCard.Location = new Point(cx, 85);
                pCard.BackColor = Color.White;
                pCard.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, 255, 80, 10, 10));

                Panel accent = new Panel();
                accent.Size = new Size(5, 80);
                accent.Location = new Point(0, 0);
                accent.BackColor = card.Color;
                pCard.Controls.Add(accent);

                Label lblVal = new Label();
                lblVal.Text = card.Value;
                lblVal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
                lblVal.ForeColor = card.Color;
                lblVal.AutoSize = true;
                lblVal.Location = new Point(20, 12);
                pCard.Controls.Add(lblVal);

                Label lblCardTitle = new Label();
                lblCardTitle.Text = card.Title;
                lblCardTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblCardTitle.ForeColor = Color.FromArgb(100, 100, 100);
                lblCardTitle.AutoSize = true;
                lblCardTitle.Location = new Point(20, 50);
                pCard.Controls.Add(lblCardTitle);

                contentPanel.Controls.Add(pCard);
                cx += 275;
            }

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add Product", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDeactivate = MakeToolbarButton("Deactivate", 195, Color.FromArgb(107, 114, 128));
            Button btnExport = MakeToolbarButton("Export", 290, Color.FromArgb(16, 185, 129));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search products...";

            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ProductID", "Product ID");
            dgv.Columns.Add("ProductName", "Product Name");
            dgv.Columns.Add("Tier", "Tier");
            dgv.Columns.Add("MinAmount", "Min Amount (₱)");
            dgv.Columns.Add("MaxAmount", "Max Amount (₱)");
            dgv.Columns.Add("InterestRate", "Interest Rate");
            dgv.Columns.Add("MinTerm", "Min Term");
            dgv.Columns.Add("MaxTerm", "Max Term");
            dgv.Columns.Add("Penalty", "Penalty Rate");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("PRD-001", "Micro Business Loan", "Micro", "5,000.00", "50,000.00", "2.5%/mo", "3 mos", "24 mos", "5%", "Active");
            dgv.Rows.Add("PRD-002", "Quick Cash Loan", "Micro", "1,000.00", "20,000.00", "3.0%/mo", "1 mo", "12 mos", "5%", "Active");
            dgv.Rows.Add("PRD-003", "SME Growth Loan", "Small", "50,000.00", "300,000.00", "2.0%/mo", "6 mos", "36 mos", "3%", "Active");
            dgv.Rows.Add("PRD-004", "SME Expansion Loan", "Small", "100,000.00", "500,000.00", "1.8%/mo", "12 mos", "48 mos", "3%", "Active");
            dgv.Rows.Add("PRD-005", "Equipment Financing", "Small", "50,000.00", "400,000.00", "1.5%/mo", "12 mos", "60 mos", "3%", "Active");
            dgv.Rows.Add("PRD-006", "Corporate Loan", "Medium", "500,000.00", "5,000,000.00", "1.2%/mo", "12 mos", "84 mos", "2%", "Active");
            dgv.Rows.Add("PRD-007", "Working Capital Loan", "Medium", "200,000.00", "2,000,000.00", "1.5%/mo", "6 mos", "36 mos", "2%", "Inactive");
            dgv.Rows.Add("PRD-008", "Property Backed Loan", "Medium", "1,000,000.00", "10,000,000.00", "1.0%/mo", "24 mos", "120 mos", "2%", "Inactive");

            contentPanel.Controls.Add(dgv);
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SHARED HELPERS
        // ═══════════════════════════════════════════════════════════════════════════════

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

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }
    }
}