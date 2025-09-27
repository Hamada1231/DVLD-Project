namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormScheduleTest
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
            this.scheduleTest1 = new WindowsFormsPresentationLayer_DVLD_.Tests.TestTypes.ScheduleTest();
            this.SuspendLayout();
            // 
            // scheduleTest1
            // 
            this.scheduleTest1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleTest1.Location = new System.Drawing.Point(0, 0);
            this.scheduleTest1.Name = "scheduleTest1";
            this.scheduleTest1.Size = new System.Drawing.Size(767, 794);
            this.scheduleTest1.TabIndex = 0;
            this.scheduleTest1.TestType = ClassLibraryBusinessDataLAyer_DVLD.Project_.clsTestTypes.enTestType.VisionTest;
            this.scheduleTest1.Load += new System.EventHandler(this.scheduleTest1_Load);
            // 
            // FormScheduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(767, 794);
            this.Controls.Add(this.scheduleTest1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FormScheduleTest";
            this.Text = "FormTest";
            this.Load += new System.EventHandler(this.FormBookTestappointment_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Tests.TestTypes.ScheduleTest scheduleTest1;
    }
}