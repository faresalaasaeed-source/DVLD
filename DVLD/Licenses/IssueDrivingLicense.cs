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
    public partial class IssueDrivingLicense : Form
    {


        public int LocalDrivingLicenseApplicationID { get; set; }



        clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication;
        clsApplicationTypesBusiness ApplicationType;
        clsLicenseBusiness License;
        clsDriversBusiness Driver;

        public IssueDrivingLicense(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

       


        private void _LoadInfo()
        {

           
            //this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;


            if (this.LocalDrivingLicenseApplicationID > 0)
            {


                

                LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(this.LocalDrivingLicenseApplicationID);
                if (LocalDrivingLicenseApplication != null)
                {

                    ApplicationType = clsApplicationTypesBusiness.FindApplicationType(LocalDrivingLicenseApplication.Application.ApplicationTypeID);
                    DataTable Table = clsLocalDrivingLicenseApplicationsBusiness.GetLocalApplications();



                    lblL_D_L_ApplcationID.Text = LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                    lblPassedTests.Text = clsTestsBusiness.GetNumberOfPassedTests(LocalDrivingLicenseApplicationID).ToString();
                    lblApplicationID.Text = LocalDrivingLicenseApplication.Application.ApplicationID.ToString();
                    lblApplicationFees.Text = LocalDrivingLicenseApplication.Application.PaidFees.ToString();
                    lblApplicationType.Text = ApplicationType.ApplicationTypeTitle;
                    lblApplicationDate.Text = LocalDrivingLicenseApplication.Application.ApplicationDate.ToString();
                    lblApplicationStatusDate.Text = LocalDrivingLicenseApplication.Application.LastStatusDate.ToString();
                    lblApplicationStatus.Text = clsApplicationsBusiness.GetStatusName(LocalDrivingLicenseApplication.Application.ApplicationStatus).ToString();



                    DataRow Row = Table.Select($"LocalDrivingLicenseApplicationID = {LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID}").FirstOrDefault();
                    if (Row != null)
                    {
                        lblApplicantPerson.Text = Row["FullName"].ToString();
                    }

                    Table = clsLicenseClassesBusiness.GetLicenseClasses();
                    Row = Table.Select($"LicenseClassID = {LocalDrivingLicenseApplication.LicenseClassID}").FirstOrDefault();
                    if (Row != null)
                        lblLicenseClass.Text = Row["ClassName"].ToString();

                    Table = clsUsersManagementBusiness.GetUsersByUserID(LocalDrivingLicenseApplication.Application.CreatedByUserID);
                    Row = Table.Select($"UserID = {LocalDrivingLicenseApplication.Application.CreatedByUserID}").FirstOrDefault();
                    if (Row != null)
                        lblCreatedByUser.Text = Row["UserName"].ToString();


                }







            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frmShowPersonInfo = new ShowPersonInfo(LocalDrivingLicenseApplication.Application.ApplicantPersonID);
            frmShowPersonInfo.ShowDialog();
        }

        private void IssueDrivingLicense_Load(object sender, EventArgs e)
        {
            if (clsTestsBusiness.GetNumberOfPassedTests(LocalDrivingLicenseApplicationID) < 3)
            {
                MessageBox.Show("This Applicatino must Pass All Tests", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LoadInfo();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            License = new clsLicenseBusiness();

            Driver = new clsDriversBusiness();

            if (!clsDriversBusiness.IsExistByPersonID(LocalDrivingLicenseApplication.Application.ApplicantPersonID))
            {
                Driver.PersonID = LocalDrivingLicenseApplication.Application.ApplicantPersonID;
                Driver.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
                Driver.CreatedDate = DateTime.Now;
                if (!Driver.Save())
                {
                    MessageBox.Show($"Create License is not success", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
                Driver = clsDriversBusiness.FindByPersonID(LocalDrivingLicenseApplication.Application.ApplicantPersonID);
            


            if (Driver != null)
            {
                License.ApplicationID = LocalDrivingLicenseApplication.Application.ApplicationID;
                License.DriverID = Driver.DriverID;
                License.LicenseClass = LocalDrivingLicenseApplication.LicenseClassID;
                License.IssueDate = DateTime.Now;
                License.Notes = txtNotes.Text;
                License.PaidFees = LocalDrivingLicenseApplication.Application.PaidFees;
                License.IsActive = true;
                License.IssueReason = (int)clsLicenseBusiness.enIssueReason.FirstTime;
                License.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                if (License.Save())
                {
                    MessageBox.Show($"Create License is success , License ID = {License.LicenseID} ", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
                    LocalDrivingLicenseApplication.Application.Save();
                    btnSave.Enabled = false;




                }
                else
                {
                    MessageBox.Show($"Create License is not success", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clsDriversBusiness.Delete(Driver.DriverID);
                }


            }







        }
    }
}
