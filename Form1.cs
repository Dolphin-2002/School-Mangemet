using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Data.SQLite;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Data;

namespace Study_assis
{
    public partial class Form1 : Form
    {
        private string imagePath;
        private readonly string dbPath = Path.Combine(Application.StartupPath, "notes.db");
        private SQLiteConnection connection;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupDateTimeTimer();
        }

        private void InitializeDatabase()
        {
            bool createTable = !File.Exists(dbPath);
            connection = new SQLiteConnection($"Data Source={dbPath};Version=3;");
            if (createTable)
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Notes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TopicName TEXT,
                    CoveringArea TEXT,
                    Content TEXT,
                    ImagePath TEXT,
                    CreatedDate TEXT
                )";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        private void SetupDateTimeTimer()
        {
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (sender, e) => 
            {
                lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            timer.Start();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                    pictureBox1.Image = System.Drawing.Image.FromFile(imagePath);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string savedImagePath = "";
                if (!string.IsNullOrEmpty(imagePath))
                {
                    string imagesFolder = Path.Combine(Application.StartupPath, "NoteImages");
                    Directory.CreateDirectory(imagesFolder);
                    savedImagePath = Path.Combine(imagesFolder, $"{Guid.NewGuid()}{Path.GetExtension(imagePath)}");
                    File.Copy(imagePath, savedImagePath, true);
                }
                connection.Open();
                string sql = @"INSERT INTO Notes (TopicName, CoveringArea, Content, ImagePath, CreatedDate) VALUES (@TopicName, @CoveringArea, @Content, @ImagePath, @CreatedDate)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@TopicName", txtTopicName.Text);
                    command.Parameters.AddWithValue("@CoveringArea", txtCoveringArea.Text);
                    command.Parameters.AddWithValue("@Content", txtNotes.Text);
                    command.Parameters.AddWithValue("@ImagePath", savedImagePath);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.ExecuteNonQuery();
                }
                connection.Close();
                MessageBox.Show("Notes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving notes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveAsPdf_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.FilterIndex = 1;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (FileStream fs = new FileStream(saveFileDialog.FileName, FileMode.Create))
                        {
                            Document document = new Document(PageSize.A4, 25, 25, 30, 30);
                            PdfWriter writer = PdfWriter.GetInstance(document, fs);
                            document.Open();
                            document.Add(new Paragraph($"Topic: {txtTopicName.Text}"));
                            document.Add(new Paragraph($"Covering Area: {txtCoveringArea.Text}"));
                            document.Add(new Paragraph($"Date: {DateTime.Now}"));
                            document.Add(new Paragraph("Reference Image:"));
                            if (!string.IsNullOrEmpty(imagePath))
                            {
                                iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(imagePath);
                                float maxWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                                float maxHeight = document.PageSize.Height - document.TopMargin - document.BottomMargin;
                                if (image.Width > maxWidth || image.Height > maxHeight)
                                {
                                    image.ScaleToFit(maxWidth, maxHeight);
                                }
                                document.Add(image);
                                document.Add(new Paragraph("\nNotes:"));
                                document.Add(new Paragraph(txtNotes.Text));
                            }
                            else
                            {
                                document.Add(new Paragraph("Notes:"));
                                document.Add(new Paragraph(txtNotes.Text));
                            }
                            document.Close();
                        }
                        MessageBox.Show("PDF saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void chkShowNotes_CheckedChanged(object sender, EventArgs e)
        {
            bool showNotes = chkShowNotes.Checked;
            txtTopicName.Enabled = !showNotes;
            txtCoveringArea.Enabled = !showNotes;
            txtNotes.Enabled = !showNotes;
            btnBrowseImage.Enabled = !showNotes;
            btnSave.Enabled = !showNotes;
            btnSaveAsPdf.Enabled = true; // Always enabled
            pictureBox1.Enabled = !showNotes;
            dgvNotes.Visible = showNotes;
            if (showNotes)
            {
                LoadNotesToGrid();
            }
            else
            {
                ClearInputFields();
            }
        }

        private void ClearInputFields()
        {
            txtTopicName.Text = "";
            txtCoveringArea.Text = "";
            txtNotes.Text = "";
            pictureBox1.Image = null;
            imagePath = "";
        }

        private void LoadNotesToGrid()
        {
            DataTable dt = new DataTable();
            connection.Open();
            string sql = "SELECT Id, TopicName, CoveringArea, Content, ImagePath, CreatedDate FROM Notes";
            using (var command = new SQLiteCommand(sql, connection))
            {
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }
            connection.Close();
            dgvNotes.DataSource = dt;
            // Remove existing button columns if present
            var columnsToRemove = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn col in dgvNotes.Columns)
            {
                if (col is DataGridViewButtonColumn && (col.Name == "Show" || col.Name == "Delete"))
                    columnsToRemove.Add(col);
            }
            foreach (var col in columnsToRemove)
            {
                dgvNotes.Columns.Remove(col);
            }
            // Add Show and Delete buttons
            if (!dgvNotes.Columns.Contains("Show"))
            {
                DataGridViewButtonColumn showBtn = new DataGridViewButtonColumn();
                showBtn.Name = "Show";
                showBtn.HeaderText = "Show";
                showBtn.Text = "Show";
                showBtn.UseColumnTextForButtonValue = true;
                dgvNotes.Columns.Add(showBtn);
            }
            if (!dgvNotes.Columns.Contains("Delete"))
            {
                DataGridViewButtonColumn delBtn = new DataGridViewButtonColumn();
                delBtn.Name = "Delete";
                delBtn.HeaderText = "Delete";
                delBtn.Text = "Delete";
                delBtn.UseColumnTextForButtonValue = true;
                dgvNotes.Columns.Add(delBtn);
            }
            dgvNotes.CellClick -= dgvNotes_CellClick;
            dgvNotes.CellClick += dgvNotes_CellClick;
        }

        private void dgvNotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvNotes.Columns[e.ColumnIndex].Name == "Show")
            {
                int noteId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["Id"].Value);
                ShowNoteById(noteId);
                // Do NOT untick chkShowNotes here
            }
            else if (dgvNotes.Columns[e.ColumnIndex].Name == "Delete")
            {
                int noteId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["Id"].Value);
                var confirm1 = MessageBox.Show("Are you sure you want to delete this note?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm1 == DialogResult.Yes)
                {
                    var confirm2 = MessageBox.Show("This action cannot be undone. Delete note?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirm2 == DialogResult.Yes)
                    {
                        DeleteNoteById(noteId);
                        LoadNotesToGrid();
                    }
                }
            }
        }

        private void ShowNoteById(int noteId)
        {
            connection.Open();
            string sql = "SELECT TopicName, CoveringArea, Content, ImagePath FROM Notes WHERE Id = @Id";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", noteId);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtTopicName.Text = reader["TopicName"].ToString();
                        txtCoveringArea.Text = reader["CoveringArea"].ToString();
                        txtNotes.Text = reader["Content"].ToString();
                        string imgPath = reader["ImagePath"].ToString();
                        if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
                        {
                            pictureBox1.Image = System.Drawing.Image.FromFile(imgPath);
                        }
                        else
                        {
                            pictureBox1.Image = null;
                        }
                    }
                }
            }
            connection.Close();
        }

        private void DeleteNoteById(int noteId)
        {
            string imgPath = "";
            connection.Open();
            string sql = "SELECT ImagePath FROM Notes WHERE Id = @Id";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", noteId);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        imgPath = reader["ImagePath"].ToString();
                    }
                }
            }
            sql = "DELETE FROM Notes WHERE Id = @Id";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", noteId);
                command.ExecuteNonQuery();
            }
            connection.Close();
            if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
            {
                // Dispose PictureBox image if it is loaded from this file
                if (pictureBox1.Image != null && imgPath == imagePath)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }
                File.Delete(imgPath);
            }
        }
    }
}
