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
    public partial class TestsManagement : Form
    {
        public TestsManagement()
        {
            InitializeComponent();
        }

        private void TestsManagement_Load(object sender, EventArgs e)
        {
            dgvTest.DataSource = clsManageTestTypesBusiness.GetTests();
            dgvTest.Columns["TestTypeTitle"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvTest.Columns["TestTypeDescription"].Width = 200;
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditTestType frmEditTest = new EditTestType(Convert.ToInt32(dgvTest.CurrentRow.Cells["TestTypeID"].Value));
            frmEditTest.ShowDialog();
            dgvTest.DataSource = clsManageTestTypesBusiness.GetTests();
        }
    }
}
