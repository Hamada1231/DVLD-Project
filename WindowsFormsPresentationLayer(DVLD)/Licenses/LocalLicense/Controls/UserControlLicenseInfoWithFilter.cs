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

namespace WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense.Controls
{
    public partial class UserControlLicenseInfoWithFilter : UserControl
    {
        private int _LicenseID=-1;


        public int LicenseID
        {
            get { return userControlLicenseInfo1.LicenseID; }
        }

        public clsLicense SelectedLicense
        {

            get { return userControlLicenseInfo1.SelectedLicense; ; }
        }


        public event Action <int>OnLicenseSelected;
        protected virtual void LicenseSelected(int LicenseID )
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler( LicenseID );
            }

        } 

        public UserControlLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get { return _FilterEnabled; }

            set { _FilterEnabled = value; 
                        
            groupBoxFilter.Enabled = _FilterEnabled;

            }
        }




        public void LoadInfo(int LicenseID)
        {
            textBoxFilter.Text = LicenseID.ToString();  
            userControlLicenseInfo1.LoadDataByLicenseID( LicenseID );

            if (userControlLicenseInfo1.LicenseID == -1)
            {
                return;
            }
            _LicenseID = LicenseID;

            if (OnLicenseSelected != null)
            {

                OnLicenseSelected( LicenseID );
            }

        }

        public void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {

                buttonSearch.PerformClick();
            }

            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
               MessageBox.Show("There are Filed required","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                textBoxFilter.Focus();
                return;


            }
            _LicenseID = int.Parse(textBoxFilter.Text);
            LoadInfo(_LicenseID);




        }

        public void TextBoxFocus()
        {
            textBoxFilter.Focus();
        }
        private void textBoxFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxFilter.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxFilter, "Please Enter LicenseID");

            }
            else
            {
                errorProvider1.SetError(textBoxFilter, null);


            }
        }
    }
}
