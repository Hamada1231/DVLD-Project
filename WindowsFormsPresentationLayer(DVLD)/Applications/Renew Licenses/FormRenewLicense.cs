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
    public partial class FormRenewLicense : Form
    {
        private int _OldLicenseID = -1;
        private int _NewLicenseID = -1;

        public delegate void DataBackSender(int NewLicenseID);
        public event DataBackSender DataBack;
        public FormRenewLicense()
        {
            InitializeComponent();
        }

        public FormRenewLicense(int LicenseID)
        {
            InitializeComponent();
            _OldLicenseID = LicenseID;
            userControlLicenseInfoWithFilter1.FilterEnabled = false;
            userControlLicenseInfoWithFilter1.LoadInfo(_OldLicenseID);
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormRenewLicnese_Load(object sender, EventArgs e)
        {
            labelAppDate.Text = DateTime.Now.ToShortDateString();
            labelExpDate.Text = "????";
            labelUser.Text = clsUserSettings.CurrentUser.UserName;
            labelIssueDate.Text=DateTime.Now.ToShortDateString();


        }


        private void linkLabelShowHistoylicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormHistoryLicenses form = new FormHistoryLicenses(userControlLicenseInfoWithFilter1.SelectedLicense.DriverID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();  
        }

        private void linkLabelShowLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowLicensesInfo form = new FormShowLicensesInfo(_NewLicenseID);
            form.StartPosition=FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void buttonRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to renew this license ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {

                clsLicense NewLicense = userControlLicenseInfoWithFilter1.SelectedLicense.RenewLicense(textBoxNotes.Text,clsUserSettings.CurrentUser.UserID);
                if (NewLicense == null) {




                    MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;

                }
              
                labelRenewapp.Text=NewLicense.AppID.ToString();
                labelNewLicenseID.Text=NewLicense.LicenseID.ToString();
                _NewLicenseID = NewLicense.LicenseID;
                if (DataBack != null)
                {
                    DataBack?.Invoke(_NewLicenseID);
                }
                MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

                userControlLicenseInfoWithFilter1.FilterEnabled = false;
                buttonRenew.Enabled = false;
                linkLabelShowLicense.Enabled = true;
            
            
            
            
            
            }






        }

        private void userControlLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseSelected = obj;
            labelOldLicense.Text = LicenseSelected.ToString();
            linkLabelShowHistoylicense.Enabled=(LicenseSelected!=-1);
            if (LicenseSelected == -1) {
                return;
                    }

            int Validity = userControlLicenseInfoWithFilter1.SelectedLicense.ClassInfo.Validity;
            labelExpDate.Text =DateTime.Now.AddYears(Validity).ToShortDateString();
            labelLicenseFees.Text = userControlLicenseInfoWithFilter1.SelectedLicense.PaidFees.ToString();

            labelAppfees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees.ToString();
            labelTotalFees.Text=(Convert.ToSingle(labelLicenseFees.Text)+Convert.ToSingle(labelAppfees.Text)).ToString();

            int PersonID = userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID;
            int ClassID = userControlLicenseInfoWithFilter1.SelectedLicense.CLassID;
         

            if (!userControlLicenseInfoWithFilter1.SelectedLicense.IsExpired())
            {
                MessageBox.Show("this license is not expired , it is valid to (" + userControlLicenseInfoWithFilter1.SelectedLicense.ExpDate + " )", "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
                buttonRenew.Enabled=false;
                return;

            } 
            if (clsLicense.IsExistAnActiveLicenseClass(PersonID, ClassID))
            {
                MessageBox.Show("cannot renew this license because this person (" + userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.Person.FullName + " ) has already an active license to this " + userControlLicenseInfoWithFilter1.SelectedLicense.ClassInfo.ClassName, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonRenew.Enabled = false;
                return;

            }
            buttonRenew.Enabled = true;

        }

        private void FormRenewLicnese_Shown(object sender, EventArgs e)
        {
            userControlLicenseInfoWithFilter1.TextBoxFocus();
        }
    }
}
