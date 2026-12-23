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
    public partial class TakeTest : Form
    {


        public TakeTest(int LocalDrivingLicenseApplicationID, int TestAppointmentID)
        {
            InitializeComponent();
            takeTestControl1.CloseRequested += CloseForm;
            takeTestControl1.LoadInfo(LocalDrivingLicenseApplicationID, TestAppointmentID);

        }

        private void TakeTest_Load(object sender, EventArgs e)
        {

        }

        private void CloseForm()
        {
            this.Close();
        }

    }
}
