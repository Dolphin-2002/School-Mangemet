using System.Data;
using Microsoft.Data.Sqlite;

namespace School
{
    public partial class SecurityGuardUpdateForm : Form
    {
        private readonly string connectionString = "Data Source=school_management.db";
        private string selectedGuardName;

        public SecurityGuardUpdateForm(string guardName, string connectionString)
        {
            InitializeComponent();
            this.selectedGuardName = guardName;
            this.connectionString = connectionString;
            LoadGuardInfo();
            SetupControls();
        }

        private void SetupControls()
        {
            // Setup status ComboBox
            cmbStatus.Items.AddRange(new object[] {
                "Present to work",
                "Medical Leave",
                "Resigned",
                "Changed by the company"
            });
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // Set button styles
            btnUpdate.BackColor = Color.FromArgb(0, 123, 255);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;

            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
        }

        private void LoadGuardInfo()
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM security_guards WHERE full_name = @fullName";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fullName", selectedGuardName);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblGuardName.Text = $"Updating: {reader["full_name"]?.ToString()}";
                                txtAddress.Text = reader["address"]?.ToString() ?? "";
                                txtNumber.Text = reader["number"]?.ToString() ?? "";
                                txtDependentNumber.Text = reader["dependent_number"]?.ToString() ?? "";
                                txtDependentAddress.Text = reader["dependent_address"]?.ToString() ?? "";
                                cmbStatus.Text = reader["status"]?.ToString() ?? "Present to work";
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string updateQuery = @"
                        UPDATE security_guards 
                        SET address = @address,
                            number = @number,
                            dependent_number = @dependentNumber,
                            dependent_address = @dependentAddress,
                            status = @status
                        WHERE full_name = @fullName";

                    using (var command = new SqliteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@address", txtAddress.Text);
                        command.Parameters.AddWithValue("@number", txtNumber.Text);
                        command.Parameters.AddWithValue("@dependentNumber", txtDependentNumber.Text);
                        command.Parameters.AddWithValue("@dependentAddress", txtDependentAddress.Text);
                        command.Parameters.AddWithValue("@status", cmbStatus.Text);
                        command.Parameters.AddWithValue("@fullName", selectedGuardName);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Guard information updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating guard information: {ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}