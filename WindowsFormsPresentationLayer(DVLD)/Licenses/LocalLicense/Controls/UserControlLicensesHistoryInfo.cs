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
    public partial class UserControlLicensesHistoryInfo : UserControl
    {


        private static DataTable LocalLicensesTable;
        private static DataTable InternationalLicensesTable;
        private int _DriverID;
        private clsDrivers _Driver;


        public UserControlLicensesHistoryInfo()
        {
            InitializeComponent();
        }

        private void _LoadDataLocalLicenses()
        {

            LocalLicensesTable = clsLicense.GetAllLicense(_DriverID);

            dvLocalLicenses.DataSource = LocalLicensesTable;
            lbRecordLocalLicense.Text = dvLocalLicenses.Rows.Count.ToString();

        }
        private void _LoadDataInternationalLicenses()
        {
           InternationalLicensesTable=clsInterNationalLicense.GetAllForDriver(_DriverID);
            dvInterLicenses.DataSource= InternationalLicensesTable;
            labelinter.Text = dvInterLicenses.Rows.Count.ToString();

        }
        public void LoadInfoByDriverID(int DriverID)
        {

            _Driver = clsDrivers.FindByDriverID(DriverID);

            if (_Driver == null)
            {
                MessageBox.Show("This Driver is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }

            _DriverID = DriverID;
            _LoadDataInternationalLicenses();
            _LoadDataLocalLicenses();
            
        }
        public void LoadInfoByPersonID(int PersonID)
        {

            _Driver = clsDrivers.FindByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("This person is not linked with Driver", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }

            _DriverID = _Driver.DriverID;
            _LoadDataInternationalLicenses();
            _LoadDataLocalLicenses();

        }


        public void clear()
        {
            dvInterLicenses.Rows.Clear();
            dvLocalLicenses.Rows.Clear();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowLicensesInfo frm = new FormShowLicensesInfo((int)dvLocalLicenses.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();

        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormShowInternationalLicenseInfo frm = new FormShowInternationalLicenseInfo((int)dvInterLicenses.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void dvInterLicenses_DoubleClick(object sender, EventArgs e)
        {
            FormShowInternationalLicenseInfo frm = new FormShowInternationalLicenseInfo((int)dvInterLicenses.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void dvLocalLicenses_DoubleClick(object sender, EventArgs e)
        {

            FormShowLicensesInfo frm = new FormShowLicensesInfo((int)dvLocalLicenses.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }
    }
}
