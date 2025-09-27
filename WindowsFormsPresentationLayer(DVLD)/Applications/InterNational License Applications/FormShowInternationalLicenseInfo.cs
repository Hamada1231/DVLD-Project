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
    public partial class FormShowInternationalLicenseInfo : Form
    {
        private int _ILicenseID;
        clsInterNationalLicense license;

        public FormShowInternationalLicenseInfo(int ILicenseID)
        {
            InitializeComponent();
            _ILicenseID = ILicenseID;
        }

        private void FormShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            license=clsInterNationalLicense.Find(_ILicenseID);
            userControlInternationalLicenseInfo1.LoadData(license);
        }
    }
}
