namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormIssueLicense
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonIssue = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.userControl_LocalDrivingApplicationInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControl_LocalDrivingApplicationInfo();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(182, 539);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(662, 123);
            this.textBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 539);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "Notes :";
            // 
            // buttonIssue
            // 
            this.buttonIssue.BackColor = System.Drawing.Color.Lime;
            this.buttonIssue.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonIssue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonIssue.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.document;
            this.buttonIssue.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonIssue.Location = new System.Drawing.Point(777, 714);
            this.buttonIssue.Name = "buttonIssue";
            this.buttonIssue.Size = new System.Drawing.Size(146, 74);
            this.buttonIssue.TabIndex = 4;
            this.buttonIssue.Text = "Issue";
            this.buttonIssue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonIssue.UseVisualStyleBackColor = false;
            this.buttonIssue.Click += new System.EventHandler(this.buttonIssue_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.Red;
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonClose.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.buttonClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonClose.Location = new System.Drawing.Point(564, 714);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(156, 74);
            this.buttonClose.TabIndex = 5;
            this.buttonClose.Text = "Close";
            this.buttonClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.button2_Click);
            // 
            // userControl_LocalDrivingApplicationInfo1
            // 
            this.userControl_LocalDrivingApplicationInfo1.BackColor = System.Drawing.Color.White;
            this.userControl_LocalDrivingApplicationInfo1.ForeColor = System.Drawing.Color.Black;
            this.userControl_LocalDrivingApplicationInfo1.Location = new System.Drawing.Point(-1, 12);
            this.userControl_LocalDrivingApplicationInfo1.Name = "userControl_LocalDrivingApplicationInfo1";
            this.userControl_LocalDrivingApplicationInfo1.Size = new System.Drawing.Size(945, 507);
            this.userControl_LocalDrivingApplicationInfo1.TabIndex = 6;
            // 
            // FormIssueLicense
            // 
            this.AcceptButton = this.buttonIssue;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(956, 811);
            this.Controls.Add(this.userControl_LocalDrivingApplicationInfo1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonIssue);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormIssueLicense";
            this.Text = "FormIssueLicense";
            this.Load += new System.EventHandler(this.FormIssueLicense_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonIssue;
        private System.Windows.Forms.Button buttonClose;
        private UserControl_LocalDrivingApplicationInfo userControl_LocalDrivingApplicationInfo1;
    }
}