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
    public partial class IssueInternationalLicense : Form
    {

        private int _LocalLicenseID;
        private clsLicenseBusiness _LocalLicense;

        private int _InternationalLicenseID;
        private clsInternationalLicensesBusiness _InternationalLicense;

        clsApplicationsBusiness Application;
        clsDriversBusiness Driver;
        public IssueInternationalLicense()
        {
            InitializeComponent();
            filterLicenseInfoControl1.BackData += SetData;

            _InternationalLicense = new clsInternationalLicensesBusiness();

        }


        private void IssueInternationalLicense_Load(object sender, EventArgs e)
        {
            btnIssue.Enabled = false;

            lblIssueDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString("dd/MM/yyyy");
            lblFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.International).ToString();

            llShowLicensesHistory.Visible = false;
            llShowInternationalLicense.Visible = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void SetData(int LocalLicenseID)
        {
            _LocalLicenseID = LocalLicenseID;
            _LocalLicense = clsLicenseBusiness.Find(LocalLicenseID);

            Application = new clsApplicationsBusiness();
            Driver = clsDriversBusiness.Find(_LocalLicense.DriverID);


            if (!clsLicenseBusiness.IsExist(_LocalLicenseID))
            {
                return;
            }

            if (clsInternationalLicensesBusiness.HasInternationalLicense(Driver.DriverID))
            {
                MessageBox.Show("Already this driver has an International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _LocalLicense = clsLicenseBusiness.Find(LocalLicenseID);

            if (_LocalLicense.LicenseClass != (int)clsLicenseClassesBusiness.enClasses.Class3)
            {
                MessageBox.Show("Sorry , International License is available for License class 3", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (clsInternationalLicensesBusiness.IsExistByLocalLicenseID(LocalLicenseID))
            {
                MessageBox.Show("Already This Local License Has an International License", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(_LocalLicense.IsActive && _LocalLicense.ExpirationDate > DateTime.Now))
            {
                MessageBox.Show("This Local License Is Expired or not active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLocalLicenseID.Text = _LocalLicenseID.ToString();
            btnIssue.Enabled = true;
            llShowLicensesHistory.Visible = true;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            if (clsInternationalLicensesBusiness.HasInternationalLicense(Driver.DriverID))
            {
                MessageBox.Show("Already this driver has an International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            _InternationalLicense = new clsInternationalLicensesBusiness();
            



            Application.ApplicantPersonID = Driver.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.International;
            Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.International);
            Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;


            if(Application.Save())
            {
                _InternationalLicense.ApplicationID = Application.ApplicationID;
                _InternationalLicense.DriverID = _LocalLicense.DriverID;
                _InternationalLicense.IssuedUsingLocalLicenseID = _LocalLicense.LicenseID;
                _InternationalLicense.IssueDate = DateTime.Now;
                _InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
                _InternationalLicense.IsActive = true;
                _InternationalLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                if (_InternationalLicense.Save())
                {
                    llShowInternationalLicense.Visible = true;
                    lblInternationalID.Text = _InternationalLicense.InternationalLicenseID.ToString();
                    MessageBox.Show("Issue International License is success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                else
                {
                    MessageBox.Show("Issue International License is unsuccess", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clsApplicationsBusiness.DeleteApplication(Application.ApplicationID);
                }


            }
            else
            {
                MessageBox.Show("Error , Can not Create ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseHistory LicenseHistory = new ShowLicenseHistory(Driver.DriverID);
            LicenseHistory.ShowDialog();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowInternationalLicenseInfo ShowLicense = new ShowInternationalLicenseInfo(_InternationalLicenseID);
            ShowLicense.ShowDialog();
        }
    }
}
