using System;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT2_MIDTERM
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void OpenPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void OpenDoctorForm()
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void OpenBillingForm()
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        private void CloseAllChildren()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void menuNewPatient_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void menuNewDoctor_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void menuNewBilling_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void menuTileH_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void menuTileV_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void btnArrange_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void ctxPatient_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void ctxDoctor_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void ctxCloseAll_Click(object sender, EventArgs e)
        {
            CloseAllChildren();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {
            // Form load initialization (left intentionally empty)
        }

        // Designer-generated handler names - forward to implemented methods
        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuNewPatient_Click(sender, e);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuNewDoctor_Click(sender, e);
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuNewBilling_Click(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuExit_Click(sender, e);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuCascade_Click(sender, e);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuTileH_Click(sender, e);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuTileV_Click(sender, e);
        }

        private void btnPatient_Click_2(object sender, EventArgs e)
        {
            btnPatient_Click(sender, e);
        }

        private void btnDoctor_Click_1(object sender, EventArgs e)
        {
            btnDoctor_Click(sender, e);
        }

        private void btnBilling_Click_1(object sender, EventArgs e)
        {
            btnBilling_Click(sender, e);
        }

        private void btnArrange_Click_1(object sender, EventArgs e)
        {
            btnArrange_Click(sender, e);
        }

        private void ctxPatient_Click_1(object sender, EventArgs e)
        {
            ctxPatient_Click(sender, e);
        }

        private void ctxDoctor_Click_1(object sender, EventArgs e)
        {
            ctxDoctor_Click(sender, e);
        }

        private void ctxCloseAll_Click_1(object sender, EventArgs e)
        {
            ctxCloseAll_Click(sender, e);
        }
    }
}