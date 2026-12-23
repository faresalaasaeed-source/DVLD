namespace DVLD
{
    partial class ShowLicenseInfo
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
            this.showLicenseInfoControl1 = new DVLD.ShowLicenseInfoControl();
            this.SuspendLayout();
            // 
            // showLicenseInfoControl1
            // 
            this.showLicenseInfoControl1.Location = new System.Drawing.Point(-7, -3);
            this.showLicenseInfoControl1.Name = "showLicenseInfoControl1";
            this.showLicenseInfoControl1.Size = new System.Drawing.Size(1051, 515);
            this.showLicenseInfoControl1.TabIndex = 0;
            // 
            // ShowLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 507);
            this.Controls.Add(this.showLicenseInfoControl1);
            this.Name = "ShowLicenseInfo";
            this.Text = "ShowLicenseInfo";
            this.Load += new System.EventHandler(this.ShowLicenseInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ShowLicenseInfoControl showLicenseInfoControl1;
    }
}