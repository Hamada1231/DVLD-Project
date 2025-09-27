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
    public partial class UserControlAddInterNationalLicense : UserControl
    {
        clsApplicationTypes AppType;
        int _LicenseID = -1;
        public UserControlAddInterNationalLicense()
        {
            InitializeComponent();
        }

     public void LoadData(int   LicenseID )
        {
            _LicenseID = LicenseID;
            AppType = clsApplicationTypes.Find(6);
            userControlLicenseInfo1.LoadDataByLicenseID(LicenseID );
            labelLocalID.Text = LicenseID.ToString();
            labelIssueDate.Text = DateTime.Now.ToShortDateString();
            labelAppDate.Text=DateTime.Now.ToShortDateString();
            labelExpDate.Text = DateTime.Now.AddYears( 1 ).ToShortDateString();
            labelUser.Text = clsUserSettings.CurrentUser.UserName;
            labelPaidFees.Text=AppType.Fees.ToString();


        }
    }
}
