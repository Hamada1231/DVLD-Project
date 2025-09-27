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
    public partial class UserControl_LocalDrivingApplicationInfo : UserControl
    {
        private clsLocaleDrivingLicenseApplication _LocalLicenseDrivingApplication;
        private int _LocalDrivingApplicationID;

        private int _LicensesID;
        public int LocalDrivingApplicationID
        {
            get
            {
                return _LocalDrivingApplicationID;
            }
        }
        public UserControl_LocalDrivingApplicationInfo()
        {
            InitializeComponent();
        }
        private void _ResetControls()
        {

            labelClassNAme.Text = "????";
            labelPAssedTests.Text = "????";
            labelLocalAppID.Text = "????";
            userControlApplicationBasicInfo1._ResetControls();


        }
        public void LoadData(int LocalAppID)
        {
          
            _LocalLicenseDrivingApplication=clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(LocalAppID);
            if (_LocalLicenseDrivingApplication==null)
            {
                MessageBox.Show("this Application is not Exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ResetControls();
                return;
            }
            _LoadLocalDrivingApp();

        }
        private void _LoadLocalDrivingApp()
        {
            _LicensesID = _LocalLicenseDrivingApplication.GetAnActiveLincenseByPersonID();
            if (_LicensesID == -1)
            {

                linkLabelLicenseInfo.Enabled = false;

            }

            labelClassNAme.Text = _LocalLicenseDrivingApplication.ClassInfo.ClassName;
            labelLocalAppID.Text = _LocalLicenseDrivingApplication.LocalLicenseAppID.ToString();
            labelPAssedTests.Text = _LocalLicenseDrivingApplication.GetPassedTests().ToString()+"/3";
            userControlApplicationBasicInfo1.LoadDataApplicationBasicInfo(_LocalLicenseDrivingApplication.AppID);


        }

        private void linkLabelLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowLicensesInfo formShowLicensesInfo = new FormShowLicensesInfo(_LicensesID);
            formShowLicensesInfo.StartPosition= FormStartPosition.CenterScreen;
            formShowLicensesInfo.ShowDialog();
        }

        private void UserControl_LocalDrivingApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
