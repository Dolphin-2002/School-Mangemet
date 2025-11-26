using System;
using System.Data;
using System.Data.Common;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;


namespace School
{
    public partial class Teacher : Form
    {
        private readonly string connectionString = "Data Source=school_management.db";
        private DataTable educationTable;
        private bool databaseInitialized = false;

        public Teacher()
        {
            InitializeComponent();
            InitializeEducationTable();
            SetupControls();
            
            if (!InitializeDatabase())
            {
                MessageBox.Show("There was an error initializing the database. The application may not work correctly.",
                    "Database Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddMissingColumns(SqliteConnection connection)
        {
            try
            {
                string[] columnsToCheck = {
                    "spouse_address TEXT",
                    "spouse_contact TEXT",
                    "email TEXT"
                };

                foreach (string column in columnsToCheck)
                {
                    string columnName = column.Split(' ')[0];
                    
                    // Check if column exists
                    string checkColumnQuery = $"PRAGMA table_info(teachers)";
                    bool columnExists = false;
                    
                    using (var command = new SqliteCommand(checkColumnQuery, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["name"].ToString() == columnName)
                                {
                                    columnExists = true;
                                    break;
                                }
                            }
                        }
                    }

                    // Add column if it doesn't exist
                    if (!columnExists)
                    {
                        string alterTableQuery = $"ALTER TABLE teachers ADD COLUMN {column}";
                        using (var command = new SqliteCommand(alterTableQuery, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding columns: {ex.Message}", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    // Create teachers table with email field
                    string createTeachersTable = @"
                        CREATE TABLE IF NOT EXISTS teachers (
                            teacher_id VARCHAR(50) PRIMARY KEY,
                            name VARCHAR(100) NOT NULL,
                            full_name VARCHAR(255) NOT NULL,
                            email VARCHAR(255),
                            date_of_birth TEXT,
                            permanent_address TEXT,
                            staying_address TEXT,
                            contact_number VARCHAR(20),
                            home_number VARCHAR(20),
                            nic NVARCHAR(20),
                            marital_status VARCHAR(10),
                            spouse_name VARCHAR(100),
                            spouse_nic NVARCHAR(20),
                            spouse_address TEXT,
                            spouse_contact TEXT
                        )";

                    using (var command = new SqliteCommand(createTeachersTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Add any missing columns including email
                    AddMissingColumns(connection);

                    // Create teacher_education table
                    string createEducationTable = @"
                        CREATE TABLE IF NOT EXISTS teacher_education (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            teacher_id VARCHAR(50),
                            education VARCHAR(255),
                            university VARCHAR(255),
                            institution_type VARCHAR(20),
                            completed_year INTEGER,
                            batch VARCHAR(50),
                            FOREIGN KEY (teacher_id) REFERENCES teachers(teacher_id) ON DELETE CASCADE
                        )";

                    using (var command = new SqliteCommand(createEducationTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    databaseInitialized = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void InitializeEducationTable()
        {
            educationTable = new DataTable();
            educationTable.Columns.Add("Education", typeof(string));
            educationTable.Columns.Add("University", typeof(string));
            educationTable.Columns.Add("Institution Type", typeof(string));
            educationTable.Columns.Add("Completed Year", typeof(int));
            educationTable.Columns.Add("Batch", typeof(string));

            dataGridViewEducation.DataSource = educationTable;

            // Adjust column widths
            foreach (DataGridViewColumn col in dataGridViewEducation.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void SetupControls()
        {
            // Set form properties
            this.Text = "Teacher Management";
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Set up the Institution Type combobox
            cmbInstitutionType.Items.AddRange(new object[] { "Private", "Government" });
            cmbInstitutionType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Hide spouse fields initially
            lblSpouseName.Visible = false;
            txtSpouseName.Visible = false;
            lblSpouseNIC.Visible = false;
            txtSpouseNIC.Visible = false;

            // Set up radio button event handlers
            radioMarried.CheckedChanged += MaritalStatus_CheckedChanged;
            radioSingle.CheckedChanged += MaritalStatus_CheckedChanged;
            radioSingle.Checked = true;

            // Set up the education DataGridView
            dataGridViewEducation.AllowUserToAddRows = false;
            dataGridViewEducation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEducation.ReadOnly = true;
            dataGridViewEducation.MultiSelect = false;
            dataGridViewEducation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Set up button appearances
            btnSave.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font(btnSave.Font, System.Drawing.FontStyle.Bold);

            btnAddEducation.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnAddEducation.ForeColor = System.Drawing.Color.White;
            btnAddEducation.FlatStyle = FlatStyle.Flat;

            btnClearEducation.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnClearEducation.ForeColor = System.Drawing.Color.White;
            btnClearEducation.FlatStyle = FlatStyle.Flat;

            // Make registration panels visible by default
            grpGeneralInfo.Visible = true;
            grpEducation.Visible = true;
            dataGridViewEducation.Visible = true;

            // Test database connection
            TestDatabaseConnection();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}\nPlease check your MySQL connection and settings.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MaritalStatus_CheckedChanged(object sender, EventArgs e)
        {
            bool isMarried = radioMarried.Checked;
            lblSpouseName.Visible = isMarried;
            txtSpouseName.Visible = isMarried;
            lblSpouseNIC.Visible = isMarried;
            txtSpouseNIC.Visible = isMarried;
        }

        private void btnAddEducation_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEducation.Text) ||
                string.IsNullOrWhiteSpace(txtUniversity.Text) ||
                cmbInstitutionType.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtCompletedYear.Text) ||
                string.IsNullOrWhiteSpace(txtBatch.Text))
            {
                MessageBox.Show("Please fill in all education fields.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCompletedYear.Text, out int year))
            {
                MessageBox.Show("Please enter a valid year.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            educationTable.Rows.Add(
                txtEducation.Text,
                txtUniversity.Text,
                cmbInstitutionType.Text,
                year,
                txtBatch.Text
            );

            // Clear education fields
            ClearEducationFields();
        }

        private void btnClearEducation_Click(object sender, EventArgs e)
        {
            if (dataGridViewEducation.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewEducation.SelectedRows)
                {
                    dataGridViewEducation.Rows.RemoveAt(row.Index);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to clear.", "Selection Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!VerifyDatabaseConnection())
                return;

            if (!ValidateInput())
                return;

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insert teacher information
                            string insertTeacherQuery = @"
                                INSERT INTO teachers (
                                    teacher_id, name, full_name, email, date_of_birth, 
                                    permanent_address, staying_address, contact_number, 
                                    home_number, nic, marital_status, spouse_name, spouse_nic,
                                    spouse_address, spouse_contact
                                ) VALUES (
                                    @teacherId, @name, @fullName, @email, @dob, 
                                    @permanentAddr, @stayingAddr, @contactNo, 
                                    @homeNo, @nic, @maritalStatus, @spouseName, @spouseNic,
                                    @spouseAddr, @spouseContact
                                )";

                            using (var command = new SqliteCommand(insertTeacherQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@teacherId", txtTeacherId.Text);
                                command.Parameters.AddWithValue("@name", txtName.Text);
                                command.Parameters.AddWithValue("@fullName", txtFullName.Text);
                                command.Parameters.AddWithValue("@email", !string.IsNullOrWhiteSpace(txtEmail.Text) ? txtEmail.Text : DBNull.Value);
                                command.Parameters.AddWithValue("@dob", datePickerDOB.Value.ToString("yyyy-MM-dd"));
                                command.Parameters.AddWithValue("@permanentAddr", txtPermanentAddress.Text);
                                command.Parameters.AddWithValue("@stayingAddr", txtStayingAddress.Text);
                                command.Parameters.AddWithValue("@contactNo", txtContactNumber.Text);
                                command.Parameters.AddWithValue("@homeNo", txtHomeNumber.Text);
                                command.Parameters.AddWithValue("@nic", txtNIC.Text);
                                command.Parameters.AddWithValue("@maritalStatus", radioMarried.Checked ? "Married" : "Single");
                                command.Parameters.AddWithValue("@spouseName", radioMarried.Checked ? txtSpouseName.Text : DBNull.Value);
                                command.Parameters.AddWithValue("@spouseNic", radioMarried.Checked ? txtSpouseNIC.Text : DBNull.Value);
                                command.Parameters.AddWithValue("@spouseAddr", DBNull.Value);
                                command.Parameters.AddWithValue("@spouseContact", DBNull.Value);

                                command.ExecuteNonQuery();
                            }

                            // Insert education records
                            string insertEducationQuery = @"
                                INSERT INTO teacher_education (
                                    teacher_id, education, university, 
                                    institution_type, completed_year, batch
                                ) VALUES (
                                    @teacherId, @education, @university, 
                                    @institutionType, @completedYear, @batch
                                )";

                            foreach (DataRow row in educationTable.Rows)
                            {
                                using (var command = new SqliteCommand(insertEducationQuery, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@teacherId", txtTeacherId.Text);
                                    command.Parameters.AddWithValue("@education", row["Education"]);
                                    command.Parameters.AddWithValue("@university", row["University"]);
                                    command.Parameters.AddWithValue("@institutionType", row["Institution Type"]);
                                    command.Parameters.AddWithValue("@completedYear", row["Completed Year"]);
                                    command.Parameters.AddWithValue("@batch", row["Batch"]);

                                    command.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Teacher information saved successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearAllFields();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception($"Error saving data: {ex.Message}", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving teacher information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTeacherId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPermanentAddress.Text) ||
                string.IsNullOrWhiteSpace(txtNIC.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate contact number format
            if (!string.IsNullOrWhiteSpace(txtContactNumber.Text) && 
                !System.Text.RegularExpressions.Regex.IsMatch(txtContactNumber.Text, @"^\d{10}$"))
            {
                MessageBox.Show("Contact number should be 10 digits.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate home number format
            if (!string.IsNullOrWhiteSpace(txtHomeNumber.Text) && 
                !System.Text.RegularExpressions.Regex.IsMatch(txtHomeNumber.Text, @"^\d{10}$"))
            {
                MessageBox.Show("Home number should be 10 digits.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (radioMarried.Checked && string.IsNullOrWhiteSpace(txtSpouseName.Text))
            {
                MessageBox.Show("Please enter spouse name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (educationTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one education record.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate email format if provided
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && 
                !System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearAllFields()
        {
            // Clear general info
            txtTeacherId.Clear();
            txtName.Clear();
            txtFullName.Clear();
            txtEmail.Clear(); // Clear email field
            datePickerDOB.Value = DateTime.Now;
            txtPermanentAddress.Clear();
            txtStayingAddress.Clear();
            txtContactNumber.Clear();
            txtHomeNumber.Clear();
            txtNIC.Clear();
            radioSingle.Checked = true;
            txtSpouseName.Clear();
            txtSpouseNIC.Clear();

            // Clear education info
            ClearEducationFields();
            educationTable.Rows.Clear();
        }

        private void ClearEducationFields()
        {
            txtEducation.Clear();
            txtUniversity.Clear();
            cmbInstitutionType.SelectedIndex = -1;
            txtCompletedYear.Clear();
            txtBatch.Clear();
        }
    }
}
