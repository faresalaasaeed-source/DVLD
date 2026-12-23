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
    public partial class EditTestType : Form
    {
        public int TestTypeID = -1;
        clsManageTestTypesBusiness Test;

        public EditTestType(int TestID)
        {
            InitializeComponent();
            this.TestTypeID = TestID;

        }

        public void EditTestType_Load(object sender, EventArgs e)
        {
            if (clsManageTestTypesBusiness.IsExist(TestTypeID))
            {
                Test = clsManageTestTypesBusiness.FindTest(TestTypeID);

                lblTestID.Text = Test.TestTypeID.ToString();
                txtTestTitle.Text = Test.TestTitle;
                txtTestDescription.Text = Test.TestDescription;
                txtTestFees.Text = Test.TestFees.ToString();

            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Please correct the errors before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            Test.TestTitle = txtTestTitle.Text;
            Test.TestDescription = txtTestDescription.Text;
            Test.TestFees = Convert.ToInt32(txtTestFees.Text);

            if (Test.UpdateTest())
            {
                MessageBox.Show("Test Type Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to Update Test Type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void txtTestTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTestTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestTitle, "Test Title is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTestTitle, null);
            }
        }

        private void txtTestDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTestDescription.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestDescription, "Test Description is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTestDescription, null);
            }
        }

        private void txtTestFees_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTestFees.Text))
            {
                errorProvider1.SetError(txtTestFees, "Test Fees is required.");
            }
            else if (!int.TryParse(txtTestFees.Text, out _))
            {
                errorProvider1.SetError(txtTestFees, "Test Fees must be a valid integer.");
            }
            else
            {
                errorProvider1.SetError(txtTestFees, null);
            }
        }
    }
}
