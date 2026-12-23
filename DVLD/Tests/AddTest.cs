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
    public partial class AddTest : Form
    {




        public AddTest(int LocalDrivingLicenseApplicationID , AddTestControl.enTestType TestTypeID)
        {
            InitializeComponent();

            addTestControl1.LoadInfo(LocalDrivingLicenseApplicationID, TestTypeID);


        }

        private void AddTest_Load(object sender, EventArgs e)
        {

        }
    }
}
