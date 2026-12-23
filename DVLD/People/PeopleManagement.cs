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
    public partial class PeopleManagement : Form
    {


        public void _RefreshPeople()
        {
            dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeople();
        }

        public PeopleManagement()
        {
            InitializeComponent();
        }

        

        private void PeopleManagement_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            textBox1.Visible = false;
            _RefreshPeople();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Clear();
            if (comboBox1.SelectedIndex != 0)
            {
                
                textBox1.Visible = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedItem)
            {
                case "PersonID":
                    { 
                        if(int.TryParse(textBox1.Text.ToString() , out int PersonID))
                            dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByPersonID(PersonID);
                        break;
                    }
                case "NationalNO":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByNationalNo(textBox1.Text.ToString());
                        break;
                    }
                case "FirstName":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByFirstName(textBox1.Text.ToString());
                        break;
                    }
                case "SecondName":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleBySecondName(textBox1.Text.ToString());
                        break;
                    }
                case "ThirdName":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByThirdName(textBox1.Text.ToString());
                        break;
                    }
                case "LastName":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByLastName(textBox1.Text.ToString());
                        break;
                    }

                case "Gender":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByGender(textBox1.Text.ToString());
                        break;
                    }
                case "Phone":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByPhone(textBox1.Text.ToString());
                        break;
                    }
                case "Email":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByEmail(textBox1.Text.ToString());
                        break;
                    }
                case "Nationality":
                    {
                        dgvPeopleManagement.DataSource = clsPeopleBusiness.GetPeopleByNationality(textBox1.Text.ToString());
                        break;
                    }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditPerson frmAddPerson = new AddEditPerson();
            frmAddPerson.ShowDialog();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBox1.SelectedItem == "PersonID" && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnRefrech_Click(object sender, EventArgs e)
        {
            _RefreshPeople();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AddEditPerson frmAddPerson = new AddEditPerson((int)dgvPeopleManagement.CurrentRow.Cells["PersonID"].Value);
            frmAddPerson.ShowDialog();
        }

        private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (clsPeopleBusiness.DeletePerson((int)dgvPeopleManagement.CurrentRow.Cells["PersonID"].Value))
            {
                MessageBox.Show("Deleted successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshPeople();
            }
            else
            {
                MessageBox.Show("Deleted unsuccessfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmShowPersonInfo = new ShowPersonInfo((int)dgvPeopleManagement.CurrentRow.Cells["PersonID"].Value);
            frmShowPersonInfo.ShowDialog();
        }
    }
}