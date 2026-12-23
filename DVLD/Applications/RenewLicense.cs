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
    public partial class RenewLicense : Form
    {
        clsLicenseBusiness OldLicense;
        clsLicenseBusiness NewLicense;
        clsLocalDrivingLicenseApplicationsBusiness LocalDrivingLicenseApplication;

        public RenewLicense()
        {
            InitializeComponent();
            filterLicenseInfoControl1.BackData += LoadData;
        }

        private void RenewLicense_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            lblIssueDate.Text = DateTime.Now.ToString("dd/MM/yyyy"); 
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblApplicationFees.Text = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.Renew).ToString();





        }


        private void LoadData(int LicenseID )
        {


            OldLicense = clsLicenseBusiness.Find(LicenseID);

            if(OldLicense.ExpirationDate > DateTime.Now)
            {
                MessageBox.Show("This License is not Expired", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (!OldLicense.IsActive)
                {
                    MessageBox.Show("This License is not Active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                

                btnSave.Enabled = true;

                lblOldLinceseID.Text = OldLicense.LicenseID.ToString();
                lblExpirationDate.Text = DateTime.Now.AddYears(clsLicenseClassesBusiness.Find(OldLicense.LicenseClass).DefaultValidityLength).ToString("dd/MM/yyyy");
                lblLicenseFees.Text = clsLicenseClassesBusiness.Find(OldLicense.LicenseClass).ClassFees.ToString();

                lblTotalFees.Text = (Convert.ToInt32(lblLicenseFees.Text) + Convert.ToInt32(lblApplicationFees.Text)) .ToString();

            }







        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (OldLicense != null)
            {
                LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplicationsBusiness();
                NewLicense = new clsLicenseBusiness();



                LocalDrivingLicenseApplication.Application.ApplicantPersonID = clsDriversBusiness.Find(OldLicense.DriverID).PersonID;
                LocalDrivingLicenseApplication.Application.ApplicationDate = DateTime.Now;
                LocalDrivingLicenseApplication.Application.ApplicationTypeID = (int)clsApplicationTypesBusiness.enApplicationType.Renew;
                LocalDrivingLicenseApplication.Application.ApplicationStatus = (int)clsApplicationsBusiness.enStatus.Compelet;
                LocalDrivingLicenseApplication.Application.LastStatusDate = DateTime.Now;
                LocalDrivingLicenseApplication.Application.PaidFees = clsApplicationTypesBusiness.GetFees((int)clsApplicationTypesBusiness.enApplicationType.Renew);
                LocalDrivingLicenseApplication.Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                LocalDrivingLicenseApplication.LicenseClassID = OldLicense.LicenseClass;


                if (LocalDrivingLicenseApplication.Save())
                {
                    NewLicense = new clsLicenseBusiness();





                    NewLicense.ApplicationID = LocalDrivingLicenseApplication.Application.ApplicationID;
                    NewLicense.DriverID = OldLicense.DriverID;
                    NewLicense.LicenseClass = OldLicense.LicenseClass;
                    NewLicense.IssueDate = DateTime.Now;
                    NewLicense.Notes = txtNotes.Text;
                    NewLicense.PaidFees = clsLicenseClassesBusiness.Find(OldLicense.LicenseClass).ClassFees;
                    NewLicense.IsActive = true;
                    NewLicense.IssueReason = (int)clsLicenseBusiness.enIssueReason.Renew;
                    NewLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
                                        
                    OldLicense.IsActive = false;

                    if (NewLicense.Save())
                    {
                        OldLicense.Save();

                        lblRenewedLicenseID.Text = NewLicense.LicenseID.ToString();
                        lblR_N_ApplicationID.Text = LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();

                        MessageBox.Show("Renew License is success", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        btnSave.Enabled = false;
                        llShowLicenseInfo.Visible = true;
                        llShowLicensesHistory.Visible = true;
                    }
                    else
                    {
                        clsLocalDrivingLicenseApplicationsBusiness.Delete(LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID);

                        MessageBox.Show("Renew License is not success", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }



                }
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseInfo frmLicenseInfo = new ShowLicenseInfo(NewLicense.LicenseID);
            frmLicenseInfo.ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowLicenseHistory frmLicensesHistory = new ShowLicenseHistory(NewLicense.DriverID);
            frmLicensesHistory.ShowDialog();
        }
    }
}
