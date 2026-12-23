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
    public partial class ShowInternationalLicenseControl : UserControl
    {
        public ShowInternationalLicenseControl()
        {
            InitializeComponent();
        }

        private void ShowInternationalLicenseControl_Load(object sender, EventArgs e)
        {

        }

        public void LoadInfo(int InternatinoalLicenseID)
        {
            clsInternationalLicensesBusiness InternationalLicense = clsInternationalLicensesBusiness.Find(InternatinoalLicenseID);
            clsDriversBusiness Driver = clsDriversBusiness.Find(InternationalLicense.DriverID);
            clsPeopleBusiness Person = clsPeopleBusiness.FindByPersonID(Driver.PersonID);


            if (InternationalLicense != null)
            {
                lblLicenseID.Text = InternationalLicense.InternationalLicenseID.ToString();
                lblName.Text = Person.FullName.ToString();
                lblNationalNo.Text = Person.NationalNo.ToString();  
                lblGender.Text = Person.GetGenderText.ToString();
                lblIssueDate.Text = InternationalLicense.IssueDate.ToString("dd/MM/yyyy");
                lblExpriationDate.Text = InternationalLicense.ExpirationDate.ToString("dd/MM/yyyy");
                if (InternationalLicense.IsActive)
                    lblIsActive.Text = "Yes";
                else
                    lblIsActive.Text = "No";
                lblDateOfBirth.Text = Person.DateOfBirth.ToString("dd/MM/yyyy");
                lblDrivierID.Text = Driver.DriverID.ToString();

                pbPersonalPhoto.Image = Image.FromFile(Person.ImagePath);



            }




        }


    }
}
