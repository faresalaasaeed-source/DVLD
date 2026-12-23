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
    public partial class ShowPersonInfoControl : UserControl
    {
        public int _PersonID { get; set; }
        clsPeopleBusiness _Person;

        public ShowPersonInfoControl()
        {
            InitializeComponent();
        }

        private void _LoadPersonInfo()
        {
            if (_PersonID <= 0)
            {
                return;
            }

            _Person = clsPeopleBusiness.FindByPersonID(_PersonID);


            lblPersonID.Text = _Person.PersonID.ToString();
            lblNationalNo.Text = _Person.NationalNo;
            lblFirstName.Text = _Person.FirstName;
            lblSecondName.Text = _Person.SecondName;
            lblThirdName.Text = _Person.ThirdName;
            lblLastName.Text = _Person.LastName;
            lblPhone.Text = _Person.Phone;
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            //load country Name
            lblCountry.Text = clsCountriesBusiness.GetCountryName(_Person.NationalityCountryID);
            lblDateOfBirth.Text = _Person.DateOfBirth.Year.ToString() + "/" + _Person.DateOfBirth.Month.ToString() + "/" + _Person.DateOfBirth.Day.ToString();


            if (_Person.Gender == 0)
                lblGender.Text = "Male";
            else if (_Person.Gender == 1)
                lblGender.Text = "Woman";

            //We have ex if the image path is equle null in the database 

            using (Image img = Image.FromFile(_Person.ImagePath))
            {
                pictureBox1.BackgroundImage = new Bitmap(img);
            }
        }



        private void ShowPersonInfoControl_Load(object sender, EventArgs e)
        {
            _LoadPersonInfo();
        }

        public void RefreshPersonInfo()
        {
            _LoadPersonInfo();
        }
    }
}
