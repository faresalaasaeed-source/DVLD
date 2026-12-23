namespace DVLD
{
    partial class AddEditUser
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
            this.addEditUserControl1 = new DVLD.AddEditUserControl();
            this.SuspendLayout();
            // 
            // addEditUserControl1
            // 
            this.addEditUserControl1.Location = new System.Drawing.Point(-2, 6);
            this.addEditUserControl1.Name = "addEditUserControl1";
            this.addEditUserControl1.Size = new System.Drawing.Size(1091, 733);
            this.addEditUserControl1.TabIndex = 0;
            // 
            // AddEditUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 751);
            this.Controls.Add(this.addEditUserControl1);
            this.Name = "AddEditUser";
            this.Text = "AddEditUser";
            this.Load += new System.EventHandler(this.AddEditUser_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AddEditUserControl addEditUserControl1;
    }
}