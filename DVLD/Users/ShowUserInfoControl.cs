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
    public partial class ShowUserInfoControl : UserControl
    {

        public int UserID = -1;

        public ShowUserInfoControl()
        {
            InitializeComponent();
        }

        public void Refresh()
        {
            if (clsUsersManagementBusiness.IsExistByUserID(UserID))
            {

                clsUsersManagementBusiness User = clsUsersManagementBusiness.FindUserByUserID(UserID);

                if (User == null)
                {
                    MessageBox.Show("User not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                showPersonInfoControl1._PersonID = User.PersonID;
                showPersonInfoControl1.RefreshPersonInfo();

                lblUserID.Text = User.UserID.ToString();
                lblUserName.Text = User.UserName;
                lblIsActive.Text = (User.IsActive == 1) ? "Yes" : "No";
            }
        }


        private void ShowUserInfoControl_Load(object sender, EventArgs e)
        {
            Refresh();
        }

    }
}
