namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormUserInfo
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
            this.buttonClose = new System.Windows.Forms.Button();
            this.userControlUserInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlUserInfo();
            this.SuspendLayout();
            // 
            // buttonClose
            // 
            this.buttonClose.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.buttonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonClose.Location = new System.Drawing.Point(734, 708);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(110, 42);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "Close";
            this.buttonClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.button1_Click);
            // 
            // userControlUserInfo1
            // 
            this.userControlUserInfo1.BackColor = System.Drawing.Color.White;
            this.userControlUserInfo1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.userControlUserInfo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControlUserInfo1.Location = new System.Drawing.Point(0, 0);
            this.userControlUserInfo1.Name = "userControlUserInfo1";
            this.userControlUserInfo1.Size = new System.Drawing.Size(856, 762);
            this.userControlUserInfo1.TabIndex = 0;
            this.userControlUserInfo1.Load += new System.EventHandler(this.userControlUserInfo1_Load);
            // 
            // FormUserInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 762);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.userControlUserInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormUserInfo";
            this.Text = "FormUserInfo";
            this.ResumeLayout(false);

        }

        #endregion

        private UserControlUserInfo userControlUserInfo1;
        private System.Windows.Forms.Button buttonClose;
    }
}