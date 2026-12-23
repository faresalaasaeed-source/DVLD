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
    public partial class InternationalDrivingLicenseApplication : Form
    {
        public InternationalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            IssueInternationalLicense Issue = new IssueInternationalLicense();
            Issue.ShowDialog();
            _Refresh();
        }

        private void _Refresh()
        {
            dgvInternationalApplications.DataSource = clsInternationalLicensesBusiness.GetLicenses();
            dgvInternationalApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void InternationalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _Refresh();
            
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsDriversBusiness Driver = new clsDriversBusiness();
            Driver = clsDriversBusiness.Find((int)dgvInternationalApplications.CurrentRow.Cells["DriverID"].Value);

            ShowPersonInfo PersonInfo = new ShowPersonInfo(Driver.PersonID);
            PersonInfo.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowInternationalLicenseInfo InternationalLicense = new ShowInternationalLicenseInfo((int)dgvInternationalApplications.CurrentRow.Cells["InternationalLicenseID"].Value);
            InternationalLicense.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            clsDriversBusiness Driver = new clsDriversBusiness();
            Driver = clsDriversBusiness.Find((int)dgvInternationalApplications.CurrentRow.Cells["DriverID"].Value);

            ShowLicenseHistory History = new ShowLicenseHistory(Driver.DriverID);
            History.ShowDialog();
        }
    }
}
