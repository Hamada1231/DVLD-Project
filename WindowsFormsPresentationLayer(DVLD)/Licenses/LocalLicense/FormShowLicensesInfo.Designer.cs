namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormShowLicensesInfo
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
            this.userControlLicenseInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlLicenseInfo();
            this.SuspendLayout();
            // 
            // userControlLicenseInfo1
            // 
            this.userControlLicenseInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControlLicenseInfo1.Location = new System.Drawing.Point(0, 0);
            this.userControlLicenseInfo1.Name = "userControlLicenseInfo1";
            this.userControlLicenseInfo1.Size = new System.Drawing.Size(1459, 554);
            this.userControlLicenseInfo1.TabIndex = 0;
            // 
            // FormShowLicensesInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1459, 554);
            this.Controls.Add(this.userControlLicenseInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormShowLicensesInfo";
            this.Text = "FormShowLicensesInfo";
            this.Load += new System.EventHandler(this.FormShowLicensesInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private UserControlLicenseInfo userControlLicenseInfo1;
    }
}