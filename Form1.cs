using System.Data;
using Microsoft.Data.Sqlite;

namespace School
{
    public partial class StudentManagementForm : Form
    {
        // Create a list to store students
        private List<Student> students = new List<Student>();
        private DataTable studentsTable;
        private DataTable subjectsTable;
        private DataTable studentSubjectsTable;
        private List<string> currentStudentSubjects = new List<string>();
        private int maxSubjects = 0;
        private Student? selectedStudent = null;
        private string connectionString = "Data Source=student_management.db";

        public StudentManagementForm()
        {
            InitializeComponent();
            InitializeStudentsTable();
            InitializeSubjectsTable();
            InitializeStudentSubjectsTable();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    // Create Students table
                    string createStudentsTable = @"
                        CREATE TABLE IF NOT EXISTS Students (
                            RegistrationNo TEXT PRIMARY KEY,
                            Fullname TEXT NOT NULL,
                            Address TEXT,
                            DateOfBirth TEXT,
                            Guardian TEXT,
                            GuardianAddress TEXT,
                            GuardianTelephone TEXT,
                            EducationLevel TEXT,
                            Status TEXT DEFAULT 'Enrolling',
                            DropDate TEXT,
                            DropReason TEXT,
                            StudiedTill TEXT,
                            CompletionDate TEXT,
                            CompletionResult TEXT
                        )";

                    // Create Subjects table
                    string createSubjectsTable = @"
                        CREATE TABLE IF NOT EXISTS Subjects (
                            SubjectId INTEGER PRIMARY KEY AUTOINCREMENT,
                            RegistrationNo TEXT,
                            SubjectName TEXT,
                            FOREIGN KEY (RegistrationNo) REFERENCES Students(RegistrationNo) ON DELETE CASCADE
                        )";

                    using (var command = new SqliteCommand(createStudentsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SqliteCommand(createSubjectsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Check if new columns exist, if not add them
                    AddMissingColumns(connection);
                }

                // Load existing students from database
                LoadStudentsFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMissingColumns(SqliteConnection connection)
        {
            try
            {
                // Check and add new columns for "Changed School" functionality
                string[] newColumns = {
                    "ChangeSchoolDate TEXT",
                    "ChangeSchoolReason TEXT", 
                    "GradeChanged TEXT",
                    "NewSchool TEXT",
                    "SchoolProvince TEXT",
                    "TransferApproved TEXT"
                };

                foreach (string column in newColumns)
                {
                    string columnName = column.Split(' ')[0];
                    
                    // Check if column exists
                    string checkColumnQuery = $"PRAGMA table_info(Students)";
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
                        string alterTableQuery = $"ALTER TABLE Students ADD COLUMN {column}";
                        using (var command = new SqliteCommand(alterTableQuery, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Column might already exist, which is fine
                Console.WriteLine($"Note: Some columns might already exist: {ex.Message}");
            }
        }

        private void LoadStudentsFromDatabase()
        {
            students.Clear();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "SELECT * FROM Students";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Student student = new Student
                                {
                                    RegistrationNo = reader["RegistrationNo"].ToString(),
                                    Fullname = reader["Fullname"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    DateOfBirth = reader["DateOfBirth"].ToString() != "" ? 
                                        DateTime.Parse(reader["DateOfBirth"].ToString()) : DateTime.Now,
                                    Guardian = reader["Guardian"].ToString(),
                                    GuardianAddress = reader["GuardianAddress"].ToString(),
                                    GuardianTelephone = reader["GuardianTelephone"].ToString(),
                                    EducationLevel = reader["EducationLevel"].ToString(),
                                    Status = reader["Status"].ToString()
                                };

                                // Set status-specific properties
                                if (student.Status == "Dropped")
                                {
                                    if (reader["DropDate"] != DBNull.Value && !string.IsNullOrEmpty(reader["DropDate"].ToString()))
                                        student.DropDate = DateTime.Parse(reader["DropDate"].ToString());
                                    student.DropReason = reader["DropReason"].ToString();
                                    student.StudiedTill = reader["StudiedTill"].ToString();
                                }
                                else if (student.Status == "Completed")
                                {
                                    if (reader["CompletionDate"] != DBNull.Value && !string.IsNullOrEmpty(reader["CompletionDate"].ToString()))
                                        student.CompletionDate = DateTime.Parse(reader["CompletionDate"].ToString());
                                    student.CompletionResult = reader["CompletionResult"].ToString();
                                }

                                // Load subjects for this student
                                student.Subjects = GetStudentSubjects(student.RegistrationNo);
                                students.Add(student);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students from database: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetStudentSubjects(string registrationNo)
        {
            List<string> subjects = new List<string>();
            
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    string query = "SELECT SubjectName FROM Subjects WHERE RegistrationNo = @RegNo";
                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RegNo", registrationNo);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                subjects.Add(reader["SubjectName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects from database: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return subjects;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Set the current time when form loads
            UpdateClock();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            // Update clock display every second
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void InitializeStudentsTable()
        {
            // Create DataTable for displaying students
            studentsTable = new DataTable();
            studentsTable.Columns.Add("Registration No", typeof(string));
            studentsTable.Columns.Add("Fullname", typeof(string));
            studentsTable.Columns.Add("Address", typeof(string));
            studentsTable.Columns.Add("Date of Birth", typeof(string));
            studentsTable.Columns.Add("Guardian", typeof(string));
            studentsTable.Columns.Add("Guardian Address", typeof(string));
            studentsTable.Columns.Add("Guardian Telephone", typeof(string));
            studentsTable.Columns.Add("Education Level", typeof(string));
            studentsTable.Columns.Add("Status", typeof(string));

            // Set DataSource for DataGridView
            dataGridViewStudents.DataSource = studentsTable;
        }

        private void InitializeSubjectsTable()
        {
            // Create DataTable for subjects
            subjectsTable = new DataTable();
            subjectsTable.Columns.Add("Subject", typeof(string));
            
            // Set DataSource for subjects DataGridView
            dataGridViewSubjects.DataSource = subjectsTable;
            dataGridViewSubjects.Columns["Subject"].Width = 350;
            dataGridViewSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void InitializeStudentSubjectsTable()
        {
            // Create DataTable for student subjects display
            studentSubjectsTable = new DataTable();
            studentSubjectsTable.Columns.Add("Subject", typeof(string));
            
            // Set DataSource for student subjects DataGridView
            dataGridViewStudentSubjects.DataSource = studentSubjectsTable;
        }

        private void cmbEducationLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear existing subjects when education level changes
            currentStudentSubjects.Clear();
            subjectsTable.Rows.Clear();
            UpdateSubjectCount();

            // Show subjects panel when education level is selected
            panelSubjects.Visible = cmbEducationLevel.SelectedIndex >= 0;

            // Set max subjects based on education level
            switch (cmbEducationLevel.SelectedIndex)
            {
                case 0: // Primary
                    maxSubjects = 15;
                    break;
                case 1: // Secondary
                    maxSubjects = 10;
                    break;
                case 2: // Advanced Level
                    maxSubjects = 4;
                    break;
                default:
                    maxSubjects = 0;
                    break;
            }

            lblSubjects.Text = $"Subjects (Max: {maxSubjects})";
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim();

            // Validate subject input
            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("Please enter a subject name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if max subjects limit is reached
            if (currentStudentSubjects.Count >= maxSubjects)
            {
                MessageBox.Show($"Maximum {maxSubjects} subjects allowed for the selected education level.", 
                    "Subject Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if subject already exists
            if (currentStudentSubjects.Contains(subject))
            {
                MessageBox.Show("This subject has already been added.", 
                    "Duplicate Subject", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add subject to list and DataTable
            currentStudentSubjects.Add(subject);
            subjectsTable.Rows.Add(subject);

            // Clear text field
            txtSubject.Text = string.Empty;
            txtSubject.Focus();

            // Update subject count
            UpdateSubjectCount();
        }

        private void btnEraseSubject_Click(object sender, EventArgs e)
        {
            // Check if a subject is selected
            if (dataGridViewSubjects.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewSubjects.SelectedRows[0].Index;
                string subject = dataGridViewSubjects.Rows[selectedIndex].Cells["Subject"].Value.ToString();

                // Remove from list and DataTable
                if (subject != null)
                {
                    currentStudentSubjects.Remove(subject);
                    subjectsTable.Rows.RemoveAt(selectedIndex);
                    UpdateSubjectCount();
                }
            }
            else
            {
                MessageBox.Show("Please select a subject to erase.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateSubjectCount()
        {
            lblSubjectCount.Text = $"Subjects Added: {currentStudentSubjects.Count}/{maxSubjects}";
        }

        private void checkBoxRegisterNew_CheckedChanged(object sender, EventArgs e)
        {
            // Show/hide registration panel when Register New checkbox is checked/unchecked
            panelRegistration.Visible = checkBoxRegisterNew.Checked;
            panelSubjects.Visible = checkBoxRegisterNew.Checked && cmbEducationLevel.SelectedIndex >= 0;

            // If Register New is checked, uncheck Show Existing
            if (checkBoxRegisterNew.Checked && checkBoxShowExisting.Checked)
            {
                checkBoxShowExisting.Checked = false;
                panelStudentSearch.Visible = false;
                panelStudentInfo.Visible = false;
                dataGridViewStudents.Visible = false;
                dataGridViewStudentSubjects.Visible = false;
            }

            // Clear the form fields if unchecked
            if (!checkBoxRegisterNew.Checked)
            {
                ClearFormFields();
            }

            // Hide edit panels
            checkBoxChangeInfo.Checked = false;
            panelStatusUpdate.Visible = false;
        }

        private void checkBoxShowExisting_CheckedChanged(object sender, EventArgs e)
        {
            // Show/hide students DataGridView and search panel when Show Existing checkbox is checked/unchecked
            panelStudentSearch.Visible = checkBoxShowExisting.Checked;
            dataGridViewStudents.Visible = checkBoxShowExisting.Checked;

            // If Show Existing is checked, uncheck Register New
            if (checkBoxShowExisting.Checked && checkBoxRegisterNew.Checked)
            {
                checkBoxRegisterNew.Checked = false;
                panelRegistration.Visible = false;
                panelSubjects.Visible = false;
            }

            // Reset student info panel when toggling
            panelStudentInfo.Visible = false;
            dataGridViewStudentSubjects.Visible = false;

            // Refresh data grid view when showing
            if (checkBoxShowExisting.Checked)
            {
                RefreshStudentsDataGrid();
                PopulateRegistrationNumberComboBox();
            }
        }

        private void PopulateRegistrationNumberComboBox()
        {
            cmbRegistrationSearch.Items.Clear();
            foreach (var student in students)
            {
                cmbRegistrationSearch.Items.Add(student.RegistrationNo);
            }
        }

        private void btnShowStudentInfo_Click(object sender, EventArgs e)
        {
            if (cmbRegistrationSearch.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a registration number.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string regNo = cmbRegistrationSearch.SelectedItem.ToString();
            selectedStudent = students.FirstOrDefault(s => s.RegistrationNo == regNo);

            if (selectedStudent != null)
            {
                DisplayStudentInfo(selectedStudent);
                LoadStudentSubjects(selectedStudent);
                panelStudentInfo.Visible = true;
                dataGridViewStudentSubjects.Visible = true;
            }
        }

        private void cmbStudentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string status = cmbStudentStatus.Text;
            
            // Hide all status-specific panels
            panelDroppedStatus.Visible = false;
            panelCompletedStatus.Visible = false;
            
            // Show appropriate panel based on status
            if (status == "Dropped")
            {
                panelDroppedStatus.Visible = true;
                
                // Set default values if available
                if (selectedStudent != null && selectedStudent.DropDate.HasValue)
                {
                    dateTimePickerDropDate.Value = selectedStudent.DropDate.Value;
                    txtDropReason.Text = selectedStudent.DropReason;
                    txtStudiedTill.Text = selectedStudent.StudiedTill;
                }
            }
            else if (status == "Completed")
            {
                panelCompletedStatus.Visible = true;
                
                // Set default values if available
                if (selectedStudent != null && selectedStudent.CompletionDate.HasValue)
                {
                    dateTimePickerCompletionDate.Value = selectedStudent.CompletionDate.Value;
                    cmbCompletionResult.Text = selectedStudent.CompletionResult;
                }
            }
        }

        private void DisplayStudentInfo(Student student)
        {
            // Display general student information in the student info panel
            lblStudentName.Text = student.Fullname;
            lblStudentRegNo.Text = student.RegistrationNo;
            lblStudentDOB.Text = student.DateOfBirth.ToShortDateString();
            lblStudentEducationLevel.Text = student.EducationLevel;
            lblStudentGuardian.Text = student.Guardian;
            lblStudentStatus.Text = student.Status;
            
            // Show status-specific information
            if (student.Status == "Dropped")
            {
                lblDropInfo.Visible = true;
                lblDropInfo.Text = $"Dropped on: {student.DropDate?.ToShortDateString() ?? "N/A"}\nReason: {student.DropReason}\nStudied till: {student.StudiedTill}";
            }
            else if (student.Status == "Completed")
            {
                lblDropInfo.Visible = true;
                lblDropInfo.Text = $"Completed on: {student.CompletionDate?.ToShortDateString() ?? "N/A"}\nResult: {student.CompletionResult}";
            }
            else
            {
                lblDropInfo.Visible = false;
            }
        }

        private void LoadStudentSubjects(Student student)
        {
            studentSubjectsTable.Rows.Clear();
            foreach (var subject in student.Subjects)
            {
                studentSubjectsTable.Rows.Add(subject);
            }
        }

        private void checkBoxChangeInfo_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxChangeInfo.Checked)
            {
                if (selectedStudent == null)
                {
                    MessageBox.Show("Please select a student first.", "No Student Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    checkBoxChangeInfo.Checked = false;
                    return;
                }

                // Populate edit fields with current data
                txtEditAddress.Text = selectedStudent.Address;
                txtEditGuardianAddress.Text = selectedStudent.GuardianAddress;
                txtEditGuardianTelephone.Text = selectedStudent.GuardianTelephone;

                // Show the edit fields
                panelEditInfo.Visible = true;
                panelStatusUpdate.Visible = true;
                cmbStudentStatus.Text = selectedStudent.Status;
            }
            else
            {
                panelEditInfo.Visible = false;
                panelStatusUpdate.Visible = false;
            }
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (selectedStudent == null)
            {
                MessageBox.Show("No student selected.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    // Update student information
                    string updateQuery = @"
                        UPDATE Students 
                        SET Address = @Address,
                            GuardianAddress = @GuardianAddress,
                            GuardianTelephone = @GuardianTelephone,
                            Status = @Status,
                            DropDate = @DropDate,
                            DropReason = @DropReason,
                            StudiedTill = @StudiedTill,
                            CompletionDate = @CompletionDate,
                            CompletionResult = @CompletionResult
                        WHERE RegistrationNo = @RegNo";

                    using (var command = new SqliteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@RegNo", selectedStudent.RegistrationNo);
                        command.Parameters.AddWithValue("@Address", txtEditAddress.Text);
                        command.Parameters.AddWithValue("@GuardianAddress", txtEditGuardianAddress.Text);
                        command.Parameters.AddWithValue("@GuardianTelephone", txtEditGuardianTelephone.Text);
                        command.Parameters.AddWithValue("@Status", cmbStudentStatus.Text);

                        // Status-specific information
                        if (cmbStudentStatus.Text == "Dropped")
                        {
                            command.Parameters.AddWithValue("@DropDate", dateTimePickerDropDate.Value.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@DropReason", txtDropReason.Text);
                            command.Parameters.AddWithValue("@StudiedTill", txtStudiedTill.Text);
                            command.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                            command.Parameters.AddWithValue("@CompletionResult", DBNull.Value);
                        }
                        else if (cmbStudentStatus.Text == "Completed")
                        {
                            command.Parameters.AddWithValue("@CompletionDate", dateTimePickerCompletionDate.Value.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@CompletionResult", cmbCompletionResult.Text);
                            command.Parameters.AddWithValue("@DropDate", DBNull.Value);
                            command.Parameters.AddWithValue("@DropReason", DBNull.Value);
                            command.Parameters.AddWithValue("@StudiedTill", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@DropDate", DBNull.Value);
                            command.Parameters.AddWithValue("@DropReason", DBNull.Value);
                            command.Parameters.AddWithValue("@StudiedTill", DBNull.Value);
                            command.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                            command.Parameters.AddWithValue("@CompletionResult", DBNull.Value);
                        }

                        command.ExecuteNonQuery();
                    }
                }

                // Update student object
                selectedStudent.Address = txtEditAddress.Text;
                selectedStudent.GuardianAddress = txtEditGuardianAddress.Text;
                selectedStudent.GuardianTelephone = txtEditGuardianTelephone.Text;
                selectedStudent.Status = cmbStudentStatus.Text;

                // Update status-specific information
                if (cmbStudentStatus.Text == "Dropped")
                {
                    selectedStudent.DropDate = dateTimePickerDropDate.Value;
                    selectedStudent.DropReason = txtDropReason.Text;
                    selectedStudent.StudiedTill = txtStudiedTill.Text;
                    selectedStudent.CompletionDate = null;
                    selectedStudent.CompletionResult = "";
                }
                else if (cmbStudentStatus.Text == "Completed")
                {
                    selectedStudent.CompletionDate = dateTimePickerCompletionDate.Value;
                    selectedStudent.CompletionResult = cmbCompletionResult.Text;
                    selectedStudent.DropDate = null;
                    selectedStudent.DropReason = "";
                    selectedStudent.StudiedTill = "";
                }
                else
                {
                    selectedStudent.DropDate = null;
                    selectedStudent.DropReason = "";
                    selectedStudent.StudiedTill = "";
                    selectedStudent.CompletionDate = null;
                    selectedStudent.CompletionResult = "";
                }

                MessageBox.Show("Student information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Refresh displays
                RefreshStudentsDataGrid();
                DisplayStudentInfo(selectedStudent);
                
                // Reset UI
                checkBoxChangeInfo.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveAll_Click(object sender, EventArgs e)
        {
            // Validate required input fields
            if (string.IsNullOrWhiteSpace(txtRegistrationNo.Text))
            {
                MessageBox.Show("Please enter Registration Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRegistrationNo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullname.Text))
            {
                MessageBox.Show("Please enter Full Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullname.Focus();
                return;
            }

            if (cmbEducationLevel.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an Education Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEducationLevel.Focus();
                return;
            }

            // Check if any subjects have been added
            if (currentStudentSubjects.Count == 0)
            {
                MessageBox.Show("Please add at least one subject.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus();
                return;
            }

            // Check for duplicate registration number
            if (students.Any(s => s.RegistrationNo == txtRegistrationNo.Text))
            {
                MessageBox.Show("A student with this Registration Number already exists.", "Duplicate Registration", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRegistrationNo.Focus();
                return;
            }

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    
                    // Begin a transaction to ensure all operations complete together
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insert student record
                            string insertStudentQuery = @"
                                INSERT INTO Students (
                                    RegistrationNo, Fullname, Address, DateOfBirth, Guardian, 
                                    GuardianAddress, GuardianTelephone, EducationLevel, Status
                                ) VALUES (
                                    @RegNo, @Fullname, @Address, @DOB, @Guardian,
                                    @GuardianAddress, @GuardianTelephone, @EducationLevel, @Status
                                )";

                            using (var command = new SqliteCommand(insertStudentQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@RegNo", txtRegistrationNo.Text);
                                command.Parameters.AddWithValue("@Fullname", txtFullname.Text);
                                command.Parameters.AddWithValue("@Address", txtAddress.Text);
                                command.Parameters.AddWithValue("@DOB", dateTimePickerDOB.Value.ToString("yyyy-MM-dd"));
                                command.Parameters.AddWithValue("@Guardian", txtGuardian.Text);
                                command.Parameters.AddWithValue("@GuardianAddress", txtGuardianAddress.Text);
                                command.Parameters.AddWithValue("@GuardianTelephone", txtGuardianTelephone.Text);
                                command.Parameters.AddWithValue("@EducationLevel", cmbEducationLevel.SelectedItem.ToString());
                                command.Parameters.AddWithValue("@Status", "Enrolling"); // Default status for new students
                                
                                command.ExecuteNonQuery();
                            }

                            // Insert subjects
                            string insertSubjectQuery = @"
                                INSERT INTO Subjects (RegistrationNo, SubjectName)
                                VALUES (@RegNo, @SubjectName)";

                            foreach (var subject in currentStudentSubjects)
                            {
                                using (var command = new SqliteCommand(insertSubjectQuery, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@RegNo", txtRegistrationNo.Text);
                                    command.Parameters.AddWithValue("@SubjectName", subject);
                                    command.ExecuteNonQuery();
                                }
                            }

                            // Commit the transaction
                            transaction.Commit();

                            // Create a new student with the form data and add to the in-memory list
                            Student newStudent = new Student
                            {
                                RegistrationNo = txtRegistrationNo.Text,
                                Fullname = txtFullname.Text,
                                Address = txtAddress.Text,
                                DateOfBirth = dateTimePickerDOB.Value,
                                Guardian = txtGuardian.Text,
                                GuardianAddress = txtGuardianAddress.Text,
                                GuardianTelephone = txtGuardianTelephone.Text,
                                EducationLevel = cmbEducationLevel.SelectedItem.ToString(),
                                Subjects = new List<string>(currentStudentSubjects),
                                Status = "Enrolling"
                            };

                            students.Add(newStudent);

                            // Show success message
                            MessageBox.Show("Student registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear form fields
                            ClearFormFields();

                            // Refresh data grid in case it's visible
                            RefreshStudentsDataGrid();
                            
                            // Update combobox if search panel is visible
                            if (panelStudentSearch.Visible)
                            {
                                PopulateRegistrationNumberComboBox();
                            }
                        }
                        catch (Exception ex)
                        {
                            // Roll back the transaction if there's an error
                            transaction.Rollback();
                            throw; // Re-throw the exception to be caught by the outer try-catch
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving student data: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFormFields()
        {
            txtRegistrationNo.Text = string.Empty;
            txtFullname.Text = string.Empty;
            txtAddress.Text = string.Empty;
            dateTimePickerDOB.Value = DateTime.Now;
            txtGuardian.Text = string.Empty;
            txtGuardianAddress.Text = string.Empty;
            txtGuardianTelephone.Text = string.Empty;
            cmbEducationLevel.SelectedIndex = -1;
            currentStudentSubjects.Clear();
            subjectsTable.Rows.Clear();
            panelSubjects.Visible = false;
            UpdateSubjectCount();
        }

        private void RefreshStudentsDataGrid()
        {
            // Clear existing rows
            studentsTable.Rows.Clear();

            // Add students to the DataTable
            foreach (var student in students)
            {
                studentsTable.Rows.Add(
                    student.RegistrationNo,
                    student.Fullname,
                    student.Address,
                    student.DateOfBirth.ToShortDateString(),
                    student.Guardian,
                    student.GuardianAddress,
                    student.GuardianTelephone,
                    student.EducationLevel,
                    student.Status
                );
            }
        }
    }

    // Student class to store student information
    public class Student
    {
        public string RegistrationNo { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Guardian { get; set; } = string.Empty;
        public string GuardianAddress { get; set; } = string.Empty;
        public string GuardianTelephone { get; set; } = string.Empty;
        public string EducationLevel { get; set; } = string.Empty;
        public List<string> Subjects { get; set; } = new List<string>();
        
        // Status tracking properties
        public string Status { get; set; } = "Enrolling"; // Default status (Enrolling, Completed, Changed School, Dropped)
        
        // For Dropped status
        public DateTime? DropDate { get; set; }
        public string DropReason { get; set; } = string.Empty;
        public string StudiedTill { get; set; } = string.Empty;
        
        // For Completed status
        public DateTime? CompletionDate { get; set; }
        public string CompletionResult { get; set; } = string.Empty; // AL Passed or Failed
    }
}
