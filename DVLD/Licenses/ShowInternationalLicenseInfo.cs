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
    public partial class ShowInternationalLicenseInfo : Form
    {
        private int _InternationalLicenseID;

        public ShowInternationalLicenseInfo(int InternationalLicenseID)
        {
            InitializeComponent();
            this._InternationalLicenseID = InternationalLicenseID;
        }

        private void ShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {

            showInternationalLicenseControl1.LoadInfo(_InternationalLicenseID);

        }
    }
}
