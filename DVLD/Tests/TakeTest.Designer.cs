namespace DVLD
{
    partial class TakeTest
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
            this.takeTestControl1 = new DVLD.TakeTestControl();
            this.SuspendLayout();
            // 
            // takeTestControl1
            // 
            this.takeTestControl1.Location = new System.Drawing.Point(-2, 0);
            this.takeTestControl1.Name = "takeTestControl1";
            this.takeTestControl1.Size = new System.Drawing.Size(571, 790);
            this.takeTestControl1.TabIndex = 0;
            // 
            // TakeTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(558, 787);
            this.Controls.Add(this.takeTestControl1);
            this.Name = "TakeTest";
            this.Text = "TakeTestcs";
            this.Load += new System.EventHandler(this.TakeTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private TakeTestControl takeTestControl1;
    }
}