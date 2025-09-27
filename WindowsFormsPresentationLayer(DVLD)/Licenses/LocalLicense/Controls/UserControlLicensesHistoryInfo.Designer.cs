namespace WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense.Controls
{
    partial class UserControlLicensesHistoryInfo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageLocalLicenses = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.lbRecordLocalLicense = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dvLocalLicenses = new System.Windows.Forms.DataGridView();
            this.tabPageInternationalLicenses = new System.Windows.Forms.TabPage();
            this.labelinter = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbRecordInterlicense = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dvInterLicenses = new System.Windows.Forms.DataGridView();
            this.contextMenuStripLocal = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStripInternational = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseInfoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPageLocalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvLocalLicenses)).BeginInit();
            this.tabPageInternationalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvInterLicenses)).BeginInit();
            this.contextMenuStripLocal.SuspendLayout();
            this.contextMenuStripInternational.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageLocalLicenses);
            this.tabControl1.Controls.Add(this.tabPageInternationalLicenses);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(801, 290);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageLocalLicenses
            // 
            this.tabPageLocalLicenses.Controls.Add(this.label4);
            this.tabPageLocalLicenses.Controls.Add(this.lbRecordLocalLicense);
            this.tabPageLocalLicenses.Controls.Add(this.label1);
            this.tabPageLocalLicenses.Controls.Add(this.dvLocalLicenses);
            this.tabPageLocalLicenses.Location = new System.Drawing.Point(4, 31);
            this.tabPageLocalLicenses.Name = "tabPageLocalLicenses";
            this.tabPageLocalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLocalLicenses.Size = new System.Drawing.Size(793, 255);
            this.tabPageLocalLicenses.TabIndex = 0;
            this.tabPageLocalLicenses.Text = "Local Licneses";
            this.tabPageLocalLicenses.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 22);
            this.label4.TabIndex = 6;
            this.label4.Text = "Local Licenses :";
            // 
            // lbRecordLocalLicense
            // 
            this.lbRecordLocalLicense.AutoSize = true;
            this.lbRecordLocalLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRecordLocalLicense.Location = new System.Drawing.Point(105, 230);
            this.lbRecordLocalLicense.Name = "lbRecordLocalLicense";
            this.lbRecordLocalLicense.Size = new System.Drawing.Size(0, 22);
            this.lbRecordLocalLicense.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 230);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "# Record";
            // 
            // dvLocalLicenses
            // 
            this.dvLocalLicenses.AllowUserToAddRows = false;
            this.dvLocalLicenses.AllowUserToDeleteRows = false;
            this.dvLocalLicenses.AllowUserToOrderColumns = true;
            this.dvLocalLicenses.BackgroundColor = System.Drawing.Color.White;
            this.dvLocalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvLocalLicenses.ContextMenuStrip = this.contextMenuStripLocal;
            this.dvLocalLicenses.GridColor = System.Drawing.Color.Black;
            this.dvLocalLicenses.Location = new System.Drawing.Point(3, 44);
            this.dvLocalLicenses.Name = "dvLocalLicenses";
            this.dvLocalLicenses.ReadOnly = true;
            this.dvLocalLicenses.RowHeadersWidth = 51;
            this.dvLocalLicenses.RowTemplate.Height = 24;
            this.dvLocalLicenses.Size = new System.Drawing.Size(778, 173);
            this.dvLocalLicenses.TabIndex = 0;
            this.dvLocalLicenses.DoubleClick += new System.EventHandler(this.dvLocalLicenses_DoubleClick);
            // 
            // tabPageInternationalLicenses
            // 
            this.tabPageInternationalLicenses.Controls.Add(this.labelinter);
            this.tabPageInternationalLicenses.Controls.Add(this.label2);
            this.tabPageInternationalLicenses.Controls.Add(this.lbRecordInterlicense);
            this.tabPageInternationalLicenses.Controls.Add(this.label3);
            this.tabPageInternationalLicenses.Controls.Add(this.dvInterLicenses);
            this.tabPageInternationalLicenses.Location = new System.Drawing.Point(4, 31);
            this.tabPageInternationalLicenses.Name = "tabPageInternationalLicenses";
            this.tabPageInternationalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageInternationalLicenses.Size = new System.Drawing.Size(793, 255);
            this.tabPageInternationalLicenses.TabIndex = 1;
            this.tabPageInternationalLicenses.Text = "International Licenses";
            this.tabPageInternationalLicenses.UseVisualStyleBackColor = true;
            // 
            // labelinter
            // 
            this.labelinter.AutoSize = true;
            this.labelinter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelinter.Location = new System.Drawing.Point(106, 230);
            this.labelinter.Name = "labelinter";
            this.labelinter.Size = new System.Drawing.Size(0, 22);
            this.labelinter.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "International Licenses :";
            // 
            // lbRecordInterlicense
            // 
            this.lbRecordInterlicense.AutoSize = true;
            this.lbRecordInterlicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRecordInterlicense.Location = new System.Drawing.Point(-324, 132);
            this.lbRecordInterlicense.Name = "lbRecordInterlicense";
            this.lbRecordInterlicense.Size = new System.Drawing.Size(194, 22);
            this.lbRecordInterlicense.TabIndex = 5;
            this.lbRecordInterlicense.Text = "International Licenses :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "# Record";
            // 
            // dvInterLicenses
            // 
            this.dvInterLicenses.AllowUserToAddRows = false;
            this.dvInterLicenses.AllowUserToDeleteRows = false;
            this.dvInterLicenses.AllowUserToOrderColumns = true;
            this.dvInterLicenses.BackgroundColor = System.Drawing.Color.White;
            this.dvInterLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvInterLicenses.ContextMenuStrip = this.contextMenuStripInternational;
            this.dvInterLicenses.GridColor = System.Drawing.Color.Black;
            this.dvInterLicenses.Location = new System.Drawing.Point(3, 43);
            this.dvInterLicenses.Name = "dvInterLicenses";
            this.dvInterLicenses.ReadOnly = true;
            this.dvInterLicenses.RowHeadersWidth = 51;
            this.dvInterLicenses.RowTemplate.Height = 24;
            this.dvInterLicenses.Size = new System.Drawing.Size(784, 173);
            this.dvInterLicenses.TabIndex = 3;
            this.dvInterLicenses.DoubleClick += new System.EventHandler(this.dvInterLicenses_DoubleClick);
            // 
            // contextMenuStripLocal
            // 
            this.contextMenuStripLocal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStripLocal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripLocal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseInfoToolStripMenuItem});
            this.contextMenuStripLocal.Name = "contextMenuStripLocal";
            this.contextMenuStripLocal.Size = new System.Drawing.Size(231, 30);
            // 
            // contextMenuStripInternational
            // 
            this.contextMenuStripInternational.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripInternational.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseInfoToolStripMenuItem1});
            this.contextMenuStripInternational.Name = "contextMenuStripInternational";
            this.contextMenuStripInternational.Size = new System.Drawing.Size(230, 30);
            // 
            // showLicenseInfoToolStripMenuItem
            // 
            this.showLicenseInfoToolStripMenuItem.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.user_id;
            this.showLicenseInfoToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.showLicenseInfoToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.White;
            this.showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
            this.showLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(230, 26);
            this.showLicenseInfoToolStripMenuItem.Text = "Show License Info";
            this.showLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
            // 
            // showLicenseInfoToolStripMenuItem1
            // 
            this.showLicenseInfoToolStripMenuItem1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showLicenseInfoToolStripMenuItem1.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.world;
            this.showLicenseInfoToolStripMenuItem1.Name = "showLicenseInfoToolStripMenuItem1";
            this.showLicenseInfoToolStripMenuItem1.Size = new System.Drawing.Size(229, 26);
            this.showLicenseInfoToolStripMenuItem1.Text = "Show License Info";
            this.showLicenseInfoToolStripMenuItem1.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem1_Click);
            // 
            // UserControlLicensesHistoryInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Name = "UserControlLicensesHistoryInfo";
            this.Size = new System.Drawing.Size(808, 299);
            this.tabControl1.ResumeLayout(false);
            this.tabPageLocalLicenses.ResumeLayout(false);
            this.tabPageLocalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvLocalLicenses)).EndInit();
            this.tabPageInternationalLicenses.ResumeLayout(false);
            this.tabPageInternationalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvInterLicenses)).EndInit();
            this.contextMenuStripLocal.ResumeLayout(false);
            this.contextMenuStripInternational.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageLocalLicenses;
        private System.Windows.Forms.DataGridView dvLocalLicenses;
        private System.Windows.Forms.TabPage tabPageInternationalLicenses;
        private System.Windows.Forms.Label lbRecordLocalLicense;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbRecordInterlicense;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dvInterLicenses;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelinter;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripLocal;
        private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripInternational;
        private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem1;
    }
}
