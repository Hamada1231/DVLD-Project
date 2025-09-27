using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Internal;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormShowLicensesInfo : Form
    {

        private int _LicenseID=-1;
     
       
        public FormShowLicensesInfo(int LicenseID)
        {

            InitializeComponent();
            _LicenseID = LicenseID;
        

        }

        private void FormShowLicensesInfo_Load(object sender, EventArgs e)
        {

                userControlLicenseInfo1.LoadDataByLicenseID(_LicenseID);
            
        }
    }
}
