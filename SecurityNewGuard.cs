using System.Data;
using Microsoft.Data.Sqlite;

namespace School
{
    public partial class SecurityNewGuard : Form
    {
        private readonly string connectionString = "Data Source=school_management.db";
        private bool databaseInitialized = false;

        public SecurityNewGuard()
        {
            InitializeComponent();
            if (!InitializeDatabase())
            {
                MessageBox.Show("Database initialization failed. Some features may not work correctly.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetupControls();
            LoadGuardNames();
        }

        private bool InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    string createGuardsTable = @"
                        CREATE TABLE IF NOT EXISTS security_guards (
                            guard_id INTEGER PRIMARY KEY AUTOINCREMENT,
                            full_name TEXT NOT NULL,
                            number TEXT,
                            address TEXT,
                            nic TEXT,
                            age INTEGER,
                            dependent_name TEXT,
                            relationship TEXT,
                            dependent_number TEXT,
                            dependent_address TEXT,
                            status TEXT DEFAULT 'Present to work'
                        )";

                    using (var command = new SqliteCommand(createGuardsTable, connection))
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

        private void SetupControls()
        {
            pnlRegister.Visible = false;
            grpGuardInfo.Visible = false;
        }

        private void LoadGuardNames()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT full_name FROM security_guards ORDER BY full_name";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        cmbGuards.Items.Clear();
                        while (reader.Read())
                        {
                            string? fullName = reader["full_name"].ToString();
                            if (!string.IsNullOrEmpty(fullName))
                            {
                                cmbGuards.Items.Add(fullName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading guard names: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGuardInfo(string fullName)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM security_guards WHERE full_name = @fullName";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fullName", fullName);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblName.Text = reader["full_name"]?.ToString() ?? "";
                                lblNumber.Text = reader["number"]?.ToString() ?? "";
                                lblAddress.Text = reader["address"]?.ToString() ?? "";
                                lblNIC.Text = reader["nic"]?.ToString() ?? "";
                                lblAge.Text = reader["age"]?.ToString() ?? "";
                                lblDependentName.Text = reader["dependent_name"]?.ToString() ?? "";
                                lblRelationship.Text = reader["relationship"]?.ToString() ?? "";
                                lblDependentNumber.Text = reader["dependent_number"]?.ToString() ?? "";
                                lblDependentAddress.Text = reader["dependent_address"]?.ToString() ?? "";
                                lblStatus.Text = reader["status"]?.ToString() ?? "Present to work";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading guard information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnRegisterNewChecked(object sender, EventArgs e)
        {
            pnlRegister.Visible = checkRegisterNew.Checked;
            if (checkRegisterNew.Checked && checkShowExisting.Checked)
            {
                checkShowExisting.Checked = false;
            }
            if (!checkRegisterNew.Checked)
            {
                ClearFields();
            }
        }

        private void OnShowExistingChecked(object sender, EventArgs e)
        {
            grpGuardInfo.Visible = checkShowExisting.Checked;
            if (checkShowExisting.Checked && checkRegisterNew.Checked)
            {
                checkRegisterNew.Checked = false;
            }
            if (checkShowExisting.Checked)
            {
                LoadGuardNames();
            }
        }

        private void OnGuardSelected(object sender, EventArgs e)
        {
            if (cmbGuards.SelectedIndex != -1)
            {
                LoadGuardInfo(cmbGuards.Text);
            }
        }

        private void OnUpdateChecked(object sender, EventArgs e)
        {
            if (checkUpdate.Checked)
            {
                if (cmbGuards.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a guard first.", "Selection Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    checkUpdate.Checked = false;
                    return;
                }

                // Open the update form as a modal dialog
                using (var updateForm = new SecurityGuardUpdateForm(cmbGuards.Text, connectionString))
                {
                    if (updateForm.ShowDialog() == DialogResult.OK)
                    {
                        // Refresh the guard information after successful update
                        LoadGuardInfo(cmbGuards.Text);
                        LoadGuardNames(); // Refresh the combo box in case name changed
                    }
                }

                // Uncheck the update checkbox
                checkUpdate.Checked = false;
            }
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string insertQuery = @"
                        INSERT INTO security_guards (
                            full_name, number, address, nic, age,
                            dependent_name, relationship, dependent_number,
                            dependent_address, status
                        ) VALUES (
                            @fullName, @number, @address, @nic, @age,
                            @dependentName, @relationship, @dependentNumber,
                            @dependentAddress, @status
                        )";

                    using (var command = new SqliteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@fullName", txtFullName.Text);
                        command.Parameters.AddWithValue("@number", txtNewNumber.Text);
                        command.Parameters.AddWithValue("@address", txtNewAddress.Text);
                        command.Parameters.AddWithValue("@nic", txtNewNIC.Text);
                        command.Parameters.AddWithValue("@age", txtAge.Text);
                        command.Parameters.AddWithValue("@dependentName", txtDependentName.Text);
                        command.Parameters.AddWithValue("@relationship", txtRelationship.Text);
                        command.Parameters.AddWithValue("@dependentNumber", txtNewDependentNumber.Text);
                        command.Parameters.AddWithValue("@dependentAddress", txtNewDependentAddress.Text);
                        command.Parameters.AddWithValue("@status", "Present to work");

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Security guard information saved successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadGuardNames();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving guard information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (cmbGuards.SelectedIndex == -1)
                return;

            var result = MessageBox.Show(
                "Are you sure you want to delete this security guard's information?\nThis action cannot be undone.",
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
                        string deleteQuery = "DELETE FROM security_guards WHERE full_name = @fullName";

                        using (var command = new SqliteCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@fullName", cmbGuards.Text);
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Security guard information deleted successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadGuardNames();
                    grpGuardInfo.Visible = false;
                    checkUpdate.Checked = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting guard information: {ex.Message}",
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtNewNumber.Text) ||
                string.IsNullOrWhiteSpace(txtNewAddress.Text) ||
                string.IsNullOrWhiteSpace(txtNewNIC.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(txtDependentName.Text) ||
                string.IsNullOrWhiteSpace(txtRelationship.Text) ||
                string.IsNullOrWhiteSpace(txtNewDependentNumber.Text) ||
                string.IsNullOrWhiteSpace(txtNewDependentAddress.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtAge.Text, out _))
            {
                MessageBox.Show("Please enter a valid age.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtNewNumber.Clear();
            txtNewAddress.Clear();
            txtNewNIC.Clear();
            txtAge.Clear();
            txtDependentName.Clear();
            txtRelationship.Clear();
            txtNewDependentNumber.Clear();
            txtNewDependentAddress.Clear();
        }

        private void SecurityNewGuard_Load(object sender, EventArgs e)
        {

        }
    }
}