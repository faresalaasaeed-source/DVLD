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
    public partial class ShowLicenseInfo : Form
    {
        int LicenseID;
        public ShowLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            this.LicenseID = LicenseID;
        }

        private void ShowLicenseInfo_Load(object sender, EventArgs e)
        {
            
            showLicenseInfoControl1.LoadInfo(LicenseID);

        }

        private void CloseForm()
        {
            this.Close();
        }

    }
}
