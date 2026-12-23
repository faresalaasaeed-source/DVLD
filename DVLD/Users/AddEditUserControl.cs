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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD
{
    public partial class AddEditUserControl : UserControl
    {

        bool IsFound = false;

        clsUsersManagementBusiness User;
        public int UserID = -1;
        int _PersonID = -1;


        public event EventHandler CancelClicked;
        

        public AddEditUserControl()
        {
            InitializeComponent();
        }

        //private void LoadUserInfo()
        //{
        //    if (clsUsersManagementBusiness.IsExistByUserID(UserID))
        //    {
        //        User = clsUsersManagementBusiness.FindUserByUserID(UserID);

        //        IsFound = true;

        //        cbFind.SelectedItem = "PersonID";
        //        cbFind.Enabled = false;
        //        txtFind.Text = User.PersonID.ToString();
        //        txtFind.Enabled = false;

        //        showPersonInfoControl1._PersonID = User.PersonID;
        //        showPersonInfoControl1.RefreshPersonInfo();

        //        lblUserID.Text = User.UserID.ToString();
        //        txtUserName.Text = User.UserName;
        //        txtPassword.Text = User.Password;

        //        txtConfirmPassword.Text = User.Password;
                
        //        checkBox1.Checked = (User.IsActive == 1 ? true : false);

        //    }

        //}



        private void AddEditUser_Load(object sender, EventArgs e)
        {
            //cbFind.SelectedIndex = 0;

            //if(UserID > 0)
            //{
            //    LoadUserInfo();
            //}


            filterPersonControl1.DataBack += _SetPersonID;

        }


        private void _SetPersonID(int PersonID)
        {
            this._PersonID = PersonID; 
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            if (IsFound)
                tabControl1.SelectedIndex = 1;
            else
                MessageBox.Show("Please search for a person first", "Error", MessageBoxButtons.OK);

        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                errorProvider1.SetError(txtUserName, "User Name Is Requird");
                e.Cancel = true;
            }
            else if (clsUsersManagementBusiness.IsExistByUserName(txtUserName.Text) )
            {
                if (UserID > 0 )
                    errorProvider1.SetError(txtUserName, "");
                else
                {
                    errorProvider1.SetError(txtUserName, "User Name Is Exist , Choose another UserName");
                    e.Cancel = true;
                }
               
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
            }

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password Is Requird");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password Is Requird");
                e.Cancel = true;
            }
            else if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Confirm Password does not match Password");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ValidateChildren())
            {
                MessageBox.Show("Some Feilds is Required", "Error", MessageBoxButtons.OK);
                return;
            }
            
            if(User == null )
            {
                User = new clsUsersManagementBusiness();
            }

            User.PersonID = _PersonID;
            User.UserName = txtUserName.Text;
            User.Password = txtPassword.Text;
            User.IsActive = (checkBox1.Checked ? 1 : 0);


            if (User.Save())
            {
                MessageBox.Show("Save User info is successfully", "Info", MessageBoxButtons.OK , MessageBoxIcon.Information);
                lblUserID.Text = User.UserID.ToString();
                return;
            }
            else
            {
                MessageBox.Show("Save User info is unsuccessfully", "Error", MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }

        }



        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClicked?.Invoke(this, EventArgs.Empty);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbFind_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
