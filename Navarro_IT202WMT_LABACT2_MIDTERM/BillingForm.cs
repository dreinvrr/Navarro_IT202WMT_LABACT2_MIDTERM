using System;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT2_MIDTERM
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
            this.Text = "Billing Record";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Billing record saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            // Load-time initialization (left intentionally empty)
        }
    }
}