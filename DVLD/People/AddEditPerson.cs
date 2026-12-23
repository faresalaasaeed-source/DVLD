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
    public partial class AddEditPerson : Form
    {
        private int _PersonID = -1;

        public AddEditPerson()
        {
            InitializeComponent();
        }

        public AddEditPerson(int PersonID)
        {
            InitializeComponent();
            this._PersonID = PersonID;
            addEditPersonInfoControl1.PersonID = _PersonID;
        }

        private void AddPerson_Load(object sender, EventArgs e)
        {
            addEditPersonInfoControl1.CancelClicked += CancelClicked;

            
        }


        private void CancelClicked(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
