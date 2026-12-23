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
    public partial class ShowUserInfo : Form
    {
        public ShowUserInfo(int UserID)
        {
            InitializeComponent();
            showUserInfoControl1.UserID = UserID;
            showUserInfoControl1.Refresh();
        }

        private void ShowUserInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
