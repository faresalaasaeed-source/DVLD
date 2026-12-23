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
    public partial class AddEditPersonInfoControl : UserControl
    {
        public int PersonID = -1;

        private bool _HasCustomImage = false;
        private string _ImagePath = "";

        clsPeopleBusiness Person;

        public event EventHandler CancelClicked;



        public AddEditPersonInfoControl()
        {
            InitializeComponent();
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClicked?.Invoke(this, EventArgs.Empty);
        }
        public void _RefreshCountries()
        {
            cbCountries.DataSource = clsCountriesBusiness.GetCountries();

            cbCountries.DisplayMember = "CountryName";
            cbCountries.ValueMember = "CountryID";

        }
        private void PersonInfo_Load(object sender, EventArgs e)
        {
            
            pictureBox1.BackgroundImage = Resources.Man;
            _HasCustomImage = false;
            _RefreshCountries();
            cbCountries.SelectedIndex = 50;


            dateTimePicker1.MaxDate = DateTime.Today.AddYears(-18);

             
            if (PersonID > 0)
            {
                Person = clsPeopleBusiness.FindByPersonID(PersonID);

                lblProcessName.Text = "Update Person Info";

                lblPersonID.Text = Person.PersonID.ToString();
                txtNatinoalNo.Text = Person.NationalNo;
                txtFirstName.Text = Person.FirstName;
                txtSecondName.Text = Person.SecondName;
                txtThirdName.Text = Person.ThirdName;
                txtLastName.Text = Person.LastName;
                txtPhone.Text = Person.Phone;
                txtEmail.Text = Person.Email;
                txtAddress.Text = Person.Address;
                cbCountries.SelectedValue = Person.NationalityCountryID;
                dateTimePicker1.Value = Person.DateOfBirth;

                if (Person.Gender == 0)
                    rbtnMan.Checked = true;
                else if (Person.Gender == 1)
                    rbtnWoman.Checked = true;

                //We have ex if the image path is equle null in the database 

                using (Image img = Image.FromFile(Person.ImagePath))
                {
                    pictureBox1.BackgroundImage = new Bitmap(img);
                }

            }
        }
                  

        private void txtNatinoalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNatinoalNo.Text))
            {
                errorProvider1.SetError(txtNatinoalNo, "NationalNo Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNatinoalNo, "");
            }

            if (clsPeopleBusiness.IsExistByNationalNo(txtNatinoalNo.Text) && PersonID <= 0)
            {
                errorProvider1.SetError(txtNatinoalNo, "NationalNo is Exist");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNatinoalNo, "");
            }





        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "First Name Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtFirstName, "");
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                errorProvider1.SetError(txtSecondName, "Second Name Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Last Name Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errorProvider1.SetError(txtAddress, "Address Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtAddress, "");
            }
        }
        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "Phone Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }
        private void rbnWoman_CheckedChanged(object sender, EventArgs e)
        {
            if (!_HasCustomImage)
                pictureBox1.BackgroundImage = Resources.Woman;
        }
        private void rbnMan_CheckedChanged(object sender, EventArgs e)
        {
            if (!_HasCustomImage)
                pictureBox1.BackgroundImage = Resources.Man;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (PersonID <= 0 )
            {
                Person = new clsPeopleBusiness();
            }

            if (!ValidateChildren())
            {
                MessageBox.Show("Some Feilds is Required", "Error", MessageBoxButtons.OK);
                return;
            }

            


            Person.NationalNo = txtNatinoalNo.Text;
            Person.FirstName = txtFirstName.Text;
            Person.SecondName = txtSecondName.Text;
            Person.ThirdName = txtThirdName.Text;
            Person.LastName = txtLastName.Text;
            Person.Address = txtAddress.Text;
            Person.Email = txtEmail.Text;
            Person.Phone = txtPhone.Text;
            Person.DateOfBirth = dateTimePicker1.Value;
            Person.NationalityCountryID = cbCountries.SelectedIndex + 1;
            Person.ImagePath = _ImagePath;

            if (rbtnMan.Checked)
                Person.Gender = 0;
            else
                Person.Gender = 1;



            if (Person.Save())
            {
                lblPersonID.Text = Person.PersonID.ToString();
                MessageBox.Show("Save is successfully", "info", MessageBoxButtons.OK , MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Save is invalid", "Error", MessageBoxButtons.OK);
            }
        }

        private void linklblSetImagePath_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog FileDialog = new OpenFileDialog();

            FileDialog.Title = "Select Image";
            FileDialog.Filter = "Image Files |.jpg;*.png;.jpeg";

            if(FileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.BackgroundImage = Image.FromFile(FileDialog.FileName);

                _HasCustomImage = true;
                _ImagePath = FileDialog.FileName;
            }



        }

        private void _RefrechImage()
        {
            if (rbtnMan.Checked)
                pictureBox1.BackgroundImage = Resources.Man;
            if(rbtnWoman.Checked)
                pictureBox1.BackgroundImage= Resources.Woman;
        }

        private void LinklblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _RefrechImage();
            _HasCustomImage = false;
            _ImagePath = "";
        }

        private void cbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNatinoalNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
