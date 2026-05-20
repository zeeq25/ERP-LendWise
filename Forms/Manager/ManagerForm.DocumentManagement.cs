using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LendWise_ERP
{
    public partial class ManagerForm
    {
        private DataGridView dgvDocuments;
        private TextBox txtDocSearch;
        private Label[] docCardLabels;

        // ═══════════════════════════════════════════════════════════════════════════
        // LOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void LoadDocumentManagement()
        {
            AddPageTitle("Document Management",
                "Manage loan-related documents, borrower files, and compliance records.");

            docCardLabels = BuildSummaryCards(
                new[] { "Total Documents", "Pending Review", "Expiring (30 days)", "Verified" },
                new[]
                {
                    Color.FromArgb(37,  99,  235),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(239, 68,  68),
                    Color.FromArgb(16,  185, 129)
                }, 85);

            // ── Toolbar ───────────────────────────────────────────────────────────
            Panel toolbar = new Panel();
            toolbar.Size = new Size(1080, 45);
            toolbar.Location = new Point(30, 180);
            toolbar.BackColor = Color.White;

            Button btnUpload = MakeToolbarButton("Upload Doc", 10, Color.FromArgb(37, 99, 235));
            Button btnVerify = MakeToolbarButton("Verify", 120, Color.FromArgb(16, 185, 129));
            Button btnDownload = MakeToolbarButton("Download", 205, Color.FromArgb(99, 102, 241));
            Button btnDelete = MakeToolbarButton("Delete", 300, Color.FromArgb(239, 68, 68));
            Button btnExport = MakeToolbarButton("Export", 390, Color.FromArgb(107, 114, 128));

            txtDocSearch = new TextBox();
            txtDocSearch.Size = new Size(200, 28);
            txtDocSearch.Location = new Point(860, 8);
            txtDocSearch.Font = new Font("Segoe UI", 9);
            txtDocSearch.Text = "Search documents...";

            toolbar.Controls.AddRange(new Control[]
            {
                btnUpload, btnVerify, btnDownload, btnDelete, btnExport, txtDocSearch
            });
            contentPanel.Controls.Add(toolbar);

            // ── Grid ──────────────────────────────────────────────────────────────
            dgvDocuments = BuildDataGrid(new Point(30, 235), new Size(1080, 430));
            dgvDocuments.Columns.Add("DocID", "Document #");
            dgvDocuments.Columns.Add("DocType", "Document Type");
            dgvDocuments.Columns.Add("LinkedTo", "Linked To");
            dgvDocuments.Columns.Add("Borrower", "Borrower / Entity");
            dgvDocuments.Columns.Add("UploadedBy", "Uploaded By");
            dgvDocuments.Columns.Add("UploadDate", "Upload Date");
            dgvDocuments.Columns.Add("Expiry", "Expiry Date");
            dgvDocuments.Columns.Add("Status", "Status");

            // Hidden column to carry the raw DocumentID for DB operations
            DataGridViewTextBoxColumn colHidden = new DataGridViewTextBoxColumn();
            colHidden.Name = "RawID";
            colHidden.Visible = false;
            dgvDocuments.Columns.Add(colHidden);

            // Hidden column to carry the stored file path
            DataGridViewTextBoxColumn colPath = new DataGridViewTextBoxColumn();
            colPath.Name = "FilePath";
            colPath.Visible = false;
            dgvDocuments.Columns.Add(colPath);

            contentPanel.Controls.Add(dgvDocuments);

            // ── Wire buttons ──────────────────────────────────────────────────────
            btnUpload.Click += (s, e) => UploadDocument();
            btnVerify.Click += (s, e) => VerifySelectedDocument();
            btnDownload.Click += (s, e) => DownloadSelectedDocument();
            btnDelete.Click += (s, e) => DeleteSelectedDocument();
            btnExport.Click += (s, e) => ExportGrid(dgvDocuments, "Documents");

            WirePlaceholderSearch(txtDocSearch, "Search documents...",
                () => FilterGrid(dgvDocuments, txtDocSearch.Text));

            RefreshDocumentGrid();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // REFRESH
        // ═══════════════════════════════════════════════════════════════════════════

        private void RefreshDocumentGrid()
        {
            if (dgvDocuments == null) return;
            dgvDocuments.Rows.Clear();

            int total = 0, pending = 0, expiring = 0, verified = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Auto-flag docs whose ExpiryDate is within 30 days as 'Expiring Soon'
                    using (SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE Documents SET Status = 'Expiring Soon'
                        WHERE MSMEID   = @MID
                          AND Status   = 'Verified'
                          AND ExpiryDate IS NOT NULL
                          AND ExpiryDate BETWEEN CAST(GETDATE() AS DATE)
                                             AND CAST(DATEADD(DAY,30,GETDATE()) AS DATE)", conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@MID", userMSMEID);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // Auto-flag expired docs
                    using (SqlCommand cmdExpired = new SqlCommand(@"
                        UPDATE Documents SET Status = 'Expired'
                        WHERE MSMEID     = @MID
                          AND ExpiryDate IS NOT NULL
                          AND ExpiryDate < CAST(GETDATE() AS DATE)
                          AND Status    <> 'Expired'", conn))
                    {
                        cmdExpired.Parameters.AddWithValue("@MID", userMSMEID);
                        cmdExpired.ExecuteNonQuery();
                    }

                    const string q = @"
                        SELECT
                            d.DocumentID,
                            d.DocType,
                            CASE d.LinkedTo
                                WHEN 'Loan'     THEN 'LN-'  + CAST(d.LinkedID AS VARCHAR)
                                WHEN 'Borrower' THEN 'BRW-' + RIGHT('000' + CAST(d.LinkedID AS VARCHAR), 3)
                                ELSE 'General'
                            END                                         AS LinkedLabel,
                            CASE d.LinkedTo
                                WHEN 'Loan'
                                    THEN b.FirstName + ' ' + b.LastName
                                WHEN 'Borrower'
                                    THEN b2.FirstName + ' ' + b2.LastName
                                ELSE '—'
                            END                                         AS EntityName,
                            u.FirstName + ' ' + u.LastName              AS UploadedBy,
                            d.UploadedAt,
                            d.ExpiryDate,
                            d.Status,
                            d.FilePath
                        FROM  Documents d
                        JOIN  Users u ON u.UserID = d.UploadedByUserID
                        LEFT JOIN Loans    l  ON l.LoanID     = d.LinkedID AND d.LinkedTo = 'Loan'
                        LEFT JOIN Borrowers b  ON b.BorrowerID = l.BorrowerID
                        LEFT JOIN Borrowers b2 ON b2.BorrowerID = d.LinkedID AND d.LinkedTo = 'Borrower'
                        WHERE d.MSMEID = @MID
                        ORDER BY d.UploadedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string status = r["Status"].ToString();
                                string expiry = r["ExpiryDate"] == DBNull.Value
                                                    ? "N/A"
                                                    : Convert.ToDateTime(r["ExpiryDate"]).ToString("MMM d, yyyy");
                                string docIdFmt = "DOC-" + r["DocumentID"].ToString().PadLeft(3, '0');

                                dgvDocuments.Rows.Add(
                                    docIdFmt,
                                    r["DocType"].ToString(),
                                    r["LinkedLabel"].ToString(),
                                    r["EntityName"].ToString(),
                                    r["UploadedBy"].ToString(),
                                    Convert.ToDateTime(r["UploadedAt"]).ToString("MMM d, yyyy"),
                                    expiry,
                                    status,
                                    r["DocumentID"].ToString(),   // RawID (hidden)
                                    r["FilePath"].ToString()       // FilePath (hidden)
                                );

                                total++;
                                if (status == "Pending Review") pending++;
                                if (status == "Expiring Soon") expiring++;
                                if (status == "Verified") verified++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbError(ex); }

            docCardLabels[0].Text = total.ToString();
            docCardLabels[1].Text = pending.ToString();
            docCardLabels[2].Text = expiring.ToString();
            docCardLabels[3].Text = verified.ToString();
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // UPLOAD
        // ═══════════════════════════════════════════════════════════════════════════

        private void UploadDocument()
        {
            // ── Step 1: pick a file ───────────────────────────────────────────────
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Select Document to Upload";
            ofd.Filter = "All supported files|*.pdf;*.jpg;*.jpeg;*.png;*.doc;*.docx;*.xls;*.xlsx" +
                         "|PDF Files|*.pdf" +
                         "|Images|*.jpg;*.jpeg;*.png" +
                         "|Word Documents|*.doc;*.docx" +
                         "|Excel Files|*.xls;*.xlsx";

            if (ofd.ShowDialog() != DialogResult.OK) return;

            string sourcePath = ofd.FileName;
            string fileName = Path.GetFileName(sourcePath);

            // ── Step 2: metadata dialog ───────────────────────────────────────────
            Form dlg = new Form();
            dlg.Text = "Upload Document";
            dlg.Size = new Size(440, 520);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.BackColor = Color.FromArgb(245, 245, 245);

            int ly = 20;

            // File name (read-only display)
            var txtFile = DlgAddField(dlg, "File", ref ly, 380, fileName);
            txtFile.ReadOnly = true;
            txtFile.BackColor = Color.FromArgb(235, 235, 235);

            var cmbDocType = DlgAddCombo(dlg, "Document Type", ref ly, 380,
                new[]
                {
                    "Promissory Note", "Loan Application Form", "Government ID (Front)",
                    "Government ID (Back)", "Business Permit", "DTI Certificate",
                    "Income Statement", "Collateral Appraisal", "Deed of Sale",
                    "Certificate of Employment", "Other"
                }, "Promissory Note");

            var cmbLinkedTo = DlgAddCombo(dlg, "Link To", ref ly, 380,
                new[] { "Loan", "Borrower", "General" }, "Loan");

            var txtLinkedID = DlgAddField(dlg, "Linked ID (Loan ID or Borrower ID)", ref ly, 380, "");

            // Hide LinkedID field when "General" is selected
            cmbLinkedTo.SelectedIndexChanged += (s, e) =>
            {
                bool needsId = cmbLinkedTo.SelectedItem?.ToString() != "General";
                txtLinkedID.Enabled = needsId;
                txtLinkedID.BackColor = needsId
                    ? Color.White
                    : Color.FromArgb(235, 235, 235);
            };

            var txtExpiry = DlgAddField(dlg, "Expiry Date (leave blank if none)", ref ly, 380, "");

            DlgAddSaveCancel(dlg, "Upload Document", ly, (s, e) =>
            {
                string linkedToVal = cmbLinkedTo.SelectedItem?.ToString() ?? "General";
                int? linkedId = null;

                if (linkedToVal != "General")
                {
                    if (!int.TryParse(txtLinkedID.Text.Trim(), out int lid))
                    {
                        MessageBox.Show("Please enter a valid numeric ID for the linked record.",
                            "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    linkedId = lid;
                }

                DateTime? expiryDate = null;
                if (!string.IsNullOrWhiteSpace(txtExpiry.Text))
                {
                    if (!DateTime.TryParse(txtExpiry.Text.Trim(), out DateTime ed))
                    {
                        MessageBox.Show("Expiry date format not recognised. Use MM/DD/YYYY.",
                            "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    expiryDate = ed;
                }

                // ── Copy file to a dedicated documents folder ──────────────────────
                string docFolder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Documents",
                    userMSMEID.ToString());
                Directory.CreateDirectory(docFolder);

                string destFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + fileName;
                string destPath = Path.Combine(docFolder, destFileName);

                try { File.Copy(sourcePath, destPath, overwrite: false); }
                catch (Exception ex)
                {
                    ShowDbError(ex);
                    return;
                }

                // ── Insert into DB ─────────────────────────────────────────────────
                try
                {
                    using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO Documents
                                (MSMEID, DocType, LinkedTo, LinkedID,
                                 FileName, FilePath, ExpiryDate,
                                 Status, UploadedByUserID, UploadedAt)
                            VALUES
                                (@MID, @DT, @LT, @LID,
                                 @FN, @FP, @ED,
                                 'Pending Review', @UID, GETDATE())", conn))
                        {
                            cmd.Parameters.AddWithValue("@MID", userMSMEID);
                            cmd.Parameters.AddWithValue("@DT", cmbDocType.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@LT", linkedToVal);
                            cmd.Parameters.AddWithValue("@LID", linkedId.HasValue ? (object)linkedId.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@FN", destFileName);
                            cmd.Parameters.AddWithValue("@FP", destPath);
                            cmd.Parameters.AddWithValue("@ED", expiryDate.HasValue ? (object)expiryDate.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@UID", userID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex) { ShowDbError(ex); return; }

                dlg.Close();
                RefreshDocumentGrid();
            });

            dlg.ShowDialog(this);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // VERIFY  (Manager-only action)
        // ═══════════════════════════════════════════════════════════════════════════

        private void VerifySelectedDocument()
        {
            if (dgvDocuments.CurrentRow == null)
            {
                ShowSelectWarning("a document to verify");
                return;
            }

            string status = dgvDocuments.CurrentRow.Cells["Status"].Value.ToString();
            if (status == "Verified")
            {
                MessageBox.Show("This document is already verified.",
                    "Already Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgvDocuments.CurrentRow.Cells["RawID"].Value.ToString(), out int docId))
                return;

            string docType = dgvDocuments.CurrentRow.Cells["DocType"].Value.ToString();

            var confirm = MessageBox.Show(
                $"Mark \"{docType}\" as Verified?",
                "Confirm Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE Documents SET
                            Status          = 'Verified',
                            VerifiedByUserID = @UID,
                            VerifiedAt      = GETDATE()
                        WHERE DocumentID = @ID AND MSMEID = @MID", conn))
                    {
                        cmd.Parameters.AddWithValue("@UID", userID);
                        cmd.Parameters.AddWithValue("@ID", docId);
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.ExecuteNonQuery();
                    }
                }
                RefreshDocumentGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DOWNLOAD  (open the stored file)
        // ═══════════════════════════════════════════════════════════════════════════

        private void DownloadSelectedDocument()
        {
            if (dgvDocuments.CurrentRow == null)
            {
                ShowSelectWarning("a document to download");
                return;
            }

            string filePath = dgvDocuments.CurrentRow.Cells["FilePath"].Value?.ToString();

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show(
                    "The file could not be found on disk.\n\nPath: " + filePath,
                    "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Open with default system application
            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // DELETE
        // ═══════════════════════════════════════════════════════════════════════════

        private void DeleteSelectedDocument()
        {
            if (dgvDocuments.CurrentRow == null)
            {
                ShowSelectWarning("a document to delete");
                return;
            }

            if (!int.TryParse(dgvDocuments.CurrentRow.Cells["RawID"].Value.ToString(), out int docId))
                return;

            string docType = dgvDocuments.CurrentRow.Cells["DocType"].Value.ToString();
            string filePath = dgvDocuments.CurrentRow.Cells["FilePath"].Value?.ToString();

            var confirm = MessageBox.Show(
                $"Permanently delete \"{docType}\"?\n\nThis will also remove the file from disk.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Documents WHERE DocumentID = @ID AND MSMEID = @MID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", docId);
                        cmd.Parameters.AddWithValue("@MID", userMSMEID);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Best-effort file deletion — don't crash if file is missing
                if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
                {
                    try { File.Delete(filePath); }
                    catch { /* log if needed */ }
                }

                RefreshDocumentGrid();
            }
            catch (Exception ex) { ShowDbError(ex); }
        }
    }
}