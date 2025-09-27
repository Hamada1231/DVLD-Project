namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormManageLocalDrivingLicenseApplication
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemshowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemEditAppliction = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemCaneled = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemScheduleTests = new System.Windows.Forms.ToolStripMenuItem();
            this.visionTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.writtenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drivingTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemIssueDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemShowLicenseDetalis = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItemShowLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelRecords = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.buttonAddLocal = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBoxFilter = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.GridColor = System.Drawing.Color.Black;
            this.dataGridView1.Location = new System.Drawing.Point(13, 376);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1084, 347);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.DoubleClick += new System.EventHandler(this.dataGridView1_DoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemshowDetails,
            this.toolStripSeparator1,
            this.toolStripMenuItemDelete,
            this.toolStripMenuItemEditAppliction,
            this.toolStripMenuItemCaneled,
            this.toolStripSeparator2,
            this.toolStripMenuItemScheduleTests,
            this.toolStripSeparator3,
            this.toolStripMenuItemIssueDrivingLicense,
            this.toolStripSeparator4,
            this.toolStripMenuItemShowLicenseDetalis,
            this.toolStripSeparator5,
            this.toolStripMenuItemShowLicensesHistory,
            this.toolStripSeparator6});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(353, 308);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // toolStripMenuItemshowDetails
            // 
            this.toolStripMenuItemshowDetails.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.id;
            this.toolStripMenuItemshowDetails.Name = "toolStripMenuItemshowDetails";
            this.toolStripMenuItemshowDetails.Size = new System.Drawing.Size(311, 30);
            this.toolStripMenuItemshowDetails.Text = "ShowApplictionDetails";
            this.toolStripMenuItemshowDetails.Click += new System.EventHandler(this.toolStripMenuItemshowDetails_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(308, 6);
            // 
            // toolStripMenuItemDelete
            // 
            this.toolStripMenuItemDelete.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.icons8_delete_94;
            this.toolStripMenuItemDelete.Name = "toolStripMenuItemDelete";
            this.toolStripMenuItemDelete.Size = new System.Drawing.Size(311, 30);
            this.toolStripMenuItemDelete.Text = "DeleteAppliction";
            this.toolStripMenuItemDelete.Click += new System.EventHandler(this.toolStripMenuItemDelete_Click);
            // 
            // toolStripMenuItemEditAppliction
            // 
            this.toolStripMenuItemEditAppliction.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItemEditAppliction.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.card_design;
            this.toolStripMenuItemEditAppliction.Name = "toolStripMenuItemEditAppliction";
            this.toolStripMenuItemEditAppliction.Size = new System.Drawing.Size(311, 30);
            this.toolStripMenuItemEditAppliction.Text = "EditAppliction";
            this.toolStripMenuItemEditAppliction.Click += new System.EventHandler(this.toolStripMenuItemEditApplication_Click);
            // 
            // toolStripMenuItemCaneled
            // 
            this.toolStripMenuItemCaneled.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.exam_fail;
            this.toolStripMenuItemCaneled.Name = "toolStripMenuItemCaneled";
            this.toolStripMenuItemCaneled.Size = new System.Drawing.Size(352, 30);
            this.toolStripMenuItemCaneled.Text = "CaneledAppliction";
            this.toolStripMenuItemCaneled.Click += new System.EventHandler(this.toolStripMenuItemCaneled_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(308, 6);
            // 
            // toolStripMenuItemScheduleTests
            // 
            this.toolStripMenuItemScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.visionTestToolStripMenuItem,
            this.writtenTestToolStripMenuItem,
            this.drivingTestToolStripMenuItem});
            this.toolStripMenuItemScheduleTests.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.list;
            this.toolStripMenuItemScheduleTests.Name = "toolStripMenuItemScheduleTests";
            this.toolStripMenuItemScheduleTests.Size = new System.Drawing.Size(352, 30);
            this.toolStripMenuItemScheduleTests.Text = "ScheduleTests";
            // 
            // visionTestToolStripMenuItem
            // 
            this.visionTestToolStripMenuItem.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.eye;
            this.visionTestToolStripMenuItem.Name = "visionTestToolStripMenuItem";
            this.visionTestToolStripMenuItem.Size = new System.Drawing.Size(287, 30);
            this.visionTestToolStripMenuItem.Text = "Schedule VisionTest";
            this.visionTestToolStripMenuItem.Click += new System.EventHandler(this.visionTestToolStripMenuItem_Click);
            // 
            // writtenTestToolStripMenuItem
            // 
            this.writtenTestToolStripMenuItem.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.test__2_;
            this.writtenTestToolStripMenuItem.Name = "writtenTestToolStripMenuItem";
            this.writtenTestToolStripMenuItem.Size = new System.Drawing.Size(287, 30);
            this.writtenTestToolStripMenuItem.Text = "Schedule WrittenTest";
            this.writtenTestToolStripMenuItem.Click += new System.EventHandler(this.writtenTestToolStripMenuItem_Click);
            // 
            // drivingTestToolStripMenuItem
            // 
            this.drivingTestToolStripMenuItem.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.car;
            this.drivingTestToolStripMenuItem.Name = "drivingTestToolStripMenuItem";
            this.drivingTestToolStripMenuItem.Size = new System.Drawing.Size(287, 30);
            this.drivingTestToolStripMenuItem.Text = "Schedule DrivingTest";
            this.drivingTestToolStripMenuItem.Click += new System.EventHandler(this.drivingTestToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(308, 6);
            // 
            // toolStripMenuItemIssueDrivingLicense
            // 
            this.toolStripMenuItemIssueDrivingLicense.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.card_design;
            this.toolStripMenuItemIssueDrivingLicense.Name = "toolStripMenuItemIssueDrivingLicense";
            this.toolStripMenuItemIssueDrivingLicense.Size = new System.Drawing.Size(352, 30);
            this.toolStripMenuItemIssueDrivingLicense.Text = "IssueDrivingLicense(FirstOne)";
            this.toolStripMenuItemIssueDrivingLicense.Click += new System.EventHandler(this.toolStripMenuItemIssueDrivingLicense_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(308, 6);
            // 
            // toolStripMenuItemShowLicenseDetalis
            // 
            this.toolStripMenuItemShowLicenseDetalis.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.card;
            this.toolStripMenuItemShowLicenseDetalis.Name = "toolStripMenuItemShowLicenseDetalis";
            this.toolStripMenuItemShowLicenseDetalis.Size = new System.Drawing.Size(352, 30);
            this.toolStripMenuItemShowLicenseDetalis.Text = "ShowLicenseDetails";
            this.toolStripMenuItemShowLicenseDetalis.Click += new System.EventHandler(this.toolStripMenuItemShowLicenseDetalis_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(308, 6);
            // 
            // toolStripMenuItemShowLicensesHistory
            // 
            this.toolStripMenuItemShowLicensesHistory.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.user_id;
            this.toolStripMenuItemShowLicensesHistory.Name = "toolStripMenuItemShowLicensesHistory";
            this.toolStripMenuItemShowLicensesHistory.Size = new System.Drawing.Size(311, 30);
            this.toolStripMenuItemShowLicensesHistory.Text = "ShowPersonLicensesHistory";
            this.toolStripMenuItemShowLicensesHistory.Click += new System.EventHandler(this.toolStripMenuItemShowLicensesHistory_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(308, 6);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(230, 241);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(641, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "Manage Local Driving License Applications";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 742);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "# Record";
            // 
            // labelRecords
            // 
            this.labelRecords.AutoSize = true;
            this.labelRecords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRecords.Location = new System.Drawing.Point(128, 742);
            this.labelRecords.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRecords.Name = "labelRecords";
            this.labelRecords.Size = new System.Drawing.Size(2, 27);
            this.labelRecords.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 330);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "Filter By :";
            // 
            // comboBoxFilter
            // 
            this.comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Items.AddRange(new object[] {
            "None",
            "L.D.ApplicationID",
            "National Num",
            "Full Name",
            "Status"});
            this.comboBoxFilter.Location = new System.Drawing.Point(159, 327);
            this.comboBoxFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(187, 30);
            this.comboBoxFilter.TabIndex = 9;
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilter_SelectedIndexChanged);
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Items.AddRange(new object[] {
            "New",
            "Canceled",
            "Completed"});
            this.comboBoxStatus.Location = new System.Drawing.Point(386, 327);
            this.comboBoxStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(186, 30);
            this.comboBoxStatus.TabIndex = 11;
            this.comboBoxStatus.SelectedIndexChanged += new System.EventHandler(this.comboBoxStatus_SelectedIndexChanged);
            // 
            // buttonAddLocal
            // 
            this.buttonAddLocal.BackColor = System.Drawing.Color.White;
            this.buttonAddLocal.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.document;
            this.buttonAddLocal.Location = new System.Drawing.Point(1020, 291);
            this.buttonAddLocal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonAddLocal.Name = "buttonAddLocal";
            this.buttonAddLocal.Size = new System.Drawing.Size(77, 77);
            this.buttonAddLocal.TabIndex = 7;
            this.buttonAddLocal.UseVisualStyleBackColor = false;
            this.buttonAddLocal.Click += new System.EventHandler(this.buttonAddLocal_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.home;
            this.pictureBox2.Location = new System.Drawing.Point(642, 73);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(66, 72);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.account_settings__1_;
            this.pictureBox1.Location = new System.Drawing.Point(434, 13);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(216, 208);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(931, 742);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(166, 51);
            this.button1.TabIndex = 1;
            this.button1.Text = "Close";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBoxFilter
            // 
            this.textBoxFilter.Location = new System.Drawing.Point(386, 328);
            this.textBoxFilter.Name = "textBoxFilter";
            this.textBoxFilter.Size = new System.Drawing.Size(193, 28);
            this.textBoxFilter.TabIndex = 12;
            this.textBoxFilter.TextChanged += new System.EventHandler(this.textBoxFilter_TextChanged);
            this.textBoxFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFilter_KeyPress);
            // 
            // FormManageLocalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1118, 804);
            this.Controls.Add(this.textBoxFilter);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.comboBoxFilter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonAddLocal);
            this.Controls.Add(this.labelRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormManageLocalDrivingLicenseApplication";
            this.Text = "FormManageLocalDrivingLicenseApplication";
            this.Load += new System.EventHandler(this.FormManageLocalDrivingLicenseApplication_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelRecords;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button buttonAddLocal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemEditAppliction;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemshowDetails;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDelete;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemCaneled;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemScheduleTests;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemIssueDrivingLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemShowLicenseDetalis;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemShowLicensesHistory;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem visionTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem writtenTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drivingTestToolStripMenuItem;
        private System.Windows.Forms.TextBox textBoxFilter;
    }
}