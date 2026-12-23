namespace DVLD
{
    partial class ShowUserInfo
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
            this.showUserInfoControl1 = new DVLD.ShowUserInfoControl();
            this.SuspendLayout();
            // 
            // showUserInfoControl1
            // 
            this.showUserInfoControl1.Location = new System.Drawing.Point(3, 12);
            this.showUserInfoControl1.Name = "showUserInfoControl1";
            this.showUserInfoControl1.Size = new System.Drawing.Size(1028, 508);
            this.showUserInfoControl1.TabIndex = 0;
            // 
            // ShowUserInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 529);
            this.Controls.Add(this.showUserInfoControl1);
            this.Name = "ShowUserInfo";
            this.Text = "ShowUserInfo";
            this.Load += new System.EventHandler(this.ShowUserInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ShowUserInfoControl showUserInfoControl1;
    }
}