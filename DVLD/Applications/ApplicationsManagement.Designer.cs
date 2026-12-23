namespace DVLD
{
    partial class ApplicationsManagement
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
            this.components = new System.ComponentModel.Container();
            this.dgvLocalApplications = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsShowdetails = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsCancel = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsScheduleTests = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsWrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsPractecalTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsIssueFirstDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmsShowHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAddLocalDrivingLicenseApplication = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalApplications)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLocalApplications
            // 
            this.dgvLocalApplications.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocalApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalApplications.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvLocalApplications.Location = new System.Drawing.Point(0, 302);
            this.dgvLocalApplications.Name = "dgvLocalApplications";
            this.dgvLocalApplications.RowHeadersWidth = 51;
            this.dgvLocalApplications.RowTemplate.Height = 24;
            this.dgvLocalApplications.Size = new System.Drawing.Size(1391, 492);
            this.dgvLocalApplications.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsShowdetails,
            this.cmsEdit,
            this.cmsDelete,
            this.cmsCancel,
            this.cmsScheduleTests,
            this.cmsIssueFirstDrivingLicense,
            this.cmsShowLicense,
            this.cmsShowHistory});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(293, 224);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            this.contextMenuStrip1.Click += new System.EventHandler(this.contextMenuStrip1_Click);
            // 
            // cmsShowdetails
            // 
            this.cmsShowdetails.Name = "cmsShowdetails";
            this.cmsShowdetails.Size = new System.Drawing.Size(292, 24);
            this.cmsShowdetails.Text = "Show Details";
            // 
            // cmsEdit
            // 
            this.cmsEdit.Name = "cmsEdit";
            this.cmsEdit.Size = new System.Drawing.Size(292, 24);
            this.cmsEdit.Text = "Edit";
            // 
            // cmsDelete
            // 
            this.cmsDelete.Name = "cmsDelete";
            this.cmsDelete.Size = new System.Drawing.Size(292, 24);
            this.cmsDelete.Text = "Delete";
            this.cmsDelete.Click += new System.EventHandler(this.cmsDelete_Click);
            // 
            // cmsCancel
            // 
            this.cmsCancel.Name = "cmsCancel";
            this.cmsCancel.Size = new System.Drawing.Size(292, 24);
            this.cmsCancel.Text = "Canceled";
            this.cmsCancel.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // cmsScheduleTests
            // 
            this.cmsScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsVisionTest,
            this.cmsWrittenTest,
            this.cmsPractecalTest});
            this.cmsScheduleTests.Name = "cmsScheduleTests";
            this.cmsScheduleTests.Size = new System.Drawing.Size(292, 24);
            this.cmsScheduleTests.Text = "Schedule Tests";
            this.cmsScheduleTests.Click += new System.EventHandler(this.sToolStripMenuItem_Click);
            // 
            // cmsVisionTest
            // 
            this.cmsVisionTest.Name = "cmsVisionTest";
            this.cmsVisionTest.Size = new System.Drawing.Size(182, 26);
            this.cmsVisionTest.Text = "Vision Test";
            this.cmsVisionTest.Click += new System.EventHandler(this.scheduleToolStripMenuItem_Click);
            // 
            // cmsWrittenTest
            // 
            this.cmsWrittenTest.Name = "cmsWrittenTest";
            this.cmsWrittenTest.Size = new System.Drawing.Size(182, 26);
            this.cmsWrittenTest.Text = "Written Test";
            this.cmsWrittenTest.Click += new System.EventHandler(this.wrtToolStripMenuItem_Click);
            // 
            // cmsPractecalTest
            // 
            this.cmsPractecalTest.Name = "cmsPractecalTest";
            this.cmsPractecalTest.Size = new System.Drawing.Size(182, 26);
            this.cmsPractecalTest.Text = "Practecal Test";
            this.cmsPractecalTest.Click += new System.EventHandler(this.practeToolStripMenuItem_Click);
            // 
            // cmsIssueFirstDrivingLicense
            // 
            this.cmsIssueFirstDrivingLicense.Enabled = false;
            this.cmsIssueFirstDrivingLicense.Name = "cmsIssueFirstDrivingLicense";
            this.cmsIssueFirstDrivingLicense.Size = new System.Drawing.Size(292, 24);
            this.cmsIssueFirstDrivingLicense.Text = "Issue Driving License (First Time)";
            this.cmsIssueFirstDrivingLicense.Click += new System.EventHandler(this.issueDrivingLicenseFirstTimeToolStripMenuItem_Click);
            // 
            // cmsShowLicense
            // 
            this.cmsShowLicense.Enabled = false;
            this.cmsShowLicense.Name = "cmsShowLicense";
            this.cmsShowLicense.Size = new System.Drawing.Size(292, 24);
            this.cmsShowLicense.Text = "Show License";
            this.cmsShowLicense.Click += new System.EventHandler(this.cmsShowLicense_Click);
            // 
            // cbFilter
            // 
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "None",
            "L_D_L_ApplicationID",
            "NationalNo",
            "FullName"});
            this.cbFilter.Location = new System.Drawing.Point(162, 255);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(121, 24);
            this.cbFilter.TabIndex = 2;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 254);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Filtry By";
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(305, 257);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(192, 22);
            this.txtFilter.TabIndex = 4;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(440, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(434, 41);
            this.label2.TabIndex = 6;
            this.label2.Text = "Applications Management";
            // 
            // cmsShowHistory
            // 
            this.cmsShowHistory.Name = "cmsShowHistory";
            this.cmsShowHistory.Size = new System.Drawing.Size(292, 24);
            this.cmsShowHistory.Text = "Show License History";
            this.cmsShowHistory.Click += new System.EventHandler(this.cmsShowHistory_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackgroundImage = global::DVLD.Properties.Resources.refresh;
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRefresh.Location = new System.Drawing.Point(1145, 196);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 81);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::DVLD.Properties.Resources.Application;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(578, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(175, 129);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnAddLocalDrivingLicenseApplication
            // 
            this.btnAddLocalDrivingLicenseApplication.BackgroundImage = global::DVLD.Properties.Resources.Add_Application_License;
            this.btnAddLocalDrivingLicenseApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddLocalDrivingLicenseApplication.Location = new System.Drawing.Point(1272, 196);
            this.btnAddLocalDrivingLicenseApplication.Name = "btnAddLocalDrivingLicenseApplication";
            this.btnAddLocalDrivingLicenseApplication.Size = new System.Drawing.Size(95, 81);
            this.btnAddLocalDrivingLicenseApplication.TabIndex = 1;
            this.btnAddLocalDrivingLicenseApplication.UseVisualStyleBackColor = true;
            this.btnAddLocalDrivingLicenseApplication.Click += new System.EventHandler(this.btnAddLocalDrivingLicenseApplication_Click);
            // 
            // ApplicationsManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1393, 795);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.btnAddLocalDrivingLicenseApplication);
            this.Controls.Add(this.dgvLocalApplications);
            this.Name = "ApplicationsManagement";
            this.Text = "ApplicationsManagement";
            this.Load += new System.EventHandler(this.ApplicationsManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalApplications)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLocalApplications;
        private System.Windows.Forms.Button btnAddLocalDrivingLicenseApplication;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cmsShowdetails;
        private System.Windows.Forms.ToolStripMenuItem cmsEdit;
        private System.Windows.Forms.ToolStripMenuItem cmsCancel;
        private System.Windows.Forms.ToolStripMenuItem cmsScheduleTests;
        private System.Windows.Forms.ToolStripMenuItem cmsVisionTest;
        private System.Windows.Forms.ToolStripMenuItem cmsWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem cmsPractecalTest;
        private System.Windows.Forms.ToolStripMenuItem cmsIssueFirstDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem cmsShowLicense;
        private System.Windows.Forms.ToolStripMenuItem cmsDelete;
        private System.Windows.Forms.ToolStripMenuItem cmsShowHistory;
    }
}