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
    public partial class ReplacementLicense : Form
    {

        int _LicenseID;

        clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication;

        clsLicenseBusiness OldLicense;
        clsLicenseBusiness NewLicense;



        public ReplacementLicense()
        {
            InitializeComponent();
            filterLicenseInfoControl1.BackData += SetData;      
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            lblApplicationFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReplacementForLost).ToString();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            lblApplicationFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReplacementForDamaged).ToString();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReplacementLicense_Load(object sender, EventArgs e)
        {
            llShowLicenseInfo.Visible = false;
            llShowLicensesHistory.Visible = false;
            btnSave.Enabled = false;

            rbDamaged.Checked = true;
            lblApplicationFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReplacementForDamaged).ToString();

            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");



        }

        private void SetData(int LicenseID)
        {
            _LicenseID = LicenseID;
            OldLicense = clsLicenseBusiness.Find(LicenseID);

            if (OldLicense != null)
            {
                if (OldLicense.IsActive)
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    MessageBox.Show("This License ID is not active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSave.Enabled = false;
                }
                llShowLicensesHistory.Visible = true;
                lblOldLicenseID.Text = OldLicense.LicenseID.ToString();
                
            }
            else
            {
                btnSave.Enabled = false;
                MessageBox.Show("This License ID is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplicationsBusiness();

            LocalDrivingLicenseApplication.Application.ApplicantPersonID = clsDriversBusiness.Find(OldLicense.DriverID).PersonID;
            LocalDrivingLicenseApplication.Application.ApplicationDate = DateTime.Now;
            if (rbDamaged.Checked)
            {
                LocalDrivingLicenseApplication.Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.ReplacementForDamaged;
                LocalDrivingLicenseApplication.Application.PaidFees = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReplacementForDamaged);
            }

            if (rbLost.Checked)
            {
                LocalDrivingLicenseApplication.Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.ReplacementForLost;
                LocalDrivingLicenseApplication.Application.PaidFees = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.ReplacementForLost);
            }
            LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
            LocalDrivingLicenseApplication.Application.LastStatusDate = DateTime.Now;
            LocalDrivingLicenseApplication.Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

            LocalDrivingLicenseApplication.LicenseClassID = OldLicense.LicenseClass;



            if (LocalDrivingLicenseApplication.Save())
            {

                NewLicense = new clsLicenseBusiness();

                NewLicense.ApplicationID = LocalDrivingLicenseApplication.Application.ApplicationID;
                NewLicense.DriverID = OldLicense.DriverID;
                NewLicense.LicenseClass = OldLicense.LicenseClass;
                NewLicense.IssueDate = OldLicense.IssueDate;
                NewLicense.Notes = OldLicense.Notes;
                NewLicense.PaidFees = clsLicenseClassesBusiness.Find(NewLicense.LicenseClass).ClassFees;
                NewLicense.IsActive = true;
                if(rbDamaged.Checked)
                    NewLicense.IssueReason =(int) clsLicenseBusiness.enIssueReason.ReplacementForDamaged;
                else if(rbLost.Checked)
                    NewLicense.IssueReason = (int)clsLicenseBusiness.enIssueReason.ReplacementForLost;
                NewLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                if (NewLicense.Save())
                {
                    OldLicense.IsActive = false;
                    OldLicense.Save();
                    MessageBox.Show("Replacement is success", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblApplicationID.Text = LocalDrivingLicenseApplication.Application.ApplicationID.ToString();
                    lblReplacedLicenseID.Text = NewLicense.LicenseID.ToString();

                    llShowLicenseInfo.Visible = true;

                    btnSave.Enabled = false;

                }
                else
                {
                    LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Cancel;
                    LocalDrivingLicenseApplication.Save();
                    MessageBox.Show("Error Replacement is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



            }
            else
            {
                MessageBox.Show("Error Replacement is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }










        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseHistory frmLicensesHistory = new ShowLicenseHistory(OldLicense.DriverID);
            frmLicensesHistory.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseInfo frmLicenseInfo = new ShowLicenseInfo(NewLicense.LicenseID);
            frmLicenseInfo.ShowDialog();
        }
    }
}
