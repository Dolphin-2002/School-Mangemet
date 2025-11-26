namespace School
{
    partial class SecurityGuardUpdateForm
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
            this.lblGuardName = new Label();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblNumber = new Label();
            this.txtNumber = new TextBox();
            this.lblDependentNumber = new Label();
            this.txtDependentNumber = new TextBox();
            this.lblDependentAddress = new Label();
            this.txtDependentAddress = new TextBox();
            this.lblStatus = new Label();
            this.cmbStatus = new ComboBox();
            this.btnUpdate = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form settings
            this.Text = "Update Security Guard";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // lblGuardName
            this.lblGuardName.AutoSize = true;
            this.lblGuardName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblGuardName.Location = new Point(20, 20);
            this.lblGuardName.Text = "Updating: Guard Name";

            // lblAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new Point(20, 60);
            this.lblAddress.Text = "Address:";

            // txtAddress
            this.txtAddress.Location = new Point(150, 57);
            this.txtAddress.Size = new Size(250, 25);

            // lblNumber
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new Point(20, 95);
            this.lblNumber.Text = "Number:";

            // txtNumber
            this.txtNumber.Location = new Point(150, 92);
            this.txtNumber.Size = new Size(250, 25);

            // lblDependentNumber
            this.lblDependentNumber.AutoSize = true;
            this.lblDependentNumber.Location = new Point(20, 130);
            this.lblDependentNumber.Text = "Dependent Number:";

            // txtDependentNumber
            this.txtDependentNumber.Location = new Point(150, 127);
            this.txtDependentNumber.Size = new Size(250, 25);

            // lblDependentAddress
            this.lblDependentAddress.AutoSize = true;
            this.lblDependentAddress.Location = new Point(20, 165);
            this.lblDependentAddress.Text = "Dependent Address:";

            // txtDependentAddress
            this.txtDependentAddress.Location = new Point(150, 162);
            this.txtDependentAddress.Size = new Size(250, 25);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(20, 200);
            this.lblStatus.Text = "Status:";

            // cmbStatus
            this.cmbStatus.Location = new Point(150, 197);
            this.cmbStatus.Size = new Size(250, 25);
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnUpdate
            this.btnUpdate.Location = new Point(230, 250);
            this.btnUpdate.Size = new Size(80, 35);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += btnUpdate_Click;

            // btnCancel
            this.btnCancel.Location = new Point(320, 250);
            this.btnCancel.Size = new Size(80, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += btnCancel_Click;

            // Add controls to form
            this.Controls.Add(this.lblGuardName);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.lblDependentNumber);
            this.Controls.Add(this.txtDependentNumber);
            this.Controls.Add(this.lblDependentAddress);
            this.Controls.Add(this.txtDependentAddress);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblGuardName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblDependentNumber;
        private TextBox txtDependentNumber;
        private Label lblDependentAddress;
        private TextBox txtDependentAddress;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnUpdate;
        private Button btnCancel;
    }
}