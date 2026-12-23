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
    public partial class DetainedLicensesManagement : Form
    {
        public DetainedLicensesManagement()
        {
            InitializeComponent();
        }

        private void _Refresh()
        {
            dgvDetainedLIcenses.DataSource = clsDetainedLicensesBusiness.GetDetainedList();
            dgvDetainedLIcenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            DetainLicense frmDetainedLicense = new DetainLicense();
            frmDetainedLicense.ShowDialog();
            _Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReleaseDetainedLicenses frmReleaseLicense = new ReleaseDetainedLicenses();
            frmReleaseLicense.ShowDialog();
            _Refresh();
        }

        private void DetainedLicensesManagement_Load(object sender, EventArgs e)
        {
            _Refresh();
        }
    }
}
