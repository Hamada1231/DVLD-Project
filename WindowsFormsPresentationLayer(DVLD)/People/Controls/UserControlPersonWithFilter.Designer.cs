namespace WindowsFormsPresentationLayer_DVLD_
{
    partial class UserControlPersonWithFilter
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
            this.userControlPersonInfo1 = new WindowsFormsPresentationLayer_DVLD_.UserControlPersonInfo();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.buttonAddNewPerson = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.textBoxFilter = new System.Windows.Forms.TextBox();
            this.labelFilter = new System.Windows.Forms.Label();
            this.comboBoxFilter = new System.Windows.Forms.ComboBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBoxFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // userControlPersonInfo1
            // 
            this.userControlPersonInfo1.BackColor = System.Drawing.Color.White;
            this.userControlPersonInfo1.Location = new System.Drawing.Point(-1, 87);
            this.userControlPersonInfo1.Name = "userControlPersonInfo1";
            this.userControlPersonInfo1.Size = new System.Drawing.Size(840, 550);
            this.userControlPersonInfo1.TabIndex = 0;
            this.userControlPersonInfo1.Load += new System.EventHandler(this.userControlPersonInfo1_Load);
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.Controls.Add(this.buttonAddNewPerson);
            this.groupBoxFilter.Controls.Add(this.buttonSearch);
            this.groupBoxFilter.Controls.Add(this.textBoxFilter);
            this.groupBoxFilter.Controls.Add(this.labelFilter);
            this.groupBoxFilter.Controls.Add(this.comboBoxFilter);
            this.groupBoxFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxFilter.ForeColor = System.Drawing.Color.Black;
            this.groupBoxFilter.Location = new System.Drawing.Point(1, 3);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(839, 78);
            this.groupBoxFilter.TabIndex = 1;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Filter Person";
            // 
            // buttonAddNewPerson
            // 
            this.buttonAddNewPerson.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.invite_friends__5_;
            this.buttonAddNewPerson.Location = new System.Drawing.Point(634, 35);
            this.buttonAddNewPerson.Name = "buttonAddNewPerson";
            this.buttonAddNewPerson.Size = new System.Drawing.Size(39, 35);
            this.buttonAddNewPerson.TabIndex = 4;
            this.buttonAddNewPerson.UseVisualStyleBackColor = true;
            this.buttonAddNewPerson.Click += new System.EventHandler(this.buttonAddNewPerson_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Image = global::WindowsFormsPresentationLayer_DVLD_.Properties.Resources.search;
            this.buttonSearch.Location = new System.Drawing.Point(572, 35);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(39, 35);
            this.buttonSearch.TabIndex = 3;
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // textBoxFilter
            // 
            this.textBoxFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFilter.Location = new System.Drawing.Point(318, 38);
            this.textBoxFilter.Name = "textBoxFilter";
            this.textBoxFilter.Size = new System.Drawing.Size(221, 27);
            this.textBoxFilter.TabIndex = 2;
            this.textBoxFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFilter_KeyPress);
            this.textBoxFilter.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxFilter_Validating);
            // 
            // labelFilter
            // 
            this.labelFilter.AutoSize = true;
            this.labelFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFilter.ForeColor = System.Drawing.Color.Black;
            this.labelFilter.Location = new System.Drawing.Point(6, 40);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(97, 22);
            this.labelFilter.TabIndex = 1;
            this.labelFilter.Text = "Filter By :";
            // 
            // comboBoxFilter
            // 
            this.comboBoxFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilter.FormattingEnabled = true;
            this.comboBoxFilter.Items.AddRange(new object[] {
            "PersonID",
            "NationalNumber"});
            this.comboBoxFilter.Location = new System.Drawing.Point(124, 38);
            this.comboBoxFilter.Name = "comboBoxFilter";
            this.comboBoxFilter.Size = new System.Drawing.Size(176, 26);
            this.comboBoxFilter.TabIndex = 0;
            this.comboBoxFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilter_SelectedIndexChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // UserControlPersonWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.userControlPersonInfo1);
            this.Name = "UserControlPersonWithFilter";
            this.Size = new System.Drawing.Size(842, 644);
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UserControlPersonInfo userControlPersonInfo1;
        private System.Windows.Forms.GroupBox groupBoxFilter;
        private System.Windows.Forms.Button buttonAddNewPerson;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Label labelFilter;
        private System.Windows.Forms.ComboBox comboBoxFilter;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        public System.Windows.Forms.TextBox textBoxFilter;
    }
}
