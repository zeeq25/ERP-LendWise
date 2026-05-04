using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class SuperAdminForm
    {
        // ═══════════════════════════════════════════════════════════════════════════
        // MSME MANAGEMENT
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadMSMEManagement()
        {
            AddPageTitle("MSME Management", "Manage and monitor MSME enterprises in the system.");

            Label[] cardValueLabels = BuildSummaryCards(
                new[] { "Total MSMEs", "Micro", "Small", "Medium" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(139, 92, 246)
                }, 85);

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

            dgvMSME = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgvMSME.Columns.Add("MSMEID", "MSME ID");
            dgvMSME.Columns.Add("CompanyName", "Company Name");
            dgvMSME.Columns.Add("Tier", "Tier");
            dgvMSME.Columns.Add("ContactEmail", "Contact Email");
            dgvMSME.Columns.Add("ContactPhone", "Contact Phone");
            dgvMSME.Columns.Add("UserCount", "Assigned Users");
            dgvMSME.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgvMSME);

            btnAdd.Click += (s, e) => { if (OpenMSMEDialog("Add New MSME", null)) RefreshMSMEGrid(cardValueLabels); };
            btnEdit.Click += (s, e) => OpenEditMSMEDialog(cardValueLabels);
            btnToggle.Click += (s, e) => ToggleMSMEStatus(cardValueLabels);
            btnDelete.Click += (s, e) => DeleteSelectedMSME(cardValueLabels);

            WirePlaceholderSearch(txtMSMESearch, "Search by company name...",
                () => FilterGrid(dgvMSME, txtMSMESearch.Text));

            RefreshMSMEGrid(cardValueLabels);
        }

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
                    string q = @"
                        SELECT m.MSMEID, m.CompanyName, m.Tier, m.Status,
                               m.ContactEmail, m.ContactPhone,
                               COUNT(um.UserID) AS UserCount
                        FROM   MSME m
                        LEFT JOIN UserMSME um ON m.MSMEID = um.MSMEID
                        GROUP BY m.MSMEID, m.CompanyName, m.Tier, m.Status,
                                 m.ContactEmail, m.ContactPhone
                        ORDER BY m.MSMEID";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            string tier = r["Tier"].ToString();
                            string status = r["Status"].ToString();

                            dgvMSME.Rows.Add(
                                r["MSMEID"].ToString(),
                                r["CompanyName"].ToString(),
                                tier,
                                r["ContactEmail"] == DBNull.Value ? "" : r["ContactEmail"].ToString(),
                                r["ContactPhone"] == DBNull.Value ? "" : r["ContactPhone"].ToString(),
                                r["UserCount"].ToString(),
                                status);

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
            catch (Exception ex) { ShowDbError(ex); }

            if (cardValueLabels != null)
            {
                cardValueLabels[0].Text = total.ToString();
                cardValueLabels[1].Text = micro.ToString();
                cardValueLabels[2].Text = small.ToString();
                cardValueLabels[3].Text = medium.ToString();
            }
        }

        private void OpenEditMSMEDialog(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            { ShowSelectWarning("an MSME to edit"); return; }

            int id = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            if (OpenMSMEDialog("Edit MSME", id))
                RefreshMSMEGrid(cardValueLabels);
        }

        private bool OpenMSMEDialog(string title, int? editID)
        {
            string prefCompany = "", prefTier = "Micro", prefStatus = "Active";
            string prefEmail = "", prefPhone = "";

            if (editID.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            @"SELECT CompanyName, Tier, Status, ContactEmail, ContactPhone
                              FROM MSME WHERE MSMEID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", editID.Value);
                            using (SqlDataReader r = cmd.ExecuteReader())
                                if (r.Read())
                                {
                                    prefCompany = r["CompanyName"].ToString();
                                    prefTier = r["Tier"].ToString();
                                    prefStatus = r["Status"].ToString();
                                    prefEmail = r["ContactEmail"] == DBNull.Value ? "" : r["ContactEmail"].ToString();
                                    prefPhone = r["ContactPhone"] == DBNull.Value ? "" : r["ContactPhone"].ToString();
                                }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return false; }
            }

            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(420, 420);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 24; const int lw = 350;
            var txtCompany = DlgAddField(dlg, "Company Name", ref ly, lw, prefCompany);
            var cmbTier = DlgAddCombo(dlg, "Tier", ref ly, lw, new[] { "Micro", "Small", "Medium" }, prefTier);
            var cmbStatus = DlgAddCombo(dlg, "Status", ref ly, lw, new[] { "Active", "Inactive" }, prefStatus);
            var txtEmail = DlgAddField(dlg, "Contact Email", ref ly, lw, prefEmail);
            var txtPhone = DlgAddField(dlg, "Contact Phone", ref ly, lw, prefPhone);

            bool saved = false;
            DlgAddSaveCancel(dlg, editID.HasValue ? "Save Changes" : "Create MSME", ly, (s, e) =>
            {
                string company = txtCompany.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (string.IsNullOrEmpty(company))
                { ShowSelectWarning("a company name"); return; }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        if (!editID.HasValue)
                        {
                            // ── Duplicate check ──────────────────────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM MSME WHERE CompanyName = @N", conn))
                            {
                                chk.Parameters.AddWithValue("@N", company);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("A company with this name already exists.",
                                        "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── INSERT ───────────────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO MSME
                                    (CompanyName, Tier, Status,
                                     CreatedByUserID, CreatedAt,
                                     ContactEmail, ContactPhone)
                                VALUES
                                    (@C, @T, @S,
                                     @CBy, GETDATE(),
                                     @Email, @Phone)", conn))
                            {
                                cmd.Parameters.AddWithValue("@C", company);
                                cmd.Parameters.AddWithValue("@T", cmbTier.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@CBy", Program.LoggedInUserID);
                                cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                                cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("MSME created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // ── Duplicate check ──────────────────────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM MSME WHERE CompanyName = @N AND MSMEID <> @ID", conn))
                            {
                                chk.Parameters.AddWithValue("@N", company);
                                chk.Parameters.AddWithValue("@ID", editID.Value);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("A company with this name already exists.",
                                        "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── UPDATE ───────────────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE MSME
                                SET    CompanyName  = @C,
                                       Tier         = @T,
                                       Status       = @S,
                                       ContactEmail = @Email,
                                       ContactPhone = @Phone
                                WHERE  MSMEID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@C", company);
                                cmd.Parameters.AddWithValue("@T", cmbTier.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@S", cmbStatus.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                                cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                                cmd.Parameters.AddWithValue("@ID", editID.Value);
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
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
            return saved;
        }

        private void ToggleMSMEStatus(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            { ShowSelectWarning("an MSME to toggle"); return; }

            int id = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            string name = dgvMSME.CurrentRow.Cells["CompanyName"].Value.ToString();
            string current = dgvMSME.CurrentRow.Cells["Status"].Value.ToString();
            string next = current == "Active" ? "Inactive" : "Active";

            if (MessageBox.Show($"Set \"{name}\" to {next}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE MSME SET Status = @S WHERE MSMEID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", next);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshMSMEGrid(cardValueLabels);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void DeleteSelectedMSME(Label[] cardValueLabels)
        {
            if (dgvMSME == null || dgvMSME.CurrentRow == null)
            { ShowSelectWarning("an MSME to delete"); return; }

            int id = int.Parse(dgvMSME.CurrentRow.Cells["MSMEID"].Value.ToString());
            string name = dgvMSME.CurrentRow.Cells["CompanyName"].Value.ToString();
            string userCount = dgvMSME.CurrentRow.Cells["UserCount"].Value.ToString();

            if (int.TryParse(userCount, out int count) && count > 0)
            {
                MessageBox.Show(
                    $"\"{name}\" still has {count} assigned user(s).\n" +
                    "Please reassign or remove those users before deleting.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Permanently delete \"{name}\"? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM UserMSME WHERE MSMEID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }

                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM MSME WHERE MSMEID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }
                }
                MessageBox.Show("MSME deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshMSMEGrid(cardValueLabels);
            }
            catch (Exception ex) { ShowDbError(ex); }
        }
    }
}