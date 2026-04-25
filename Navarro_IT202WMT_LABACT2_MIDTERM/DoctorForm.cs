using System;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT2_MIDTERM
{
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
            this.Text = "Doctor Profile";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Doctor profile saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DoctorForm_Load(object sender, EventArgs e)
        {
            // Load-time initialization (left intentionally empty)
        }
    }
}