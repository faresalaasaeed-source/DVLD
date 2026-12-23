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
    public partial class ChangePassword : Form
    {
        clsUsersManagementBusiness User;
        int UserID = -1;
        public ChangePassword(int UserID)
        {
            InitializeComponent();
            this.UserID = UserID;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChangePassword_Load(object sender, EventArgs e)
        {
            User = clsUsersManagementBusiness.FindUserByUserID(UserID);
            if (User == null)
            {
                MessageBox.Show("User not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            showUserInfoControl1.UserID = User.UserID;
            showUserInfoControl1.Refresh();
            



        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is required");
                e.Cancel = true;
            }
            else if (txtCurrentPassword.Text != User.Password)
            {
                errorProvider1.SetError(txtCurrentPassword, "Current password is incorrect");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
            }
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword, "New password is required");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNewPassword, "");
            }
        }

        private void txtConfirmNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmNewPassword.Text))
            {
                errorProvider1.SetError(txtConfirmNewPassword, "Confirm new password is required");
                e.Cancel = true;
            }
            else if (txtConfirmNewPassword.Text != txtNewPassword.Text)
            {
                errorProvider1.SetError(txtConfirmNewPassword, "Passwords do not match");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtConfirmNewPassword, "");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            User.Password = txtNewPassword.Text;
            if (User.Save())
            {
                MessageBox.Show("Password changed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Password could not be changed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
