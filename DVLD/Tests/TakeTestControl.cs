using DVLD.Properties;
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
    public partial class TakeTestControl : UserControl
    {
        public TakeTestControl()
        {
            InitializeComponent();
        }

        public event Action CloseRequested;

        enum enMode { VisionTest = 1 , WrittenTest , PractecalTest}

        clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication;
        clsTestAppointmentsBusiness TestAppointment;
        clsTestsBusiness Test;

        public void LoadInfo(int LocalDrivingLicenseApplicationID , int TestAppointmentID)
        {


            this.LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(LocalDrivingLicenseApplicationID);
            this.TestAppointment = clsTestAppointmentsBusiness.GetTestAppointmentInfoByID(TestAppointmentID);

            if (TestAppointment.IsLocked)
            {
                MessageBox.Show("This Appointment is locked", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNotes.Enabled = false;
                btnSave.Enabled = false;
            }



            HandleHeader((enMode)TestAppointment.TestTypeID);

            lblD_L_App_ID.Text = LocalDrivingLicenseApplicationID.ToString();
            lblD_Class.Text = LocalDrivingLicenseApplication.LicenseClassID.ToString();
            lblName.Text = clsPeopleBusiness.FindByPersonID(LocalDrivingLicenseApplication.Application.ApplicantPersonID).FullName.ToString();
            lblDate.Text = TestAppointment.AppointmentDate.ToString("dd/MM/yyyy");
            lblFees.Text = TestAppointment.PaidFees.ToString();
            lblTestID.Text = "????";


            Test = clsTestsBusiness.Find( clsTestsBusiness.GetTestIDByTestAppointmentID(TestAppointmentID));
            if (Test != null)
            {
                lblTestID.Text = Test.TestID.ToString();

                if(Test.Notes == "Null")
                    txtNotes.Text = "";
                else
                    txtNotes.Text = Test.Notes;

                if(Test.TestResult)
                    rbtnPass.Checked = true;
                else
                    rbtnFail.Checked = true;
            }

        }

        private void HandleHeader(enMode Mode)
        {
            switch (Mode)
            {

                case enMode.VisionTest:
                    pictureBox1.BackgroundImage = Resources.Vision;
                    return;
                case enMode.WrittenTest:
                    pictureBox1.BackgroundImage = Resources.Written_Test;
                    return;
                case enMode.PractecalTest:
                    pictureBox1.BackgroundImage= Resources.Practecal;
                    return;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Test = new clsTestsBusiness();

            Test.TestAppointmentID = TestAppointment.TestAppointmentID;
            if (rbtnPass.Checked)
                Test.TestResult = true;
            else if (rbtnFail.Checked)
                Test.TestResult = false;

            Test.Notes = txtNotes.Text;
            Test.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;




            if (Test.AddTest())
            {
                MessageBox.Show("Data Saved Successfully", "Take Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblTestID.Text = Test.TestID.ToString();
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Data Saved unsuccess", "Take Test", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            TestAppointment.IsLocked = true;
            TestAppointment.Save();



            //if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID, (int)clsManageTestTypesBusiness.enTestType.PractecalTest))
            //{
            //    LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
            //    LocalDrivingLicenseApplication.Application.Save();

            //}


        }
    }
}
