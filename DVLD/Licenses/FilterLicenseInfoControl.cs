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
    public partial class FilterLicenseInfoControl : UserControl
    {
        public FilterLicenseInfoControl()
        {
            InitializeComponent();
        }

        public event Action<int> BackData;

        private void FilterLicenseInfoControl_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(int.TryParse(txtSearch.Text.ToString(), out int LicenseID))
            {
                if (clsLicenseBusiness.IsExist(LicenseID))
                {
                    showLicenseInfoControl1.LoadInfo(LicenseID);
                    BackData?.Invoke(LicenseID);
                }
                else
                    MessageBox.Show("This License ID is not Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
    }
}
