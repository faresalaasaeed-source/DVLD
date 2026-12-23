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
    public partial class FilterPersonControl : UserControl
    {

        public delegate void DataBackEventHandler(int PersonID);

        public event DataBackEventHandler DataBack; 

        bool IsFound = false;

        clsUsersManagementBusiness User;
        public int UserID = -1;
        int _PersonID = -1;


        public FilterPersonControl()
        {
            InitializeComponent();
        }



        private void _LoadPersonInfo(int PersonID)
        {
            showPersonInfoControl1._PersonID = PersonID;
            showPersonInfoControl1.RefreshPersonInfo();
        }



        private void FilterPersonControl_Load(object sender, EventArgs e)
        {
            cbFind.SelectedIndex = 0;
        }




        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFind.Text))
            {
                MessageBox.Show("Enter person info to Find", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (cbFind.SelectedItem == "PersonID")
            {
                if (clsPeopleBusiness.IsExistByPersonID(int.Parse(txtFind.Text)))
                {

                    //showPersonInfoControl1._PersonID = int.Parse(txtFind.Text);
                    //showPersonInfoControl1.RefreshPersonInfo();
                    _LoadPersonInfo(int.Parse(txtFind.Text));
                    IsFound = true;
                    _PersonID = int.Parse(txtFind.Text);
                    User = clsUsersManagementBusiness.FindUserByPersonID(int.Parse(txtFind.Text));

                    DataBack?.Invoke(_PersonID);

                }
                else
                {
                    MessageBox.Show("This Person is not found", "Error", MessageBoxButtons.OK);
                }

            }
            else if (cbFind.SelectedItem == "NationalNo")
            {
                if (clsPeopleBusiness.IsExistByNationalNo(txtFind.Text))
                {
                    clsPeopleBusiness Person = clsPeopleBusiness.FindByNationalNo(txtFind.Text);

                    _LoadPersonInfo(Person.PersonID);
                    IsFound = true;
                    _PersonID = Person.PersonID;
                    User = clsUsersManagementBusiness.FindUserByPersonID(Person.PersonID);

                    DataBack?.Invoke(_PersonID);

                }
                else
                {
                    MessageBox.Show("This Person is not found", "Error", MessageBoxButtons.OK);
                }
            }
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            Form frmAddPerson = new AddEditPerson();
            frmAddPerson.ShowDialog();
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFind.SelectedIndex == 0 && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
