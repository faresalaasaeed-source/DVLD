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
    public partial class ShowLicenseInfoControl : UserControl
    {
        public ShowLicenseInfoControl()
        {
            InitializeComponent();
        }


        clsLocalDrivingLicenseApplicationsBusiness _LocalDrivingLicenseApplication;
        clsLicenseBusiness _License;
        clsPeopleBusiness _Person;

        public void LoadInfo(int LicenseID)
        {
            int LocalDrivingLicenseApplicatinoID = clsLocalDrivingLicenseApplicationsBusiness.GetLoaclDrivingLiceseApplicationIDByLicenseID(LicenseID);
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationsBusiness.FindL_D_L_Application(LocalDrivingLicenseApplicatinoID);
            _License = clsLicenseBusiness.Find(LicenseID);
            _Person = clsPeopleBusiness.FindByPersonID(_LocalDrivingLicenseApplication.Application.ApplicantPersonID);

            if (_LocalDrivingLicenseApplication != null && _License != null)
            {
                lblLicenseID.Text = _License.LicenseID.ToString();
                lblName.Text = _Person.FullName.ToString();
                lblLicenseClass.Text =_LocalDrivingLicenseApplication.LicenseClass.ClassName.ToString();
                lblNationalNo.Text = _Person.NationalNo.ToString();
                lblGender.Text = _Person.GetGenderText.ToString();   
                lblIssueDate.Text = _License.IssueDate.ToString("dd/MM/yyyy");
                lblExpriationDate.Text = _License.ExpirationDate.ToString("dd/MM/yyyy");
                lblNotes.Text = _License.Notes.ToString();
                if (_License.IsActive)
                    lblIsActive.Text = "Yes";
                else
                    lblIsActive.Text = "No";
                lblDateOfBirth.Text = _Person.DateOfBirth.ToString("dd/MM/yyyy");
                lblDrivierID.Text = _License.DriverID.ToString();
                pbPersonalPhoto.Image = Image.FromFile(_Person.ImagePath);



                if (clsDetainedLicensesBusiness.IsDetained(LicenseID))
                {
                    lblIsDetained.Text = "Yes";
                }
                else
                    lblIsDetained.Text = "No";




            }





        }



        private void ShowLicenseInfoControl_Load(object sender, EventArgs e)
        {

        }
    }
}
