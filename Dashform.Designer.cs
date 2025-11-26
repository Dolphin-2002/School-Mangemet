using System.IO;
using System.Windows.Forms;

namespace Study_assis
{
    partial class Dashform
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Button btnNotes;
        private System.Windows.Forms.Button btnDocuments;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label lblTips;
        private System.Windows.Forms.Timer dateTimeTimer;
        private System.Windows.Forms.Label lblStudyTips;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashform));
            this.sidePanel = new System.Windows.Forms.Panel();
            this.btnNotes = new System.Windows.Forms.Button();
            this.btnDocuments = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.Company = new System.Windows.Forms.Label();
            this.lblTips = new System.Windows.Forms.Label();
            this.lblStudyTips = new System.Windows.Forms.Label();
            this.dateTimeTimer = new System.Windows.Forms.Timer(this.components);
            this.sidePanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.sidePanel.Controls.Add(this.btnNotes);
            this.sidePanel.Controls.Add(this.btnDocuments);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(220, 600);
            this.sidePanel.TabIndex = 2;
            // 
            // btnNotes
            // 
            this.btnNotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotes.ForeColor = System.Drawing.Color.White;
            this.btnNotes.Location = new System.Drawing.Point(0, 100);
            this.btnNotes.Name = "btnNotes";
            this.btnNotes.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNotes.Size = new System.Drawing.Size(220, 60);
            this.btnNotes.TabIndex = 0;
            this.btnNotes.Text = "Study Notes";
            this.btnNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNotes.Click += new System.EventHandler(this.btnNotes_Click);
            // 
            // btnDocuments
            // 
            this.btnDocuments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDocuments.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDocuments.ForeColor = System.Drawing.Color.White;
            this.btnDocuments.Location = new System.Drawing.Point(0, 160);
            this.btnDocuments.Name = "btnDocuments";
            this.btnDocuments.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDocuments.Size = new System.Drawing.Size(220, 60);
            this.btnDocuments.TabIndex = 1;
            this.btnDocuments.Text = "Document Manager";
            this.btnDocuments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDocuments.Click += new System.EventHandler(this.btnDocuments_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.headerPanel.Controls.Add(this.lblWelcome);
            this.headerPanel.Controls.Add(this.lblDateTime);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(220, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(780, 80);
            this.headerPanel.TabIndex = 1;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(292, 54);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Study Assistant";
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.White;
            this.lblDateTime.Location = new System.Drawing.Point(500, 30);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(0, 28);
            this.lblDateTime.TabIndex = 1;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.Company);
            this.mainPanel.Controls.Add(this.lblTips);
            this.mainPanel.Controls.Add(this.lblStudyTips);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(220, 80);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(780, 520);
            this.mainPanel.TabIndex = 0;
            // 
            // Company
            // 
            this.Company.AutoSize = true;
            this.Company.Location = new System.Drawing.Point(583, 495);
            this.Company.Name = "Company";
            this.Company.Size = new System.Drawing.Size(174, 16);
            this.Company.TabIndex = 2;
            this.Company.Text = "©2025 Dolphin Co & Soluation";
            // 
            // lblTips
            // 
            this.lblTips.AutoSize = true;
            this.lblTips.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTips.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.lblTips.Location = new System.Drawing.Point(250, 100);
            this.lblTips.Name = "lblTips";
            this.lblTips.Size = new System.Drawing.Size(211, 32);
            this.lblTips.TabIndex = 0;
            this.lblTips.Text = "Quick Study Tips:";
            // 
            // lblStudyTips
            // 
            this.lblStudyTips.AutoSize = true;
            this.lblStudyTips.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStudyTips.Location = new System.Drawing.Point(250, 140);
            this.lblStudyTips.Name = "lblStudyTips";
            this.lblStudyTips.Size = new System.Drawing.Size(450, 140);
            this.lblStudyTips.TabIndex = 1;
            this.lblStudyTips.Text = "1. Break your study sessions into 25-minute blocks\r\n2. Take regular short breaks\r" +
    "\n3. Keep your study notes organized\r\n4. Review your notes regularly\r\n5. Create m" +
    "ind maps for complex topics";
            // 
            // Dashform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidePanel);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Study Assistant Dashboard";
            this.Icon = new System.Drawing.Icon(Path.Combine(Application.StartupPath, "Logo.ico"));
            this.sidePanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label Company;
    }
}