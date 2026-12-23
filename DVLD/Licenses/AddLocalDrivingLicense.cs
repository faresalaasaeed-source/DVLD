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
    public partial class AddLocalDrivingLicense : Form
    {


        public int PersonID = -1;

        clsApplicationTypesBusiness ApplicationType;
        //clsApplicationsBusiness Application;

        clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication;

        public AddLocalDrivingLicense()
        {
            InitializeComponent();
        }

        private void _SetPersonID(int PersonID)
        {
            this.PersonID = PersonID;
        }

        private void AddLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            filterPersonControl1.DataBack += _SetPersonID;

            ApplicationType = clsApplicationTypesBusiness.FindApplicationType(1);

            cbLicenseClasses.DataSource = clsLicenseClassesBusiness.GetLicenseClasses();

            cbLicenseClasses.DisplayMember = "ClassName";
            cbLicenseClasses.ValueMember = "LicenseClassID";
            cbLicenseClasses.SelectedIndex = 2;

           

            lblApplicationDate.Text = DateTime.Now.ToString();
            lblFees.Text = ApplicationType.ApplicationTypeFees.ToString();
            lblCreatedByUser.Text = clsGlobalSettings.CurrentUser.UserName;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(PersonID > 0)
            {
                tabControl1.SelectedIndex = 1;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        


        private void btnSave_Click(object sender, EventArgs e)
        {

            if(PersonID > 0)
            {

                if (clsApplicationsBusiness.IsActiveApplicationIDForLicenseClass(PersonID , 1,(int)cbLicenseClasses.SelectedValue))
                {
                    MessageBox.Show("This person has an Application with this License Class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                if (clsApplicationsBusiness.IsCompletedApplicationIDForLicenseClass(PersonID , 1 , (int)cbLicenseClasses.SelectedValue))
                {
                    MessageBox.Show("This person has a Completed Application with this License Class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }



                LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplicationsBusiness();

                LocalDrivingLicenseApplication.LicenseClassID = Convert.ToInt32(cbLicenseClasses.SelectedValue);

                LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.New;


                LocalDrivingLicenseApplication.Application.ApplicantPersonID = PersonID;
                LocalDrivingLicenseApplication.Application.ApplicationDate = DateTime.Now;
                LocalDrivingLicenseApplication.Application.ApplicationTypeID = ApplicationType.ApplicationTypeID;
                LocalDrivingLicenseApplication.Application.LastStatusDate = DateTime.Now;
                LocalDrivingLicenseApplication.Application.PaidFees = ApplicationType.ApplicationTypeFees;
                LocalDrivingLicenseApplication.Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;


                if (LocalDrivingLicenseApplication.Save())
                {
                    MessageBox.Show("Save is Successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblLocalApplicationID.Text = LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                    return;
                }
                else
                {
                    MessageBox.Show("Save is unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }
            else
            {
                MessageBox.Show("You Needed select Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
