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
using WindowsFormsPresentationLayer_DVLD_.Licenses;
using WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormDetainLicense : Form
    {
      private  int _LicenseID=-1;
        private int DetainID=-1;


        public FormDetainLicense(int License)
        {
            InitializeComponent();
            _LicenseID = License;
            userControlLicenseInfoWithFilter1.FilterEnabled = false;
            userControlLicenseInfoWithFilter1.LoadInfo(_LicenseID);

        
        }

        public FormDetainLicense()
        {

            InitializeComponent();
            


        }



        private void FormDetainLicense_Load(object sender, EventArgs e)
        {

            labelUser.Text = clsUserSettings.CurrentUser.UserName ;
            labelDetainDate.Text = DateTime.Now.ToShortDateString();
          


        }

        private void linkLabelShowHistoylicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            FormHistoryLicenses form = new FormHistoryLicenses(clsDrivers.FindByDriverID(userControlLicenseInfoWithFilter1.SelectedLicense.DriverID).PersonID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void linkLabelShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowLicensesInfo form = new FormShowLicensesInfo(_LicenseID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void buttonDetain_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {

                MessageBox.Show("there are fields reauired","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
           if(MessageBox.Show("Are sure you want to Detain this licnese ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question)== DialogResult.Yes){

                DetainID = userControlLicenseInfoWithFilter1.SelectedLicense.Detain(Convert.ToSingle(textBoxFees.Text.Trim()), clsUserSettings.CurrentUser.UserID);
                if (DetainID!=-1)
                {
                    labelDetainID.Text=DetainID.ToString();

                    MessageBox.Show("License Detained with Detain ID : "+DetainID ,"Done",MessageBoxButtons.OK);

                    userControlLicenseInfoWithFilter1.userControlLicenseInfo1.LoadDataByLicenseID(_LicenseID);
                    buttonDetain.Enabled = false;
                    linkLabelShowLicense.Enabled = true;

                }
                else
                {
                    MessageBox.Show("Failed Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void textBoxFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void userControlLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;
            if (_LicenseID == -1)
            {
                buttonDetain.Enabled = false;
                linkLabelShowHistoylicense.Enabled = false;
                return;
            }
            if (userControlLicenseInfoWithFilter1.SelectedLicense.IsDetained)
            {
                buttonDetain.Enabled = false;
                MessageBox.Show("This License is  detained", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   return;

            }
            labelLicenseID.Text = _LicenseID.ToString();
            buttonDetain.Enabled=true;
            textBoxFees.Focus();
            linkLabelShowHistoylicense.Enabled=true;

        }

        private void textBoxFees_Validated(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBoxFees.Text))
            {
                errorProvider1.SetError(textBoxFees, "Please Enter Fees");
            }
            else
            {
                errorProvider1.SetError(textBoxFees, null);
            }
        }

        private void FormDetainLicense_Shown(object sender, EventArgs e)
        {
            userControlLicenseInfoWithFilter1.TextBoxFocus();
        }

        private void groupBoXDetain_Enter(object sender, EventArgs e)
        {

        }
    }
}