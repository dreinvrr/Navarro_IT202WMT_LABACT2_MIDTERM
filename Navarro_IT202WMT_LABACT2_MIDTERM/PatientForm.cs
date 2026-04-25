using System;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT2_MIDTERM
{
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
            this.Text = "Patient Record";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Patient record saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            // Load-time initialization (left intentionally empty)
        }
    }
}