namespace School
{
    partial class TeacherShow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TeacherShow));
            cmbTeachers = new ComboBox();
            lblSelectTeacher = new Label();
            grpTeacherInfo = new GroupBox();
            lblEmail = new Label();
            btnUpdate = new Button();
            lblEmailTitle = new Label();
            lblMaritalStatus = new Label();
            lblMaritalStatusTitle = new Label();
            lblNIC = new Label();
            lblStayingAddressEdit = new Label();
            lblNICTitle = new Label();
            lblContactNumberEdit = new Label();
            lblSpouseNameEdit = new Label();
            lblSpouseNICEdit = new Label();
            lblEmailEdit = new Label();
            lblHomeNumberEdit = new Label();
            chkMarried = new CheckBox();
            lblHomeNumber = new Label();
            txtSpouseNIC = new TextBox();
            lblHomeNumberTitle = new Label();
            txtStayingAddress = new TextBox();
            txtEmail = new TextBox();
            txtContactNumber = new TextBox();
            txtHomeNumber = new TextBox();
            lblContactNumber = new Label();
            lblContactNumberTitle = new Label();
            txtSpouseName = new TextBox();
            lblStayingAddress = new Label();
            lblStayingAddressTitle = new Label();
            lblPermanentAddress = new Label();
            lblPermanentAddressTitle = new Label();
            lblDOB = new Label();
            lblDOBTitle = new Label();
            lblFullName = new Label();
            lblFullNameTitle = new Label();
            lblName = new Label();
            lblNameTitle = new Label();
            lblTeacherId = new Label();
            lblTeacherIdTitle = new Label();
            dataGridViewEducation = new DataGridView();
            chkUpdate = new CheckBox();
            btnDelete = new Button();
            lblEducationTitle = new Label();
            label1 = new Label();
            grpTeacherInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEducation).BeginInit();
            SuspendLayout();
            // 
            // cmbTeachers
            // 
            cmbTeachers.FormattingEnabled = true;
            cmbTeachers.Location = new Point(120, 12);
            cmbTeachers.Name = "cmbTeachers";
            cmbTeachers.Size = new Size(400, 28);
            cmbTeachers.TabIndex = 0;
            cmbTeachers.SelectedIndexChanged += cmbTeachers_SelectedIndexChanged;
            // 
            // lblSelectTeacher
            // 
            lblSelectTeacher.AutoSize = true;
            lblSelectTeacher.Location = new Point(12, 16);
            lblSelectTeacher.Name = "lblSelectTeacher";
            lblSelectTeacher.Size = new Size(107, 20);
            lblSelectTeacher.TabIndex = 1;
            lblSelectTeacher.Text = "Select Teacher:";
            // 
            // grpTeacherInfo
            // 
            grpTeacherInfo.BackColor = Color.Transparent;
            grpTeacherInfo.Controls.Add(lblEmail);
            grpTeacherInfo.Controls.Add(btnUpdate);
            grpTeacherInfo.Controls.Add(lblEmailTitle);
            grpTeacherInfo.Controls.Add(lblMaritalStatus);
            grpTeacherInfo.Controls.Add(lblMaritalStatusTitle);
            grpTeacherInfo.Controls.Add(lblNIC);
            grpTeacherInfo.Controls.Add(lblStayingAddressEdit);
            grpTeacherInfo.Controls.Add(lblNICTitle);
            grpTeacherInfo.Controls.Add(lblContactNumberEdit);
            grpTeacherInfo.Controls.Add(lblSpouseNameEdit);
            grpTeacherInfo.Controls.Add(lblSpouseNICEdit);
            grpTeacherInfo.Controls.Add(lblEmailEdit);
            grpTeacherInfo.Controls.Add(lblHomeNumberEdit);
            grpTeacherInfo.Controls.Add(chkMarried);
            grpTeacherInfo.Controls.Add(lblHomeNumber);
            grpTeacherInfo.Controls.Add(txtSpouseNIC);
            grpTeacherInfo.Controls.Add(lblHomeNumberTitle);
            grpTeacherInfo.Controls.Add(txtStayingAddress);
            grpTeacherInfo.Controls.Add(txtEmail);
            grpTeacherInfo.Controls.Add(txtContactNumber);
            grpTeacherInfo.Controls.Add(txtHomeNumber);
            grpTeacherInfo.Controls.Add(lblContactNumber);
            grpTeacherInfo.Controls.Add(lblContactNumberTitle);
            grpTeacherInfo.Controls.Add(txtSpouseName);
            grpTeacherInfo.Controls.Add(lblStayingAddress);
            grpTeacherInfo.Controls.Add(lblStayingAddressTitle);
            grpTeacherInfo.Controls.Add(lblPermanentAddress);
            grpTeacherInfo.Controls.Add(lblPermanentAddressTitle);
            grpTeacherInfo.Controls.Add(lblDOB);
            grpTeacherInfo.Controls.Add(lblDOBTitle);
            grpTeacherInfo.Controls.Add(lblFullName);
            grpTeacherInfo.Controls.Add(lblFullNameTitle);
            grpTeacherInfo.Controls.Add(lblName);
            grpTeacherInfo.Controls.Add(lblNameTitle);
            grpTeacherInfo.Controls.Add(lblTeacherId);
            grpTeacherInfo.Controls.Add(lblTeacherIdTitle);
            grpTeacherInfo.Location = new Point(23, 67);
            grpTeacherInfo.Name = "grpTeacherInfo";
            grpTeacherInfo.Size = new Size(1241, 400);
            grpTeacherInfo.TabIndex = 2;
            grpTeacherInfo.TabStop = false;
            grpTeacherInfo.Text = "Teacher Information";
            grpTeacherInfo.Visible = false;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(146, 354);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 21;
            lblEmail.Text = "Email:";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Orange;
            btnUpdate.Location = new Point(966, 364);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Visible = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lblEmailTitle
            // 
            lblEmailTitle.AutoSize = true;
            lblEmailTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmailTitle.Location = new Point(16, 354);
            lblEmailTitle.Name = "lblEmailTitle";
            lblEmailTitle.Size = new Size(51, 20);
            lblEmailTitle.TabIndex = 20;
            lblEmailTitle.Text = "Email:";
            // 
            // lblMaritalStatus
            // 
            lblMaritalStatus.AutoSize = true;
            lblMaritalStatus.Location = new Point(150, 300);
            lblMaritalStatus.Name = "lblMaritalStatus";
            lblMaritalStatus.Size = new Size(103, 20);
            lblMaritalStatus.TabIndex = 19;
            lblMaritalStatus.Text = "Marital Status:";
            // 
            // lblMaritalStatusTitle
            // 
            lblMaritalStatusTitle.AutoSize = true;
            lblMaritalStatusTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaritalStatusTitle.Location = new Point(20, 300);
            lblMaritalStatusTitle.Name = "lblMaritalStatusTitle";
            lblMaritalStatusTitle.Size = new Size(111, 20);
            lblMaritalStatusTitle.TabIndex = 18;
            lblMaritalStatusTitle.Text = "Marital Status:";
            // 
            // lblNIC
            // 
            lblNIC.AutoSize = true;
            lblNIC.Location = new Point(150, 270);
            lblNIC.Name = "lblNIC";
            lblNIC.Size = new Size(36, 20);
            lblNIC.TabIndex = 17;
            lblNIC.Text = "NIC:";
            // 
            // lblStayingAddressEdit
            // 
            lblStayingAddressEdit.BackColor = Color.White;
            lblStayingAddressEdit.ForeColor = Color.Black;
            lblStayingAddressEdit.Location = new Point(949, 26);
            lblStayingAddressEdit.Name = "lblStayingAddressEdit";
            lblStayingAddressEdit.Size = new Size(139, 23);
            lblStayingAddressEdit.TabIndex = 23;
            lblStayingAddressEdit.Text = "StayingAddressEdit";
            // 
            // lblNICTitle
            // 
            lblNICTitle.AutoSize = true;
            lblNICTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNICTitle.Location = new Point(20, 270);
            lblNICTitle.Name = "lblNICTitle";
            lblNICTitle.Size = new Size(39, 20);
            lblNICTitle.TabIndex = 16;
            lblNICTitle.Text = "NIC:";
            // 
            // lblContactNumberEdit
            // 
            lblContactNumberEdit.BackColor = Color.Transparent;
            lblContactNumberEdit.Location = new Point(949, 106);
            lblContactNumberEdit.Name = "lblContactNumberEdit";
            lblContactNumberEdit.Size = new Size(145, 23);
            lblContactNumberEdit.TabIndex = 21;
            lblContactNumberEdit.Text = "ContactNumberEdit";
            // 
            // lblSpouseNameEdit
            // 
            lblSpouseNameEdit.BackColor = Color.Transparent;
            lblSpouseNameEdit.Font = new Font("Segoe UI", 9F);
            lblSpouseNameEdit.Location = new Point(603, 249);
            lblSpouseNameEdit.Name = "lblSpouseNameEdit";
            lblSpouseNameEdit.Size = new Size(100, 23);
            lblSpouseNameEdit.TabIndex = 25;
            lblSpouseNameEdit.Text = "Spouse Name:";
            lblSpouseNameEdit.Visible = false;
            // 
            // lblSpouseNICEdit
            // 
            lblSpouseNICEdit.BackColor = Color.Transparent;
            lblSpouseNICEdit.Font = new Font("Segoe UI", 9F);
            lblSpouseNICEdit.Location = new Point(894, 249);
            lblSpouseNICEdit.Name = "lblSpouseNICEdit";
            lblSpouseNICEdit.Size = new Size(100, 23);
            lblSpouseNICEdit.TabIndex = 27;
            lblSpouseNICEdit.Text = "Spouse NIC:";
            lblSpouseNICEdit.Visible = false;
            // 
            // lblEmailEdit
            // 
            lblEmailEdit.BackColor = Color.White;
            lblEmailEdit.Location = new Point(694, 149);
            lblEmailEdit.Name = "lblEmailEdit";
            lblEmailEdit.Size = new Size(100, 23);
            lblEmailEdit.TabIndex = 22;
            lblEmailEdit.Text = "EmailEdit";
            // 
            // lblHomeNumberEdit
            // 
            lblHomeNumberEdit.BackColor = Color.White;
            lblHomeNumberEdit.Location = new Point(943, 162);
            lblHomeNumberEdit.Name = "lblHomeNumberEdit";
            lblHomeNumberEdit.Size = new Size(159, 23);
            lblHomeNumberEdit.TabIndex = 20;
            lblHomeNumberEdit.Text = "HomeNumberEdit";
            // 
            // chkMarried
            // 
            chkMarried.AutoSize = true;
            chkMarried.Location = new Point(341, 300);
            chkMarried.Name = "chkMarried";
            chkMarried.Size = new Size(83, 24);
            chkMarried.TabIndex = 24;
            chkMarried.Text = "Married";
            chkMarried.Visible = false;
            chkMarried.CheckedChanged += chkMarried_CheckedChanged;
            // 
            // lblHomeNumber
            // 
            lblHomeNumber.AutoSize = true;
            lblHomeNumber.Location = new Point(150, 240);
            lblHomeNumber.Name = "lblHomeNumber";
            lblHomeNumber.Size = new Size(111, 20);
            lblHomeNumber.TabIndex = 15;
            lblHomeNumber.Text = "Home Number:";
            // 
            // txtSpouseNIC
            // 
            txtSpouseNIC.Location = new Point(894, 272);
            txtSpouseNIC.Name = "txtSpouseNIC";
            txtSpouseNIC.Size = new Size(309, 27);
            txtSpouseNIC.TabIndex = 28;
            txtSpouseNIC.Visible = false;
            // 
            // lblHomeNumberTitle
            // 
            lblHomeNumberTitle.AutoSize = true;
            lblHomeNumberTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHomeNumberTitle.Location = new Point(20, 240);
            lblHomeNumberTitle.Name = "lblHomeNumberTitle";
            lblHomeNumberTitle.Size = new Size(118, 20);
            lblHomeNumberTitle.TabIndex = 14;
            lblHomeNumberTitle.Text = "Home Number:";
            // 
            // txtStayingAddress
            // 
            txtStayingAddress.Location = new Point(879, 59);
            txtStayingAddress.Name = "txtStayingAddress";
            txtStayingAddress.Size = new Size(291, 27);
            txtStayingAddress.TabIndex = 19;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(603, 179);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(305, 27);
            txtEmail.TabIndex = 18;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Location = new Point(943, 132);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(172, 27);
            txtContactNumber.TabIndex = 17;
            // 
            // txtHomeNumber
            // 
            txtHomeNumber.Location = new Point(943, 193);
            txtHomeNumber.Name = "txtHomeNumber";
            txtHomeNumber.Size = new Size(172, 27);
            txtHomeNumber.TabIndex = 16;
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Location = new Point(150, 210);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(121, 20);
            lblContactNumber.TabIndex = 13;
            lblContactNumber.Text = "Contact Number:";
            // 
            // lblContactNumberTitle
            // 
            lblContactNumberTitle.AutoSize = true;
            lblContactNumberTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContactNumberTitle.Location = new Point(20, 210);
            lblContactNumberTitle.Name = "lblContactNumberTitle";
            lblContactNumberTitle.Size = new Size(130, 20);
            lblContactNumberTitle.TabIndex = 12;
            lblContactNumberTitle.Text = "Contact Number:";
            // 
            // txtSpouseName
            // 
            txtSpouseName.Location = new Point(603, 275);
            txtSpouseName.Name = "txtSpouseName";
            txtSpouseName.Size = new Size(276, 27);
            txtSpouseName.TabIndex = 26;
            txtSpouseName.Visible = false;
            // 
            // lblStayingAddress
            // 
            lblStayingAddress.AutoSize = true;
            lblStayingAddress.Location = new Point(150, 180);
            lblStayingAddress.Name = "lblStayingAddress";
            lblStayingAddress.Size = new Size(118, 20);
            lblStayingAddress.TabIndex = 11;
            lblStayingAddress.Text = "Staying Address:";
            // 
            // lblStayingAddressTitle
            // 
            lblStayingAddressTitle.AutoSize = true;
            lblStayingAddressTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStayingAddressTitle.Location = new Point(20, 180);
            lblStayingAddressTitle.Name = "lblStayingAddressTitle";
            lblStayingAddressTitle.Size = new Size(126, 20);
            lblStayingAddressTitle.TabIndex = 10;
            lblStayingAddressTitle.Text = "Staying Address:";
            // 
            // lblPermanentAddress
            // 
            lblPermanentAddress.AutoSize = true;
            lblPermanentAddress.Location = new Point(150, 150);
            lblPermanentAddress.Name = "lblPermanentAddress";
            lblPermanentAddress.Size = new Size(139, 20);
            lblPermanentAddress.TabIndex = 9;
            lblPermanentAddress.Text = "Permanent Address:";
            // 
            // lblPermanentAddressTitle
            // 
            lblPermanentAddressTitle.AutoSize = true;
            lblPermanentAddressTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPermanentAddressTitle.Location = new Point(20, 150);
            lblPermanentAddressTitle.Name = "lblPermanentAddressTitle";
            lblPermanentAddressTitle.Size = new Size(151, 20);
            lblPermanentAddressTitle.TabIndex = 8;
            lblPermanentAddressTitle.Text = "Permanent Address:";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(150, 120);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(97, 20);
            lblDOB.TabIndex = 7;
            lblDOB.Text = "Date of Birth:";
            // 
            // lblDOBTitle
            // 
            lblDOBTitle.AutoSize = true;
            lblDOBTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDOBTitle.Location = new Point(20, 120);
            lblDOBTitle.Name = "lblDOBTitle";
            lblDOBTitle.Size = new Size(104, 20);
            lblDOBTitle.TabIndex = 6;
            lblDOBTitle.Text = "Date of Birth:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(150, 90);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(79, 20);
            lblFullName.TabIndex = 5;
            lblFullName.Text = "Full Name:";
            // 
            // lblFullNameTitle
            // 
            lblFullNameTitle.AutoSize = true;
            lblFullNameTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullNameTitle.Location = new Point(20, 90);
            lblFullNameTitle.Name = "lblFullNameTitle";
            lblFullNameTitle.Size = new Size(84, 20);
            lblFullNameTitle.TabIndex = 4;
            lblFullNameTitle.Text = "Full Name:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(150, 60);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name:";
            // 
            // lblNameTitle
            // 
            lblNameTitle.AutoSize = true;
            lblNameTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNameTitle.Location = new Point(20, 60);
            lblNameTitle.Name = "lblNameTitle";
            lblNameTitle.Size = new Size(55, 20);
            lblNameTitle.TabIndex = 2;
            lblNameTitle.Text = "Name:";
            // 
            // lblTeacherId
            // 
            lblTeacherId.AutoSize = true;
            lblTeacherId.Location = new Point(150, 30);
            lblTeacherId.Name = "lblTeacherId";
            lblTeacherId.Size = new Size(82, 20);
            lblTeacherId.TabIndex = 1;
            lblTeacherId.Text = "Teacher ID:";
            // 
            // lblTeacherIdTitle
            // 
            lblTeacherIdTitle.AutoSize = true;
            lblTeacherIdTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTeacherIdTitle.Location = new Point(20, 30);
            lblTeacherIdTitle.Name = "lblTeacherIdTitle";
            lblTeacherIdTitle.Size = new Size(87, 20);
            lblTeacherIdTitle.TabIndex = 0;
            lblTeacherIdTitle.Text = "Teacher ID:";
            // 
            // dataGridViewEducation
            // 
            dataGridViewEducation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEducation.Location = new Point(12, 500);
            dataGridViewEducation.Name = "dataGridViewEducation";
            dataGridViewEducation.RowHeadersWidth = 51;
            dataGridViewEducation.Size = new Size(776, 200);
            dataGridViewEducation.TabIndex = 3;
            // 
            // chkUpdate
            // 
            chkUpdate.AutoSize = true;
            chkUpdate.Location = new Point(540, 14);
            chkUpdate.Name = "chkUpdate";
            chkUpdate.Size = new Size(110, 24);
            chkUpdate.TabIndex = 4;
            chkUpdate.Text = "Update Info";
            chkUpdate.UseVisualStyleBackColor = true;
            chkUpdate.CheckedChanged += chkUpdate_CheckedChanged;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(670, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 28);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblEducationTitle
            // 
            lblEducationTitle.AutoSize = true;
            lblEducationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEducationTitle.Location = new Point(12, 470);
            lblEducationTitle.Name = "lblEducationTitle";
            lblEducationTitle.Size = new Size(138, 20);
            lblEducationTitle.TabIndex = 15;
            lblEducationTitle.Text = "Education History:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1218, 9);
            label1.Name = "label1";
            label1.Size = new Size(208, 20);
            label1.TabIndex = 16;
            label1.Text = "©2025 Dolphin Co & Soluation ";
            // 
            // TeacherShow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1453, 720);
            Controls.Add(label1);
            Controls.Add(lblEducationTitle);
            Controls.Add(btnDelete);
            Controls.Add(chkUpdate);
            Controls.Add(dataGridViewEducation);
            Controls.Add(grpTeacherInfo);
            Controls.Add(cmbTeachers);
            Controls.Add(lblSelectTeacher);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "TeacherShow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "View/Edit Teacher Information";
            grpTeacherInfo.ResumeLayout(false);
            grpTeacherInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEducation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void AddInfoLabels()
        {
            // Teacher ID
            lblTeacherIdTitle = new Label();
            lblTeacherIdTitle.AutoSize = true;
            lblTeacherIdTitle.Location = new Point(20, 30);
            lblTeacherIdTitle.Size = new Size(82, 20);
            lblTeacherIdTitle.Text = "Teacher ID:";
            lblTeacherIdTitle.Font = new Font(lblTeacherIdTitle.Font, FontStyle.Bold);

            lblTeacherId = new Label();
            lblTeacherId.AutoSize = true;
            lblTeacherId.Location = new Point(150, 30);
            lblTeacherId.Size = new Size(200, 20);

            // Name
            lblNameTitle = new Label();
            lblNameTitle.AutoSize = true;
            lblNameTitle.Location = new Point(20, 60);
            lblNameTitle.Size = new Size(52, 20);
            lblNameTitle.Text = "Name:";
            lblNameTitle.Font = new Font(lblNameTitle.Font, FontStyle.Bold);

            lblName = new Label();
            lblName.AutoSize = true;
            lblName.Location = new Point(150, 60);
            lblName.Size = new Size(200, 20);

            // Full Name
            lblFullNameTitle = new Label();
            lblFullNameTitle.AutoSize = true;
            lblFullNameTitle.Location = new Point(20, 90);
            lblFullNameTitle.Size = new Size(79, 20);
            lblFullNameTitle.Text = "Full Name:";
            lblFullNameTitle.Font = new Font(lblFullNameTitle.Font, FontStyle.Bold);

            lblFullName = new Label();
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(150, 90);
            lblFullName.Size = new Size(400, 20);

            // Date of Birth
            lblDOBTitle = new Label();
            lblDOBTitle.AutoSize = true;
            lblDOBTitle.Location = new Point(20, 120);
            lblDOBTitle.Size = new Size(97, 20);
            lblDOBTitle.Text = "Date of Birth:";
            lblDOBTitle.Font = new Font(lblDOBTitle.Font, FontStyle.Bold);

            lblDOB = new Label();
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(150, 120);
            lblDOB.Size = new Size(200, 20);

            // Permanent Address
            lblPermanentAddressTitle = new Label();
            lblPermanentAddressTitle.AutoSize = true;
            lblPermanentAddressTitle.Location = new Point(20, 150);
            lblPermanentAddressTitle.Size = new Size(139, 20);
            lblPermanentAddressTitle.Text = "Permanent Address:";
            lblPermanentAddressTitle.Font = new Font(lblPermanentAddressTitle.Font, FontStyle.Bold);

            lblPermanentAddress = new Label();
            lblPermanentAddress.AutoSize = true;
            lblPermanentAddress.Location = new Point(150, 150);
            lblPermanentAddress.Size = new Size(400, 40);

            // Staying Address
            lblStayingAddressTitle = new Label();
            lblStayingAddressTitle.AutoSize = true;
            lblStayingAddressTitle.Location = new Point(20, 200);
            lblStayingAddressTitle.Size = new Size(118, 20);
            lblStayingAddressTitle.Text = "Staying Address:";
            lblStayingAddressTitle.Font = new Font(lblStayingAddressTitle.Font, FontStyle.Bold);

            lblStayingAddress = new Label();
            lblStayingAddress.AutoSize = true;
            lblStayingAddress.Location = new Point(150, 200);
            lblStayingAddress.Size = new Size(400, 40);

            // Contact Number
            lblContactNumberTitle = new Label();
            lblContactNumberTitle.AutoSize = true;
            lblContactNumberTitle.Location = new Point(20, 250);
            lblContactNumberTitle.Size = new Size(121, 20);
            lblContactNumberTitle.Text = "Contact Number:";
            lblContactNumberTitle.Font = new Font(lblContactNumberTitle.Font, FontStyle.Bold);

            lblContactNumber = new Label();
            lblContactNumber.AutoSize = true;
            lblContactNumber.Location = new Point(150, 250);
            lblContactNumber.Size = new Size(200, 20);

            // Home Number
            lblHomeNumberTitle = new Label();
            lblHomeNumberTitle.AutoSize = true;
            lblHomeNumberTitle.Location = new Point(20, 300);
            lblHomeNumberTitle.Size = new Size(111, 20);
            lblHomeNumberTitle.Text = "Home Number:";
            lblHomeNumberTitle.Font = new Font(lblHomeNumberTitle.Font, FontStyle.Bold);

            lblHomeNumber = new Label();
            lblHomeNumber.AutoSize = true;
            lblHomeNumber.Location = new Point(150, 300);
            lblHomeNumber.Size = new Size(200, 20);

            // NIC
            lblNICTitle = new Label();
            lblNICTitle.AutoSize = true;
            lblNICTitle.Location = new Point(20, 350);
            lblNICTitle.Size = new Size(44, 20);
            lblNICTitle.Text = "NIC:";
            lblNICTitle.Font = new Font(lblNICTitle.Font, FontStyle.Bold);

            lblNIC = new Label();
            lblNIC.AutoSize = true;
            lblNIC.Location = new Point(150, 350);
            lblNIC.Size = new Size(200, 20);

            // Marital Status
            lblMaritalStatusTitle = new Label();
            lblMaritalStatusTitle.AutoSize = true;
            lblMaritalStatusTitle.Location = new Point(20, 400);
            lblMaritalStatusTitle.Size = new Size(102, 20);
            lblMaritalStatusTitle.Text = "Marital Status:";
            lblMaritalStatusTitle.Font = new Font(lblMaritalStatusTitle.Font, FontStyle.Bold);

            lblMaritalStatus = new Label();
            lblMaritalStatus.AutoSize = true;
            lblMaritalStatus.Location = new Point(150, 400);
            lblMaritalStatus.Size = new Size(200, 20);

            // Email
            lblEmailTitle = new Label();
            lblEmailTitle.AutoSize = true;
            lblEmailTitle.Location = new Point(370, 460);
            lblEmailTitle.Size = new Size(49, 20);
            lblEmailTitle.Text = "Email:";
            lblEmailTitle.Font = new Font(lblEmailTitle.Font, FontStyle.Bold);

            lblEmail = new Label();
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(430, 460);
            lblEmail.Size = new Size(250, 27);
        }

        private void AddUpdateControls()
        {
            // Home Number Edit
            lblHomeNumberEdit = new Label();
            lblHomeNumberEdit.AutoSize = true;
            lblHomeNumberEdit.Location = new Point(20, 460);
            lblHomeNumberEdit.Size = new Size(111, 20);
            lblHomeNumberEdit.Text = "Home Number:";
            lblHomeNumberEdit.Visible = false;

            txtHomeNumber = new TextBox();
            txtHomeNumber.Location = new Point(150, 460);
            txtHomeNumber.Size = new Size(200, 27);
            txtHomeNumber.Visible = false;

            // Contact Number Edit
            lblContactNumberEdit = new Label();
            lblContactNumberEdit.AutoSize = true;
            lblContactNumberEdit.Location = new Point(20, 490);
            lblContactNumberEdit.Size = new Size(121, 20);
            lblContactNumberEdit.Text = "Contact Number:";
            lblContactNumberEdit.Visible = false;

            txtContactNumber = new TextBox();
            txtContactNumber.Location = new Point(150, 490);
            txtContactNumber.Size = new Size(200, 27);
            txtContactNumber.Visible = false;

            // Email Edit
            lblEmailEdit = new Label();
            lblEmailEdit.AutoSize = true;
            lblEmailEdit.Location = new Point(370, 460);
            lblEmailEdit.Size = new Size(49, 20);
            lblEmailEdit.Text = "Email:";
            lblEmailEdit.Visible = false;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(430, 460);
            txtEmail.Size = new Size(250, 27);
            txtEmail.Visible = false;

            // Staying Address Edit
            lblStayingAddressEdit = new Label();
            lblStayingAddressEdit.AutoSize = true;
            lblStayingAddressEdit.Location = new Point(370, 490);
            lblStayingAddressEdit.Size = new Size(118, 20);
            lblStayingAddressEdit.Text = "Staying Address:";
            lblStayingAddressEdit.Visible = false;

            txtStayingAddress = new TextBox();
            txtStayingAddress.Location = new Point(430, 490);
            txtStayingAddress.Size = new Size(250, 27);
            txtStayingAddress.Visible = false;

            // Add marital status checkbox
            chkMarried = new CheckBox();
            chkMarried.AutoSize = true;
            chkMarried.Location = new Point(20, 430);
            chkMarried.Size = new Size(82, 24);
            chkMarried.Text = "Married";
            chkMarried.Visible = false;
            chkMarried.CheckedChanged += chkMarried_CheckedChanged;

            // Spouse Name Edit
            lblSpouseNameEdit = new Label();
            lblSpouseNameEdit.AutoSize = true;
            lblSpouseNameEdit.Location = new Point(150, 430);
            lblSpouseNameEdit.Size = new Size(104, 20);
            lblSpouseNameEdit.Text = "Spouse Name:";
            lblSpouseNameEdit.Visible = false;

            txtSpouseName = new TextBox();
            txtSpouseName.Location = new Point(260, 430);
            txtSpouseName.Size = new Size(200, 27);
            txtSpouseName.Visible = false;

            // Spouse NIC Edit
            lblSpouseNICEdit = new Label();
            lblSpouseNICEdit.AutoSize = true;
            lblSpouseNICEdit.Location = new Point(150, 460);
            lblSpouseNICEdit.Size = new Size(88, 20);
            lblSpouseNICEdit.Text = "Spouse NIC:";
            lblSpouseNICEdit.Visible = false;

            txtSpouseNIC = new TextBox();
            txtSpouseNIC.Location = new Point(260, 460);
            txtSpouseNIC.Size = new Size(200, 27);
            txtSpouseNIC.Visible = false;
        }

        #endregion

        private ComboBox cmbTeachers;
        private Label lblSelectTeacher;
        private GroupBox grpTeacherInfo;
        private DataGridView dataGridViewEducation;
        private CheckBox chkUpdate;
        private Button btnDelete;
        private TextBox txtHomeNumber;
        private TextBox txtContactNumber;
        private TextBox txtEmail;
        private TextBox txtStayingAddress;
        private Button btnUpdate;
        private Label lblHomeNumberEdit;
        private Label lblContactNumberEdit;
        private Label lblEmailEdit;
        private Label lblStayingAddressEdit;
        private Label lblEducationTitle;

        // Info Labels
        private Label lblTeacherIdTitle;
        private Label lblTeacherId;
        private Label lblNameTitle;
        private Label lblName;
        private Label lblFullNameTitle;
        private Label lblFullName;
        private Label lblDOBTitle;
        private Label lblDOB;
        private Label lblPermanentAddressTitle;
        private Label lblPermanentAddress;
        private Label lblStayingAddressTitle;
        private Label lblStayingAddress;
        private Label lblContactNumberTitle;
        private Label lblContactNumber;
        private Label lblHomeNumberTitle;
        private Label lblHomeNumber;
        private Label lblNICTitle;
        private Label lblMaritalStatusTitle;
        private Label lblMaritalStatus;
        private Label lblEmailTitle;
        private Label lblEmail;

        private CheckBox chkMarried;
        private Label lblSpouseNameEdit;
        private TextBox txtSpouseName;
        private Label lblSpouseNICEdit;
        private TextBox txtSpouseNIC;
        private Label lblNIC;
        private Label label1;
    }
}