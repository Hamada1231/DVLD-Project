using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormEditTestType : Form
    {
        private clsTestTypes.enTestType _TestID;
        clsTestTypes TestType;
        public FormEditTestType(clsTestTypes.enTestType TestID)
        {
            InitializeComponent();
            _TestID = TestID;
        }

      
        private void FormEditTestType_Load(object sender, EventArgs e)
        {

            TestType = clsTestTypes.FindByID(_TestID);
            if (TestType == null)
            {
                MessageBox.Show("Failed");
                this.Close();
                return;
            }
            labelTestTypeID.Text = ((int)TestType.ID).ToString();
            textBoxDectiption.Text = TestType.Description;
            textBoxTitle.Text = TestType.Title;
            textBoxFees.Text = TestType.Fees.ToString();

        }

        private void textBoxTitle_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxTitle.Text)) {
                
                errorProvider1.SetError(textBoxTitle, "Please Enter the Title");
                textBoxTitle.Focus();
                buttonSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(textBoxTitle, "");
                buttonSave.Enabled = true;

            }
        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxDectiption.Text))
            {

                errorProvider1.SetError(textBoxDectiption, "Please Enter the Description");
                textBoxDectiption.Focus();
                buttonSave.Enabled = false;
            }
            else
            {
                errorProvider1.SetError(textBoxDectiption, "");
                buttonSave.Enabled = true;

            }

        }

        
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }
            TestType.Title=textBoxTitle.Text;
            TestType.Description = textBoxDectiption.Text;
            TestType.Fees = float.Parse(textBoxFees.Text);
            if (TestType.Save())
            {
                MessageBox.Show("Updated successfully");


            }
            else
            {
                MessageBox.Show("Failed update");
            }
        }

        private void textBoxTitle_Validating(object sender, CancelEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrEmpty(textBox.Text.Trim())){

                e.Cancel = true;
                errorProvider1.SetError(textBox, "Please Enter this Field");
            }
            else
            {
                errorProvider1.SetError(textBox, null);
            }
        }

        private void textBoxFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled= !char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }
    }
}
