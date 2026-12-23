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
    public partial class ShowPersonInfo : Form
    {
        int PersonID = -1;
        public ShowPersonInfo(int PersonID)
        {
            InitializeComponent();
            //this.PersonID = PersonID;
            showPersonInfoControl1._PersonID = PersonID;
        }

        private void showPersonInfoControl1_Load(object sender, EventArgs e)
        {

        }

        private void ShowPersonInfo_Load(object sender, EventArgs e)
        {
        }
    }
}
