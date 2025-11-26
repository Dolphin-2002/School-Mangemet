namespace School
{
    partial class StudentManagementForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentManagementForm));
            mainScrollPanel = new Panel();
            label1 = new Label();
            panelStatusUpdate = new Panel();
            panelCompletedStatus = new Panel();
            cmbCompletionResult = new ComboBox();
            lblCompletionResult = new Label();
            lblCompletionDate = new Label();
            dateTimePickerCompletionDate = new DateTimePicker();
            panelDroppedStatus = new Panel();
            txtStudiedTill = new TextBox();
            lblStudiedTill = new Label();
            txtDropReason = new TextBox();
            lblDropReason = new Label();
            lblDropDate = new Label();
            dateTimePickerDropDate = new DateTimePicker();
            cmbStudentStatus = new ComboBox();
            lblUpdateStatus = new Label();
            lblStatusUpdateTitle = new Label();
            panelEditInfo = new Panel();
            btnUpdateStudent = new Button();
            txtEditGuardianTelephone = new TextBox();
            lblEditGuardianTelephone = new Label();
            txtEditGuardianAddress = new TextBox();
            lblEditGuardianAddress = new Label();
            txtEditAddress = new TextBox();
            lblEditAddress = new Label();
            lblEditInfoTitle = new Label();
            dataGridViewStudentSubjects = new DataGridView();
            panelStudentInfo = new Panel();
            checkBoxChangeInfo = new CheckBox();
            lblDropInfo = new Label();
            lblLabelStatus = new Label();
            lblStudentStatus = new Label();
            lblLabelEducationLevel = new Label();
            lblStudentEducationLevel = new Label();
            lblLabelGuardian = new Label();
            lblStudentGuardian = new Label();
            lblLabelDOB = new Label();
            lblStudentDOB = new Label();
            lblLabelRegNo = new Label();
            lblStudentRegNo = new Label();
            lblLabelName = new Label();
            lblStudentName = new Label();
            lblStudentInfoTitle = new Label();
            panelStudentSearch = new Panel();
            btnShowStudentInfo = new Button();
            cmbRegistrationSearch = new ComboBox();
            lblSelectRegistration = new Label();
            panelSubjects = new Panel();
            lblSubjectCount = new Label();
            btnEraseSubject = new Button();
            btnAddSubject = new Button();
            txtSubject = new TextBox();
            dataGridViewSubjects = new DataGridView();
            lblSubjects = new Label();
            lblClock = new Label();
            labelTitle = new Label();
            dataGridViewStudents = new DataGridView();
            panelRegistration = new Panel();
            lblRegistrationNo = new Label();
            txtRegistrationNo = new TextBox();
            cmbEducationLevel = new ComboBox();
            lblEducationLevel = new Label();
            txtGuardianTelephone = new TextBox();
            lblGuardianTelephone = new Label();
            dateTimePickerDOB = new DateTimePicker();
            txtGuardianAddress = new TextBox();
            txtGuardian = new TextBox();
            txtAddress = new TextBox();
            txtFullname = new TextBox();
            btnSaveAll = new Button();
            lblGuardianAddress = new Label();
            lblGuardian = new Label();
            lblDOB = new Label();
            lblAddress = new Label();
            lblFullname = new Label();
            checkBoxShowExisting = new CheckBox();
            checkBoxRegisterNew = new CheckBox();
            timerClock = new System.Windows.Forms.Timer(components);
            mainScrollPanel.SuspendLayout();
            panelStatusUpdate.SuspendLayout();
            panelCompletedStatus.SuspendLayout();
            panelDroppedStatus.SuspendLayout();
            panelEditInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentSubjects).BeginInit();
            panelStudentInfo.SuspendLayout();
            panelStudentSearch.SuspendLayout();
            panelSubjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSubjects).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            panelRegistration.SuspendLayout();
            SuspendLayout();
            // 
            // mainScrollPanel
            // 
            mainScrollPanel.AutoScroll = true;
            mainScrollPanel.Controls.Add(label1);
            mainScrollPanel.Controls.Add(panelStatusUpdate);
            mainScrollPanel.Controls.Add(panelEditInfo);
            mainScrollPanel.Controls.Add(dataGridViewStudentSubjects);
            mainScrollPanel.Controls.Add(panelStudentInfo);
            mainScrollPanel.Controls.Add(panelStudentSearch);
            mainScrollPanel.Controls.Add(panelSubjects);
            mainScrollPanel.Controls.Add(lblClock);
            mainScrollPanel.Controls.Add(labelTitle);
            mainScrollPanel.Controls.Add(dataGridViewStudents);
            mainScrollPanel.Controls.Add(panelRegistration);
            mainScrollPanel.Controls.Add(checkBoxShowExisting);
            mainScrollPanel.Controls.Add(checkBoxRegisterNew);
            mainScrollPanel.Dock = DockStyle.Fill;
            mainScrollPanel.Location = new Point(0, 0);
            mainScrollPanel.Margin = new Padding(3, 4, 3, 4);
            mainScrollPanel.Name = "mainScrollPanel";
            mainScrollPanel.Size = new Size(1248, 1024);
            mainScrollPanel.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1002, 109);
            label1.Name = "label1";
            label1.Size = new Size(208, 20);
            label1.TabIndex = 12;
            label1.Text = "©2025 Dolphin Co & Soluation ";
            // 
            // panelStatusUpdate
            // 
            panelStatusUpdate.BorderStyle = BorderStyle.FixedSingle;
            panelStatusUpdate.Controls.Add(panelCompletedStatus);
            panelStatusUpdate.Controls.Add(panelDroppedStatus);
            panelStatusUpdate.Controls.Add(cmbStudentStatus);
            panelStatusUpdate.Controls.Add(lblUpdateStatus);
            panelStatusUpdate.Controls.Add(lblStatusUpdateTitle);
            panelStatusUpdate.Location = new Point(559, 853);
            panelStatusUpdate.Margin = new Padding(3, 4, 3, 4);
            panelStatusUpdate.Name = "panelStatusUpdate";
            panelStatusUpdate.Size = new Size(675, 453);
            panelStatusUpdate.TabIndex = 11;
            panelStatusUpdate.Visible = false;
            // 
            // panelCompletedStatus
            // 
            panelCompletedStatus.Controls.Add(cmbCompletionResult);
            panelCompletedStatus.Controls.Add(lblCompletionResult);
            panelCompletedStatus.Controls.Add(lblCompletionDate);
            panelCompletedStatus.Controls.Add(dateTimePickerCompletionDate);
            panelCompletedStatus.Location = new Point(23, 240);
            panelCompletedStatus.Margin = new Padding(3, 4, 3, 4);
            panelCompletedStatus.Name = "panelCompletedStatus";
            panelCompletedStatus.Size = new Size(627, 93);
            panelCompletedStatus.TabIndex = 5;
            panelCompletedStatus.Visible = false;
            // 
            // cmbCompletionResult
            // 
            cmbCompletionResult.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompletionResult.FormattingEnabled = true;
            cmbCompletionResult.Items.AddRange(new object[] { "AL Passed", "AL Failed" });
            cmbCompletionResult.Location = new Point(349, 33);
            cmbCompletionResult.Margin = new Padding(3, 4, 3, 4);
            cmbCompletionResult.Name = "cmbCompletionResult";
            cmbCompletionResult.Size = new Size(138, 28);
            cmbCompletionResult.TabIndex = 3;
            // 
            // lblCompletionResult
            // 
            lblCompletionResult.AutoSize = true;
            lblCompletionResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCompletionResult.Location = new Point(349, 9);
            lblCompletionResult.Name = "lblCompletionResult";
            lblCompletionResult.Size = new Size(57, 20);
            lblCompletionResult.TabIndex = 2;
            lblCompletionResult.Text = "Result:";
            // 
            // lblCompletionDate
            // 
            lblCompletionDate.AutoSize = true;
            lblCompletionDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCompletionDate.Location = new Point(24, 9);
            lblCompletionDate.Name = "lblCompletionDate";
            lblCompletionDate.Size = new Size(131, 20);
            lblCompletionDate.TabIndex = 1;
            lblCompletionDate.Text = "Completion Date:";
            // 
            // dateTimePickerCompletionDate
            // 
            dateTimePickerCompletionDate.Format = DateTimePickerFormat.Short;
            dateTimePickerCompletionDate.Location = new Point(24, 33);
            dateTimePickerCompletionDate.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerCompletionDate.Name = "dateTimePickerCompletionDate";
            dateTimePickerCompletionDate.Size = new Size(228, 27);
            dateTimePickerCompletionDate.TabIndex = 0;
            // 
            // panelDroppedStatus
            // 
            panelDroppedStatus.Controls.Add(txtStudiedTill);
            panelDroppedStatus.Controls.Add(lblStudiedTill);
            panelDroppedStatus.Controls.Add(txtDropReason);
            panelDroppedStatus.Controls.Add(lblDropReason);
            panelDroppedStatus.Controls.Add(lblDropDate);
            panelDroppedStatus.Controls.Add(dateTimePickerDropDate);
            panelDroppedStatus.Location = new Point(23, 93);
            panelDroppedStatus.Margin = new Padding(3, 4, 3, 4);
            panelDroppedStatus.Name = "panelDroppedStatus";
            panelDroppedStatus.Size = new Size(627, 133);
            panelDroppedStatus.TabIndex = 4;
            panelDroppedStatus.Visible = false;
            // 
            // txtStudiedTill
            // 
            txtStudiedTill.Location = new Point(349, 33);
            txtStudiedTill.Margin = new Padding(3, 4, 3, 4);
            txtStudiedTill.Name = "txtStudiedTill";
            txtStudiedTill.Size = new Size(245, 27);
            txtStudiedTill.TabIndex = 5;
            // 
            // lblStudiedTill
            // 
            lblStudiedTill.AutoSize = true;
            lblStudiedTill.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStudiedTill.Location = new Point(349, 9);
            lblStudiedTill.Name = "lblStudiedTill";
            lblStudiedTill.Size = new Size(91, 20);
            lblStudiedTill.TabIndex = 4;
            lblStudiedTill.Text = "Studied Till:";
            // 
            // txtDropReason
            // 
            txtDropReason.Location = new Point(24, 93);
            txtDropReason.Margin = new Padding(3, 4, 3, 4);
            txtDropReason.Name = "txtDropReason";
            txtDropReason.Size = new Size(570, 27);
            txtDropReason.TabIndex = 3;
            // 
            // lblDropReason
            // 
            lblDropReason.AutoSize = true;
            lblDropReason.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDropReason.Location = new Point(24, 69);
            lblDropReason.Name = "lblDropReason";
            lblDropReason.Size = new Size(64, 20);
            lblDropReason.TabIndex = 2;
            lblDropReason.Text = "Reason:";
            // 
            // lblDropDate
            // 
            lblDropDate.AutoSize = true;
            lblDropDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDropDate.Location = new Point(24, 9);
            lblDropDate.Name = "lblDropDate";
            lblDropDate.Size = new Size(85, 20);
            lblDropDate.TabIndex = 1;
            lblDropDate.Text = "Drop Date:";
            // 
            // dateTimePickerDropDate
            // 
            dateTimePickerDropDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDropDate.Location = new Point(24, 33);
            dateTimePickerDropDate.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerDropDate.Name = "dateTimePickerDropDate";
            dateTimePickerDropDate.Size = new Size(228, 27);
            dateTimePickerDropDate.TabIndex = 0;
            // 
            // cmbStudentStatus
            // 
            cmbStudentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudentStatus.FormattingEnabled = true;
            cmbStudentStatus.Items.AddRange(new object[] { "Enrolling", "Completed", "Dropped" });
            cmbStudentStatus.Location = new Point(189, 47);
            cmbStudentStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStudentStatus.Name = "cmbStudentStatus";
            cmbStudentStatus.Size = new Size(274, 28);
            cmbStudentStatus.TabIndex = 3;
            cmbStudentStatus.SelectedIndexChanged += cmbStudentStatus_SelectedIndexChanged;
            // 
            // lblUpdateStatus
            // 
            lblUpdateStatus.AutoSize = true;
            lblUpdateStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUpdateStatus.Location = new Point(23, 52);
            lblUpdateStatus.Name = "lblUpdateStatus";
            lblUpdateStatus.Size = new Size(171, 20);
            lblUpdateStatus.TabIndex = 2;
            lblUpdateStatus.Text = "Update Student Status:";
            // 
            // lblStatusUpdateTitle
            // 
            lblStatusUpdateTitle.AutoSize = true;
            lblStatusUpdateTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatusUpdateTitle.Location = new Point(264, 15);
            lblStatusUpdateTitle.Name = "lblStatusUpdateTitle";
            lblStatusUpdateTitle.Size = new Size(145, 28);
            lblStatusUpdateTitle.TabIndex = 1;
            lblStatusUpdateTitle.Text = "Status Update";
            // 
            // panelEditInfo
            // 
            panelEditInfo.BorderStyle = BorderStyle.FixedSingle;
            panelEditInfo.Controls.Add(btnUpdateStudent);
            panelEditInfo.Controls.Add(txtEditGuardianTelephone);
            panelEditInfo.Controls.Add(lblEditGuardianTelephone);
            panelEditInfo.Controls.Add(txtEditGuardianAddress);
            panelEditInfo.Controls.Add(lblEditGuardianAddress);
            panelEditInfo.Controls.Add(txtEditAddress);
            panelEditInfo.Controls.Add(lblEditAddress);
            panelEditInfo.Controls.Add(lblEditInfoTitle);
            panelEditInfo.Location = new Point(31, 1013);
            panelEditInfo.Margin = new Padding(3, 4, 3, 4);
            panelEditInfo.Name = "panelEditInfo";
            panelEditInfo.Size = new Size(509, 293);
            panelEditInfo.TabIndex = 10;
            panelEditInfo.Visible = false;
            // 
            // btnUpdateStudent
            // 
            btnUpdateStudent.BackColor = Color.SteelBlue;
            btnUpdateStudent.FlatStyle = FlatStyle.Flat;
            btnUpdateStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateStudent.ForeColor = Color.White;
            btnUpdateStudent.Location = new Point(206, 233);
            btnUpdateStudent.Margin = new Padding(3, 4, 3, 4);
            btnUpdateStudent.Name = "btnUpdateStudent";
            btnUpdateStudent.Size = new Size(99, 44);
            btnUpdateStudent.TabIndex = 8;
            btnUpdateStudent.Text = "Update";
            btnUpdateStudent.UseVisualStyleBackColor = false;
            btnUpdateStudent.Click += btnUpdateStudent_Click;
            // 
            // txtEditGuardianTelephone
            // 
            txtEditGuardianTelephone.Location = new Point(206, 181);
            txtEditGuardianTelephone.Margin = new Padding(3, 4, 3, 4);
            txtEditGuardianTelephone.Name = "txtEditGuardianTelephone";
            txtEditGuardianTelephone.Size = new Size(281, 27);
            txtEditGuardianTelephone.TabIndex = 6;
            // 
            // lblEditGuardianTelephone
            // 
            lblEditGuardianTelephone.AutoSize = true;
            lblEditGuardianTelephone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEditGuardianTelephone.Location = new Point(23, 185);
            lblEditGuardianTelephone.Name = "lblEditGuardianTelephone";
            lblEditGuardianTelephone.Size = new Size(153, 20);
            lblEditGuardianTelephone.TabIndex = 5;
            lblEditGuardianTelephone.Text = "Guardian Telephone:";
            // 
            // txtEditGuardianAddress
            // 
            txtEditGuardianAddress.Location = new Point(206, 119);
            txtEditGuardianAddress.Margin = new Padding(3, 4, 3, 4);
            txtEditGuardianAddress.Multiline = true;
            txtEditGuardianAddress.Name = "txtEditGuardianAddress";
            txtEditGuardianAddress.Size = new Size(281, 47);
            txtEditGuardianAddress.TabIndex = 4;
            // 
            // lblEditGuardianAddress
            // 
            lblEditGuardianAddress.AutoSize = true;
            lblEditGuardianAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEditGuardianAddress.Location = new Point(23, 123);
            lblEditGuardianAddress.Name = "lblEditGuardianAddress";
            lblEditGuardianAddress.Size = new Size(138, 20);
            lblEditGuardianAddress.TabIndex = 3;
            lblEditGuardianAddress.Text = "Guardian Address:";
            // 
            // txtEditAddress
            // 
            txtEditAddress.Location = new Point(206, 60);
            txtEditAddress.Margin = new Padding(3, 4, 3, 4);
            txtEditAddress.Multiline = true;
            txtEditAddress.Name = "txtEditAddress";
            txtEditAddress.Size = new Size(281, 47);
            txtEditAddress.TabIndex = 2;
            // 
            // lblEditAddress
            // 
            lblEditAddress.AutoSize = true;
            lblEditAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEditAddress.Location = new Point(23, 64);
            lblEditAddress.Name = "lblEditAddress";
            lblEditAddress.Size = new Size(70, 20);
            lblEditAddress.TabIndex = 1;
            lblEditAddress.Text = "Address:";
            // 
            // lblEditInfoTitle
            // 
            lblEditInfoTitle.AutoSize = true;
            lblEditInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEditInfoTitle.Location = new Point(158, 15);
            lblEditInfoTitle.Name = "lblEditInfoTitle";
            lblEditInfoTitle.Size = new Size(248, 28);
            lblEditInfoTitle.TabIndex = 0;
            lblEditInfoTitle.Text = "Edit Student Information";
            // 
            // dataGridViewStudentSubjects
            // 
            dataGridViewStudentSubjects.AllowUserToAddRows = false;
            dataGridViewStudentSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudentSubjects.Location = new Point(909, 467);
            dataGridViewStudentSubjects.Margin = new Padding(3, 4, 3, 4);
            dataGridViewStudentSubjects.Name = "dataGridViewStudentSubjects";
            dataGridViewStudentSubjects.ReadOnly = true;
            dataGridViewStudentSubjects.RowHeadersWidth = 51;
            dataGridViewStudentSubjects.RowTemplate.Height = 25;
            dataGridViewStudentSubjects.Size = new Size(326, 267);
            dataGridViewStudentSubjects.TabIndex = 9;
            dataGridViewStudentSubjects.Visible = false;
            // 
            // panelStudentInfo
            // 
            panelStudentInfo.BorderStyle = BorderStyle.FixedSingle;
            panelStudentInfo.Controls.Add(checkBoxChangeInfo);
            panelStudentInfo.Controls.Add(lblDropInfo);
            panelStudentInfo.Controls.Add(lblLabelStatus);
            panelStudentInfo.Controls.Add(lblStudentStatus);
            panelStudentInfo.Controls.Add(lblLabelEducationLevel);
            panelStudentInfo.Controls.Add(lblStudentEducationLevel);
            panelStudentInfo.Controls.Add(lblLabelGuardian);
            panelStudentInfo.Controls.Add(lblStudentGuardian);
            panelStudentInfo.Controls.Add(lblLabelDOB);
            panelStudentInfo.Controls.Add(lblStudentDOB);
            panelStudentInfo.Controls.Add(lblLabelRegNo);
            panelStudentInfo.Controls.Add(lblStudentRegNo);
            panelStudentInfo.Controls.Add(lblLabelName);
            panelStudentInfo.Controls.Add(lblStudentName);
            panelStudentInfo.Controls.Add(lblStudentInfoTitle);
            panelStudentInfo.Location = new Point(559, 467);
            panelStudentInfo.Margin = new Padding(3, 4, 3, 4);
            panelStudentInfo.Name = "panelStudentInfo";
            panelStudentInfo.Size = new Size(343, 373);
            panelStudentInfo.TabIndex = 8;
            panelStudentInfo.Visible = false;
            // 
            // checkBoxChangeInfo
            // 
            checkBoxChangeInfo.AutoSize = true;
            checkBoxChangeInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            checkBoxChangeInfo.Location = new Point(80, 328);
            checkBoxChangeInfo.Margin = new Padding(3, 4, 3, 4);
            checkBoxChangeInfo.Name = "checkBoxChangeInfo";
            checkBoxChangeInfo.Size = new Size(175, 24);
            checkBoxChangeInfo.TabIndex = 14;
            checkBoxChangeInfo.Text = "Change Student Info";
            checkBoxChangeInfo.UseVisualStyleBackColor = true;
            checkBoxChangeInfo.CheckedChanged += checkBoxChangeInfo_CheckedChanged;
            // 
            // lblDropInfo
            // 
            lblDropInfo.AutoSize = true;
            lblDropInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblDropInfo.ForeColor = Color.DarkRed;
            lblDropInfo.Location = new Point(23, 267);
            lblDropInfo.MaximumSize = new Size(286, 0);
            lblDropInfo.Name = "lblDropInfo";
            lblDropInfo.Size = new Size(0, 20);
            lblDropInfo.TabIndex = 13;
            // 
            // lblLabelStatus
            // 
            lblLabelStatus.AutoSize = true;
            lblLabelStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelStatus.Location = new Point(23, 235);
            lblLabelStatus.Name = "lblLabelStatus";
            lblLabelStatus.Size = new Size(57, 20);
            lblLabelStatus.TabIndex = 12;
            lblLabelStatus.Text = "Status:";
            // 
            // lblStudentStatus
            // 
            lblStudentStatus.AutoSize = true;
            lblStudentStatus.Location = new Point(160, 235);
            lblStudentStatus.Name = "lblStudentStatus";
            lblStudentStatus.Size = new Size(18, 20);
            lblStudentStatus.TabIndex = 11;
            lblStudentStatus.Text = "...";
            // 
            // lblLabelEducationLevel
            // 
            lblLabelEducationLevel.AutoSize = true;
            lblLabelEducationLevel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelEducationLevel.Location = new Point(23, 203);
            lblLabelEducationLevel.Name = "lblLabelEducationLevel";
            lblLabelEducationLevel.Size = new Size(122, 20);
            lblLabelEducationLevel.TabIndex = 10;
            lblLabelEducationLevel.Text = "Education Level:";
            // 
            // lblStudentEducationLevel
            // 
            lblStudentEducationLevel.AutoSize = true;
            lblStudentEducationLevel.Location = new Point(160, 203);
            lblStudentEducationLevel.Name = "lblStudentEducationLevel";
            lblStudentEducationLevel.Size = new Size(18, 20);
            lblStudentEducationLevel.TabIndex = 9;
            lblStudentEducationLevel.Text = "...";
            // 
            // lblLabelGuardian
            // 
            lblLabelGuardian.AutoSize = true;
            lblLabelGuardian.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelGuardian.Location = new Point(23, 171);
            lblLabelGuardian.Name = "lblLabelGuardian";
            lblLabelGuardian.Size = new Size(77, 20);
            lblLabelGuardian.TabIndex = 8;
            lblLabelGuardian.Text = "Guardian:";
            // 
            // lblStudentGuardian
            // 
            lblStudentGuardian.AutoSize = true;
            lblStudentGuardian.Location = new Point(160, 171);
            lblStudentGuardian.Name = "lblStudentGuardian";
            lblStudentGuardian.Size = new Size(18, 20);
            lblStudentGuardian.TabIndex = 7;
            lblStudentGuardian.Text = "...";
            // 
            // lblLabelDOB
            // 
            lblLabelDOB.AutoSize = true;
            lblLabelDOB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelDOB.Location = new Point(23, 139);
            lblLabelDOB.Name = "lblLabelDOB";
            lblLabelDOB.Size = new Size(104, 20);
            lblLabelDOB.TabIndex = 6;
            lblLabelDOB.Text = "Date of Birth:";
            // 
            // lblStudentDOB
            // 
            lblStudentDOB.AutoSize = true;
            lblStudentDOB.Location = new Point(160, 139);
            lblStudentDOB.Name = "lblStudentDOB";
            lblStudentDOB.Size = new Size(18, 20);
            lblStudentDOB.TabIndex = 5;
            lblStudentDOB.Text = "...";
            // 
            // lblLabelRegNo
            // 
            lblLabelRegNo.AutoSize = true;
            lblLabelRegNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelRegNo.Location = new Point(23, 107);
            lblLabelRegNo.Name = "lblLabelRegNo";
            lblLabelRegNo.Size = new Size(124, 20);
            lblLabelRegNo.TabIndex = 4;
            lblLabelRegNo.Text = "Registration No:";
            // 
            // lblStudentRegNo
            // 
            lblStudentRegNo.AutoSize = true;
            lblStudentRegNo.Location = new Point(160, 107);
            lblStudentRegNo.Name = "lblStudentRegNo";
            lblStudentRegNo.Size = new Size(18, 20);
            lblStudentRegNo.TabIndex = 3;
            lblStudentRegNo.Text = "...";
            // 
            // lblLabelName
            // 
            lblLabelName.AutoSize = true;
            lblLabelName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLabelName.Location = new Point(23, 75);
            lblLabelName.Name = "lblLabelName";
            lblLabelName.Size = new Size(55, 20);
            lblLabelName.TabIndex = 2;
            lblLabelName.Text = "Name:";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(160, 75);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(18, 20);
            lblStudentName.TabIndex = 1;
            lblStudentName.Text = "...";
            // 
            // lblStudentInfoTitle
            // 
            lblStudentInfoTitle.AutoSize = true;
            lblStudentInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStudentInfoTitle.Location = new Point(80, 20);
            lblStudentInfoTitle.Name = "lblStudentInfoTitle";
            lblStudentInfoTitle.Size = new Size(205, 28);
            lblStudentInfoTitle.TabIndex = 0;
            lblStudentInfoTitle.Text = "Student Information";
            // 
            // panelStudentSearch
            // 
            panelStudentSearch.BorderStyle = BorderStyle.FixedSingle;
            panelStudentSearch.Controls.Add(btnShowStudentInfo);
            panelStudentSearch.Controls.Add(cmbRegistrationSearch);
            panelStudentSearch.Controls.Add(lblSelectRegistration);
            panelStudentSearch.Location = new Point(559, 133);
            panelStudentSearch.Margin = new Padding(3, 4, 3, 4);
            panelStudentSearch.Name = "panelStudentSearch";
            panelStudentSearch.Size = new Size(675, 53);
            panelStudentSearch.TabIndex = 7;
            panelStudentSearch.Visible = false;
            // 
            // btnShowStudentInfo
            // 
            btnShowStudentInfo.BackColor = Color.RoyalBlue;
            btnShowStudentInfo.FlatStyle = FlatStyle.Flat;
            btnShowStudentInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShowStudentInfo.ForeColor = Color.White;
            btnShowStudentInfo.Location = new Point(507, 9);
            btnShowStudentInfo.Margin = new Padding(3, 4, 3, 4);
            btnShowStudentInfo.Name = "btnShowStudentInfo";
            btnShowStudentInfo.Size = new Size(143, 33);
            btnShowStudentInfo.TabIndex = 2;
            btnShowStudentInfo.Text = "Show Student Info";
            btnShowStudentInfo.UseVisualStyleBackColor = false;
            btnShowStudentInfo.Click += btnShowStudentInfo_Click;
            // 
            // cmbRegistrationSearch
            // 
            cmbRegistrationSearch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegistrationSearch.FormattingEnabled = true;
            cmbRegistrationSearch.Location = new Point(214, 11);
            cmbRegistrationSearch.Margin = new Padding(3, 4, 3, 4);
            cmbRegistrationSearch.Name = "cmbRegistrationSearch";
            cmbRegistrationSearch.Size = new Size(274, 28);
            cmbRegistrationSearch.TabIndex = 1;
            // 
            // lblSelectRegistration
            // 
            lblSelectRegistration.AutoSize = true;
            lblSelectRegistration.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectRegistration.Location = new Point(14, 15);
            lblSelectRegistration.Name = "lblSelectRegistration";
            lblSelectRegistration.Size = new Size(207, 20);
            lblSelectRegistration.TabIndex = 0;
            lblSelectRegistration.Text = "Select Registration Number:";
            // 
            // panelSubjects
            // 
            panelSubjects.BorderStyle = BorderStyle.FixedSingle;
            panelSubjects.Controls.Add(lblSubjectCount);
            panelSubjects.Controls.Add(btnEraseSubject);
            panelSubjects.Controls.Add(btnAddSubject);
            panelSubjects.Controls.Add(txtSubject);
            panelSubjects.Controls.Add(dataGridViewSubjects);
            panelSubjects.Controls.Add(lblSubjects);
            panelSubjects.Location = new Point(31, 713);
            panelSubjects.Margin = new Padding(3, 4, 3, 4);
            panelSubjects.Name = "panelSubjects";
            panelSubjects.Size = new Size(509, 293);
            panelSubjects.TabIndex = 6;
            panelSubjects.Visible = false;
            // 
            // lblSubjectCount
            // 
            lblSubjectCount.AutoSize = true;
            lblSubjectCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubjectCount.ForeColor = Color.Blue;
            lblSubjectCount.Location = new Point(175, 253);
            lblSubjectCount.Name = "lblSubjectCount";
            lblSubjectCount.Size = new Size(134, 20);
            lblSubjectCount.TabIndex = 5;
            lblSubjectCount.Text = "Subjects Added: 0";
            // 
            // btnEraseSubject
            // 
            btnEraseSubject.BackColor = Color.IndianRed;
            btnEraseSubject.FlatStyle = FlatStyle.Flat;
            btnEraseSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEraseSubject.ForeColor = Color.White;
            btnEraseSubject.Location = new Point(391, 71);
            btnEraseSubject.Margin = new Padding(3, 4, 3, 4);
            btnEraseSubject.Name = "btnEraseSubject";
            btnEraseSubject.Size = new Size(99, 36);
            btnEraseSubject.TabIndex = 4;
            btnEraseSubject.Text = "Erase";
            btnEraseSubject.UseVisualStyleBackColor = false;
            btnEraseSubject.Click += btnEraseSubject_Click;
            // 
            // btnAddSubject
            // 
            btnAddSubject.BackColor = Color.ForestGreen;
            btnAddSubject.FlatStyle = FlatStyle.Flat;
            btnAddSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddSubject.ForeColor = Color.White;
            btnAddSubject.Location = new Point(271, 71);
            btnAddSubject.Margin = new Padding(3, 4, 3, 4);
            btnAddSubject.Name = "btnAddSubject";
            btnAddSubject.Size = new Size(99, 36);
            btnAddSubject.TabIndex = 3;
            btnAddSubject.Text = "Add";
            btnAddSubject.UseVisualStyleBackColor = false;
            btnAddSubject.Click += btnAddSubject_Click;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(23, 71);
            txtSubject.Margin = new Padding(3, 4, 3, 4);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(228, 27);
            txtSubject.TabIndex = 2;
            // 
            // dataGridViewSubjects
            // 
            dataGridViewSubjects.AllowUserToAddRows = false;
            dataGridViewSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSubjects.Location = new Point(23, 124);
            dataGridViewSubjects.Margin = new Padding(3, 4, 3, 4);
            dataGridViewSubjects.Name = "dataGridViewSubjects";
            dataGridViewSubjects.RowHeadersWidth = 51;
            dataGridViewSubjects.RowTemplate.Height = 25;
            dataGridViewSubjects.Size = new Size(467, 113);
            dataGridViewSubjects.TabIndex = 1;
            // 
            // lblSubjects
            // 
            lblSubjects.AutoSize = true;
            lblSubjects.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSubjects.Location = new Point(206, 15);
            lblSubjects.Name = "lblSubjects";
            lblSubjects.Size = new Size(91, 28);
            lblSubjects.TabIndex = 0;
            lblSubjects.Text = "Subjects";
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblClock.Location = new Point(960, 23);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(0, 23);
            lblClock.TabIndex = 5;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTitle.Location = new Point(470, 12);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(295, 37);
            labelTitle.TabIndex = 4;
            labelTitle.Text = "Student Management";
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Location = new Point(559, 187);
            dataGridViewStudents.Margin = new Padding(3, 4, 3, 4);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.ReadOnly = true;
            dataGridViewStudents.RowHeadersWidth = 51;
            dataGridViewStudents.RowTemplate.Height = 25;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Size = new Size(675, 267);
            dataGridViewStudents.TabIndex = 3;
            dataGridViewStudents.Visible = false;
            // 
            // panelRegistration
            // 
            panelRegistration.BorderStyle = BorderStyle.FixedSingle;
            panelRegistration.Controls.Add(lblRegistrationNo);
            panelRegistration.Controls.Add(txtRegistrationNo);
            panelRegistration.Controls.Add(cmbEducationLevel);
            panelRegistration.Controls.Add(lblEducationLevel);
            panelRegistration.Controls.Add(txtGuardianTelephone);
            panelRegistration.Controls.Add(lblGuardianTelephone);
            panelRegistration.Controls.Add(dateTimePickerDOB);
            panelRegistration.Controls.Add(txtGuardianAddress);
            panelRegistration.Controls.Add(txtGuardian);
            panelRegistration.Controls.Add(txtAddress);
            panelRegistration.Controls.Add(txtFullname);
            panelRegistration.Controls.Add(btnSaveAll);
            panelRegistration.Controls.Add(lblGuardianAddress);
            panelRegistration.Controls.Add(lblGuardian);
            panelRegistration.Controls.Add(lblDOB);
            panelRegistration.Controls.Add(lblAddress);
            panelRegistration.Controls.Add(lblFullname);
            panelRegistration.Location = new Point(31, 133);
            panelRegistration.Margin = new Padding(3, 4, 3, 4);
            panelRegistration.Name = "panelRegistration";
            panelRegistration.Size = new Size(509, 559);
            panelRegistration.TabIndex = 2;
            panelRegistration.Visible = false;
            // 
            // lblRegistrationNo
            // 
            lblRegistrationNo.AutoSize = true;
            lblRegistrationNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRegistrationNo.Location = new Point(23, 27);
            lblRegistrationNo.Name = "lblRegistrationNo";
            lblRegistrationNo.Size = new Size(128, 20);
            lblRegistrationNo.TabIndex = 16;
            lblRegistrationNo.Text = "Registration No.:";
            // 
            // txtRegistrationNo
            // 
            txtRegistrationNo.Location = new Point(206, 23);
            txtRegistrationNo.Margin = new Padding(3, 4, 3, 4);
            txtRegistrationNo.Name = "txtRegistrationNo";
            txtRegistrationNo.Size = new Size(281, 27);
            txtRegistrationNo.TabIndex = 0;
            // 
            // cmbEducationLevel
            // 
            cmbEducationLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEducationLevel.FormattingEnabled = true;
            cmbEducationLevel.Items.AddRange(new object[] { "Primary", "Secondary", "Advanced Level" });
            cmbEducationLevel.Location = new Point(206, 388);
            cmbEducationLevel.Margin = new Padding(3, 4, 3, 4);
            cmbEducationLevel.Name = "cmbEducationLevel";
            cmbEducationLevel.Size = new Size(281, 28);
            cmbEducationLevel.TabIndex = 6;
            cmbEducationLevel.SelectedIndexChanged += cmbEducationLevel_SelectedIndexChanged;
            // 
            // lblEducationLevel
            // 
            lblEducationLevel.AutoSize = true;
            lblEducationLevel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEducationLevel.Location = new Point(23, 392);
            lblEducationLevel.Name = "lblEducationLevel";
            lblEducationLevel.Size = new Size(122, 20);
            lblEducationLevel.TabIndex = 14;
            lblEducationLevel.Text = "Education Level:";
            // 
            // txtGuardianTelephone
            // 
            txtGuardianTelephone.Location = new Point(206, 332);
            txtGuardianTelephone.Margin = new Padding(3, 4, 3, 4);
            txtGuardianTelephone.Name = "txtGuardianTelephone";
            txtGuardianTelephone.Size = new Size(281, 27);
            txtGuardianTelephone.TabIndex = 5;
            // 
            // lblGuardianTelephone
            // 
            lblGuardianTelephone.AutoSize = true;
            lblGuardianTelephone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGuardianTelephone.Location = new Point(23, 336);
            lblGuardianTelephone.Name = "lblGuardianTelephone";
            lblGuardianTelephone.Size = new Size(153, 20);
            lblGuardianTelephone.TabIndex = 12;
            lblGuardianTelephone.Text = "Guardian Telephone:";
            // 
            // dateTimePickerDOB
            // 
            dateTimePickerDOB.Format = DateTimePickerFormat.Short;
            dateTimePickerDOB.Location = new Point(206, 169);
            dateTimePickerDOB.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerDOB.Name = "dateTimePickerDOB";
            dateTimePickerDOB.Size = new Size(281, 27);
            dateTimePickerDOB.TabIndex = 3;
            // 
            // txtGuardianAddress
            // 
            txtGuardianAddress.Location = new Point(206, 224);
            txtGuardianAddress.Margin = new Padding(3, 4, 3, 4);
            txtGuardianAddress.Multiline = true;
            txtGuardianAddress.Name = "txtGuardianAddress";
            txtGuardianAddress.Size = new Size(281, 79);
            txtGuardianAddress.TabIndex = 4;
            // 
            // txtGuardian
            // 
            txtGuardian.Location = new Point(206, 129);
            txtGuardian.Margin = new Padding(3, 4, 3, 4);
            txtGuardian.Name = "txtGuardian";
            txtGuardian.Size = new Size(281, 27);
            txtGuardian.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(206, 91);
            txtAddress.Margin = new Padding(3, 4, 3, 4);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(281, 33);
            txtAddress.TabIndex = 1;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(206, 64);
            txtFullname.Margin = new Padding(3, 4, 3, 4);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(281, 27);
            txtFullname.TabIndex = 0;
            // 
            // btnSaveAll
            // 
            btnSaveAll.BackColor = Color.SteelBlue;
            btnSaveAll.FlatStyle = FlatStyle.Flat;
            btnSaveAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveAll.ForeColor = Color.White;
            btnSaveAll.Location = new Point(183, 493);
            btnSaveAll.Margin = new Padding(3, 4, 3, 4);
            btnSaveAll.Name = "btnSaveAll";
            btnSaveAll.Size = new Size(151, 44);
            btnSaveAll.TabIndex = 7;
            btnSaveAll.Text = "Save All";
            btnSaveAll.UseVisualStyleBackColor = false;
            btnSaveAll.Click += btnSaveAll_Click;
            // 
            // lblGuardianAddress
            // 
            lblGuardianAddress.AutoSize = true;
            lblGuardianAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGuardianAddress.Location = new Point(23, 228);
            lblGuardianAddress.Name = "lblGuardianAddress";
            lblGuardianAddress.Size = new Size(138, 20);
            lblGuardianAddress.TabIndex = 4;
            lblGuardianAddress.Text = "Guardian Address:";
            // 
            // lblGuardian
            // 
            lblGuardian.AutoSize = true;
            lblGuardian.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGuardian.Location = new Point(23, 133);
            lblGuardian.Name = "lblGuardian";
            lblGuardian.Size = new Size(77, 20);
            lblGuardian.TabIndex = 3;
            lblGuardian.Text = "Guardian:";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDOB.Location = new Point(23, 169);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(104, 20);
            lblDOB.TabIndex = 2;
            lblDOB.Text = "Date of Birth:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAddress.Location = new Point(32, 94);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(70, 20);
            lblAddress.TabIndex = 1;
            lblAddress.Text = "Address:";
            // 
            // lblFullname
            // 
            lblFullname.AutoSize = true;
            lblFullname.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullname.Location = new Point(32, 67);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(84, 20);
            lblFullname.TabIndex = 0;
            lblFullname.Text = "Full Name:";
            // 
            // checkBoxShowExisting
            // 
            checkBoxShowExisting.AutoSize = true;
            checkBoxShowExisting.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            checkBoxShowExisting.Location = new Point(263, 80);
            checkBoxShowExisting.Margin = new Padding(3, 4, 3, 4);
            checkBoxShowExisting.Name = "checkBoxShowExisting";
            checkBoxShowExisting.Size = new Size(220, 27);
            checkBoxShowExisting.TabIndex = 1;
            checkBoxShowExisting.Text = "Show Existing Students";
            checkBoxShowExisting.UseVisualStyleBackColor = true;
            checkBoxShowExisting.CheckedChanged += checkBoxShowExisting_CheckedChanged;
            // 
            // checkBoxRegisterNew
            // 
            checkBoxRegisterNew.AutoSize = true;
            checkBoxRegisterNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            checkBoxRegisterNew.Location = new Point(31, 80);
            checkBoxRegisterNew.Margin = new Padding(3, 4, 3, 4);
            checkBoxRegisterNew.Name = "checkBoxRegisterNew";
            checkBoxRegisterNew.Size = new Size(208, 27);
            checkBoxRegisterNew.TabIndex = 0;
            checkBoxRegisterNew.Text = "Register New Student";
            checkBoxRegisterNew.UseVisualStyleBackColor = true;
            checkBoxRegisterNew.CheckedChanged += checkBoxRegisterNew_CheckedChanged;
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // StudentManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 1024);
            Controls.Add(mainScrollPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 784);
            Name = "StudentManagementForm";
            Text = "Student Management System";
            Load += Form1_Load;
            mainScrollPanel.ResumeLayout(false);
            mainScrollPanel.PerformLayout();
            panelStatusUpdate.ResumeLayout(false);
            panelStatusUpdate.PerformLayout();
            panelCompletedStatus.ResumeLayout(false);
            panelCompletedStatus.PerformLayout();
            panelDroppedStatus.ResumeLayout(false);
            panelDroppedStatus.PerformLayout();
            panelEditInfo.ResumeLayout(false);
            panelEditInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudentSubjects).EndInit();
            panelStudentInfo.ResumeLayout(false);
            panelStudentInfo.PerformLayout();
            panelStudentSearch.ResumeLayout(false);
            panelStudentSearch.PerformLayout();
            panelSubjects.ResumeLayout(false);
            panelSubjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSubjects).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            panelRegistration.ResumeLayout(false);
            panelRegistration.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel mainScrollPanel;
        private CheckBox checkBoxRegisterNew;
        private CheckBox checkBoxShowExisting;
        private Panel panelRegistration;
        private Label lblFullname;
        private Label lblGuardianAddress;
        private Label lblGuardian;
        private Label lblDOB;
        private Label lblAddress;
        private Button btnSaveAll;
        private TextBox txtGuardianAddress;
        private TextBox txtGuardian;
        private TextBox txtAddress;
        private TextBox txtFullname;
        private DateTimePicker dateTimePickerDOB;
        private DataGridView dataGridViewStudents;
        private Label labelTitle;
        private Label lblClock;
        private System.Windows.Forms.Timer timerClock;
        private TextBox txtGuardianTelephone;
        private Label lblGuardianTelephone;
        private ComboBox cmbEducationLevel;
        private Label lblEducationLevel;
        private Panel panelSubjects;
        private Button btnEraseSubject;
        private Button btnAddSubject;
        private TextBox txtSubject;
        private DataGridView dataGridViewSubjects;
        private Label lblSubjects;
        private Label lblSubjectCount;
        private Label lblRegistrationNo;
        private TextBox txtRegistrationNo;
        private Panel panelStudentSearch;
        private Button btnShowStudentInfo;
        private ComboBox cmbRegistrationSearch;
        private Label lblSelectRegistration;
        private Panel panelStudentInfo;
        private Label lblStudentInfoTitle;
        private Label lblLabelName;
        private Label lblStudentName;
        private Label lblLabelRegNo;
        private Label lblStudentRegNo;
        private Label lblLabelGuardian;
        private Label lblStudentGuardian;
        private Label lblLabelDOB;
        private Label lblStudentDOB;
        private Label lblLabelEducationLevel;
        private Label lblStudentEducationLevel;
        private Label lblLabelStatus;
        private Label lblStudentStatus;
        private Label lblDropInfo;
        private CheckBox checkBoxChangeInfo;
        private DataGridView dataGridViewStudentSubjects;
        private Panel panelEditInfo;
        private TextBox txtEditGuardianTelephone;
        private Label lblEditGuardianTelephone;
        private TextBox txtEditGuardianAddress;
        private Label lblEditGuardianAddress;
        private TextBox txtEditAddress;
        private Label lblEditAddress;
        private Label lblEditInfoTitle;
        private Button btnUpdateStudent;
        private Panel panelStatusUpdate;
        private Label lblStatusUpdateTitle;
        private ComboBox cmbStudentStatus;
        private Label lblUpdateStatus;
        private Panel panelDroppedStatus;
        private TextBox txtDropReason;
        private Label lblDropReason;
        private Label lblDropDate;
        private DateTimePicker dateTimePickerDropDate;
        private Panel panelCompletedStatus;
        private ComboBox cmbCompletionResult;
        private Label lblCompletionResult;
        private Label lblCompletionDate;
        private DateTimePicker dateTimePickerCompletionDate;
        private TextBox txtStudiedTill;
        private Label lblStudiedTill;
        private Label label1;
    }
}
