using System.IO;
using System.Windows.Forms;

namespace Study_assis
{
    partial class Document_Organizer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtDocName;
        private System.Windows.Forms.TextBox txtDocPurpose;
        private System.Windows.Forms.Label lblDocType;
        private System.Windows.Forms.Label lblDocSize;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblDateTimeTitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label Company;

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
            this.txtDocName = new System.Windows.Forms.TextBox();
            this.txtDocPurpose = new System.Windows.Forms.TextBox();
            this.lblDocType = new System.Windows.Forms.Label();
            this.lblDocSize = new System.Windows.Forms.Label();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.btnView = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblDateTimeTitle = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.Company = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDocName
            // 
            this.txtDocName.Location = new System.Drawing.Point(150, 20);
            this.txtDocName.Name = "txtDocName";
            this.txtDocName.Size = new System.Drawing.Size(200, 22);
            this.txtDocName.TabIndex = 1;
            // 
            // txtDocPurpose
            // 
            this.txtDocPurpose.Location = new System.Drawing.Point(150, 60);
            this.txtDocPurpose.Name = "txtDocPurpose";
            this.txtDocPurpose.Size = new System.Drawing.Size(200, 22);
            this.txtDocPurpose.TabIndex = 3;
            // 
            // lblDocType
            // 
            this.lblDocType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDocType.Location = new System.Drawing.Point(150, 100);
            this.lblDocType.Name = "lblDocType";
            this.lblDocType.Size = new System.Drawing.Size(200, 20);
            this.lblDocType.TabIndex = 5;
            // 
            // lblDocSize
            // 
            this.lblDocSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDocSize.Location = new System.Drawing.Point(150, 140);
            this.lblDocSize.Name = "lblDocSize";
            this.lblDocSize.Size = new System.Drawing.Size(200, 20);
            this.lblDocSize.TabIndex = 7;
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(370, 20);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(150, 30);
            this.btnUpload.TabIndex = 8;
            this.btnUpload.Text = "Upload Document";
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(370, 60);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dgvDocuments
            // 
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.ColumnHeadersHeight = 29;
            this.dgvDocuments.Location = new System.Drawing.Point(20, 180);
            this.dgvDocuments.MultiSelect = false;
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.RowHeadersWidth = 51;
            this.dgvDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocuments.Size = new System.Drawing.Size(750, 200);
            this.dgvDocuments.TabIndex = 11;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.Items.AddRange(new object[] {
            "All",
            "PDF",
            "DOCX"});
            this.cmbFilterType.Location = new System.Drawing.Point(623, 150);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(120, 24);
            this.cmbFilterType.TabIndex = 10;
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.cmbFilterType_SelectedIndexChanged);
            // 
            // btnView
            // 
            this.btnView.Location = new System.Drawing.Point(20, 400);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(100, 30);
            this.btnView.TabIndex = 12;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(140, 400);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(100, 30);
            this.btnDownload.TabIndex = 13;
            this.btnDownload.Text = "Download";
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(260, 400);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Document Name:";
            // 
            // lblPurpose
            // 
            this.lblPurpose.Location = new System.Drawing.Point(20, 60);
            this.lblPurpose.Name = "lblPurpose";
            this.lblPurpose.Size = new System.Drawing.Size(120, 20);
            this.lblPurpose.TabIndex = 2;
            this.lblPurpose.Text = "Document Purpose:";
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(20, 100);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(120, 20);
            this.lblType.TabIndex = 4;
            this.lblType.Text = "Document Type:";
            // 
            // lblSize
            // 
            this.lblSize.Location = new System.Drawing.Point(20, 140);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(120, 20);
            this.lblSize.TabIndex = 6;
            this.lblSize.Text = "Document Size:";
            // 
            // lblDateTimeTitle
            // 
            this.lblDateTimeTitle.AutoSize = true;
            this.lblDateTimeTitle.Location = new System.Drawing.Point(370, 100);
            this.lblDateTimeTitle.Name = "lblDateTimeTitle";
            this.lblDateTimeTitle.Size = new System.Drawing.Size(121, 16);
            this.lblDateTimeTitle.TabIndex = 20;
            this.lblDateTimeTitle.Text = "Current Date & Time:";
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Location = new System.Drawing.Point(510, 100);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(0, 16);
            this.lblDateTime.TabIndex = 21;
            // 
            // Company
            // 
            this.Company.AutoSize = true;
            this.Company.Location = new System.Drawing.Point(544, 9);
            this.Company.Name = "Company";
            this.Company.Size = new System.Drawing.Size(174, 16);
            this.Company.TabIndex = 22;
            this.Company.Text = "©2025 Dolphin Co & Soluation";
            // 
            // Document_Organizer
            // 
            this.ClientSize = new System.Drawing.Size(802, 449);
            this.Controls.Add(this.Company);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtDocName);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.txtDocPurpose);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.lblDocType);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblDocSize);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbFilterType);
            this.Controls.Add(this.dgvDocuments);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblDateTimeTitle);
            this.Controls.Add(this.lblDateTime);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Document_Organizer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Document Organizer";
            this.Icon = new System.Drawing.Icon(Path.Combine(Application.StartupPath, "Logo.ico"));
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}