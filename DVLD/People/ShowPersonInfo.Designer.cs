namespace DVLD
{
    partial class ShowPersonInfo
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
            this.showPersonInfoControl1 = new DVLD.ShowPersonInfoControl();
            this.SuspendLayout();
            // 
            // showPersonInfoControl1
            // 
            this.showPersonInfoControl1._PersonID = 0;
            this.showPersonInfoControl1.Location = new System.Drawing.Point(3, 1);
            this.showPersonInfoControl1.Name = "showPersonInfoControl1";
            this.showPersonInfoControl1.Size = new System.Drawing.Size(1010, 409);
            this.showPersonInfoControl1.TabIndex = 0;
            this.showPersonInfoControl1.Load += new System.EventHandler(this.showPersonInfoControl1_Load);
            // 
            // ShowPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1018, 410);
            this.Controls.Add(this.showPersonInfoControl1);
            this.Name = "ShowPersonInfo";
            this.Text = "ShowPersonInfo";
            this.Load += new System.EventHandler(this.ShowPersonInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ShowPersonInfoControl showPersonInfoControl1;
    }
}