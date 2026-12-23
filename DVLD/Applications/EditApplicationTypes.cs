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
    public partial class EditApplicationTypes : Form
    {
        clsApplicationTypesBusiness Application;
        int ApplicationID = -1;
        public EditApplicationTypes(int ApplicationID)
        {
            InitializeComponent();
            this.ApplicationID = ApplicationID;
        }

        private void EditApplicationTypes_Load(object sender, EventArgs e)
        {
            if (ApplicationID > 0)
            {
                Application = clsApplicationTypesBusiness.FindApplicationType(ApplicationID);

                if(Application != null)
                {
                    lblApplicationID.Text = ApplicationID.ToString();
                    txtApplicationTitle.Text = Application.ApplicationTypeTitle.ToString();
                    txtApplicationFees.Text = Application.ApplicationTypeFees.ToString();
                }

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(Application != null)
            {
                Application.ApplicationTypeTitle = txtApplicationTitle.Text;
                Application.ApplicationTypeFees = Convert.ToInt32(txtApplicationFees.Text);
                if(Application.UpdateApplication())
                {
                    MessageBox.Show("Application Type Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to Update Application Type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtApplicationTitle_Validating(object sender, CancelEventArgs e)
        {
            if(Application != null)
            {
                if(string.IsNullOrWhiteSpace(txtApplicationTitle.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtApplicationTitle, "Application Title is required");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtApplicationTitle, null);
                }
            }
        }

        private void txtApplicationFees_Validating(object sender, CancelEventArgs e)
        {
            if(Application != null)
            {
                if(string.IsNullOrWhiteSpace(txtApplicationFees.Text) || !int.TryParse(txtApplicationFees.Text, out int fees) || fees < 0)
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtApplicationFees, "Valid Application Fees is required");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtApplicationFees, null);
                }
            }
        }
    }
}
