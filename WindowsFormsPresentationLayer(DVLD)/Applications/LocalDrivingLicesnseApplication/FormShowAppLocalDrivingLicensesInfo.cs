using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsPresentationLayer_DVLD_.Applications.LocalDrivingLicesnseApplication
{
    public partial class FormShowAppLocalDrivingLicensesInfo : Form
    {
        private int _LocalLicenseAppID = -1;
        public FormShowAppLocalDrivingLicensesInfo(int LocalLicenseAppID)
        {
            InitializeComponent();
            _LocalLicenseAppID=LocalLicenseAppID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormShowAppLocalDrivingLicensesInfo_Load(object sender, EventArgs e)
        {
            if (_LocalLicenseAppID != -1)
            {
                userControl_LocalDrivingApplicationInfo1.LoadData(_LocalLicenseAppID);
            }
            else
            {

                MessageBox.Show("Failed","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
