using DVLD_BusineesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class ApplicationsManagement : Form
    {
        public ApplicationsManagement()
        {
            InitializeComponent();
        }

        private void RefreshApplications()
        {
            dgvLocalApplications.DataSource = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplications();
        }

        private void ApplicationsManagement_Load(object sender, EventArgs e)
        {
            RefreshApplications();
            cbFilter.SelectedIndex = 0;
            txtFilter.Visible = false;

        }

        private void btnAddLocalDrivingLicenseApplication_Click(object sender, EventArgs e)
        {
            Form frmAddLocalApplication = new AddLocalDrivingLicense();
            frmAddLocalApplication.ShowDialog();
            RefreshApplications();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.SelectedIndex == 0)
            {
                txtFilter.Text = "";
                txtFilter.Visible = false;
            }
            else
            {
                txtFilter.Visible = true;
            }

            
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (txtFilter.Text == "")
            {
                RefreshApplications();
                return;
            }

            if(cbFilter.SelectedItem == "L_D_L_ApplicationID")
            {
                dgvLocalApplications.DataSource = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplicationsByL_D_L_ApplicationID(int.Parse( txtFilter.Text));
            }
            else if (cbFilter.SelectedItem == "NationalNo")
            {
                dgvLocalApplications.DataSource = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplicationsByNationalNo(txtFilter.Text);
            }
            else if (cbFilter.SelectedItem == "FullName")
            {
                dgvLocalApplications.DataSource = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplicationsByFullName(txtFilter.Text);
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshApplications();
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsApplicationsBusiness.CanceledApplictionStatus((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value))
            {
                MessageBox.Show("Cancel this Application is success.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshApplications();
            }
            else
            {
                MessageBox.Show("Cancel this Application is not success.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void practeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAddTest = new AddTest((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, AddTestControl.enTestType.Practecal);
            frmAddTest.ShowDialog();
            RefreshApplications();
        }

        private void scheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAddTest = new AddTest((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, AddTestControl.enTestType.Vision);
            frmAddTest.ShowDialog();
            RefreshApplications();
        }

        private void wrtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAddTest = new AddTest((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value, AddTestControl.enTestType.Written);
            frmAddTest.ShowDialog();
            RefreshApplications();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value;

            clsLocalDrivingLicenseApplicationsBusiness L_D_L_Application = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(LocalDrivingLicenseApplicationID);

          

            if (clsTestsBusiness.GetNumberOfPassedTests(LocalDrivingLicenseApplicationID) >= 3)
            {
                cmsIssueFirstDrivingLicense.Enabled = true;
            }

            if(clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(LocalDrivingLicenseApplicationID).Application.ApplicationStatus == (int)clsApplicationsBusiness.enStatus.Compelet)
            {
                cmsEdit.Enabled = false;
                cmsDelete.Enabled = false;
                cmsCancel.Enabled = false;
                cmsShowLicense.Enabled = true;
                cmsIssueFirstDrivingLicense.Enabled = false;
            }
            else 
            {
                cmsShowLicense.Enabled=false;
            }



            if (!clsApplicationsBusiness.IsActiveApplicationIDForLicenseClass(L_D_L_Application.Application.ApplicantPersonID, L_D_L_Application.Application.ApplicationTypeID, L_D_L_Application.LicenseClassID))
            {
                cmsScheduleTests.Enabled = false;
                cmsVisionTest.Enabled = false;
                cmsWrittenTest.Enabled = false;
                cmsPractecalTest.Enabled = false;
                return;
            }
            else
            {
                cmsScheduleTests.Enabled = true;
                cmsVisionTest.Enabled = true;
                cmsWrittenTest.Enabled = true;
                cmsPractecalTest.Enabled = true;
            }


            cmsVisionTest.Enabled = true;
            cmsWrittenTest.Enabled = false;
            cmsPractecalTest.Enabled = false;

            if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(LocalDrivingLicenseApplicationID, (int)clsManageTestTypesBusiness.enTestType.VisionTest))
            {
                cmsVisionTest.Enabled = false;
                cmsWrittenTest.Enabled = true;
                cmsPractecalTest.Enabled = false;
            }
            if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(LocalDrivingLicenseApplicationID, (int)clsManageTestTypesBusiness.enTestType.WrittenTest))
            {
                cmsVisionTest.Enabled = false;
                cmsWrittenTest.Enabled = false;
                cmsPractecalTest.Enabled = true;
            }
            if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(LocalDrivingLicenseApplicationID, (int)clsManageTestTypesBusiness.enTestType.PractecalTest))
            {
                cmsVisionTest.Enabled = false;
                cmsWrittenTest.Enabled = false;
                cmsPractecalTest.Enabled = false;
                cmsScheduleTests.Enabled = false;
            }

        }

        private void contextMenuStrip1_Click(object sender, EventArgs e)
        {
           
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {



            IssueDrivingLicense DrivingLicense = new IssueDrivingLicense((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value);
            DrivingLicense.ShowDialog();
            RefreshApplications();
        }

        private void cmsShowLicense_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value);
            clsLicenseBusiness License = clsLicenseBusiness.Find(LocalDrivingLicenseApplication.Application.ApplicantPersonID, LocalDrivingLicenseApplication.LicenseClassID);

            ShowLicenseInfo ShowLicense = new ShowLicenseInfo(License.LicenseID);
            ShowLicense.ShowDialog();
            RefreshApplications();
        }

        private void cmsDelete_Click(object sender, EventArgs e)
        {

            if(clsLocalDrivingLicenseApplicationsBusiness.Delete((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value))
            {
                MessageBox.Show("Deleted Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Deleted unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            RefreshApplications();
        }

        private void cmsShowHistory_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application((int)dgvLocalApplications.CurrentRow.Cells["LocalDrivingLicenseApplicationID"].Value);
            clsDriversBusiness Driver = clsDriversBusiness.FindByPersonID(LocalDrivingLicenseApplication.Application.ApplicantPersonID);

            ShowLicenseHistory LicenseHistory = new ShowLicenseHistory(Driver.DriverID);
            LicenseHistory.ShowDialog();
            
        }
    }
}
