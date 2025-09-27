namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class UserControlAddApplication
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonAddPerson = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.maskedTextBoxFilter = new System.Windows.Forms.MaskedTextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.userControlPersonInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlPersonInfo();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.buttonAddPerson);
            this.groupBox1.Controls.Add(this.buttonSearch);
            this.groupBox1.Controls.Add(this.maskedTextBoxFilter);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(31, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(779, 64);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter :";
            // 
            // buttonAddPerson
            // 
            this.buttonAddPerson.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.invite_friends__5_;
            this.buttonAddPerson.Location = new System.Drawing.Point(579, 26);
            this.buttonAddPerson.Name = "buttonAddPerson";
            this.buttonAddPerson.Size = new System.Drawing.Size(32, 28);
            this.buttonAddPerson.TabIndex = 4;
            this.buttonAddPerson.UseVisualStyleBackColor = true;
            this.buttonAddPerson.Click += new System.EventHandler(this.buttonAddPerson_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.search;
            this.buttonSearch.Location = new System.Drawing.Point(530, 26);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(32, 28);
            this.buttonSearch.TabIndex = 3;
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // maskedTextBoxFilter
            // 
            this.maskedTextBoxFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedTextBoxFilter.Location = new System.Drawing.Point(309, 27);
            this.maskedTextBoxFilter.Mask = "0000000000000000000000000000";
            this.maskedTextBoxFilter.Name = "maskedTextBoxFilter";
            this.maskedTextBoxFilter.Size = new System.Drawing.Size(186, 27);
            this.maskedTextBoxFilter.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "PersonID",
            "NationalNo"});
            this.comboBox1.Location = new System.Drawing.Point(116, 26);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(174, 28);
            this.comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Filter By :";
            // 
            // userControlPersonInfo1
            // 
            this.userControlPersonInfo1.BackColor = System.Drawing.Color.White;
            this.userControlPersonInfo1.Location = new System.Drawing.Point(9, 93);
            this.userControlPersonInfo1.Name = "userControlPersonInfo1";
            this.userControlPersonInfo1.Size = new System.Drawing.Size(840, 550);
            this.userControlPersonInfo1.TabIndex = 2;
            // 
            // UserControlAddApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.userControlPersonInfo1);
            this.Controls.Add(this.groupBox1);
            this.Name = "UserControlAddApplication";
            this.Size = new System.Drawing.Size(849, 661);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.MaskedTextBox maskedTextBoxFilter;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonAddPerson;
        private System.Windows.Forms.Button buttonSearch;
        public System.Windows.Forms.GroupBox groupBox1;
        private UserControlPersonInfo userControlPersonInfo1;
    }
}
