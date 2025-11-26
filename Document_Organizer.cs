using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Data.SQLite;
using System.Diagnostics;

namespace Study_assis
{
    public partial class Document_Organizer : Form
    {
        private string dbPath = Path.Combine(Application.StartupPath, "documents.db");
        private SQLiteConnection connection;
        private string uploadedFilePath = "";
        private string uploadedFileType = "";
        private long uploadedFileSize = 0;
        private Timer dateTimeTimer;

        public Document_Organizer()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadDocuments();
            SetupDateTimeTimer();
        }

        private void SetupDateTimeTimer()
        {
            dateTimeTimer = new Timer();
            dateTimeTimer.Interval = 1000;
            dateTimeTimer.Tick += (sender, e) =>
            {
                lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            dateTimeTimer.Start();
        }

        private void InitializeDatabase()
        {
            bool createTable = !File.Exists(dbPath);
            connection = new SQLiteConnection($"Data Source={dbPath};Version=3;");
            if (createTable)
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Documents (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Purpose TEXT,
                    Type TEXT,
                    Size INTEGER,
                    FilePath TEXT,
                    UploadDate TEXT
                )";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Documents|*.pdf;*.docx";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    uploadedFilePath = openFileDialog.FileName;
                    uploadedFileType = Path.GetExtension(uploadedFilePath).ToLower() == ".pdf" ? "PDF" : "DOCX";
                    uploadedFileSize = new FileInfo(uploadedFilePath).Length;
                    lblDocType.Text = uploadedFileType;
                    lblDocSize.Text = (uploadedFileSize / 1024.0).ToString("F2") + " KB";
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(uploadedFilePath) || string.IsNullOrEmpty(txtDocName.Text) || string.IsNullOrEmpty(txtDocPurpose.Text))
            {
                MessageBox.Show("Please fill all fields and upload a document.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                string docsFolder = Path.Combine(Application.StartupPath, "UploadedDocs");
                Directory.CreateDirectory(docsFolder);
                string destFileName = Path.Combine(docsFolder, Guid.NewGuid().ToString() + Path.GetExtension(uploadedFilePath));
                File.Copy(uploadedFilePath, destFileName, true);
                connection.Open();
                string sql = @"INSERT INTO Documents (Name, Purpose, Type, Size, FilePath, UploadDate) VALUES (@Name, @Purpose, @Type, @Size, @FilePath, @UploadDate)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", txtDocName.Text);
                    command.Parameters.AddWithValue("@Purpose", txtDocPurpose.Text);
                    command.Parameters.AddWithValue("@Type", uploadedFileType);
                    command.Parameters.AddWithValue("@Size", uploadedFileSize);
                    command.Parameters.AddWithValue("@FilePath", destFileName);
                    command.Parameters.AddWithValue("@UploadDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.ExecuteNonQuery();
                }
                connection.Close();
                MessageBox.Show("Document saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDocuments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving document: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDocuments(string filterType = "All")
        {
            DataTable dt = new DataTable();
            connection.Open();
            string sql = filterType == "All" ? "SELECT Id, Name, Purpose, Type, Size, UploadDate FROM Documents" : "SELECT Id, Name, Purpose, Type, Size, UploadDate FROM Documents WHERE Type = @Type";
            using (var command = new SQLiteCommand(sql, connection))
            {
                if (filterType != "All")
                    command.Parameters.AddWithValue("@Type", filterType);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }
            connection.Close();
            dgvDocuments.DataSource = dt;
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDocuments(cmbFilterType.SelectedItem.ToString());
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a document to view.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int docId = Convert.ToInt32(dgvDocuments.SelectedRows[0].Cells["Id"].Value);
            string filePath = GetFilePathById(docId);
            if (File.Exists(filePath))
            {
                Process.Start(filePath);
            }
            else
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a document to download.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int docId = Convert.ToInt32(dgvDocuments.SelectedRows[0].Cells["Id"].Value);
            string filePath = GetFilePathById(docId);
            if (File.Exists(filePath))
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = uploadedFileType == "PDF" ? "PDF files (*.pdf)|*.pdf" : "Word files (*.docx)|*.docx";
                    saveFileDialog.FileName = Path.GetFileName(filePath);
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(filePath, saveFileDialog.FileName, true);
                        MessageBox.Show("Document downloaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("File not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetFilePathById(int id)
        {
            string filePath = "";
            connection.Open();
            string sql = "SELECT FilePath FROM Documents WHERE Id = @Id";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        filePath = reader["FilePath"].ToString();
                }
            }
            connection.Close();
            return filePath;
        }

        private void ClearFields()
        {
            txtDocName.Text = "";
            txtDocPurpose.Text = "";
            lblDocType.Text = "";
            lblDocSize.Text = "";
            uploadedFilePath = "";
            uploadedFileType = "";
            uploadedFileSize = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a document to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int docId = Convert.ToInt32(dgvDocuments.SelectedRows[0].Cells["Id"].Value);
            string filePath = GetFilePathById(docId);
            var confirm1 = MessageBox.Show("Are you sure you want to delete this document?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm1 == DialogResult.Yes)
            {
                var confirm2 = MessageBox.Show("This action cannot be undone. Delete document?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm2 == DialogResult.Yes)
                {
                    try
                    {
                        connection.Open();
                        string sql = "DELETE FROM Documents WHERE Id = @Id";
                        using (var command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Id", docId);
                            command.ExecuteNonQuery();
                        }
                        connection.Close();
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                        MessageBox.Show("Document deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDocuments();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting document: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
