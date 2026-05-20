using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        // ═══════════════════════════════════════════════════════════════════════════
        // USER MANAGEMENT
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadUserManagement()
        {
            AddPageTitle("User Management", "Manage users within your company.");

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 80);
            toolbar.BackColor = Color.White;

            Button btnAdd = MakeToolbarButton("+ Add User", 10, Color.FromArgb(37, 99, 235));
            Button btnEdit = MakeToolbarButton("Edit", 120, Color.FromArgb(245, 158, 11));
            Button btnDelete = MakeToolbarButton("Delete", 200, Color.FromArgb(239, 68, 68));
            Button btnResetPw = MakeToolbarButton("Reset Password", 280, Color.FromArgb(99, 102, 241));
            btnResetPw.Size = new Size(120, 30);
            Button btnToggle = MakeToolbarButton("Toggle Status", 410, Color.FromArgb(107, 114, 128));
            btnToggle.Size = new Size(110, 30);

            txtUserSearch = new TextBox();
            txtUserSearch.Size = new Size(200, 28);
            txtUserSearch.Location = new Point(860, 8);
            txtUserSearch.Font = new Font("Segoe UI", 9);
            txtUserSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtUserSearch.Text = "Search users...";

            toolbar.Controls.AddRange(new Control[]
                { btnAdd, btnEdit, btnDelete, btnResetPw, btnToggle, txtUserSearch });
            contentPanel.Controls.Add(toolbar);

            dgvUsers = BuildDataGrid(new Point(30, 135), new Size(1080, 530));
            dgvUsers.Columns.Add("UserID", "User ID");
            dgvUsers.Columns.Add("FirstName", "First Name");
            dgvUsers.Columns.Add("LastName", "Last Name");
            dgvUsers.Columns.Add("Username", "Username");
            dgvUsers.Columns.Add("Role", "Role");
            dgvUsers.Columns.Add("Status", "Status");
            dgvUsers.Columns.Add("LastLogin", "Last Login");
            contentPanel.Controls.Add(dgvUsers);

            btnAdd.Click += (s, e) => OpenAddUserDialog();
            btnEdit.Click += (s, e) => OpenEditUserDialog();
            btnDelete.Click += (s, e) => DeleteSelectedUser();
            btnResetPw.Click += (s, e) => OpenResetPasswordDialog();
            btnToggle.Click += (s, e) => ToggleUserStatus();

            WirePlaceholderSearch(txtUserSearch, "Search users...",
                () => FilterGrid(dgvUsers, txtUserSearch.Text));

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
                    string q = @"
                        SELECT u.UserID, u.FirstName, u.LastName, u.Username,
                               u.Role, u.Status,
                               ISNULL(CONVERT(VARCHAR, u.LastLogin, 120), '— Never —') AS LastLogin
                        FROM   Users u
                        JOIN   UserMSME um ON u.UserID  = um.UserID
                        WHERE  um.MSMEID = @MID
                        AND    u.Role IN ('Manager', 'Employee')
                        ORDER  BY u.UserID";
                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                                dgvUsers.Rows.Add(
                                    r["UserID"].ToString(),
                                    r["FirstName"].ToString(),
                                    r["LastName"].ToString(),
                                    r["Username"].ToString(),
                                    r["Role"].ToString(),
                                    r["Status"].ToString(),
                                    r["LastLogin"].ToString());
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void OpenAddUserDialog()
        {
            Form dlg = BuildUserDialog("Add New User", null);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshUserGrid();
        }

        private void OpenEditUserDialog()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            { ShowSelectWarning("a user to edit"); return; }
            int id = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            Form dlg = BuildUserDialog("Edit User", id);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshUserGrid();
        }

        private Form BuildUserDialog(string title, int? editUserID)
        {
            // ── Prefill for edit ───────────────────────────────────────────────────
            string prefFirst = "", prefLast = "", prefUsername = "";
            string prefRole = "Manager", prefStatus = "Active";

            if (editUserID.HasValue)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT FirstName, LastName, Username, Role, Status
                            FROM   Users WHERE UserID = @ID", conn))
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
                                }
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); }
            }

            // ── Build dialog ───────────────────────────────────────────────────────
            Form dlg = new Form();
            dlg.Text = title;
            dlg.Size = new Size(440, editUserID.HasValue ? 420 : 480);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 380;

            var txtFirst = DlgAddField(dlg, "First Name", ref ly, lw, prefFirst);
            var txtLast = DlgAddField(dlg, "Last Name", ref ly, lw, prefLast);
            var txtUsername = DlgAddField(dlg, "Username", ref ly, lw, prefUsername);

            TextBox txtPassword = null;
            if (!editUserID.HasValue)
            {
                DlgAddLabel(dlg, "Password", ref ly);
                txtPassword = new TextBox();
                txtPassword.Size = new Size(lw, 28);
                txtPassword.Location = new Point(30, ly);
                txtPassword.Font = new Font("Segoe UI", 9);
                txtPassword.PasswordChar = '●';
                dlg.Controls.Add(txtPassword);
                ly += 38;
            }

            // Admin can only create Manager or Employee
            var cmbRole = DlgAddCombo(dlg, "Role", ref ly, lw,
                new[] { "Manager", "Employee" }, prefRole);
            var cmbStatus = DlgAddCombo(dlg, "Status", ref ly, lw,
                new[] { "Active", "Inactive" }, prefStatus);

            // ── Position field (used for Employees table) ──────────────────────────
            var txtPosition = DlgAddField(dlg, "Position / Job Title", ref ly, lw, prefRole);
            dlg.Size = new Size(dlg.Width, dlg.Height + 60);   // grow dialog to fit new field

            DlgAddSaveCancel(dlg, editUserID.HasValue ? "Save Changes" : "Create User", ly, (s, e) =>
            {
                string fn = txtFirst.Text.Trim();
                string ln = txtLast.Text.Trim();
                string un = txtUsername.Text.Trim();
                string role = cmbRole.SelectedItem.ToString();
                string stat = cmbStatus.SelectedItem.ToString();
                string position = string.IsNullOrWhiteSpace(txtPosition.Text.Trim())
                                    ? role   // fall back to role name if blank
                                    : txtPosition.Text.Trim();

                if (string.IsNullOrEmpty(fn) || string.IsNullOrEmpty(ln) || string.IsNullOrEmpty(un))
                {
                    MessageBox.Show("First name, last name, and username are required.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!editUserID.HasValue && string.IsNullOrEmpty(txtPassword?.Text))
                {
                    MessageBox.Show("Password is required.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        if (!editUserID.HasValue)
                        {
                            // ── Duplicate check ──────────────────────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM Users WHERE Username = @U", conn))
                            {
                                chk.Parameters.AddWithValue("@U", un);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("Username already exists.", "Duplicate",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── INSERT Users ─────────────────────────────────────
                            int newID;
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO Users
                                    (Username, Password, FirstName, LastName,
                                     Role, Status, CreatedByUserID, CreatedAt)
                                OUTPUT INSERTED.UserID
                                VALUES
                                    (@U, @P, @F, @L,
                                     @R, @S, @CBy, GETDATE())", conn))
                            {
                                cmd.Parameters.AddWithValue("@U", un);
                                cmd.Parameters.AddWithValue("@P", HashSHA256(txtPassword.Text));
                                cmd.Parameters.AddWithValue("@F", fn);
                                cmd.Parameters.AddWithValue("@L", ln);
                                cmd.Parameters.AddWithValue("@R", role);
                                cmd.Parameters.AddWithValue("@S", stat);
                                cmd.Parameters.AddWithValue("@CBy", Program.LoggedInUserID);
                                newID = (int)cmd.ExecuteScalar();
                            }

                            // ── INSERT UserMSME ──────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(
                                "INSERT INTO UserMSME (UserID, MSMEID) VALUES (@UID, @MID)", conn))
                            {
                                cmd.Parameters.AddWithValue("@UID", newID);
                                cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                cmd.ExecuteNonQuery();
                            }

                            // ── INSERT Employees (auto-sync) ─────────────────────
                            // Always create an Employees profile so the user appears
                            // in Payroll immediately. BasicPay/Allowance default to 0
                            // and can be updated via Process Payroll.
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO Employees
                                    (UserID, MSMEID, Position, BasicPay, Allowance, Status)
                                VALUES
                                    (@UID, @MID, @POS, 0.00, 0.00, @STAT)", conn))
                            {
                                cmd.Parameters.AddWithValue("@UID", newID);
                                cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                cmd.Parameters.AddWithValue("@POS", position);
                                cmd.Parameters.AddWithValue("@STAT", stat);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("User created successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // ── Duplicate check ──────────────────────────────────
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM Users WHERE Username = @U AND UserID <> @ID", conn))
                            {
                                chk.Parameters.AddWithValue("@U", un);
                                chk.Parameters.AddWithValue("@ID", editUserID.Value);
                                if ((int)chk.ExecuteScalar() > 0)
                                {
                                    MessageBox.Show("Username already exists.", "Duplicate",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // ── UPDATE Users ─────────────────────────────────────
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE Users SET
                                    FirstName = @F, LastName = @L,
                                    Username  = @U, Role     = @R,
                                    Status    = @S
                                WHERE UserID = @ID", conn))
                            {
                                cmd.Parameters.AddWithValue("@F", fn);
                                cmd.Parameters.AddWithValue("@L", ln);
                                cmd.Parameters.AddWithValue("@U", un);
                                cmd.Parameters.AddWithValue("@R", role);
                                cmd.Parameters.AddWithValue("@S", stat);
                                cmd.Parameters.AddWithValue("@ID", editUserID.Value);
                                cmd.ExecuteNonQuery();
                            }

                            // ── UPSERT Employees (auto-sync) ─────────────────────
                            // Update position/status if record exists; insert if somehow missing.
                            using (SqlCommand cmd = new SqlCommand(@"
                                IF EXISTS (SELECT 1 FROM Employees WHERE UserID = @UID)
                                    UPDATE Employees SET
                                        Position = @POS,
                                        Status   = @STAT
                                    WHERE UserID = @UID
                                ELSE
                                    INSERT INTO Employees
                                        (UserID, MSMEID, Position, BasicPay, Allowance, Status)
                                    VALUES
                                        (@UID, @MID, @POS, 0.00, 0.00, @STAT)", conn))
                            {
                                cmd.Parameters.AddWithValue("@UID", editUserID.Value);
                                cmd.Parameters.AddWithValue("@MID", userMSMEID);
                                cmd.Parameters.AddWithValue("@POS", position);
                                cmd.Parameters.AddWithValue("@STAT", stat);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("User updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            return dlg;
        }

        private void DeleteSelectedUser()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            { ShowSelectWarning("a user to delete"); return; }

            int id = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string name = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " +
                          dgvUsers.CurrentRow.Cells["LastName"].Value;

            if (MessageBox.Show($"Delete user \"{name}\"? This cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Delete PayrollRecords first (FK chain: Records → Employees)
                    using (SqlCommand cmd = new SqlCommand(@"
                        DELETE pr FROM PayrollRecords pr
                        JOIN Employees e ON e.EmployeeID = pr.EmployeeID
                        WHERE e.UserID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }

                    // Delete Employees row
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Employees WHERE UserID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }

                    // Delete UserMSME link
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM UserMSME WHERE UserID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }

                    // Delete User
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Users WHERE UserID = @ID", conn))
                    { cmd.Parameters.AddWithValue("@ID", id); cmd.ExecuteNonQuery(); }
                }
                MessageBox.Show("User deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshUserGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        private void OpenResetPasswordDialog()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            { ShowSelectWarning("a user to reset"); return; }

            int id = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string name = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " +
                          dgvUsers.CurrentRow.Cells["LastName"].Value;

            Form dlg = new Form();
            dlg.Text = "Reset Password — " + name;
            dlg.Size = new Size(380, 240);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 310;
            var txtNew = DlgAddField(dlg, "New Password", ref ly, lw, "", password: true);
            var txtConfirm = DlgAddField(dlg, "Confirm Password", ref ly, lw, "", password: true);

            DlgAddSaveCancel(dlg, "Reset Password", ly, (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNew.Text))
                {
                    MessageBox.Show("Password cannot be empty.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }
                if (txtNew.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE Users SET Password = @P WHERE UserID = @ID", conn))
                        {
                            cmd.Parameters.AddWithValue("@P", HashSHA256(txtNew.Text));
                            cmd.Parameters.AddWithValue("@ID", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Password reset successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
        }

        private void ToggleUserStatus()
        {
            if (dgvUsers == null || dgvUsers.CurrentRow == null)
            { ShowSelectWarning("a user to toggle"); return; }

            int id = int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString());
            string name = dgvUsers.CurrentRow.Cells["FirstName"].Value + " " +
                             dgvUsers.CurrentRow.Cells["LastName"].Value;
            string current = dgvUsers.CurrentRow.Cells["Status"].Value.ToString();
            string next = current == "Active" ? "Inactive" : "Active";

            if (MessageBox.Show($"Set \"{name}\" to {next}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Sync status to both Users and Employees
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET Status = @S WHERE UserID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", next);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Employees SET Status = @S WHERE UserID = @ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@S", next);
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshUserGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }
    }
}