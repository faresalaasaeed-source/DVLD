namespace DVLD
{
    partial class AddTest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.addTestControl1 = new DVLD.AddTestControl();
            this.SuspendLayout();
            // 
            // addTestControl1
            // 
            this.addTestControl1.LocalDrivingLicenseApplicationID = 0;
            this.addTestControl1.Location = new System.Drawing.Point(1, -5);
            this.addTestControl1.Name = "addTestControl1";
            this.addTestControl1.Size = new System.Drawing.Size(983, 866);
            this.addTestControl1.TabIndex = 0;
            // 
            // AddTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 863);
            this.Controls.Add(this.addTestControl1);
            this.Name = "AddTest";
            this.Text = "AddTest";
            this.Load += new System.EventHandler(this.AddTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AddTestControl addTestControl1;
    }
}