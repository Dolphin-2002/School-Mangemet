namespace School
{
    partial class Teacher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Teacher));
            grpGeneralInfo = new GroupBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            txtSpouseNIC = new TextBox();
            lblSpouseNIC = new Label();
            txtSpouseName = new TextBox();
            lblSpouseName = new Label();
            radioMarried = new RadioButton();
            radioSingle = new RadioButton();
            txtNIC = new TextBox();
            lblNIC = new Label();
            txtHomeNumber = new TextBox();
            lblHomeNumber = new Label();
            txtContactNumber = new TextBox();
            lblContactNumber = new Label();
            txtStayingAddress = new TextBox();
            lblStayingAddress = new Label();
            txtPermanentAddress = new TextBox();
            lblPermanentAddress = new Label();
            datePickerDOB = new DateTimePicker();
            lblDOB = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtName = new TextBox();
            lblName = new Label();
            txtTeacherId = new TextBox();
            lblTeacherId = new Label();
            lblMaritalStatus = new Label();
            grpEducation = new GroupBox();
            txtBatch = new TextBox();
            lblBatch = new Label();
            txtCompletedYear = new TextBox();
            lblCompletedYear = new Label();
            cmbInstitutionType = new ComboBox();
            lblInstitutionType = new Label();
            txtUniversity = new TextBox();
            lblUniversity = new Label();
            txtEducation = new TextBox();
            lblEducation = new Label();
            btnAddEducation = new Button();
            btnClearEducation = new Button();
            dataGridViewEducation = new DataGridView();
            btnSave = new Button();
            label1 = new Label();
            labelTitle = new Label();
            grpGeneralInfo.SuspendLayout();
            grpEducation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEducation).BeginInit();
            SuspendLayout();
            // 
            // grpGeneralInfo
            // 
            grpGeneralInfo.Controls.Add(lblEmail);
            grpGeneralInfo.Controls.Add(txtEmail);
            grpGeneralInfo.Controls.Add(txtSpouseNIC);
            grpGeneralInfo.Controls.Add(lblSpouseNIC);
            grpGeneralInfo.Controls.Add(txtSpouseName);
            grpGeneralInfo.Controls.Add(lblSpouseName);
            grpGeneralInfo.Controls.Add(radioMarried);
            grpGeneralInfo.Controls.Add(radioSingle);
            grpGeneralInfo.Controls.Add(txtNIC);
            grpGeneralInfo.Controls.Add(lblNIC);
            grpGeneralInfo.Controls.Add(txtHomeNumber);
            grpGeneralInfo.Controls.Add(lblHomeNumber);
            grpGeneralInfo.Controls.Add(txtContactNumber);
            grpGeneralInfo.Controls.Add(lblContactNumber);
            grpGeneralInfo.Controls.Add(txtStayingAddress);
            grpGeneralInfo.Controls.Add(lblStayingAddress);
            grpGeneralInfo.Controls.Add(txtPermanentAddress);
            grpGeneralInfo.Controls.Add(lblPermanentAddress);
            grpGeneralInfo.Controls.Add(datePickerDOB);
            grpGeneralInfo.Controls.Add(lblDOB);
            grpGeneralInfo.Controls.Add(txtFullName);
            grpGeneralInfo.Controls.Add(lblFullName);
            grpGeneralInfo.Controls.Add(txtName);
            grpGeneralInfo.Controls.Add(lblName);
            grpGeneralInfo.Controls.Add(txtTeacherId);
            grpGeneralInfo.Controls.Add(lblTeacherId);
            grpGeneralInfo.Location = new Point(22, 64);
            grpGeneralInfo.Name = "grpGeneralInfo";
            grpGeneralInfo.Size = new Size(600, 637);
            grpGeneralInfo.TabIndex = 2;
            grpGeneralInfo.TabStop = false;
            grpGeneralInfo.Text = "General Information";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 478);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 26;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 475);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.TabIndex = 25;
            // 
            // txtSpouseNIC
            // 
            txtSpouseNIC.Location = new Point(154, 588);
            txtSpouseNIC.Name = "txtSpouseNIC";
            txtSpouseNIC.Size = new Size(200, 27);
            txtSpouseNIC.TabIndex = 24;
            txtSpouseNIC.Visible = false;
            // 
            // lblSpouseNIC
            // 
            lblSpouseNIC.AutoSize = true;
            lblSpouseNIC.Location = new Point(24, 588);
            lblSpouseNIC.Name = "lblSpouseNIC";
            lblSpouseNIC.Size = new Size(88, 20);
            lblSpouseNIC.TabIndex = 23;
            lblSpouseNIC.Text = "Spouse NIC:";
            lblSpouseNIC.Visible = false;
            // 
            // txtSpouseName
            // 
            txtSpouseName.Location = new Point(154, 548);
            txtSpouseName.Name = "txtSpouseName";
            txtSpouseName.Size = new Size(200, 27);
            txtSpouseName.TabIndex = 22;
            txtSpouseName.Visible = false;
            // 
            // lblSpouseName
            // 
            lblSpouseName.AutoSize = true;
            lblSpouseName.Location = new Point(24, 548);
            lblSpouseName.Name = "lblSpouseName";
            lblSpouseName.Size = new Size(104, 20);
            lblSpouseName.TabIndex = 21;
            lblSpouseName.Text = "Spouse Name:";
            lblSpouseName.Visible = false;
            // 
            // radioMarried
            // 
            radioMarried.AutoSize = true;
            radioMarried.Location = new Point(234, 508);
            radioMarried.Name = "radioMarried";
            radioMarried.Size = new Size(82, 24);
            radioMarried.TabIndex = 20;
            radioMarried.TabStop = true;
            radioMarried.Text = "Married";
            radioMarried.UseVisualStyleBackColor = true;
            // 
            // radioSingle
            // 
            radioSingle.AutoSize = true;
            radioSingle.Location = new Point(154, 508);
            radioSingle.Name = "radioSingle";
            radioSingle.Size = new Size(71, 24);
            radioSingle.TabIndex = 19;
            radioSingle.TabStop = true;
            radioSingle.Text = "Single";
            radioSingle.UseVisualStyleBackColor = true;
            // 
            // txtNIC
            // 
            txtNIC.Location = new Point(150, 430);
            txtNIC.Name = "txtNIC";
            txtNIC.Size = new Size(200, 27);
            txtNIC.TabIndex = 17;
            // 
            // lblNIC
            // 
            lblNIC.AutoSize = true;
            lblNIC.Location = new Point(20, 430);
            lblNIC.Name = "lblNIC";
            lblNIC.Size = new Size(36, 20);
            lblNIC.TabIndex = 16;
            lblNIC.Text = "NIC:";
            // 
            // txtHomeNumber
            // 
            txtHomeNumber.Location = new Point(150, 390);
            txtHomeNumber.Name = "txtHomeNumber";
            txtHomeNumber.Size = new Size(200, 27);
            txtHomeNumber.TabIndex = 15;
            // 
            // lblHomeNumber
            // 
            lblHomeNumber.AutoSize = true;
            lblHomeNumber.Location = new Point(20, 390);
            lblHomeNumber.Name = "lblHomeNumber";
            lblHomeNumber.Size = new Size(111, 20);
            lblHomeNumber.TabIndex = 14;
            lblHomeNumber.Text = "Home Number:";
            // 
            // txtContactNumber
            // 
            txtContactNumber.Location = new Point(150, 350);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(200, 27);
            txtContactNumber.TabIndex = 13;
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Location = new Point(20, 350);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(121, 20);
            lblContactNumber.TabIndex = 12;
            lblContactNumber.Text = "Contact Number:";
            // 
            // txtStayingAddress
            // 
            txtStayingAddress.Location = new Point(150, 270);
            txtStayingAddress.Multiline = true;
            txtStayingAddress.Name = "txtStayingAddress";
            txtStayingAddress.Size = new Size(400, 60);
            txtStayingAddress.TabIndex = 11;
            // 
            // lblStayingAddress
            // 
            lblStayingAddress.AutoSize = true;
            lblStayingAddress.Location = new Point(20, 270);
            lblStayingAddress.Name = "lblStayingAddress";
            lblStayingAddress.Size = new Size(118, 20);
            lblStayingAddress.TabIndex = 10;
            lblStayingAddress.Text = "Staying Address:";
            // 
            // txtPermanentAddress
            // 
            txtPermanentAddress.Location = new Point(150, 190);
            txtPermanentAddress.Multiline = true;
            txtPermanentAddress.Name = "txtPermanentAddress";
            txtPermanentAddress.Size = new Size(400, 60);
            txtPermanentAddress.TabIndex = 9;
            // 
            // lblPermanentAddress
            // 
            lblPermanentAddress.AutoSize = true;
            lblPermanentAddress.Location = new Point(20, 190);
            lblPermanentAddress.Name = "lblPermanentAddress";
            lblPermanentAddress.Size = new Size(139, 20);
            lblPermanentAddress.TabIndex = 8;
            lblPermanentAddress.Text = "Permanent Address:";
            // 
            // datePickerDOB
            // 
            datePickerDOB.Location = new Point(150, 150);
            datePickerDOB.Name = "datePickerDOB";
            datePickerDOB.Size = new Size(200, 27);
            datePickerDOB.TabIndex = 7;
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(20, 150);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(97, 20);
            lblDOB.TabIndex = 6;
            lblDOB.Text = "Date of Birth:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(150, 110);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(400, 27);
            txtFullName.TabIndex = 5;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 110);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(79, 20);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Full Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 70);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 27);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 70);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // txtTeacherId
            // 
            txtTeacherId.Location = new Point(150, 30);
            txtTeacherId.Name = "txtTeacherId";
            txtTeacherId.Size = new Size(200, 27);
            txtTeacherId.TabIndex = 1;
            // 
            // lblTeacherId
            // 
            lblTeacherId.AutoSize = true;
            lblTeacherId.Location = new Point(20, 30);
            lblTeacherId.Name = "lblTeacherId";
            lblTeacherId.Size = new Size(82, 20);
            lblTeacherId.TabIndex = 0;
            lblTeacherId.Text = "Teacher ID:";
            // 
            // lblMaritalStatus
            // 
            lblMaritalStatus.AutoSize = true;
            lblMaritalStatus.Location = new Point(20, 470);
            lblMaritalStatus.Name = "lblMaritalStatus";
            lblMaritalStatus.Size = new Size(101, 20);
            lblMaritalStatus.TabIndex = 18;
            lblMaritalStatus.Text = "Marital Status:";
            // 
            // grpEducation
            // 
            grpEducation.Controls.Add(txtBatch);
            grpEducation.Controls.Add(lblBatch);
            grpEducation.Controls.Add(txtCompletedYear);
            grpEducation.Controls.Add(lblCompletedYear);
            grpEducation.Controls.Add(cmbInstitutionType);
            grpEducation.Controls.Add(lblInstitutionType);
            grpEducation.Controls.Add(txtUniversity);
            grpEducation.Controls.Add(lblUniversity);
            grpEducation.Controls.Add(txtEducation);
            grpEducation.Controls.Add(lblEducation);
            grpEducation.Controls.Add(btnAddEducation);
            grpEducation.Location = new Point(681, 94);
            grpEducation.Name = "grpEducation";
            grpEducation.Size = new Size(600, 250);
            grpEducation.TabIndex = 3;
            grpEducation.TabStop = false;
            grpEducation.Text = "Education Information";
            // 
            // txtBatch
            // 
            txtBatch.Location = new Point(150, 190);
            txtBatch.Name = "txtBatch";
            txtBatch.Size = new Size(200, 27);
            txtBatch.TabIndex = 9;
            // 
            // lblBatch
            // 
            lblBatch.AutoSize = true;
            lblBatch.Location = new Point(20, 190);
            lblBatch.Name = "lblBatch";
            lblBatch.Size = new Size(49, 20);
            lblBatch.TabIndex = 8;
            lblBatch.Text = "Batch:";
            // 
            // txtCompletedYear
            // 
            txtCompletedYear.Location = new Point(150, 150);
            txtCompletedYear.Name = "txtCompletedYear";
            txtCompletedYear.Size = new Size(200, 27);
            txtCompletedYear.TabIndex = 7;
            // 
            // lblCompletedYear
            // 
            lblCompletedYear.AutoSize = true;
            lblCompletedYear.Location = new Point(20, 150);
            lblCompletedYear.Name = "lblCompletedYear";
            lblCompletedYear.Size = new Size(118, 20);
            lblCompletedYear.TabIndex = 6;
            lblCompletedYear.Text = "Completed Year:";
            // 
            // cmbInstitutionType
            // 
            cmbInstitutionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstitutionType.Location = new Point(150, 110);
            cmbInstitutionType.Name = "cmbInstitutionType";
            cmbInstitutionType.Size = new Size(200, 28);
            cmbInstitutionType.TabIndex = 5;
            // 
            // lblInstitutionType
            // 
            lblInstitutionType.AutoSize = true;
            lblInstitutionType.Location = new Point(20, 110);
            lblInstitutionType.Name = "lblInstitutionType";
            lblInstitutionType.Size = new Size(113, 20);
            lblInstitutionType.TabIndex = 4;
            lblInstitutionType.Text = "Institution Type:";
            // 
            // txtUniversity
            // 
            txtUniversity.Location = new Point(150, 70);
            txtUniversity.Name = "txtUniversity";
            txtUniversity.Size = new Size(200, 27);
            txtUniversity.TabIndex = 3;
            // 
            // lblUniversity
            // 
            lblUniversity.AutoSize = true;
            lblUniversity.Location = new Point(20, 70);
            lblUniversity.Name = "lblUniversity";
            lblUniversity.Size = new Size(76, 20);
            lblUniversity.TabIndex = 2;
            lblUniversity.Text = "University:";
            // 
            // txtEducation
            // 
            txtEducation.Location = new Point(150, 30);
            txtEducation.Name = "txtEducation";
            txtEducation.Size = new Size(200, 27);
            txtEducation.TabIndex = 1;
            // 
            // lblEducation
            // 
            lblEducation.AutoSize = true;
            lblEducation.Location = new Point(20, 30);
            lblEducation.Name = "lblEducation";
            lblEducation.Size = new Size(78, 20);
            lblEducation.TabIndex = 0;
            lblEducation.Text = "Education:";
            // 
            // btnAddEducation
            // 
            btnAddEducation.BackColor = Color.Lime;
            btnAddEducation.Location = new Point(370, 30);
            btnAddEducation.Name = "btnAddEducation";
            btnAddEducation.Size = new Size(75, 30);
            btnAddEducation.TabIndex = 10;
            btnAddEducation.Text = "Add";
            btnAddEducation.UseVisualStyleBackColor = false;
            btnAddEducation.Click += btnAddEducation_Click;
            // 
            // btnClearEducation
            // 
            btnClearEducation.BackColor = Color.Red;
            btnClearEducation.Location = new Point(1265, 364);
            btnClearEducation.Name = "btnClearEducation";
            btnClearEducation.Size = new Size(75, 30);
            btnClearEducation.TabIndex = 11;
            btnClearEducation.Text = "Clear";
            btnClearEducation.UseVisualStyleBackColor = false;
            btnClearEducation.Click += btnClearEducation_Click;
            // 
            // dataGridViewEducation
            // 
            dataGridViewEducation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEducation.Location = new Point(681, 352);
            dataGridViewEducation.Name = "dataGridViewEducation";
            dataGridViewEducation.RowHeadersWidth = 51;
            dataGridViewEducation.Size = new Size(578, 250);
            dataGridViewEducation.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SpringGreen;
            btnSave.Location = new Point(1159, 647);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1149, 733);
            label1.Name = "label1";
            label1.Size = new Size(208, 20);
            label1.TabIndex = 13;
            label1.Text = "©2025 Dolphin Co & Soluation ";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTitle.Location = new Point(503, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(281, 37);
            labelTitle.TabIndex = 11;
            labelTitle.Text = "Teacher Registration";
            // 
            // Teacher
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1359, 762);
            Controls.Add(labelTitle);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(dataGridViewEducation);
            Controls.Add(grpEducation);
            Controls.Add(grpGeneralInfo);
            Controls.Add(btnClearEducation);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Teacher";
            Text = "Teacher Registeration";
            grpGeneralInfo.ResumeLayout(false);
            grpGeneralInfo.PerformLayout();
            grpEducation.ResumeLayout(false);
            grpEducation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEducation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox grpGeneralInfo;
        private Label lblTeacherId;
        private TextBox txtTeacherId;
        private Label lblName;
        private TextBox txtName;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblDOB;
        private DateTimePicker datePickerDOB;
        private Label lblPermanentAddress;
        private TextBox txtPermanentAddress;
        private Label lblStayingAddress;
        private TextBox txtStayingAddress;
        private Label lblContactNumber;
        private TextBox txtContactNumber;
        private Label lblHomeNumber;
        private TextBox txtHomeNumber;
        private Label lblNIC;
        private TextBox txtNIC;
        private Label lblMaritalStatus;
        private RadioButton radioSingle;
        private RadioButton radioMarried;
        private Label lblSpouseName;
        private TextBox txtSpouseName;
        private Label lblSpouseNIC;
        private TextBox txtSpouseNIC;
        private Label lblEmail;
        private TextBox txtEmail;

        private GroupBox grpEducation;
        private Label lblEducation;
        private TextBox txtEducation;
        private Label lblUniversity;
        private TextBox txtUniversity;
        private Label lblInstitutionType;
        private ComboBox cmbInstitutionType;
        private Label lblCompletedYear;
        private TextBox txtCompletedYear;
        private Label lblBatch;
        private TextBox txtBatch;
        private Button btnAddEducation;
        private Button btnClearEducation;
        private DataGridView dataGridViewEducation;
        private Button btnSave;
        private Label label1;
        private Label labelTitle;
    }
}