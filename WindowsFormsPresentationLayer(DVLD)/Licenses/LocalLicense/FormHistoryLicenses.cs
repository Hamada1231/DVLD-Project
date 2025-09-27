using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense
{
    public partial class FormHistoryLicenses : Form
    {
        public FormHistoryLicenses()
        {
            InitializeComponent();
        }

        int _PersonID = -1;
        public FormHistoryLicenses(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }


        private void FormAllLicenses_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                userControlPersonWithFilter1.FilterEnabled = false;
                userControlLicensesHistoryInfo1.LoadInfoByPersonID(_PersonID);
                userControlPersonWithFilter1.LoadPersonInfo(_PersonID);
            }
            else
            {

                userControlPersonWithFilter1.FilterEnabled = true;
                userControlPersonWithFilter1.FocusTextBox();
            }

        }

        private void userControlPersonWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID == -1)
                userControlLicensesHistoryInfo1.clear();
            else
                userControlLicensesHistoryInfo1.LoadInfoByPersonID(_PersonID);


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormHistoryLicenses_Shown(object sender, EventArgs e)
        {
            userControlPersonWithFilter1.FocusTextBox();
        }
    }
}
