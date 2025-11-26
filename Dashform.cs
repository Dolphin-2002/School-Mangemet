using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace Study_assis
{
    public partial class Dashform : Form
    {
        private Form activeForm = null;

        public Dashform()
        {
            InitializeComponent();
            SetupDateTimeTimer();
            CustomizeDesign();
        }

        private void SetupDateTimeTimer()
        {
            dateTimeTimer.Interval = 1000;
            dateTimeTimer.Tick += (sender, e) =>
            {
                lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            dateTimeTimer.Start();
        }

        private void CustomizeDesign()
        {
            // Remove button borders
            btnNotes.FlatAppearance.BorderSize = 0;
            btnDocuments.FlatAppearance.BorderSize = 0;

            // Add hover effect
            btnNotes.MouseEnter += (s, e) => ((Button)s).BackColor = Color.FromArgb(71, 71, 96);
            btnNotes.MouseLeave += (s, e) => ((Button)s).BackColor = Color.FromArgb(51, 51, 76);
            btnDocuments.MouseEnter += (s, e) => ((Button)s).BackColor = Color.FromArgb(71, 71, 96);
            btnDocuments.MouseLeave += (s, e) => ((Button)s).BackColor = Color.FromArgb(51, 51, 76);
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(childForm);
            mainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnNotes_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Form1());
        }

        private void btnDocuments_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Document_Organizer());
        }
    }
}
