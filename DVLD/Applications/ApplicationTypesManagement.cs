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
    public partial class ApplicationTypesManagement : Form
    {
        public ApplicationTypesManagement()
        {
            InitializeComponent();
        }

        private void ApplicationTypes_Load(object sender, EventArgs e)
        {
            dgvShowApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvShowApplicationTypes.DataSource = clsApplicationTypesBusiness.GetApplicationTypes();
            
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditApplicationTypes frmEditApplication = new EditApplicationTypes(Convert.ToInt32(dgvShowApplicationTypes.CurrentRow.Cells[0].Value));
            frmEditApplication.ShowDialog();
            dgvShowApplicationTypes.DataSource = clsApplicationTypesBusiness.GetApplicationTypes();

        }
    }
}
