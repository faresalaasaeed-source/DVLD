namespace DVLD
{
    partial class AddEditPerson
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
            this.addEditPersonInfoControl1 = new DVLD.AddEditPersonInfoControl();
            this.SuspendLayout();
            // 
            // addEditPersonInfoControl1
            // 
            this.addEditPersonInfoControl1.Location = new System.Drawing.Point(1, 1);
            this.addEditPersonInfoControl1.Name = "addEditPersonInfoControl1";
            this.addEditPersonInfoControl1.Size = new System.Drawing.Size(939, 589);
            this.addEditPersonInfoControl1.TabIndex = 0;
            // 
            // AddEditPerson
            // 
            this.ClientSize = new System.Drawing.Size(936, 583);
            this.Controls.Add(this.addEditPersonInfoControl1);
            this.Name = "AddEditPerson";
            this.Load += new System.EventHandler(this.AddPerson_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private AddEditPersonInfoControl personInfo1;
        private AddEditPersonInfoControl addEditPersonInfoControl1;
    }
}