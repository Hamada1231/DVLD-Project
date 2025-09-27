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
    public partial class UserControlLicenseInfo : UserControl
    {
         private clsLicense _License;
         private int _LicenseID = -1;


        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicense SelectedLicense
        {

            get { return _License; }
        }

        public UserControlLicenseInfo()
        {
            InitializeComponent();
            
        }


        public void LoadDataByLicenseID(int LicenseID )
        {
            _LicenseID=LicenseID;
            _License=clsLicense.FindByLicenseID(LicenseID);
            if (_License == null)
            {
                _LicenseID = -1;
                MessageBox.Show("Did not find this license","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);    
                return;
            }

            LoadDataLicense();
            LoadDataPerson();



        }
        public void LoadDataByAppID(int AppID)
        {
            _License = clsLicense.FindByAppID(AppID);
          
            if (_License == null)
            {

                MessageBox.Show("Did not find this license", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }
            _LicenseID = _License.LicenseID;
            LoadDataLicense();
            LoadDataPerson();



        }
        private void LoadDataLicense()
        {
            labelLicenseID.Text = _License.LicenseID.ToString();
            labelIsActive.Text = (_License.ISActive) ? "Yes" : "No";
            labelDetained.Text = (_License.IsDetained) ? "Yes" : "No";
            labelIssueDate.Text = _License.IssueDate.ToShortDateString();
            labelExpDate.Text = _License.ExpDate.ToShortDateString();
            labelReason.Text = _License.IssueReasonText;
            labelNotes.Text = (_License.Notes=="")? "Nothing" : _License.Notes;
            labelFees.Text=_License.PaidFees.ToString();
            labelclass.Text = _License.ClassInfo.ClassName;
            labelUser.Text = _License.UserInfo.UserName;
            labelAppID.Text = _License.AppID.ToString(); 
           labelDriverID.Text=_License.DriverID.ToString();
            



        }
        private void LoadDataPerson()
        {
            userControlPersonInfo1.LoadData(_License.DriverInfo.PersonID);


        }

        
    }
}
