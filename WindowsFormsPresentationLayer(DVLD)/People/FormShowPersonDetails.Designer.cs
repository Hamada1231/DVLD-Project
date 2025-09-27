namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormShowPersonDetails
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
            this.userControlPersonInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlPersonInfo();
            this.buttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // userControlPersonInfo1
            // 
            this.userControlPersonInfo1.BackColor = System.Drawing.Color.White;
            this.userControlPersonInfo1.Location = new System.Drawing.Point(0, 0);
            this.userControlPersonInfo1.Name = "userControlPersonInfo1";
            this.userControlPersonInfo1.Size = new System.Drawing.Size(840, 571);
            this.userControlPersonInfo1.TabIndex = 0;
            // 
            // buttonClose
            // 
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClose.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.buttonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonClose.Location = new System.Drawing.Point(723, 577);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(117, 44);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "Close";
            this.buttonClose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // FormShowPersonDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(847, 641);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.userControlPersonInfo1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormShowPersonDetails";
            this.Text = "FormShowDetails";
            this.ResumeLayout(false);

        }

        #endregion

        private UserControlPersonInfo userControlPersonInfo1;
        private System.Windows.Forms.Button buttonClose;
    }
}