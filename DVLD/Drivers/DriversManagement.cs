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
    public partial class DriversManagement : Form
    {
        public DriversManagement()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedItem.ToString() == "DriverID")
            {
                if (!int.TryParse(txtFilter.Text, out int DriverID))
                {
                    _RefreshDrivers();
                    return;
                }

                dgvDrivers.DataSource = clsDriversBusiness.GetDriversByDriverID(DriverID);
            }
            else if (cbFilter.SelectedItem.ToString() == "PersonID")
            {
                if (!int.TryParse(txtFilter.Text, out int PersonID))
                {
                    _RefreshDrivers();
                    return;
                }

                dgvDrivers.DataSource = clsDriversBusiness.GetDriversByPersonID(PersonID);
            }
            else if (cbFilter.SelectedItem == "NationalNo")
            {
                dgvDrivers.DataSource = clsDriversBusiness.GetDriversByNationalNumber(txtFilter.Text);
            }
            else if (cbFilter.SelectedItem == "Name")
            {
                dgvDrivers.DataSource = clsDriversBusiness.GetDriversByFullName(txtFilter.Text);
            }
            else
            {
                dgvDrivers.DataSource = clsDriversBusiness.GetDrivers();
            }
        }

        private void _RefreshDrivers()
        {
            dgvDrivers.DataSource = clsDriversBusiness.GetDrivers();
            dgvDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DriversManagement_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            txtFilter.Enabled = false;


            _RefreshDrivers();


        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";

            if (cbFilter.SelectedIndex != 0)
            {
                txtFilter.Enabled = true;
            }

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (cbFilter.SelectedItem == "DriverID" || cbFilter.SelectedItem == "PersonID")
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }

            }
        }

    }
}
