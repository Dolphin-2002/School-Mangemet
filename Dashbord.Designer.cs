namespace School
{
    partial class Dashbord
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // Header Panel
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblTime = new Label();
            this.lblDate = new Label();
            
            // Main Content Panel
            this.pnlMain = new Panel();
            this.pnlButtons = new Panel();
            
            // Navigation Buttons
            this.btnStudents = new Button();
            this.btnTeachers = new Button();
            this.btnTeacherShow = new Button();
            this.btnSecurity = new Button();
            this.btnExit = new Button();
            
            // Welcome Panel
            this.pnlWelcome = new Panel();
            this.lblWelcome = new Label();
            this.lblDescription = new Label();

            this.SuspendLayout();

            // 
            // Form Settings
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 800);
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.Name = "Dashbord";
            this.Text = "School Management System - Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.FormClosing += Dashbord_FormClosing;

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(52, 73, 94);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 120;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblTime);
            this.pnlHeader.Controls.Add(this.lblDate);

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Text = "🏫 School Management System";
            this.lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(30, 20);
            this.lblTitle.Size = new Size(500, 50);

            // 
            // lblTime
            // 
            this.lblTime.AutoSize = false;
            this.lblTime.Text = "12:00:00";
            this.lblTime.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTime.ForeColor = Color.FromArgb(46, 204, 113);
            this.lblTime.TextAlign = ContentAlignment.MiddleRight;
            this.lblTime.Location = new Point(900, 20);
            this.lblTime.Size = new Size(200, 40);

            // 
            // lblDate
            // 
            this.lblDate.AutoSize = false;
            this.lblDate.Text = "Monday, January 01, 2024";
            this.lblDate.Font = new Font("Segoe UI", 12F);
            this.lblDate.ForeColor = Color.FromArgb(189, 195, 199);
            this.lblDate.TextAlign = ContentAlignment.MiddleRight;
            this.lblDate.Location = new Point(900, 65);
            this.lblDate.Size = new Size(200, 30);

            // 
            // pnlMain
            // 
            this.pnlMain.Dock = DockStyle.Fill;
            this.pnlMain.BackColor = Color.FromArgb(240, 244, 248);
            this.pnlMain.Padding = new Padding(30);
            this.pnlMain.Controls.Add(this.pnlWelcome);
            this.pnlMain.Controls.Add(this.pnlButtons);

            // 
            // pnlWelcome
            // 
            this.pnlWelcome.BackColor = Color.White;
            this.pnlWelcome.Size = new Size(800, 150);
            this.pnlWelcome.Location = new Point(200, 50);
            this.pnlWelcome.Controls.Add(this.lblWelcome);
            this.pnlWelcome.Controls.Add(this.lblDescription);
            
            // Add rounded corners effect
            this.pnlWelcome.Paint += (s, e) => {
                var panel = s as Panel;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    int radius = 10;
                    path.AddArc(0, 0, radius, radius, 180, 90);
                    path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
                    path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
                    path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
                    path.CloseAllFigures();
                    panel.Region = new Region(path);
                }
            };

            // 
            // lblWelcome
            // 
            this.lblWelcome.Text = "Welcome to School Management System";
            this.lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(52, 73, 94);
            this.lblWelcome.Location = new Point(30, 30);
            this.lblWelcome.Size = new Size(740, 40);
            this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblDescription
            // 
            this.lblDescription.Text = "Manage students, teachers, and security staff efficiently with our comprehensive system";
            this.lblDescription.Font = new Font("Segoe UI", 12F);
            this.lblDescription.ForeColor = Color.FromArgb(127, 140, 141);
            this.lblDescription.Location = new Point(30, 80);
            this.lblDescription.Size = new Size(740, 40);
            this.lblDescription.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // pnlButtons
            // 
            this.pnlButtons.Size = new Size(1000, 300);
            this.pnlButtons.Location = new Point(100, 250);
            this.pnlButtons.Controls.Add(this.btnStudents);
            this.pnlButtons.Controls.Add(this.btnTeachers);
            this.pnlButtons.Controls.Add(this.btnTeacherShow);
            this.pnlButtons.Controls.Add(this.btnSecurity);
            this.pnlButtons.Controls.Add(this.btnExit);

            // 
            // btnStudents
            // 
            this.btnStudents.Size = new Size(180, 120);
            this.btnStudents.Location = new Point(50, 50);
            this.btnStudents.Text = "👨‍🎓\r\nStudent\r\nManagement";
            this.btnStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnStudents.BackColor = Color.FromArgb(52, 152, 219);
            this.btnStudents.ForeColor = Color.White;
            this.btnStudents.FlatStyle = FlatStyle.Flat;
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.Cursor = Cursors.Hand;
            this.btnStudents.Click += BtnStudents_Click;

            // 
            // btnTeachers
            // 
            this.btnTeachers.Size = new Size(180, 120);
            this.btnTeachers.Location = new Point(260, 50);
            this.btnTeachers.Text = "👨‍🏫\r\nTeacher\r\nRegistration";
            this.btnTeachers.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnTeachers.BackColor = Color.FromArgb(46, 204, 113);
            this.btnTeachers.ForeColor = Color.White;
            this.btnTeachers.FlatStyle = FlatStyle.Flat;
            this.btnTeachers.FlatAppearance.BorderSize = 0;
            this.btnTeachers.Cursor = Cursors.Hand;
            this.btnTeachers.Click += BtnTeachers_Click;

            // 
            // btnTeacherShow
            // 
            this.btnTeacherShow.Size = new Size(180, 120);
            this.btnTeacherShow.Location = new Point(470, 50);
            this.btnTeacherShow.Text = "📋\r\nTeacher\r\nInformation";
            this.btnTeacherShow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnTeacherShow.BackColor = Color.FromArgb(155, 89, 182);
            this.btnTeacherShow.ForeColor = Color.White;
            this.btnTeacherShow.FlatStyle = FlatStyle.Flat;
            this.btnTeacherShow.FlatAppearance.BorderSize = 0;
            this.btnTeacherShow.Cursor = Cursors.Hand;
            this.btnTeacherShow.Click += BtnTeacherShow_Click;

            // 
            // btnSecurity
            // 
            this.btnSecurity.Size = new Size(180, 120);
            this.btnSecurity.Location = new Point(680, 50);
            this.btnSecurity.Text = "🛡️\r\nSecurity\r\nManagement";
            this.btnSecurity.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSecurity.BackColor = Color.FromArgb(230, 126, 34);
            this.btnSecurity.ForeColor = Color.White;
            this.btnSecurity.FlatStyle = FlatStyle.Flat;
            this.btnSecurity.FlatAppearance.BorderSize = 0;
            this.btnSecurity.Cursor = Cursors.Hand;
            this.btnSecurity.Click += BtnSecurity_Click;

            // 
            // btnExit
            // 
            this.btnExit.Size = new Size(150, 50);
            this.btnExit.Location = new Point(850, 200);
            this.btnExit.Text = "🚪 Exit";
            this.btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnExit.BackColor = Color.FromArgb(231, 76, 60);
            this.btnExit.ForeColor = Color.White;
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Cursor = Cursors.Hand;
            this.btnExit.Click += BtnExit_Click;

            // Add hover effects to buttons
            AddHoverEffect(this.btnStudents);
            AddHoverEffect(this.btnTeachers);
            AddHoverEffect(this.btnTeacherShow);
            AddHoverEffect(this.btnSecurity);
            AddHoverEffect(this.btnExit);

            // Add controls to form
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);

            this.ResumeLayout(false);
        }

        private void AddHoverEffect(Button button)
        {
            Color originalColor = button.BackColor;
            Color hoverColor = ControlPaint.Light(originalColor, 0.1f);

            button.MouseEnter += (s, e) => {
                button.BackColor = hoverColor;
            };

            button.MouseLeave += (s, e) => {
                button.BackColor = originalColor;
            };
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblTime;
        private Label lblDate;
        private Panel pnlMain;
        private Panel pnlButtons;
        private Button btnStudents;
        private Button btnTeachers;
        private Button btnTeacherShow;
        private Button btnSecurity;
        private Button btnExit;
        private Panel pnlWelcome;
        private Label lblWelcome;
        private Label lblDescription;
    }
}