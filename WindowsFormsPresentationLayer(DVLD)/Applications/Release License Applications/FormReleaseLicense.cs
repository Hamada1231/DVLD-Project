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
    public partial class FormReleaseLicense : Form
    {
        private int _LicenseID=-1;
        private int _ReleaseAppID=-1;
        public FormReleaseLicense()
        {
            InitializeComponent();
        }
        public FormReleaseLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            userControlLicenseInfoWithFilter1.FilterEnabled = false;
            userControlLicenseInfoWithFilter1.LoadInfo(LicenseID);
        }

        private void FormReleaseLicense_Load(object sender, EventArgs e)
        {
            labelAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).Fees.ToString();
            labelReleaseDAte.Text = DateTime.Now.ToShortDateString();
            
        }

        private void linkLabelShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowLicensesInfo form = new FormShowLicensesInfo(_LicenseID);
            form.StartPosition=FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void linkLabelShowHistoylicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormHistoryLicenses frm = new FormHistoryLicenses(userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            frm.StartPosition=FormStartPosition.CenterParent;
            frm.ShowDialog();

        }

        private void buttonRelease_Click(object sender, EventArgs e)
        {
            
            if(MessageBox.Show("Are you sure you want to Release this license ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes){

                if(userControlLicenseInfoWithFilter1.SelectedLicense.ReleaseLicense(clsUserSettings.CurrentUser.UserID,ref _ReleaseAppID))
                {
                    labelAppID.Text=_ReleaseAppID.ToString();
                    buttonRelease.Enabled = true;
                    MessageBox.Show("The license Released successfully");
                    buttonRelease.Enabled=false;
                    userControlLicenseInfoWithFilter1.userControlLicenseInfo1.LoadDataByLicenseID(_LicenseID);

                }
                else
                {
                    MessageBox.Show("Failed Release this license","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
             

                


            }


        }
        
        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void userControlLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;
            if (_LicenseID == -1)
            {
                buttonRelease.Enabled = false;
                linkLabelShowHistoylicense.Enabled = false;

                return;
            }
            labelLicenseID.Text=_LicenseID.ToString();
            linkLabelShowHistoylicense.Enabled=true;
            if (!userControlLicenseInfoWithFilter1.SelectedLicense.IsDetained)
            {
                buttonRelease.Enabled=false;
                MessageBox.Show("This license is not Detained","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            buttonRelease.Enabled = true;
            linkLabelShowLicense.Enabled = true;
            labelUser.Text=userControlLicenseInfoWithFilter1.SelectedLicense.DetainInfo.DetainedUserInfo.UserName;
            labelFineFees.Text=userControlLicenseInfoWithFilter1.SelectedLicense.DetainInfo.FineFees.ToString();
            labelDetainDate.Text = userControlLicenseInfoWithFilter1.SelectedLicense.DetainInfo.DetainedDate.ToShortDateString();
            labelDetainID.Text=userControlLicenseInfoWithFilter1.SelectedLicense.DetainInfo.DetainID.ToString();

        }

        private void FormReleaseLicense_Shown(object sender, EventArgs e)
        {
            userControlLicenseInfoWithFilter1.TextBoxFocus();
        }
    }
}
