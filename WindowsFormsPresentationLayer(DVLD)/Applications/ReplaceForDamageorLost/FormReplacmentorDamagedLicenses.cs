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
    public partial class FormReplacementorDamagedLicenses : Form
    {
        private int _NewLicenseID = -1;

        public FormReplacementorDamagedLicenses()
        {
            InitializeComponent();
        }

        private clsApplication.enApplicationType _GetApplicationType()
        {
            if (radioButtonDamaged.Checked)
                return clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;

            else
                return clsApplication.enApplicationType.ReplaceLostDrivingLicense;

        }
        private void radioButtonDamaged_CheckedChanged(object sender, EventArgs e)
        {
                labelTitle.Text = "Replace for Damaged";
                  this.Text=labelTitle.Text;
            labelAppfees.Text = clsApplicationTypes.Find((int)_GetApplicationType()).Fees.ToString();


                
            
            
        }

        private void radioButtonLost_CheckedChanged(object sender, EventArgs e)
        {


            labelTitle.Text = "Replace for Lost";
            this.Text = labelTitle.Text;
            labelAppfees.Text = clsApplicationTypes.Find((int)_GetApplicationType()).Fees.ToString();




        }

        private void FormReplacementorDamagedLicenses_Load(object sender, EventArgs e)
        {
           
            labelIssueDate.Text = DateTime.Now.ToShortDateString();
            labelUser.Text = clsUserSettings.CurrentUser.UserName;
            labelAppDate.Text = DateTime.Now.ToShortDateString();




        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabelShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowLicensesInfo form = new FormShowLicensesInfo(_NewLicenseID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();  
        }

        private void linkLabelShowHistorylicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormHistoryLicenses form = new FormHistoryLicenses(userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }
        private clsLicense.enIssueReason _GetReason()
        {
            if (radioButtonDamaged.Checked)
                return clsLicense.enIssueReason.DamagedReplacement;
            else
                return clsLicense.enIssueReason.LostReplacement;
        }

        private void buttonIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to renew this license ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                clsLicense NewLicense = userControlLicenseInfoWithFilter1.SelectedLicense.Relpace(_GetReason(), clsUserSettings.CurrentUser.UserID);

                if (NewLicense != null)
                {

                    labelNewLicenseID.Text = NewLicense.LicenseID.ToString();
                    _NewLicenseID = NewLicense.LicenseID;
                    buttonIssue.Enabled = false;
                    linkLabelShowLicense.Enabled = true;
                    groupBoxReplacment.Enabled = false;
                    userControlLicenseInfoWithFilter1.FilterEnabled = false;
                    MessageBox.Show("It was completed the New license with Number = " + _NewLicenseID, "Done", MessageBoxButtons.OK);


                }
                else
                {

                    MessageBox.Show("Failed Replace ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }



            }
        }

            

        private void userControlLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseSelectedID = obj;

            labelOldLicense.Text=LicenseSelectedID.ToString();
            linkLabelShowHistoylicense.Enabled = (LicenseSelectedID != -1);
            if (LicenseSelectedID == -1) {

                return;
            }
            
            labelExpDate.Text=DateTime.Now.AddYears(userControlLicenseInfoWithFilter1.SelectedLicense.ClassInfo.Validity).ToShortDateString();

            if (!userControlLicenseInfoWithFilter1.SelectedLicense.ISActive)
            {

                MessageBox.Show("this license can not replace because is not activate ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonIssue.Enabled = false;
                return;
            }
            buttonIssue.Enabled = true;

            
        }

        private void FormReplacementorDamagedLicenses_Shown(object sender, EventArgs e)
        {
            userControlLicenseInfoWithFilter1.TextBoxFocus();
        }
    }
}
