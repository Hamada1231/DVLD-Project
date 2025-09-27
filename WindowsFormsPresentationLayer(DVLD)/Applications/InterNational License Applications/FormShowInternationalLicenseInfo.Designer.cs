namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormShowInternationalLicenseInfo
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.userControlInternationalLicenseInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlInternationalLicenseInfo();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.personal_card;
            this.pictureBox1.Location = new System.Drawing.Point(658, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(137, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(371, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(684, 44);
            this.label1.TabIndex = 1;
            this.label1.Text = "International Driving License Information";
            // 
            // userControlInternationalLicenseInfo1
            // 
            this.userControlInternationalLicenseInfo1.Location = new System.Drawing.Point(12, 171);
            this.userControlInternationalLicenseInfo1.Name = "userControlInternationalLicenseInfo1";
            this.userControlInternationalLicenseInfo1.Size = new System.Drawing.Size(1418, 558);
            this.userControlInternationalLicenseInfo1.TabIndex = 2;
            // 
            // FormShowInternationalLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1441, 741);
            this.Controls.Add(this.userControlInternationalLicenseInfo1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormShowInternationalLicenseInfo";
            this.Text = "FormShowInternationalLicenseInfo";
            this.Load += new System.EventHandler(this.FormShowInternationalLicenseInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private UserControlInternationalLicenseInfo userControlInternationalLicenseInfo1;
    }
}