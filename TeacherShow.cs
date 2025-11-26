using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace School
{
    public partial class TeacherShow : Form
    {
        private readonly string connectionString = "Data Source=school_management.db";
        private bool databaseInitialized = false;

        // Add spouse-related labels
        private Label lblSpouseName = new Label();
        private Label lblSpouseNIC = new Label();

        public TeacherShow()
        {
            InitializeComponent();
            if (!InitializeDatabase())
            {
                MessageBox.Show("Database initialization failed. Some features may not work correctly.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetupControls();
            LoadTeacherNames();
        }

        private bool InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Test if we can read from the teachers table
                    string testQuery = "SELECT COUNT(*) FROM teachers";
                    using (var command = new SqliteCommand(testQuery, connection))
                    {
                        command.ExecuteScalar();
                    }

                    databaseInitialized = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool VerifyDatabaseConnection()
        {
            if (!databaseInitialized)
            {
                MessageBox.Show("Database is not properly initialized. Please restart the application.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void SetupControls()
        {
            // Setup ComboBox
            cmbTeachers.DropDownStyle = ComboBoxStyle.DropDownList;

            // Setup DataGridView
            dataGridViewEducation.AllowUserToAddRows = false;
            dataGridViewEducation.AllowUserToDeleteRows = false;
            dataGridViewEducation.ReadOnly = true;
            dataGridViewEducation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEducation.MultiSelect = false;
            dataGridViewEducation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Hide update controls initially
            HideUpdateControls();

            // Set button colors
            btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;

            btnUpdate.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnUpdate.ForeColor = System.Drawing.Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
        }

        private void HideUpdateControls()
        {
            // Hide all update controls
            txtHomeNumber.Visible = false;
            txtContactNumber.Visible = false;
            txtEmail.Visible = false;
            txtStayingAddress.Visible = false;
            btnUpdate.Visible = false;
            
            // Hide spouse update controls
            txtSpouseName.Visible = false;
            txtSpouseNIC.Visible = false;
            lblSpouseNameEdit.Visible = false;
            lblSpouseNICEdit.Visible = false;
            chkMarried.Visible = false;

            lblHomeNumberEdit.Visible = false;
            lblContactNumberEdit.Visible = false;
            lblEmailEdit.Visible = false;
            lblStayingAddressEdit.Visible = false;
        }

        private void ShowUpdateControls()
        {
            // Show all update controls
            txtHomeNumber.Visible = true;
            txtContactNumber.Visible = true;
            txtEmail.Visible = true;
            txtStayingAddress.Visible = true;
            btnUpdate.Visible = true;
            
            // Show marital status checkbox and update spouse fields visibility
            chkMarried.Visible = true;

            lblHomeNumberEdit.Visible = true;
            lblContactNumberEdit.Visible = true;
            lblEmailEdit.Visible = true;
            lblStayingAddressEdit.Visible = true;

            // Show spouse fields if married is checked
            UpdateSpouseFieldsVisibility();
        }

        private void LoadTeacherNames()
        {
            if (!VerifyDatabaseConnection())
                return;

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT full_name FROM teachers ORDER BY full_name";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        cmbTeachers.Items.Clear();
                        while (reader.Read())
                        {
                            var fullName = reader["full_name"]?.ToString();
                            if (!string.IsNullOrEmpty(fullName))
                            {
                                cmbTeachers.Items.Add(fullName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teacher names: {ex.Message}", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTeachers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedIndex != -1)
            {
                LoadTeacherInfo(cmbTeachers.Text);
                grpTeacherInfo.Visible = true;
            }
            else
            {
                grpTeacherInfo.Visible = false;
            }
        }

        private void LoadTeacherInfo(string fullName)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * FROM teachers WHERE full_name = @fullName";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fullName", fullName);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Update labels with teacher information, handling nulls
                                lblTeacherId.Text = reader["teacher_id"]?.ToString() ?? "";
                                lblName.Text = reader["name"]?.ToString() ?? "";
                                lblFullName.Text = reader["full_name"]?.ToString() ?? "";
                                
                                // Handle date safely
                                var dobStr = reader["date_of_birth"]?.ToString();
                                lblDOB.Text = !string.IsNullOrEmpty(dobStr) ? 
                                    DateTime.Parse(dobStr).ToShortDateString() : "";

                                lblPermanentAddress.Text = reader["permanent_address"]?.ToString() ?? "";
                                lblStayingAddress.Text = reader["staying_address"]?.ToString() ?? "";
                                lblContactNumber.Text = reader["contact_number"]?.ToString() ?? "";
                                lblHomeNumber.Text = reader["home_number"]?.ToString() ?? "";
                                lblNIC.Text = reader["nic"]?.ToString() ?? "";
                                lblMaritalStatus.Text = reader["marital_status"]?.ToString() ?? "Single";
                                lblEmail.Text = reader["email"]?.ToString() ?? "Not provided";

                                // Update textboxes for editing
                                txtHomeNumber.Text = reader["home_number"]?.ToString() ?? "";
                                txtContactNumber.Text = reader["contact_number"]?.ToString() ?? "";
                                txtEmail.Text = reader["email"]?.ToString() ?? "";
                                txtStayingAddress.Text = reader["staying_address"]?.ToString() ?? "";
                                
                                // Update spouse info
                                bool isMarried = reader["marital_status"]?.ToString() == "Married";
                                chkMarried.Checked = isMarried;
                                txtSpouseName.Text = reader["spouse_name"]?.ToString() ?? "";
                                txtSpouseNIC.Text = reader["spouse_nic"]?.ToString() ?? "";
                                
                                // Update spouse info labels
                                lblSpouseName.Text = isMarried ? reader["spouse_name"]?.ToString() ?? "N/A" : "N/A";
                                lblSpouseNIC.Text = isMarried ? reader["spouse_nic"]?.ToString() ?? "N/A" : "N/A";

                                // Load education information if teacher_id is not null
                                var teacherId = reader["teacher_id"]?.ToString();
                                if (!string.IsNullOrEmpty(teacherId))
                                {
                                    LoadEducationInfo(teacherId);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teacher information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEducationInfo(string teacherId)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT education, university, institution_type, completed_year, batch
                        FROM teacher_education 
                        WHERE teacher_id = @teacherId
                        ORDER BY completed_year DESC";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@teacherId", teacherId);
                        
                        DataTable dt = new DataTable();
                        dt.Load(command.ExecuteReader());
                        dataGridViewEducation.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading education information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSpouseFieldsVisibility()
        {
            // Show/hide spouse fields based on married checkbox
            bool showSpouseFields = chkMarried.Checked;
            
            // Update visibility of spouse controls
            txtSpouseName.Visible = showSpouseFields;
            txtSpouseNIC.Visible = showSpouseFields;
            lblSpouseNameEdit.Visible = showSpouseFields;
            lblSpouseNICEdit.Visible = showSpouseFields;

            // Bring controls to front to ensure proper visibility
            if (showSpouseFields)
            {
                txtSpouseName.BringToFront();
                txtSpouseNIC.BringToFront();
                lblSpouseNameEdit.BringToFront();
                lblSpouseNICEdit.BringToFront();
            }
        }

        private void chkMarried_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSpouseFieldsVisibility();
        }

        private void chkUpdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdate.Checked)
            {
                ShowUpdateControls();
            }
            else
            {
                HideUpdateControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedIndex == -1)
                return;

            // Validate spouse information if changing to married
            if (chkMarried.Checked && 
                (string.IsNullOrWhiteSpace(txtSpouseName.Text) || string.IsNullOrWhiteSpace(txtSpouseNIC.Text)))
            {
                MessageBox.Show("Please enter both spouse name and NIC when marital status is married.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE teachers 
                        SET home_number = @homeNumber,
                            contact_number = @contactNumber,
                            email = @email,
                            staying_address = @stayingAddress,
                            marital_status = @maritalStatus,
                            spouse_name = @spouseName,
                            spouse_nic = @spouseNic
                        WHERE full_name = @fullName";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@homeNumber", txtHomeNumber.Text);
                        command.Parameters.AddWithValue("@contactNumber", txtContactNumber.Text);
                        command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text);
                        command.Parameters.AddWithValue("@stayingAddress", txtStayingAddress.Text);
                        command.Parameters.AddWithValue("@maritalStatus", chkMarried.Checked ? "Married" : "Single");
                        command.Parameters.AddWithValue("@spouseName", chkMarried.Checked ? txtSpouseName.Text : DBNull.Value);
                        command.Parameters.AddWithValue("@spouseNic", chkMarried.Checked ? txtSpouseNIC.Text : DBNull.Value);
                        command.Parameters.AddWithValue("@fullName", cmbTeachers.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Teacher information updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reload teacher info to show updated values
                LoadTeacherInfo(cmbTeachers.Text);
                chkUpdate.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating teacher information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbTeachers.SelectedIndex == -1)
                return;

            var result = MessageBox.Show(
                "Are you sure you want to suspend this teacher?\nThis will permanently delete all their information.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqliteConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM teachers WHERE full_name = @fullName";

                        using (var command = new SqliteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@fullName", cmbTeachers.Text);
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Teacher has been removed from the system.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload teacher names and clear display
                    LoadTeacherNames();
                    cmbTeachers.SelectedIndex = -1;
                    grpTeacherInfo.Visible = false;
                    chkUpdate.Checked = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting teacher: {ex.Message}",
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
