using System.IO;
using System.Windows.Forms;

namespace Study_assis
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTopicName = new System.Windows.Forms.Label();
            this.txtTopicName = new System.Windows.Forms.TextBox();
            this.lblCoveringArea = new System.Windows.Forms.Label();
            this.txtCoveringArea = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSaveAsPdf = new System.Windows.Forms.Button();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblDateTimeTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.chkShowNotes = new System.Windows.Forms.CheckBox();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.Company = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTopicName
            // 
            this.lblTopicName.AutoSize = true;
            this.lblTopicName.Location = new System.Drawing.Point(20, 20);
            this.lblTopicName.Name = "lblTopicName";
            this.lblTopicName.Size = new System.Drawing.Size(85, 16);
            this.lblTopicName.TabIndex = 0;
            this.lblTopicName.Text = "Topic Name:";
            // 
            // txtTopicName
            // 
            this.txtTopicName.Location = new System.Drawing.Point(140, 20);
            this.txtTopicName.Name = "txtTopicName";
            this.txtTopicName.Size = new System.Drawing.Size(300, 22);
            this.txtTopicName.TabIndex = 1;
            // 
            // lblCoveringArea
            // 
            this.lblCoveringArea.AutoSize = true;
            this.lblCoveringArea.Location = new System.Drawing.Point(20, 50);
            this.lblCoveringArea.Name = "lblCoveringArea";
            this.lblCoveringArea.Size = new System.Drawing.Size(96, 16);
            this.lblCoveringArea.TabIndex = 2;
            this.lblCoveringArea.Text = "Covering Area:";
            // 
            // txtCoveringArea
            // 
            this.txtCoveringArea.Location = new System.Drawing.Point(140, 50);
            this.txtCoveringArea.Name = "txtCoveringArea";
            this.txtCoveringArea.Size = new System.Drawing.Size(300, 22);
            this.txtCoveringArea.TabIndex = 3;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(20, 90);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(46, 16);
            this.lblNotes.TabIndex = 4;
            this.lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(12, 109);
            this.txtNotes.MaxLength = 10000;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(600, 400);
            this.txtNotes.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(20, 540);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save Notes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSaveAsPdf
            // 
            this.btnSaveAsPdf.Location = new System.Drawing.Point(190, 540);
            this.btnSaveAsPdf.Name = "btnSaveAsPdf";
            this.btnSaveAsPdf.Size = new System.Drawing.Size(150, 30);
            this.btnSaveAsPdf.TabIndex = 7;
            this.btnSaveAsPdf.Text = "Save as PDF";
            this.btnSaveAsPdf.Click += new System.EventHandler(this.btnSaveAsPdf_Click);
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Location = new System.Drawing.Point(840, 20);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(0, 16);
            this.lblDateTime.TabIndex = 8;
            // 
            // lblDateTimeTitle
            // 
            this.lblDateTimeTitle.AutoSize = true;
            this.lblDateTimeTitle.Location = new System.Drawing.Point(700, 20);
            this.lblDateTimeTitle.Name = "lblDateTimeTitle";
            this.lblDateTimeTitle.Size = new System.Drawing.Size(121, 16);
            this.lblDateTimeTitle.TabIndex = 13;
            this.lblDateTimeTitle.Text = "Current Date & Time:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(650, 120);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(300, 300);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.Location = new System.Drawing.Point(650, 430);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(300, 30);
            this.btnBrowseImage.TabIndex = 10;
            this.btnBrowseImage.Text = "Add Reference Image";
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);
            // 
            // chkShowNotes
            // 
            this.chkShowNotes.AutoSize = true;
            this.chkShowNotes.Location = new System.Drawing.Point(20, 580);
            this.chkShowNotes.Name = "chkShowNotes";
            this.chkShowNotes.Size = new System.Drawing.Size(150, 20);
            this.chkShowNotes.TabIndex = 11;
            this.chkShowNotes.Text = "Show Existing Notes";
            this.chkShowNotes.UseVisualStyleBackColor = true;
            this.chkShowNotes.CheckedChanged += new System.EventHandler(this.chkShowNotes_CheckedChanged);
            // 
            // dgvNotes
            // 
            this.dgvNotes.AllowUserToAddRows = false;
            this.dgvNotes.AllowUserToDeleteRows = false;
            this.dgvNotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotes.Location = new System.Drawing.Point(20, 620);
            this.dgvNotes.MultiSelect = false;
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.ReadOnly = true;
            this.dgvNotes.RowHeadersWidth = 51;
            this.dgvNotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotes.Size = new System.Drawing.Size(930, 200);
            this.dgvNotes.TabIndex = 12;
            this.dgvNotes.Visible = false;
            // 
            // mainPanel
            // 
            this.mainPanel.AutoScroll = true;
            this.mainPanel.Controls.Add(this.Company);
            this.mainPanel.Controls.Add(this.lblTopicName);
            this.mainPanel.Controls.Add(this.txtTopicName);
            this.mainPanel.Controls.Add(this.lblCoveringArea);
            this.mainPanel.Controls.Add(this.txtCoveringArea);
            this.mainPanel.Controls.Add(this.lblNotes);
            this.mainPanel.Controls.Add(this.txtNotes);
            this.mainPanel.Controls.Add(this.btnSave);
            this.mainPanel.Controls.Add(this.btnSaveAsPdf);
            this.mainPanel.Controls.Add(this.lblDateTimeTitle);
            this.mainPanel.Controls.Add(this.lblDateTime);
            this.mainPanel.Controls.Add(this.pictureBox1);
            this.mainPanel.Controls.Add(this.btnBrowseImage);
            this.mainPanel.Controls.Add(this.chkShowNotes);
            this.mainPanel.Controls.Add(this.dgvNotes);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(981, 835);
            this.mainPanel.TabIndex = 0;
            // 
            // Company
            // 
            this.Company.AutoSize = true;
            this.Company.Location = new System.Drawing.Point(690, 50);
            this.Company.Name = "Company";
            this.Company.Size = new System.Drawing.Size(174, 16);
            this.Company.TabIndex = 14;
            this.Company.Text = "©2025 Dolphin Co & Soluation";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(981, 835);
            this.Controls.Add(this.mainPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Study Assistant - Notes";
            this.Icon = new System.Drawing.Icon(Path.Combine(Application.StartupPath, "Logo.ico"));
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTopicName;
        private System.Windows.Forms.TextBox txtTopicName;
        private System.Windows.Forms.Label lblCoveringArea;
        private System.Windows.Forms.TextBox txtCoveringArea;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaveAsPdf;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblDateTimeTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.CheckBox chkShowNotes;
        private System.Windows.Forms.DataGridView dgvNotes;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label Company;
    }
}

