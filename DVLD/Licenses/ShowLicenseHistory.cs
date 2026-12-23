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
    public partial class ShowLicenseHistory : Form
    {

        
        int DriverID;
        clsDriversBusiness Driver;
        clsLicenseBusiness LocalLicense;
        clsInternationalLicensesBusiness International;


        public ShowLicenseHistory(int DriverID)
        {
            InitializeComponent();
            this.DriverID = DriverID;
        }

        private void ShowLicenseHistory_Load(object sender, EventArgs e)
        {

            Driver = clsDriversBusiness.Find(DriverID);

            
            if (Driver != null)
            {
                dgvLocalLicense.DataSource = clsLicenseBusiness.GetLicensesPerDriver(DriverID);
                dgvLocalLicense.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvInternatinal.DataSource = clsInternationalLicensesBusiness.GetLicensesPerDriver(DriverID);
                dgvInternatinal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }


        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ShowLicenseInfo ShowLicense = new ShowLicenseInfo((int)dgvLocalLicense.CurrentRow.Cells["LicenseID"].Value);
            ShowLicense.ShowDialog();
            
        }
    }
}
