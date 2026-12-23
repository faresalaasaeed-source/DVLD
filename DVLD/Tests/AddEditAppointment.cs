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
    public partial class AddEditAppointment : Form
    {

        public AddEditAppointment()
        {
            InitializeComponent();

            
        }

        public void LoadFormInfo(int LocalDrivingLicenseApplicationID, clsManageTestTypesBusiness.enTestType TestType, int TestAppointmentID = -1)
        {
            addAppointmentControl1.CloseRequested += CloseForm;
            addAppointmentControl1.TestTypeID = TestType;
            addAppointmentControl1.LoadInfo(LocalDrivingLicenseApplicationID, TestAppointmentID);

        }



        private void addAppointmentControl1_Load(object sender, EventArgs e)
        {

        }

        private void AddEditAppointment_Load(object sender, EventArgs e)
        {

        }

        private void CloseForm()
        {
            this.Close();
            
        }

    }
}
