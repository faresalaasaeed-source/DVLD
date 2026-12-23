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
    public partial class DetainLicense : Form
    {
        int _LicenseID;

        clsLicenseBusiness _License;
        clsDetainedLicensesBusiness _DetainedLicense;


        public DetainLicense()
        {
            InitializeComponent();
            filterLicenseInfoControl1.BackData += SetData;
        }

        private void DetainLicense_Load(object sender, EventArgs e)
        {
            btnDetain.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicensesHistory.Enabled = false;
            txtFindFees.Enabled = false;

            lblDetainDate.Text = DateTime.Now.ToString("dd/MM/yyyy");



        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void SetData(int LicenseID)
        {
            _LicenseID = LicenseID;

            _License = clsLicenseBusiness.Find(LicenseID);

            if (_License != null)
            {

                if(_License.IsActive)
                {

                    btnDetain.Enabled = true;
                    txtFindFees.Enabled=true;
                }
                else
                {
                    MessageBox.Show("This License ID Is not Active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                llShowLicensesHistory.Enabled = true;
                llShowLicenseInfo.Enabled = true;
                lblLicenseID.Text = _LicenseID.ToString();

            }
            else
            {
                MessageBox.Show("This License ID Is not Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseHistory frmLicensesHistory = new ShowLicenseHistory(_License.DriverID);
            frmLicensesHistory.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseInfo frmLicenseInfo = new ShowLicenseInfo(_LicenseID);
            frmLicenseInfo.ShowDialog();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtFindFees.Text) || Convert.ToInt32(txtFindFees.Text) <= 0)
            {
                MessageBox.Show("You must Enter Find Fees", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (clsDetainedLicensesBusiness.IsDetained(_LicenseID))
            {
                MessageBox.Show("This License already Detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            _DetainedLicense = new clsDetainedLicensesBusiness();

            _DetainedLicense.LicenseID = _LicenseID;
            _DetainedLicense.DetainDate = DateTime.Now;
            _DetainedLicense.FineFees = Convert.ToInt32(txtFindFees.Text);
            _DetainedLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            _DetainedLicense.IsReleased = false;

            if (_DetainedLicense.Save())
            {
                lblDetainID.Text = _DetainedLicense.DetainID.ToString();
                MessageBox.Show("Detain License is success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDetain.Enabled = false;
            }
            else
            {
                MessageBox.Show("Detain License is not success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void txtFindFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
