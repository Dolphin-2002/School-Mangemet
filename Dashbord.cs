using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School
{
    public partial class Dashbord : Form
    {
        private System.Windows.Forms.Timer clockTimer;

        public Dashbord()
        {
            InitializeComponent();
            SetupDashboard();
            InitializeClock();
        }

        private void InitializeClock()
        {
            // Setup and start the timer for live clock
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000; // Update every second
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();
            
            // Initialize the display
            UpdateClock();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            DateTime now = DateTime.Now;
            lblTime.Text = now.ToString("HH:mm:ss");
            lblDate.Text = now.ToString("dddd, MMMM dd, yyyy");
        }

        private void SetupDashboard()
        {
            // Set form properties for a modern look
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.Text = "School Management System - Dashboard";
        }

        private void BtnStudents_Click(object sender, EventArgs e)
        {
            try
            {
                var studentForm = new StudentManagementForm();
                studentForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Student Management: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTeachers_Click(object sender, EventArgs e)
        {
            try
            {
                var teacherForm = new Teacher();
                teacherForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Teacher Management: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTeacherShow_Click(object sender, EventArgs e)
        {
            try
            {
                var teacherShowForm = new TeacherShow();
                teacherShowForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Teacher Information: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSecurity_Click(object sender, EventArgs e)
        {
            try
            {
                var securityForm = new SecurityNewGuard();
                securityForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Security Management: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit the application?", 
                "Exit Application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Dashbord_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop the timer when form is closing
            if (clockTimer != null)
            {
                clockTimer.Stop();
                clockTimer.Dispose();
            }
        }
    }
}
