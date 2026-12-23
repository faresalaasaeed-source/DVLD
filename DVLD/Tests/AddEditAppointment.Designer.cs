namespace DVLD
{
    partial class AddEditAppointment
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
            this.addAppointmentControl1 = new DVLD.AddEditAppointmentControl();
            this.SuspendLayout();
            // 
            // addAppointmentControl1
            // 
            this.addAppointmentControl1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.addAppointmentControl1.Location = new System.Drawing.Point(-2, 2);
            this.addAppointmentControl1.Name = "addAppointmentControl1";
            this.addAppointmentControl1.Size = new System.Drawing.Size(623, 798);
            this.addAppointmentControl1.TabIndex = 0;
            this.addAppointmentControl1.TestTypeID = DVLD_BusineesLayer.clsManageTestTypesBusiness.enTestType.VisionTest;
            this.addAppointmentControl1.Load += new System.EventHandler(this.addAppointmentControl1_Load);
            // 
            // AddEditAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 790);
            this.Controls.Add(this.addAppointmentControl1);
            this.Name = "AddEditAppointment";
            this.Text = "AddAppointment";
            this.Load += new System.EventHandler(this.AddEditAppointment_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AddEditAppointmentControl addAppointmentControl1;
    }
}