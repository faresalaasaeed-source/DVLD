using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Properties;
using DVLD_BusineesLayer;


namespace DVLD
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void _RefreshPeople()
        {
            //dgvPeople.DataSource = clsPerson.Test();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //_RefreshPeople();
            

        }



        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            PeopleManagement frm = new PeopleManagement();
            frm.ShowDialog();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Form frmUserManagement = new UserManagement();
            frmUserManagement.ShowDialog();
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            Form frmShowUserInfo = new ShowUserInfo(clsGlobalSettings.CurrentUser.UserID);
            frmShowUserInfo.ShowDialog();
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            Form frmChangePassword = new ChangePassword(clsGlobalSettings.CurrentUser.UserID);
            frmChangePassword.ShowDialog();
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {

            Form frmLogin = new LoginScreen();
            this.Hide();
            frmLogin.ShowDialog();
            this.Close();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form frmApplicationTypes = new ApplicationTypesManagement();
            frmApplicationTypes.ShowDialog();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form frmTestsManagement = new TestsManagement();
            frmTestsManagement.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frmtest = new TEST();
            frmtest.ShowDialog();
        }

        

        private void localDrivingLicenseApplicationsManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmApplicationsManagement = new ApplicationsManagement();
            frmApplicationsManagement.ShowDialog();
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            DriversManagement Drivers = new DriversManagement();
            Drivers.ShowDialog();
        }

       

        private void internationalDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InternationalDrivingLicenseApplication LicenseApplications = new InternationalDrivingLicenseApplication();
            LicenseApplications.ShowDialog();
        }

        private void localLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frmtest = new AddLocalDrivingLicense();
            frmtest.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IssueInternationalLicense InternationaLicense = new IssueInternationalLicense();
            InternationaLicense.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RenewLicense renewLicense = new RenewLicense();
            renewLicense.ShowDialog();
        }

        private void replacementForDamagedOrLostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReplacementLicense frmReplacement = new ReplacementLicense();
            frmReplacement.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetainLicense frmDetainLicense = new DetainLicense();
            frmDetainLicense.ShowDialog();
        }

        private void releaseDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenses frmRelease = new ReleaseDetainedLicenses(); 
            frmRelease.ShowDialog();
        }

        private void managementDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DetainedLicensesManagement frmDetainedLicensesManagement = new DetainedLicensesManagement();
            frmDetainedLicensesManagement.ShowDialog();
        }
    }
}
