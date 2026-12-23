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
    public partial class ReleaseDetainedLicenses : Form
    {

        int _LicenseID;

        clsLicenseBusiness _License;
        clsDetainedLicensesBusiness _Detained;

        public ReleaseDetainedLicenses()
        {
            InitializeComponent();
            filterLicenseInfoControl1.BackData += SetData;

        }
        
        private void SetData(int LicenseID)
        {
            _LicenseID = LicenseID;

            _License = clsLicenseBusiness.Find(_LicenseID);

            if (_License != null)
            {
                if (clsDetainedLicensesBusiness.IsDetained(LicenseID))
                {
                    _Detained = clsDetainedLicensesBusiness.FindByLicenseID(_LicenseID);

                    lblLicenseID.Text = LicenseID.ToString();
                    lblDetainedID.Text = _Detained.DetainID.ToString();
                    lblFindFees.Text = _Detained.FineFees.ToString();
                    lblTotalFees.Text = (Convert.ToInt32(lblFindFees.Text) + Convert.ToInt32(lblApplicationFees.Text)).ToString();

                    btnRelease.Enabled = true;
                    
                }
                else
                {
                    MessageBox.Show("This License ID is not Detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                llShowLicensesHistory.Enabled = true;
                llShowLicenseInfo.Enabled = true;
            }
            else
            {
                MessageBox.Show("This License ID is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }


        }


        private void ReleaseDetainedLicenses_Load(object sender, EventArgs e)
        {
            btnRelease.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicensesHistory.Enabled = false;

            lblApplicationFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReleaseDetained).ToString();



        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseInfo License = new ShowLicenseInfo(_LicenseID);
            License.Show();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseHistory Licenses = new ShowLicenseHistory(_License.DriverID);
            Licenses.Show();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {

            if (!clsDetainedLicensesBusiness.IsDetained(_LicenseID))
            {
                MessageBox.Show("This License is not detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            clsApplicationsBusiness Application = new clsApplicationsBusiness();

            Application.ApplicantPersonID = clsDriversBusiness.Find(_License.DriverID).PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.ReleaseDetained;
            Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReleaseDetained);
            Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;


            if (Application.Save())
            {

                _Detained.IsReleased = true;
                _Detained.ReleaseDate = DateTime.Now;
                _Detained.ReleasedByUserID = clsGlobalSettings.CurrentUser.UserID;
                _Detained.ReleaseApplicationID = Application.ApplicationID;

                if (_Detained.Save())
                {
                    lblApplicationID.Text = Application.ApplicationID.ToString();
                    MessageBox.Show("Release Detained License is success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnRelease.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Release Detained License is not success", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clsApplicationsBusiness.DeleteApplication(Application.ApplicationID);
                }




            }



        }
    }
}
