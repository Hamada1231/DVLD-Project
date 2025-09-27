namespace WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense
{
    partial class FormHistoryLicenses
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
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.showLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userControlLicensesHistoryInfo1 = new WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense.Controls.UserControlLicensesHistoryInfo();
            this.userControlPersonWithFilter1 = new WindowsFormsPresentationLayer_DVLD_.UserControlPersonWithFilter();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(1156, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 34);
            this.label1.TabIndex = 14;
            this.label1.Text = "License History";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(223, 82);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.driver;
            this.pictureBox1.Location = new System.Drawing.Point(1175, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(168, 123);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.close__3_;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(1543, 651);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 50);
            this.button1.TabIndex = 15;
            this.button1.Text = "Close";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // showLicenseToolStripMenuItem
            // 
            this.showLicenseToolStripMenuItem.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.card;
            this.showLicenseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            this.showLicenseToolStripMenuItem.Size = new System.Drawing.Size(222, 78);
            this.showLicenseToolStripMenuItem.Text = "Show License";
            // 
            // userControlLicensesHistoryInfo1
            // 
            this.userControlLicensesHistoryInfo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userControlLicensesHistoryInfo1.Location = new System.Drawing.Point(850, 346);
            this.userControlLicensesHistoryInfo1.Name = "userControlLicensesHistoryInfo1";
            this.userControlLicensesHistoryInfo1.Size = new System.Drawing.Size(816, 299);
            this.userControlLicensesHistoryInfo1.TabIndex = 12;
            // 
            // userControlPersonWithFilter1
            // 
            this.userControlPersonWithFilter1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userControlPersonWithFilter1.FilterEnabled = true;
            this.userControlPersonWithFilter1.Location = new System.Drawing.Point(2, 1);
            this.userControlPersonWithFilter1.Name = "userControlPersonWithFilter1";
            this.userControlPersonWithFilter1.ShowAddPerson = true;
            this.userControlPersonWithFilter1.Size = new System.Drawing.Size(842, 644);
            this.userControlPersonWithFilter1.TabIndex = 11;
            this.userControlPersonWithFilter1.OnPersonSelected += new System.Action<int>(this.userControlPersonWithFilter1_OnPersonSelected);
            // 
            // FormHistoryLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1680, 715);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.userControlLicensesHistoryInfo1);
            this.Controls.Add(this.userControlPersonWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormHistoryLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormHistoryLicenses";
            this.Load += new System.EventHandler(this.FormAllLicenses_Load);
            this.Shown += new System.EventHandler(this.FormHistoryLicenses_Shown);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem showLicenseToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button button1;
        private Controls.UserControlLicensesHistoryInfo userControlLicensesHistoryInfo1;
        private UserControlPersonWithFilter userControlPersonWithFilter1;
    }
}