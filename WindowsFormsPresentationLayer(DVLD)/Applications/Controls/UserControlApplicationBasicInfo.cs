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
    public partial class UserControlApplicationBasicInfo : UserControl
    {
       private clsApplication _Application;
        private int _ApplicationID = -1;
        public int ApplicationID
        {

            get
            {
                return _ApplicationID;
            }
        }

        public UserControlApplicationBasicInfo()
        {
            InitializeComponent();
        }
       public void _ResetControls()
        {

            labelAppID.Text = "????";
            labelAppDate.Text = "????";
            labelStatus.Text = "????";
            labelUSerName.Text = "????";
            labelFees.Text = "$$$$";
            labelPersonID.Text = "????";
        }
        public void LoadDataApplicationBasicInfo(int AppID )
        {
            _ApplicationID = AppID;
            _Application=clsApplication.FindByID(AppID);
            if (_Application == null) { 
            
            MessageBox.Show("this Application is not Exist","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                _ResetControls();
                return;
            }
            LoadDataApplication();

        }
   
        private void LoadDataApplication()
        {
            labelAppID.Text = _Application.AppID.ToString();
            labelPersonID.Text = _Application.PersonID.ToString();
            labelStatus.Text = _Application.status;
            labelUSerName.Text = clsUserSettings.CurrentUser.UserName;
            labelAppDate.Text = _Application.AppDate.ToShortDateString();
            labelLastUpdate.Text = _Application.LastUpdate.ToShortDateString();
            labelFees.Text = _Application.PaidFees.ToString();


        }


        private void linkLabelViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormShowPersonDetails person = new FormShowPersonDetails(_Application.PersonID);
            person.StartPosition = FormStartPosition.CenterScreen;
            person.ShowDialog();
            LoadDataApplicationBasicInfo(_ApplicationID);
        }
    }
}
