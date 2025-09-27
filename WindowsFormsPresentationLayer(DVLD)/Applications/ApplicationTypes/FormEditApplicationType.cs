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
    public partial class FormEditApplicationType : Form
    {
       private int _AppID=-1;
       private clsApplicationTypes app;
        public FormEditApplicationType(int AppID)
        {
            InitializeComponent();
            _AppID = AppID;
        }
        

        private void buttonsave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {

                MessageBox.Show("there is a problem ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            app.App_Name=textBoxTitle.Text.Trim();
            app.Fees = Convert.ToSingle(textBoxFees.Text.Trim());
            if (app.Save())
            {
                MessageBox.Show("Updated successfully");

            }
            else
            {
                MessageBox.Show("Failed Update");
            }

        }

        private void FormEditApplicationType_Load(object sender, EventArgs e)
        {


            app = clsApplicationTypes.Find(_AppID);
            if (app == null)
            {

                MessageBox.Show("Did not find");
                this.Close();
                return;
            }
            labelAppID.Text = app.App_ID.ToString();

            textBoxTitle.Text = app.App_Name;
            textBoxFees.Text = app.Fees.ToString();
        }

        

        private void textBoxFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }

        private void textBoxTitle_Validating(object sender, CancelEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrEmpty(textBox.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBox, "this filed required");

            }
            else
            {
                errorProvider1.SetError(textBox, null);
            }
        }
    }
}
