namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormDetainLicense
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
            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonDetain = new System.Windows.Forms.Button();
            this.linkLabelShowHistoylicense = new System.Windows.Forms.LinkLabel();
            this.linkLabelShowLicense = new System.Windows.Forms.LinkLabel();
            this.groupBoXDetain = new System.Windows.Forms.GroupBox();
            this.textBoxFees = new System.Windows.Forms.TextBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.labelUser = new System.Windows.Forms.Label();
            this.labelDetainDate = new System.Windows.Forms.Label();
            this.labelLicenseID = new System.Windows.Forms.Label();
            this.labelDetainID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userControlLicenseInfoWithFilter1 = new WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense.Controls.UserControlLicenseInfoWithFilter();
            this.groupBoXDetain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.Red;
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.buttonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonClose.Location = new System.Drawing.Point(1306, 819);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(146, 72);
            this.buttonClose.TabIndex = 25;
            this.buttonClose.Text = "Close";
            this.buttonClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonClose.UseVisualStyleBackColor = false;
            // 
            // buttonDetain
            // 
            this.buttonDetain.BackColor = System.Drawing.Color.Lime;
            this.buttonDetain.Enabled = false;
            this.buttonDetain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDetain.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.delete;
            this.buttonDetain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonDetain.Location = new System.Drawing.Point(1306, 734);
            this.buttonDetain.Name = "buttonDetain";
            this.buttonDetain.Size = new System.Drawing.Size(146, 72);
            this.buttonDetain.TabIndex = 24;
            this.buttonDetain.Text = "Detain";
            this.buttonDetain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonDetain.UseVisualStyleBackColor = false;
            this.buttonDetain.Click += new System.EventHandler(this.buttonDetain_Click);
            // 
            // linkLabelShowHistoylicense
            // 
            this.linkLabelShowHistoylicense.AutoSize = true;
            this.linkLabelShowHistoylicense.Enabled = false;
            this.linkLabelShowHistoylicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelShowHistoylicense.Location = new System.Drawing.Point(883, 855);
            this.linkLabelShowHistoylicense.Name = "linkLabelShowHistoylicense";
            this.linkLabelShowHistoylicense.Size = new System.Drawing.Size(192, 22);
            this.linkLabelShowHistoylicense.TabIndex = 22;
            this.linkLabelShowHistoylicense.TabStop = true;
            this.linkLabelShowHistoylicense.Text = "Show History Licenses";
            this.linkLabelShowHistoylicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelShowHistoylicense_LinkClicked);
            // 
            // linkLabelShowLicense
            // 
            this.linkLabelShowLicense.AutoSize = true;
            this.linkLabelShowLicense.Enabled = false;
            this.linkLabelShowLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelShowLicense.Location = new System.Drawing.Point(1110, 855);
            this.linkLabelShowLicense.Name = "linkLabelShowLicense";
            this.linkLabelShowLicense.Size = new System.Drawing.Size(156, 22);
            this.linkLabelShowLicense.TabIndex = 21;
            this.linkLabelShowLicense.TabStop = true;
            this.linkLabelShowLicense.Text = "Show License Info";
            this.linkLabelShowLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelShowLicense_LinkClicked);
            // 
            // groupBoXDetain
            // 
            this.groupBoXDetain.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBoXDetain.Controls.Add(this.textBoxFees);
            this.groupBoXDetain.Controls.Add(this.pictureBox6);
            this.groupBoXDetain.Controls.Add(this.pictureBox4);
            this.groupBoXDetain.Controls.Add(this.pictureBox1);
            this.groupBoXDetain.Controls.Add(this.pictureBox3);
            this.groupBoXDetain.Controls.Add(this.pictureBox2);
            this.groupBoXDetain.Controls.Add(this.labelUser);
            this.groupBoXDetain.Controls.Add(this.labelDetainDate);
            this.groupBoXDetain.Controls.Add(this.labelLicenseID);
            this.groupBoXDetain.Controls.Add(this.labelDetainID);
            this.groupBoXDetain.Controls.Add(this.label4);
            this.groupBoXDetain.Controls.Add(this.label6);
            this.groupBoXDetain.Controls.Add(this.label3);
            this.groupBoXDetain.Controls.Add(this.label2);
            this.groupBoXDetain.Controls.Add(this.label7);
            this.groupBoXDetain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoXDetain.Location = new System.Drawing.Point(3, 734);
            this.groupBoXDetain.Name = "groupBoXDetain";
            this.groupBoXDetain.Size = new System.Drawing.Size(874, 157);
            this.groupBoXDetain.TabIndex = 20;
            this.groupBoXDetain.TabStop = false;
            this.groupBoXDetain.Text = "Detained Information";
            this.groupBoXDetain.Enter += new System.EventHandler(this.groupBoXDetain_Enter);
            // 
            // textBoxFees
            // 
            this.textBoxFees.Location = new System.Drawing.Point(686, 30);
            this.textBoxFees.Name = "textBoxFees";
            this.textBoxFees.Size = new System.Drawing.Size(165, 28);
            this.textBoxFees.TabIndex = 23;
            this.textBoxFees.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFees_KeyPress);
            this.textBoxFees.Validated += new System.EventHandler(this.textBoxFees_Validated);
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.user_id;
            this.pictureBox6.Location = new System.Drawing.Point(454, 96);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(27, 29);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 22;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.home;
            this.pictureBox4.Location = new System.Drawing.Point(360, 30);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(27, 29);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 20;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.bills;
            this.pictureBox1.Location = new System.Drawing.Point(620, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.calendar_year;
            this.pictureBox3.Location = new System.Drawing.Point(127, 93);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(33, 29);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 18;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.nickname;
            this.pictureBox2.Location = new System.Drawing.Point(102, 30);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(27, 29);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // labelUser
            // 
            this.labelUser.AutoSize = true;
            this.labelUser.Location = new System.Drawing.Point(508, 99);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(0, 22);
            this.labelUser.TabIndex = 14;
            // 
            // labelDetainDate
            // 
            this.labelDetainDate.AutoSize = true;
            this.labelDetainDate.Location = new System.Drawing.Point(183, 96);
            this.labelDetainDate.Name = "labelDetainDate";
            this.labelDetainDate.Size = new System.Drawing.Size(0, 22);
            this.labelDetainDate.TabIndex = 11;
            // 
            // labelLicenseID
            // 
            this.labelLicenseID.AutoSize = true;
            this.labelLicenseID.ForeColor = System.Drawing.Color.Red;
            this.labelLicenseID.Location = new System.Drawing.Point(414, 33);
            this.labelLicenseID.Name = "labelLicenseID";
            this.labelLicenseID.Size = new System.Drawing.Size(50, 22);
            this.labelLicenseID.TabIndex = 9;
            this.labelLicenseID.Text = "????";
            // 
            // labelDetainID
            // 
            this.labelDetainID.AutoSize = true;
            this.labelDetainID.ForeColor = System.Drawing.Color.Red;
            this.labelDetainID.Location = new System.Drawing.Point(147, 33);
            this.labelDetainID.Name = "labelDetainID";
            this.labelDetainID.Size = new System.Drawing.Size(50, 22);
            this.labelDetainID.TabIndex = 8;
            this.labelDetainID.Text = "????";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(343, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 22);
            this.label4.TabIndex = 5;
            this.label4.Text = "CreatedBy :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(251, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 22);
            this.label6.TabIndex = 3;
            this.label6.Text = "LicenseID :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(518, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fine Fees :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Detain Date :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 33);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 22);
            this.label7.TabIndex = 0;
            this.label7.Text = "Detain ID :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(588, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 42);
            this.label1.TabIndex = 26;
            this.label1.Text = "Detain Licenses";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userControlLicenseInfoWithFilter1
            // 
            this.userControlLicenseInfoWithFilter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userControlLicenseInfoWithFilter1.FilterEnabled = true;
            this.userControlLicenseInfoWithFilter1.Location = new System.Drawing.Point(3, 68);
            this.userControlLicenseInfoWithFilter1.Name = "userControlLicenseInfoWithFilter1";
            this.userControlLicenseInfoWithFilter1.Size = new System.Drawing.Size(1462, 660);
            this.userControlLicenseInfoWithFilter1.TabIndex = 27;
            this.userControlLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.userControlLicenseInfoWithFilter1_OnLicenseSelected);
            // 
            // FormDetainLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1464, 895);
            this.Controls.Add(this.userControlLicenseInfoWithFilter1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonDetain);
            this.Controls.Add(this.linkLabelShowHistoylicense);
            this.Controls.Add(this.linkLabelShowLicense);
            this.Controls.Add(this.groupBoXDetain);
            this.KeyPreview = true;
            this.Name = "FormDetainLicense";
            this.Text = "FormDetainLicense";
            this.Load += new System.EventHandler(this.FormDetainLicense_Load);
            this.Shown += new System.EventHandler(this.FormDetainLicense_Shown);
            this.groupBoXDetain.ResumeLayout(false);
            this.groupBoXDetain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button buttonDetain;
        private System.Windows.Forms.LinkLabel linkLabelShowHistoylicense;
        private System.Windows.Forms.LinkLabel linkLabelShowLicense;
        private System.Windows.Forms.GroupBox groupBoXDetain;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.Label labelDetainDate;
        public System.Windows.Forms.Label labelLicenseID;
        public System.Windows.Forms.Label labelDetainID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
        private Licenses.LocalLicense.Controls.UserControlLicenseInfoWithFilter userControlLicenseInfoWithFilter1;
        private System.Windows.Forms.TextBox textBoxFees;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}