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
    public partial class UserControlInternationalLicenseInfo : UserControl
    {

        clsApplication App;
        public UserControlInternationalLicenseInfo()
        {
            InitializeComponent();
        }


      public  void LoadData(clsInterNationalLicense licenses)
        {
            App=clsApplication.FindByID(licenses.AppID);
            labelLicenseID.Text=licenses.LicenseID.ToString();
            labelAppID.Text=licenses.AppID.ToString();
            labelDriverID.Text=licenses.DriverID.ToString();
            labelIssueDate.Text=licenses.IssueDate.ToShortDateString();
            labelExpDate.Text=licenses.ExpDate.ToShortDateString();
            labelUser.Text=clsUser.FindByUserID(licenses.UserID).UserName;
            labelIssuedBy.Text = licenses.IssuedUsingLocalLicenseID.ToString();
            labelIsActive.Text = (licenses.ISActive) ? "Yes" : "No";
            labelAppDate.Text=App.AppDate.ToShortDateString();
            labelFees.Text=App.PaidFees.ToString();
            userControlPersonInfo1.LoadData(App.PersonID);


        }
    }
}
