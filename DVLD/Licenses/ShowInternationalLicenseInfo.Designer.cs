namespace DVLD
{
    partial class ShowInternationalLicenseInfo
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
            this.showInternationalLicenseControl1 = new DVLD.ShowInternationalLicenseControl();
            this.SuspendLayout();
            // 
            // showInternationalLicenseControl1
            // 
            this.showInternationalLicenseControl1.Location = new System.Drawing.Point(-4, -2);
            this.showInternationalLicenseControl1.Name = "showInternationalLicenseControl1";
            this.showInternationalLicenseControl1.Size = new System.Drawing.Size(1040, 478);
            this.showInternationalLicenseControl1.TabIndex = 0;
            // 
            // ShowInternationalLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 479);
            this.Controls.Add(this.showInternationalLicenseControl1);
            this.Name = "ShowInternationalLicenseInfo";
            this.Text = "ShowInternationalLicenseInfo";
            this.Load += new System.EventHandler(this.ShowInternationalLicenseInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ShowInternationalLicenseControl showInternationalLicenseControl1;
    }
}