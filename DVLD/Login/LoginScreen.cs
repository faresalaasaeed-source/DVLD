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
    public partial class LoginScreen : Form
    {

        clsUsersManagementBusiness User;

        public LoginScreen()
        {
            InitializeComponent();
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                //e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Please enter a username.");
            }
            else
            {
                errorProvider1.SetError(txtUserName, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Please enter a password.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                return;
            }

            User = clsUsersManagementBusiness.FindUserByUserName(txtUserName.Text);

            if (User != null)
            {
                if (User.Password == txtPassword.Text)
                {
                    // Successful login
                    clsGlobalSettings.CurrentUser = User;
                    this.Hide();
                    MainForm mainForm = new MainForm();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    // Incorrect password
                    MessageBox.Show("Incorrect password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // User not found
                MessageBox.Show("User not found. Please check your username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
