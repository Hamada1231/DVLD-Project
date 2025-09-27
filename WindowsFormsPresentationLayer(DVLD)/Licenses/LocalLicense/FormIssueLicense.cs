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
    public partial class FormIssueLicense : Form
    {

        private int _AppID;
        private clsLocaleDrivingLicenseApplication _LocalDrivingApp;
        public FormIssueLicense(int AppID)
        {

            InitializeComponent();
            _AppID = AppID;
            buttonIssue.DialogResult=DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormIssueLicense_Load(object sender, EventArgs e)
        {
            _LocalDrivingApp = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(_AppID);
            if (_LocalDrivingApp == null)
            {

               MessageBox.Show("This local driving licesnes application is not exist ","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }
            if (!_LocalDrivingApp.DoesPassedAllTests()) { 
            
            MessageBox.Show("this person did not pass all tests ,sorry you can not issue license for him ","Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            int LicenseID = _LocalDrivingApp.GetAnActiveLincenseByPersonID();
            if (LicenseID != -1) { 
            MessageBox.Show("This Person has an active license for this class","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close(); return;   
            }

            userControl_LocalDrivingApplicationInfo1.LoadData(_AppID);
        }

        private void buttonIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure from Issue license for this person ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int LicenseID = _LocalDrivingApp.IssueLicenseFirstTime(clsUserSettings.CurrentUser.UserID, textBox1.Text.Trim());
                if (LicenseID != -1) {

                    MessageBox.Show("Issued License Successfully with License ID : [" + LicenseID + " ]", "Done", MessageBoxButtons.OK);
                
                }
                else
                {
                    MessageBox.Show("Failed Issue License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            

        }
    }
}
