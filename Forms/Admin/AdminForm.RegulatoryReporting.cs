using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class AdminForm
    {
        private void LoadRegulatoryReporting()
        {
            AddPageTitle("Regulatory Reporting",
                "Manage and submit compliance reports to regulatory bodies.");

            Label[] cardLabels = BuildSummaryCards(
                new[] { "Total Submissions", "Pending Submission", "Overdue Filings", "Next Deadline" },
                new[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(16, 185, 129)
                }, 85);

            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnNew = MakeToolbarButton("+ New Report", 10, Color.FromArgb(37, 99, 235));
            Button btnSubmit = MakeToolbarButton("Submit", 120, Color.FromArgb(16, 185, 129));
            Button btnProof = MakeToolbarButton("View Proof", 200, Color.FromArgb(99, 102, 241));
            Button btnExport = MakeToolbarButton("Export", 290, Color.FromArgb(107, 114, 128));

            TextBox txtSearch = new TextBox();
            txtSearch.Size = new Size(200, 28);
            txtSearch.Location = new Point(860, 8);
            txtSearch.Font = new Font("Segoe UI", 9);
            txtSearch.ForeColor = Color.FromArgb(120, 120, 120);
            txtSearch.Text = "Search reports...";

            toolbar.Controls.AddRange(new Control[] { btnNew, btnSubmit, btnProof, btnExport, txtSearch });
            contentPanel.Controls.Add(toolbar);

            DataGridView dgv = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgv.Columns.Add("ReportID", "Report #");
            dgv.Columns.Add("RegBody", "Regulatory Body");
            dgv.Columns.Add("ReportType", "Report Type");
            dgv.Columns.Add("Period", "Period");
            dgv.Columns.Add("Deadline", "Deadline");
            dgv.Columns.Add("SubmittedOn", "Submitted On");
            dgv.Columns.Add("SubmittedBy", "Submitted By");
            dgv.Columns.Add("Status", "Status");
            contentPanel.Controls.Add(dgv);

            // ── Wire up buttons ───────────────────────────────────────────────────
            btnNew.Click += (s, e) => { if (OpenNewReportDialog()) RefreshRegulatoryGrid(dgv, cardLabels); };
            btnSubmit.Click += (s, e) => { if (SubmitReport(dgv)) RefreshRegulatoryGrid(dgv, cardLabels); };
            btnProof.Click += (s, e) => ViewSubmissionProof(dgv);

            WirePlaceholderSearch(txtSearch, "Search reports...",
                () => FilterGrid(dgv, txtSearch.Text));

            RefreshRegulatoryGrid(dgv, cardLabels);
        }

        // ── Refresh grid scoped to logged-in MSME ────────────────────────────────
        private void RefreshRegulatoryGrid(DataGridView dgv, Label[] cardLabels)
        {
            if (dgv == null) return;
            dgv.Rows.Clear();

            int total = 0, pending = 0, overdue = 0;
            string nextDeadline = "—";

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    int msmeID = GetLoggedInMSMEID(conn);
                    if (msmeID == 0) return;

                    // Auto-flag overdue: Pending reports past their deadline
                    using (SqlCommand overdueCmd = new SqlCommand(@"
                        UPDATE RegulatoryReport
                        SET    Status = 'Overdue'
                        WHERE  MSMEID = @MID
                        AND    Status = 'Pending'
                        AND    Deadline < CAST(GETDATE() AS DATE)", conn))
                    {
                        overdueCmd.Parameters.AddWithValue("@MID", msmeID);
                        overdueCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT rr.ReportID,
                               rb.BodyName,
                               rt.TypeName,
                               CONVERT(NVARCHAR, rr.PeriodStart, 107) + ' - ' +
                               CONVERT(NVARCHAR, rr.PeriodEnd,   107) AS Period,
                               CONVERT(NVARCHAR, rr.Deadline,    107) AS Deadline,
                               ISNULL(CONVERT(NVARCHAR, rr.SubmittedOn, 107), '—') AS SubmittedOn,
                               ISNULL(u.FirstName + ' ' + u.LastName,   '—') AS SubmittedBy,
                               rr.Status
                        FROM   RegulatoryReport    rr
                        INNER JOIN RegulatoryBody  rb ON rb.RegulatoryBodyID = rr.RegulatoryBodyID
                        INNER JOIN ReportType      rt ON rt.ReportTypeID     = rr.ReportTypeID
                        LEFT  JOIN Users           u  ON u.UserID            = rr.SubmittedByUserID
                        WHERE  rr.MSMEID = @MID
                        ORDER  BY rr.Deadline DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", msmeID);

                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read())
                            {
                                string status = r["Status"].ToString();
                                dgv.Rows.Add(
                                    "RPT-" + r["ReportID"].ToString().PadLeft(4, '0'),
                                    r["BodyName"].ToString(),
                                    r["TypeName"].ToString(),
                                    r["Period"].ToString(),
                                    r["Deadline"].ToString(),
                                    r["SubmittedOn"].ToString(),
                                    r["SubmittedBy"].ToString(),
                                    status);

                                total++;
                                if (status == "Pending") pending++;
                                if (status == "Overdue") overdue++;
                            }
                    }

                    // Next upcoming deadline
                    using (SqlCommand dlCmd = new SqlCommand(@"
                        SELECT TOP 1 CONVERT(NVARCHAR, Deadline, 107)
                        FROM   RegulatoryReport
                        WHERE  MSMEID = @MID
                        AND    Status IN ('Draft', 'Pending')
                        AND    Deadline >= CAST(GETDATE() AS DATE)
                        ORDER  BY Deadline ASC", conn))
                    {
                        dlCmd.Parameters.AddWithValue("@MID", msmeID);
                        object dl = dlCmd.ExecuteScalar();
                        if (dl != null) nextDeadline = dl.ToString();
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            if (cardLabels != null)
            {
                cardLabels[0].Text = total.ToString();
                cardLabels[1].Text = pending.ToString();
                cardLabels[2].Text = overdue.ToString();
                cardLabels[3].Text = nextDeadline;
            }
        }

        // ── New Report dialog ─────────────────────────────────────────────────────
        private bool OpenNewReportDialog()
        {
            Form dlg = new Form();
            dlg.Text = "New Regulatory Report";
            dlg.Size = new Size(440, 500);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;

            int ly = 20; const int lw = 380;

            var cmbBody = DlgAddCombo(dlg, "Regulatory Body", ref ly, lw,
                new[] { "BSP", "SEC", "BIR", "PDIC" }, "BSP");

            var cmbType = DlgAddCombo(dlg, "Report Type", ref ly, lw,
                new[] {
                    "Quarterly Lending Report",
                    "Annual Financial Statement",
                    "Monthly Interest Rate Disclosure",
                    "Tax Compliance Report"
                }, "Quarterly Lending Report");

            var dtpStart = DlgAddDatePicker(dlg, "Period Start", ref ly, lw);
            var dtpEnd = DlgAddDatePicker(dlg, "Period End", ref ly, lw);
            var dtpDl = DlgAddDatePicker(dlg, "Deadline", ref ly, lw);

            var txtNotes = DlgAddField(dlg, "Notes (optional)", ref ly, lw, "");

            bool saved = false;
            DlgAddSaveCancel(dlg, "Create Report", ly, (s, e) =>
            {
                if (dtpEnd.Value < dtpStart.Value)
                {
                    MessageBox.Show("Period End must be after Period Start.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (dtpDl.Value < dtpEnd.Value)
                {
                    MessageBox.Show("Deadline must be after the Period End.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        int msmeID = GetLoggedInMSMEID(conn);
                        if (msmeID == 0) return;

                        int bodyID = GetOrCreateRegulatoryBodyID(conn, cmbBody.SelectedItem.ToString());
                        int typeID = GetOrCreateReportTypeID(conn, bodyID, cmbType.SelectedItem.ToString());

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO RegulatoryReport
                                (MSMEID, RegulatoryBodyID, ReportTypeID,
                                 PeriodStart, PeriodEnd, Deadline,
                                 Status, Notes, CreatedByUserID, CreatedAt)
                            VALUES
                                (@MID, @BID, @TID,
                                 @PS, @PE, @DL,
                                 'Pending', @N, @CBy, GETDATE())", conn))
                        {
                            cmd.Parameters.AddWithValue("@MID", msmeID);
                            cmd.Parameters.AddWithValue("@BID", bodyID);
                            cmd.Parameters.AddWithValue("@TID", typeID);
                            cmd.Parameters.AddWithValue("@PS", dtpStart.Value.Date);
                            cmd.Parameters.AddWithValue("@PE", dtpEnd.Value.Date);
                            cmd.Parameters.AddWithValue("@DL", dtpDl.Value.Date);
                            cmd.Parameters.AddWithValue("@N", txtNotes.Text.Trim());
                            cmd.Parameters.AddWithValue("@CBy", Program.LoggedInUserID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Report created successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    saved = true;
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                }
                catch (Exception ex) { ShowDbError(ex); }
            });

            dlg.ShowDialog();
            return saved;
        }

        // ── Submit with mandatory proof attachment ────────────────────────────────
        private bool SubmitReport(DataGridView dgv)
        {
            if (dgv == null || dgv.CurrentRow == null)
            { ShowSelectWarning("a report to submit"); return false; }

            string status = dgv.CurrentRow.Cells["Status"].Value.ToString();
            if (status == "Submitted")
            {
                MessageBox.Show("This report has already been submitted.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (status == "Overdue")
            {
                if (MessageBox.Show("This report is overdue. Do you still want to submit it?",
                    "Overdue Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return false;
            }

            int reportID = int.Parse(dgv.CurrentRow.Cells["ReportID"].Value
                                       .ToString().Replace("RPT-", ""));

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Upload Submission Proof (receipt, confirmation, etc.)";
                ofd.Filter = "Documents & Images|*.pdf;*.png;*.jpg;*.jpeg;*.docx;*.xlsx" +
                             "|All Files|*.*";

                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show(
                        "A proof of submission file is required.\nPlease upload your confirmation receipt or acknowledgment.",
                        "Attachment Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string sourceFile = ofd.FileName;
                string fileName = Path.GetFileName(sourceFile);

                string saveDir = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "RegulatoryProofs");
                Directory.CreateDirectory(saveDir);

                string destFile = Path.Combine(saveDir,
                    $"RPT{reportID:D4}_{DateTime.Now:yyyyMMddHHmmss}_{fileName}");
                File.Copy(sourceFile, destFile, overwrite: true);

                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE RegulatoryReport SET
                                Status            = 'Submitted',
                                SubmittedOn       = GETDATE(),
                                SubmittedByUserID = @UBy,
                                UpdatedByUserID   = @UBy,
                                UpdatedAt         = GETDATE()
                            WHERE ReportID = @RID", conn))
                        {
                            cmd.Parameters.AddWithValue("@UBy", Program.LoggedInUserID);
                            cmd.Parameters.AddWithValue("@RID", reportID);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO RegulatoryReportAttachment
                                (ReportID, FileName, FilePath, UploadedByUserID, UploadedAt)
                            VALUES
                                (@RID, @FN, @FP, @UBy, GETDATE())", conn))
                        {
                            cmd.Parameters.AddWithValue("@RID", reportID);
                            cmd.Parameters.AddWithValue("@FN", fileName);
                            cmd.Parameters.AddWithValue("@FP", destFile);
                            cmd.Parameters.AddWithValue("@UBy", Program.LoggedInUserID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Report submitted and proof saved successfully!", "Submitted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex) { ShowDbError(ex); return false; }
            }
        }

        // ── View proof attachment in a custom modal ───────────────────────────────────
        private void ViewSubmissionProof(DataGridView dgv)
        {
            if (dgv == null || dgv.CurrentRow == null)
            { ShowSelectWarning("a report to view proof"); return; }

            string status = dgv.CurrentRow.Cells["Status"].Value.ToString();
            if (status != "Submitted")
            {
                MessageBox.Show("Only submitted reports have proof attachments.",
                    "No Proof Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int reportID = int.Parse(dgv.CurrentRow.Cells["ReportID"].Value
                                       .ToString().Replace("RPT-", ""));

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 1 FilePath, FileName
                FROM   RegulatoryReportAttachment
                WHERE  ReportID = @RID
                ORDER  BY UploadedAt DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@RID", reportID);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                MessageBox.Show("No proof attachment found for this report.",
                                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            string filePath = r["FilePath"].ToString();
                            string fileName = r["FileName"].ToString();
                            string ext = Path.GetExtension(fileName).ToLower();

                            if (!File.Exists(filePath))
                            {
                                MessageBox.Show(
                                    $"The file \"{fileName}\" could not be found.\n\nPath: {filePath}",
                                    "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // ── Image files: show in custom modal ─────────────────────────
                            if (ext == ".png" || ext == ".jpg" || ext == ".jpeg")
                            {
                                ShowImageModal(filePath, fileName);
                            }
                            // ── Non-image files: open with system default app ─────────────
                            else
                            {
                                var confirm = MessageBox.Show(
                                    $"\"{fileName}\" cannot be previewed directly.\n\nOpen it with your default application?",
                                    "Open External File",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                                if (confirm == DialogResult.Yes)
                                {
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                    {
                                        FileName = filePath,
                                        UseShellExecute = true
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ── Custom image viewer modal ─────────────────────────────────────────────────
        private void ShowImageModal(string filePath, string fileName)
        {
            Form modal = new Form();
            modal.Text = $"Proof of Submission — {fileName}";
            modal.Size = new Size(860, 640);
            modal.StartPosition = FormStartPosition.CenterParent;
            modal.FormBorderStyle = FormBorderStyle.FixedDialog;
            modal.MaximizeBox = false;
            modal.MinimizeBox = false;
            modal.BackColor = Color.FromArgb(30, 30, 30);

            // ── File name label ───────────────────────────────────────────────────────
            Label lblName = new Label();
            lblName.Text = fileName;
            lblName.ForeColor = Color.White;
            lblName.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblName.Location = new Point(15, 10);
            lblName.Size = new Size(700, 20);
            lblName.AutoEllipsis = true;

            // ── Scrollable picture panel ──────────────────────────────────────────────
            Panel pnlScroll = new Panel();
            pnlScroll.Location = new Point(10, 38);
            pnlScroll.Size = new Size(820, 520);
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.FromArgb(45, 45, 45);
            pnlScroll.BorderStyle = BorderStyle.None;

            PictureBox pic = new PictureBox();
            pic.BorderStyle = BorderStyle.None;
            pic.BackColor = Color.FromArgb(45, 45, 45);

            // Load image from file (not locking it)
            Image img;
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                img = Image.FromStream(fs);

            // Fit image within the panel while preserving aspect ratio
            double scaleW = (double)pnlScroll.Width / img.Width;
            double scaleH = (double)pnlScroll.Height / img.Height;
            double scale = Math.Min(scaleW, scaleH);
            scale = Math.Min(scale, 1.0); // don't upscale small images

            int imgW = (int)(img.Width * scale);
            int imgH = (int)(img.Height * scale);

            // Center in panel if smaller than panel
            int posX = Math.Max(0, (pnlScroll.Width - imgW) / 2);
            int posY = Math.Max(0, (pnlScroll.Height - imgH) / 2);

            pic.Image = img;
            pic.Size = new Size(imgW, imgH);
            pic.Location = new Point(posX, posY);
            pic.SizeMode = PictureBoxSizeMode.StretchImage;

            pnlScroll.Controls.Add(pic);

            // ── Close button ──────────────────────────────────────────────────────────
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Size = new Size(90, 30);
            btnClose.Location = new Point(modal.ClientSize.Width - 110, 568);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.BackColor = Color.FromArgb(107, 114, 128);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 9);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => modal.Close();

            modal.Controls.AddRange(new Control[] { lblName, pnlScroll, btnClose });

            // Dispose image when modal closes
            modal.FormClosed += (s, e) => img.Dispose();

            modal.ShowDialog();
        }

        // ── Helpers ───────────────────────────────────────────────────────────────
        private int GetLoggedInMSMEID(SqlConnection conn)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 1 MSMEID FROM UserMSME
                WHERE UserID = @UID", conn))
            {
                cmd.Parameters.AddWithValue("@UID", Program.LoggedInUserID);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private int GetOrCreateRegulatoryBodyID(SqlConnection conn, string bodyName)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT RegulatoryBodyID FROM RegulatoryBody WHERE BodyName = @N", conn))
            {
                cmd.Parameters.AddWithValue("@N", bodyName);
                object result = cmd.ExecuteScalar();
                if (result != null) return Convert.ToInt32(result);
            }
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO RegulatoryBody (BodyName, IsActive)
                VALUES (@N, 1);
                SELECT SCOPE_IDENTITY();", conn))
            {
                cmd.Parameters.AddWithValue("@N", bodyName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetOrCreateReportTypeID(SqlConnection conn, int bodyID, string typeName)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT ReportTypeID FROM ReportType
                WHERE RegulatoryBodyID = @BID AND TypeName = @N", conn))
            {
                cmd.Parameters.AddWithValue("@BID", bodyID);
                cmd.Parameters.AddWithValue("@N", typeName);
                object result = cmd.ExecuteScalar();
                if (result != null) return Convert.ToInt32(result);
            }
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO ReportType (RegulatoryBodyID, TypeName, Frequency, IsActive)
                VALUES (@BID, @N, 'Quarterly', 1);
                SELECT SCOPE_IDENTITY();", conn))
            {
                cmd.Parameters.AddWithValue("@BID", bodyID);
                cmd.Parameters.AddWithValue("@N", typeName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}