namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class FormFindPerson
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
            this.userControlPersonWithFilter1 = new WindowsFormsPresentationLayer_DVLD_.UserControlPersonWithFilter();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonCLose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // userControlPersonWithFilter1
            // 
            this.userControlPersonWithFilter1.FilterEnabled = true;
            this.userControlPersonWithFilter1.Location = new System.Drawing.Point(56, 69);
            this.userControlPersonWithFilter1.Name = "userControlPersonWithFilter1";
            this.userControlPersonWithFilter1.ShowAddPerson = true;
            this.userControlPersonWithFilter1.Size = new System.Drawing.Size(842, 644);
            this.userControlPersonWithFilter1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(392, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Find Person";
            // 
            // buttonCLose
            // 
            this.buttonCLose.Location = new System.Drawing.Point(768, 720);
            this.buttonCLose.Name = "buttonCLose";
            this.buttonCLose.Size = new System.Drawing.Size(130, 42);
            this.buttonCLose.TabIndex = 2;
            this.buttonCLose.Text = "Close";
            this.buttonCLose.UseVisualStyleBackColor = true;
            this.buttonCLose.Click += new System.EventHandler(this.buttonCLose_Click);
            // 
            // FormFindPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(957, 774);
            this.Controls.Add(this.buttonCLose);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.userControlPersonWithFilter1);
            this.Name = "FormFindPerson";
            this.Text = "FormFindPerson";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControlPersonWithFilter userControlPersonWithFilter1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCLose;
    }
}