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
    public partial class AddTestControl : UserControl
    {
        public enum enTestType { Vision = 1 , Written , Practecal}

        public int LocalDrivingLicenseApplicationID {  get; set; }
        public enTestType TestTypeID { get; set; }


        clsLocalDrivingLicenseApplicationsBusiness L_D_L_Application;
        clsApplicationTypesBusiness ApplicationType;


        public AddTestControl()
        {
            InitializeComponent();
        }

        private void _LoadTestInfo()
        {
            switch (TestTypeID)
            {
                case enTestType.Vision :
                    {
                        lblTestName.Text = "Vision Test";
                        pictureBox1.BackgroundImage = Resources.Vision;
                        return;
                    }

                case enTestType.Written :
                    {
                        lblTestName.Text = "Written Test";
                        pictureBox1.BackgroundImage = Resources.Written_Test;
                        return;
                    }
                case enTestType.Practecal :
                    {
                        lblTestName.Text = "Practecal Test";
                        pictureBox1.BackgroundImage = Resources.Practecal;
                        return;
                    }

            }
        }


        public void LoadInfo(int LocalDrivingLicenseApplicationID , AddTestControl.enTestType TestTypeID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.TestTypeID = TestTypeID;

            if (this.LocalDrivingLicenseApplicationID > 0)
            {


                L_D_L_Application = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(this.LocalDrivingLicenseApplicationID);
                if (L_D_L_Application != null)
                {
                    ApplicationType = clsApplicationTypesBusiness.FindApplicationType(L_D_L_Application.Application.ApplicationTypeID);

                    DataTable Table = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplications();

                    _LoadTestInfo();

                    lblL_D_L_ApplcationID.Text = L_D_L_Application.LocalDrivingLicenseApplicationID.ToString();
                    lblApplicationID.Text = L_D_L_Application.Application.ApplicationID.ToString();
                    lblApplicationStatus.Text = L_D_L_Application.Application.ApplicationStatus.ToString();
                    lblApplicationFees.Text = L_D_L_Application.Application.PaidFees.ToString();
                    lblApplicationType.Text = ApplicationType.ApplicationTypeTitle;
                    lblApplicationDate.Text = L_D_L_Application.Application.ApplicationDate.ToString();
                    lblApplicationStatusDate.Text = L_D_L_Application.Application.LastStatusDate.ToString();
                    lblPassedTests.Text = clsTestsBusiness.GetNumberOfPassedTests(LocalDrivingLicenseApplicationID).ToString();



                    DataRow Row = Table.Select($"LocalDrivingLicenseApplicationID = {L_D_L_Application.LocalDrivingLicenseApplicationID}").FirstOrDefault();
                    if (Row != null)
                    {
                        lblApplicantPerson.Text = Row["FullName"].ToString();
                    }

                    Table = clsLicenseClassesBusiness.GetLicenseClasses();
                    Row = Table.Select($"LicenseClassID = {L_D_L_Application.LicenseClassID}").FirstOrDefault();
                    if (Row != null)
                        lblLicenseClass.Text = Row["ClassName"].ToString();

                    Table = clsUsersManagementBusiness.GetUsersByUserID(L_D_L_Application.Application.CreatedByUserID);
                    Row = Table.Select($"UserID = {L_D_L_Application.Application.CreatedByUserID}").FirstOrDefault();
                    if (Row != null)
                        lblCreatedByUser.Text = Row["UserName"].ToString();

                    _RefreshAppointments();
                }







            }
        }

        private void _RefreshAppointments()
        {
            if (clsTestAppointmentsBusiness.IsExist(LocalDrivingLicenseApplicationID , (int)TestTypeID))
            {

                dgvAppointments.DataSource = clsTestAppointmentsBusiness.GetTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID , (int)TestTypeID);

                dgvAppointments.Columns["TestTypeID"].Visible = false;
                dgvAppointments.Columns["LocalDrivingLicenseApplicationID"].Visible = false;
                dgvAppointments.Columns["CreatedByUserID"].Visible = false;
                dgvAppointments.Columns["RetakeTestApplicationID"].Visible = false;
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frmShowPersonInfo = new ShowPersonInfo(L_D_L_Application.Application.ApplicantPersonID);
            frmShowPersonInfo.ShowDialog();

        }

        private void btnAddApplointment_Click(object sender, EventArgs e)
        {
            AddEditAppointment frmAddEditAppointment = new AddEditAppointment();

            frmAddEditAppointment.LoadFormInfo(LocalDrivingLicenseApplicationID, (clsManageTestTypesBusiness.enTestType)TestTypeID);
            frmAddEditAppointment.ShowDialog();
            _RefreshAppointments();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditAppointment frmAddEditAppointment = new AddEditAppointment();


            frmAddEditAppointment.LoadFormInfo(LocalDrivingLicenseApplicationID, (clsManageTestTypesBusiness.enTestType)TestTypeID , (int)dgvAppointments.CurrentRow.Cells["TestAppointmentID"].Value);
            frmAddEditAppointment.ShowDialog();
            _RefreshAppointments();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TakeTest frmTakeTest = new TakeTest(LocalDrivingLicenseApplicationID,(int)dgvAppointments.CurrentRow.Cells["TestAppointmentID"].Value);
            frmTakeTest.ShowDialog();
            _RefreshAppointments();
        }
    }
}
