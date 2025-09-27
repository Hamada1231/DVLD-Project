namespace WindowsFormsPresentationLayer_DVLD_.Applications.LocalDrivingLicesnseApplication
{
    partial class FormShowAppLocalDrivingLicensesInfo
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
            this.userControl_LocalDrivingApplicationInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControl_LocalDrivingApplicationInfo();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // userControl_LocalDrivingApplicationInfo1
            // 
            this.userControl_LocalDrivingApplicationInfo1.BackColor = System.Drawing.Color.White;
            this.userControl_LocalDrivingApplicationInfo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userControl_LocalDrivingApplicationInfo1.ForeColor = System.Drawing.Color.Black;
            this.userControl_LocalDrivingApplicationInfo1.Location = new System.Drawing.Point(14, 92);
            this.userControl_LocalDrivingApplicationInfo1.Name = "userControl_LocalDrivingApplicationInfo1";
            this.userControl_LocalDrivingApplicationInfo1.Size = new System.Drawing.Size(926, 595);
            this.userControl_LocalDrivingApplicationInfo1.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(794, 703);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 54);
            this.button1.TabIndex = 5;
            this.button1.Text = "Close";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(135, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(687, 48);
            this.label1.TabIndex = 4;
            this.label1.Text = "Local Driving License Applciation Info";
            // 
            // FormShowAppLocalDrivingLicensesInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(952, 769);
            this.Controls.Add(this.userControl_LocalDrivingApplicationInfo1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormShowAppLocalDrivingLicensesInfo";
            this.Text = "FormShowAppLocalDrivingLicensesInfo";
            this.Load += new System.EventHandler(this.FormShowAppLocalDrivingLicensesInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControl_LocalDrivingApplicationInfo userControl_LocalDrivingApplicationInfo1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
    }
}