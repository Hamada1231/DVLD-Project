using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
    public partial class FormAddInternationalLicense : Form
    {
        private int _LocalLicenseID=-1;
        private int _InterNationalLicenseID = -1;
        public FormAddInternationalLicense()
        {
            InitializeComponent();
        }

        private void buttonIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure from issue International License ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
               clsInterNationalLicense InternationalLicense = new clsInterNationalLicense();
                InternationalLicense.AppDate = DateTime.Now;
                InternationalLicense.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
                InternationalLicense.PersonID = userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID;
                InternationalLicense.AppStatus = clsApplication.enApplicationStatus.Completed;
                InternationalLicense.AppTypeID = 6;
                InternationalLicense.LastUpdate = DateTime.Now;
                InternationalLicense.UserID = clsUserSettings.CurrentUser.UserID;


                InternationalLicense.DriverID = userControlLicenseInfoWithFilter1.SelectedLicense.DriverID;
                InternationalLicense.IssuedUsingLocalLicenseID = _LocalLicenseID;
                InternationalLicense.IssueDate = DateTime.Now;
                InternationalLicense.ExpDate = DateTime.Now.AddYears(1);
                InternationalLicense.ISActive = true;

                    if (InternationalLicense.Save())
                    {
                    _InterNationalLicenseID = InternationalLicense.LicenseID;
                    labelinterLicenseID.Text =InternationalLicense.LicenseID.ToString();
                    labelInterapp.Text=InternationalLicense.AppID.ToString();
                     MessageBox.Show("Issued Successfully with Number ID = " + InternationalLicense.LicenseID, "Succeeded", MessageBoxButtons.OK);
                        
                        buttonIssue.Enabled = false;
                    userControlLicenseInfoWithFilter1.FilterEnabled = false;
                    linkLabelShowLicense.Enabled = true;

                    }


                }
            }

        

        private void FormAddInternationalLicense_Load(object sender, EventArgs e)
        {
            labelUser.Text = clsUserSettings.CurrentUser.UserName;
            labelAppDate.Text = DateTime.Now.ToShortDateString();
            labelIssueDate.Text=DateTime.Now.ToShortDateString();
            labelExpDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            labelPaidFees.Text=clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees.ToString();
        }
    
        private void linkLabelHistoryLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormHistoryLicenses form = new FormHistoryLicenses(userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void linkLabelLicenes_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowInternationalLicenseInfo form = new FormShowInternationalLicenseInfo(_InterNationalLicenseID);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();

        }

        private void buttonClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void userControlLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LocalLicenseID = obj;
            linkLabelHistoryLicense.Enabled = _LocalLicenseID != -1;
            if (_LocalLicenseID == -1)
            {
                buttonIssue.Enabled = false;
                return;
            }
            labelLocalID.Text = _LocalLicenseID.ToString();
            if (userControlLicenseInfoWithFilter1.SelectedLicense.CLassID != 3)
            {

                buttonIssue.Enabled = false;
                MessageBox.Show("Sorry as to Issue an International License you must have  a  license from class( Class 3 - Ordinary driving license) ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            int DriverID = userControlLicenseInfoWithFilter1.SelectedLicense.DriverID;
            int interLicenseID = clsInterNationalLicense.GetAnActiveLicense(DriverID);
            if (interLicenseID != -1)
            {

                MessageBox.Show("This Driver with Name " + userControlLicenseInfoWithFilter1.SelectedLicense.DriverInfo.Person.FullName + " already has an active InterNationl License with ID :" + interLicenseID, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
                buttonIssue.Enabled = false;
                linkLabelShowLicense.Enabled = true;
                _InterNationalLicenseID= interLicenseID;
                labelinterLicenseID.Text = _InterNationalLicenseID.ToString();  
                
                return;


            }
            if (!userControlLicenseInfoWithFilter1.SelectedLicense.ISActive)
            {
                MessageBox.Show("this License is not Active,  you need to renew it  ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (MessageBox.Show("Do want to go screen Renew Licenses ? ", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    FormRenewLicense frm = new FormRenewLicense(_LocalLicenseID);
                    frm.DataBack += _ReceivingNewLocalLicenseID;
                    frm.StartPosition= FormStartPosition.CenterScreen;
                    frm.ShowDialog();
                    return;


                }
            }
            if (userControlLicenseInfoWithFilter1.SelectedLicense.IsDetained) {

                buttonIssue.Enabled = false;
                linkLabelShowLicense.Enabled = true;
                _InterNationalLicenseID = interLicenseID;
                labelinterLicenseID.Text = _InterNationalLicenseID.ToString();

                MessageBox.Show("Sorry : this License Detained can not Issue International License by it ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            
            
            }
                buttonIssue.Enabled = true;



            
        }

        private void _ReceivingNewLocalLicenseID(int LicenseID)
        {
            userControlLicenseInfoWithFilter1.FilterEnabled = false;
            userControlLicenseInfoWithFilter1.LoadInfo(LicenseID);


        }

        private void FormAddInternationalLicense_Shown(object sender, EventArgs e)
        {
            userControlLicenseInfoWithFilter1.TextBoxFocus();
        }
    }
}
