using System;
using System.Drawing;
using System.Windows.Forms;

namespace School
{
    partial class SecurityNewGuard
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
            this.components = new System.ComponentModel.Container();
            
            InitializeMainControls();
            InitializeRegisterControls();
            InitializeInfoControls();

            this.Text = "Security Guard Management";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 800);
            this.BackColor = Color.White;

            SetupTopControls();
            SetupRegisterPanel();
            SetupInfoGroup();

            WireUpEvents();
        }

        private void InitializeMainControls()
        {
            // Main controls
            checkRegisterNew = new CheckBox();
            checkShowExisting = new CheckBox();
            cmbGuards = new ComboBox();
            lblSelectGuard = new Label();
            grpGuardInfo = new GroupBox();
            pnlRegister = new Panel();

            pnlRegister.Location = new Point(20, 60);
            pnlRegister.Size = new Size(1150, 500);
            pnlRegister.AutoScroll = true;
            pnlRegister.Visible = false;
            pnlRegister.BackColor = Color.White;
            pnlRegister.BorderStyle = BorderStyle.FixedSingle;

            grpGuardInfo.Text = "Guard Information";
            grpGuardInfo.Location = new Point(20, 60);
            grpGuardInfo.Size = new Size(1150, 500);
            grpGuardInfo.Visible = false;
            grpGuardInfo.BackColor = Color.White;
        }

        private void InitializeRegisterControls()
        {
            // Register controls
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblNewNumber = new Label();
            txtNewNumber = new TextBox();
            lblNewAddress = new Label();
            txtNewAddress = new TextBox();
            lblNewNIC = new Label();
            txtNewNIC = new TextBox();
            lblNewAge = new Label();
            txtAge = new TextBox();
            lblNewDependentName = new Label();
            txtDependentName = new TextBox();
            lblNewRelationship = new Label();
            txtRelationship = new TextBox();
            lblNewDependentNumber = new Label();
            txtNewDependentNumber = new TextBox();
            lblNewDependentAddress = new Label();
            txtNewDependentAddress = new TextBox();
            btnSave = new Button();
        }

        private void InitializeInfoControls()
        {
            // Info display controls
            lblNameTitle = new Label();
            lblName = new Label();
            lblNumberTitle = new Label();
            lblNumber = new Label();
            lblAddressTitle = new Label();
            lblAddress = new Label();
            lblNICTitle = new Label();
            lblNIC = new Label();
            lblAgeTitle = new Label();
            lblAge = new Label();
            lblDependentNameTitle = new Label();
            lblDependentName = new Label();
            lblRelationshipTitle = new Label();
            lblRelationship = new Label();
            lblDependentNumberTitle = new Label();
            lblDependentNumber = new Label();
            lblDependentAddressTitle = new Label();
            lblDependentAddress = new Label();
            lblStatusTitle = new Label();
            lblStatus = new Label();
            
            // Update and Delete controls (only these, no edit fields)
            checkUpdate = new CheckBox();
            btnDelete = new Button();
        }

        private void SetupTopControls()
        {
            checkRegisterNew.Text = "Register Security Guard";
            checkRegisterNew.Location = new Point(20, 20);
            checkRegisterNew.AutoSize = true;

            checkShowExisting.Text = "Show Existing Guards";
            checkShowExisting.Location = new Point(200, 20);
            checkShowExisting.AutoSize = true;

            lblSelectGuard.Text = "Select Guard:";
            lblSelectGuard.Location = new Point(400, 20);
            lblSelectGuard.AutoSize = true;

            cmbGuards.Location = new Point(500, 20);
            cmbGuards.Size = new Size(300, 25);
            cmbGuards.DropDownStyle = ComboBoxStyle.DropDownList;

            this.Controls.AddRange(new Control[] {
                checkRegisterNew,
                checkShowExisting,
                lblSelectGuard,
                cmbGuards,
                pnlRegister,
                grpGuardInfo
            });
        }

        private void WireUpEvents()
        {
            checkRegisterNew.CheckedChanged += OnRegisterNewChecked;
            checkShowExisting.CheckedChanged += OnShowExistingChecked;
            cmbGuards.SelectedIndexChanged += OnGuardSelected;
            checkUpdate.CheckedChanged += OnUpdateChecked;
            btnSave.Click += OnSaveClicked;
            btnDelete.Click += OnDeleteClicked;
        }

        private void SetupRegisterPanel()
        {
            int yPos = 20;
            const int xPos = 20;
            const int spacing = 40;

            SetupRegisterControl(lblFullName, txtFullName, "Full Name:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewNumber, txtNewNumber, "Number:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewAddress, txtNewAddress, "Address:", xPos, ref yPos, spacing, 400);
            SetupRegisterControl(lblNewNIC, txtNewNIC, "NIC:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewAge, txtAge, "Age:", xPos, ref yPos, spacing, 100);
            SetupRegisterControl(lblNewDependentName, txtDependentName, "Dependent Name:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewRelationship, txtRelationship, "Relationship:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewDependentNumber, txtNewDependentNumber, "Dependent Number:", xPos, ref yPos, spacing);
            SetupRegisterControl(lblNewDependentAddress, txtNewDependentAddress, "Dependent Address:", xPos, ref yPos, spacing, 400);

            btnSave.Text = "Save";
            btnSave.Location = new Point(xPos + 150, yPos);
            btnSave.Size = new Size(100, 30);
            btnSave.BackColor = Color.FromArgb(40, 167, 69);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;

            pnlRegister.Controls.AddRange(new Control[] {
                lblFullName, txtFullName,
                lblNewNumber, txtNewNumber,
                lblNewAddress, txtNewAddress,
                lblNewNIC, txtNewNIC,
                lblNewAge, txtAge,
                lblNewDependentName, txtDependentName,
                lblNewRelationship, txtRelationship,
                lblNewDependentNumber, txtNewDependentNumber,
                lblNewDependentAddress, txtNewDependentAddress,
                btnSave
            });
        }

        private void SetupRegisterControl(Label label, TextBox textBox, string text, int xPos, ref int yPos, int spacing, int width = 250)
        {
            label.Text = text;
            label.Location = new Point(xPos, yPos);
            label.AutoSize = true;

            textBox.Location = new Point(xPos + 150, yPos);
            textBox.Size = new Size(width, 25);

            yPos += spacing;
        }

        private void SetupInfoGroup()
        {
            int yPos = 30;
            const int xPos = 20;
            const int spacing = 40;
            Font boldFont = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Setup update controls at top
            checkUpdate.Text = "Update Info";
            checkUpdate.Location = new Point(xPos, yPos);
            checkUpdate.AutoSize = true;

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(xPos + 150, yPos);
            btnDelete.Size = new Size(100, 30);
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            
            yPos += spacing;

            SetupInfoLabels(xPos, ref yPos, spacing, boldFont);

            grpGuardInfo.Controls.AddRange(new Control[] {
                checkUpdate, btnDelete,
                lblNameTitle, lblName,
                lblNumberTitle, lblNumber,
                lblAddressTitle, lblAddress,
                lblNICTitle, lblNIC,
                lblAgeTitle, lblAge,
                lblDependentNameTitle, lblDependentName,
                lblRelationshipTitle, lblRelationship,
                lblDependentNumberTitle, lblDependentNumber,
                lblDependentAddressTitle, lblDependentAddress,
                lblStatusTitle, lblStatus
            });
        }

        private void SetupInfoLabels(int xPos, ref int yPos, int spacing, Font boldFont)
        {
            SetupInfoLabel(lblNameTitle, lblName, "Name:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblNumberTitle, lblNumber, "Number:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblAddressTitle, lblAddress, "Address:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblNICTitle, lblNIC, "NIC:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblAgeTitle, lblAge, "Age:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblDependentNameTitle, lblDependentName, "Dependent Name:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblRelationshipTitle, lblRelationship, "Relationship:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblDependentNumberTitle, lblDependentNumber, "Dependent Number:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblDependentAddressTitle, lblDependentAddress, "Dependent Address:", xPos, ref yPos, spacing, boldFont);
            SetupInfoLabel(lblStatusTitle, lblStatus, "Status:", xPos, ref yPos, spacing, boldFont);
        }

        private void SetupInfoLabel(Label titleLabel, Label valueLabel, string text, int xPos, ref int yPos, int spacing, Font boldFont)
        {
            titleLabel.Text = text;
            titleLabel.Location = new Point(xPos, yPos);
            titleLabel.AutoSize = true;
            titleLabel.Font = boldFont;

            valueLabel.Location = new Point(xPos + 150, yPos);
            valueLabel.AutoSize = true;

            yPos += spacing;
        }

        #endregion

        #region Windows Form Designer variables
        private CheckBox checkRegisterNew;
        private CheckBox checkShowExisting;
        private ComboBox cmbGuards;
        private Label lblSelectGuard;
        private GroupBox grpGuardInfo;
        private Panel pnlRegister;

        // Register controls
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblNewNumber;
        private TextBox txtNewNumber;
        private Label lblNewAddress;
        private TextBox txtNewAddress;
        private Label lblNewNIC;
        private TextBox txtNewNIC;
        private Label lblNewAge;
        private TextBox txtAge;
        private Label lblNewDependentName;
        private TextBox txtDependentName;
        private Label lblNewRelationship;
        private TextBox txtRelationship;
        private Label lblNewDependentNumber;
        private TextBox txtNewDependentNumber;
        private Label lblNewDependentAddress;
        private TextBox txtNewDependentAddress;
        private Button btnSave;

        // Info display controls
        private Label lblNameTitle;
        private Label lblName;
        private Label lblNumberTitle;
        private Label lblNumber;
        private Label lblAddressTitle;
        private Label lblAddress;
        private Label lblNICTitle;
        private Label lblNIC;
        private Label lblAgeTitle;
        private Label lblAge;
        private Label lblDependentNameTitle;
        private Label lblDependentName;
        private Label lblRelationshipTitle;
        private Label lblRelationship;
        private Label lblDependentNumberTitle;
        private Label lblDependentNumber;
        private Label lblDependentAddressTitle;
        private Label lblDependentAddress;
        private Label lblStatusTitle;
        private Label lblStatus;

        // Action controls
        private CheckBox checkUpdate;
        private Button btnDelete;
        #endregion
    }
}