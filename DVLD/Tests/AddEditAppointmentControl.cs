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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD
{
    public partial class AddEditAppointmentControl : UserControl
    {
        public event Action CloseRequested;

        enum enMode { Add =1, Update };
        private enMode Mode = enMode.Add;

        enum enCreationMode { FirstTime = 1, RetakeTest = 2 }
        enCreationMode CreationMode = enCreationMode.FirstTime;
        private int _LocalDrivingLicenseApplicationID {  get; set; }
        private clsLocalDrivingLicenseApplicationsBusiness _LocalDrivingLicenseApplication;
        
        private clsTestAppointmentsBusiness _TestAppointment;
        private int _TestAppointmentID = -1;

        private clsManageTestTypesBusiness.enTestType _TestTypeID = clsManageTestTypesBusiness.enTestType.VisionTest;
        public clsManageTestTypesBusiness.enTestType TestTypeID
        { 
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsManageTestTypesBusiness.enTestType.VisionTest:
                        {
                            lblTestName.Text = "Vision Test";
                            pictureBox1.BackgroundImage = Resources.Vision;
                            return;
                        }
                    case clsManageTestTypesBusiness.enTestType.WrittenTest:
                        {
                            lblTestName.Text = "Written Test";
                            pictureBox1.BackgroundImage = Resources.Written_Test;
                            return;
                        }
                    case clsManageTestTypesBusiness.enTestType.PractecalTest:
                        {
                            lblTestName.Text = "Practecal Test";
                            pictureBox1.BackgroundImage = Resources.Practecal;
                            return;
                        }
                }

            }
        }


        public AddEditAppointmentControl()
        {
            InitializeComponent();
        }


        public void LoadInfo(int LocalDrivingLicenseApplicationID , int TestAppointmentID = -1)
        {
            if (TestAppointmentID == -1)
                Mode = enMode.Add;
            else
                Mode = enMode.Update;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error , The L_D_L_ApplicationID is not exist " , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }



            


            lblD_L_ApplicationID.Text = LocalDrivingLicenseApplicationID.ToString();
            lblLicenseClass.Text = _LocalDrivingLicenseApplication.LicenseClass.ClassName.ToString();
            lblPersonName.Text = clsPeopleBusiness.FindByPersonID(_LocalDrivingLicenseApplication.Application.ApplicantPersonID).FullName;
            dateTimePicker1.MinDate = DateTime.Now;
            lblFees.Text = clsManageTestTypesBusiness.FindTest((int)TestTypeID).TestFees.ToString();

            if (_LocalDrivingLicenseApplication.DoseAttendTestType((int)TestTypeID))
                CreationMode = enCreationMode.RetakeTest;
            else
                CreationMode = enCreationMode.FirstTime;

            if (CreationMode == enCreationMode.RetakeTest)
            {
                lblRetakeApplicationFees.Text = clsApplicationTypesBusiness.FindApplicationType((int)clsApplicationTypesBusiness.enApplicationType.RetakeTest).ApplicationTypeFees.ToString();
                int.TryParse(lblRetakeApplicationFees.Text, out int RetakeFees);
                lblTotleFees.Text = (int.Parse(lblFees.Text) + RetakeFees).ToString();

            }
            else
            {
                lblRetakeApplicationFees.Text = "None";
                lblTotleFees.Text = lblFees.Text;
            }

            //Totle Fees is not found 

            if (Mode == enMode.Add)
            {
                _TestAppointment = new clsTestAppointmentsBusiness();

            }
            else
            {
                _TestAppointment = clsTestAppointmentsBusiness.GetTestAppointmentInfoByID(TestAppointmentID);

                if (_TestAppointment == null)
                {
                    MessageBox.Show("Error , The Test Appointment ID is not exist ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSave.Enabled = false;
                    return;
                }

                

            }

            if (Mode == enMode.Add && clsLocalDrivingLicenseApplicationsBusiness.HasAnActiveTestAppointment(_LocalDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                btnSave.Enabled = false;
                lblUserMessage.Text = "Person Already have an active appointment for this test";
                MessageBox.Show("Person Already have an active appointment for this test", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return;
            }

            if (_TestAppointment.IsLocked)
            {
                dateTimePicker1.Enabled = false;
                btnSave.Enabled = false;
                lblUserMessage.Text = "Appointment locked ,Person Already sat the Test ";
                return;
            }

            if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(LocalDrivingLicenseApplicationID ,(int)TestTypeID))
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "This Aplication Passed this Test type ";
                
                dateTimePicker1.Enabled = false;
                btnSave.Enabled = false;
            }




            if (!_HandelPreviousTest())
                return;



        }

        private bool _HandelPreviousTest()
        {
            switch (TestTypeID)
            {

                case clsManageTestTypesBusiness.enTestType.VisionTest:
                    //lblUserMessage.Visible = false;
                    return true;
                case clsManageTestTypesBusiness.enTestType.WrittenTest:
                    if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(_LocalDrivingLicenseApplicationID,(int) clsManageTestTypesBusiness.enTestType.VisionTest))
                    {
                        lblUserMessage.Visible = true;
                    }
                    else
                    {
                        lblUserMessage.Visible = true;
                        lblUserMessage.Text = "Cannot Create an appointment , you must Passed vision Test";
                        btnSave.Enabled=false;
                        dateTimePicker1.Enabled=false;
                        lblRetakeApplicationFees.Visible=false;
                        return false;

                    }
                    return true;
                case clsManageTestTypesBusiness.enTestType.PractecalTest:
                    if (clsLocalDrivingLicenseApplicationsBusiness.DosePassTestType(_LocalDrivingLicenseApplicationID, (int)clsManageTestTypesBusiness.enTestType.WrittenTest))
                    {
                        lblUserMessage.Visible = true;
                    }
                    else
                    {
                        lblUserMessage.Visible = true;
                        lblUserMessage.Text = "Cannot Create an appointment , you must Passed Written Test";
                        btnSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        lblRetakeApplicationFees.Visible = false;
                        return false;

                    }
                    return true;

            }
            return true;
        }

        private void AddAppointmentControl_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            _TestAppointment.TestTypeID = (int)TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dateTimePicker1.Value;
            _TestAppointment.PaidFees = int.Parse(lblFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            _TestAppointment.IsLocked = false;
            _TestAppointment.RetakeTestApplicationID = -1;


            if (CreationMode == enCreationMode.RetakeTest)
            {
                clsApplicationsBusiness Application = new clsApplicationsBusiness();

                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.Application.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.RetakeTest;
                Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.New;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationTypesBusiness.FindApplicationType((int)clsApplicationTypesBusiness.enApplicationType.RetakeTest).ApplicationTypeFees;
                Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                if(Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
                }

            }

            if (_TestAppointment.Save())
            {
                MessageBox.Show("Save is success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                dateTimePicker1.Enabled = false;

                



            }
            else
            {
                MessageBox.Show("Save is not success", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke();
        }
    }
}
