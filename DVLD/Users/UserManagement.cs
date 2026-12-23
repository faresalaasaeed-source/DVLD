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
    public partial class UserManagement : Form
    {
        public UserManagement()
        {
            InitializeComponent();
        }

        private void _RefreshUsers()
        {
            dgvUsers.DataSource = clsUsersManagementBusiness.GetUsers();
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void UserManagement_Load(object sender, EventArgs e)
        {

            cbFilter.SelectedIndex = 0;
            txtFilter.Enabled = false;

            _RefreshUsers();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditUser frmAddEditUser = new AddEditUser();
            frmAddEditUser.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditUser frmAddEditUser = new AddEditUser(int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString()));
            frmAddEditUser.ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _RefreshUsers();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowUserInfo frmShowUserInfo = new ShowUserInfo(int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString()));
            frmShowUserInfo.ShowDialog();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (clsUsersManagementBusiness.DeleteUser(int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString())))
            {
                MessageBox.Show("User deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshUsers();
            }
            else
            {
                MessageBox.Show("User not found or could not be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ChangePassword frmChangePassword = new ChangePassword(int.Parse(dgvUsers.CurrentRow.Cells["UserID"].Value.ToString()));
            frmChangePassword.ShowDialog();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedItem == "UserID")
            {
                if (!string.IsNullOrWhiteSpace(txtFilter.Text))
                {
                    dgvUsers.DataSource = clsUsersManagementBusiness.GetUsersByUserID(int.Parse(txtFilter.Text));
                }
                else
                {
                    dgvUsers.DataSource = clsUsersManagementBusiness.GetUsers();
                }
            }
            else if (cbFilter.SelectedItem == "UserName")
            {
                dgvUsers.DataSource = clsUsersManagementBusiness.GetUsersByUserName(txtFilter.Text);
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.SelectedItem == "UserID")
                txtFilter.Enabled = true;
            else if (cbFilter.SelectedItem == "UserName")
                txtFilter.Enabled = true;
            else
            {
                txtFilter.Text = "";
                txtFilter.Enabled = false;
                dgvUsers.DataSource = clsUsersManagementBusiness.GetUsersByUserName(txtFilter.Text);
            }
        }
    }
}
