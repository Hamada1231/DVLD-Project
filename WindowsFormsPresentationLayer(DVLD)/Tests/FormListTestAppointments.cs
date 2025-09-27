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
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsPresentationLayer_DVLD_.Tests
{
    public partial class FormListTestAppointments : Form
    {
       

        private DataTable Appointments;

        private int _AppID;
        private clsTestTypes.enTestType _TestType = clsTestTypes.enTestType.VisionTest;



        public FormListTestAppointments(clsTestTypes.enTestType Test, int AppID)
        {
            InitializeComponent();

            this._AppID = AppID;
            this._TestType = Test;
        }



        private void _LoadTitleAndImageForTestType()
        {

            switch (_TestType)
            {
                case clsTestTypes.enTestType.VisionTest:
                    labelTitle.Text = "Vision Test Appointments";
                    PbTestType.Image = Properties.Resources.eye;
                    break;

                case clsTestTypes.enTestType.WrittenTest:
                    labelTitle.Text = "Written Test Appointments";

                    PbTestType.Image = Properties.Resources.test__2_;
                    break;
                case clsTestTypes.enTestType.streetTest:

                    labelTitle.Text = "Street Test Appointments";
                    PbTestType.Image = Properties.Resources.car;
                    break;

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormListAppointmentTest_Load(object sender, EventArgs e)
        {
            _LoadTitleAndImageForTestType();
            userControl_LocalDrivingApplicationInfo1.LoadData(_AppID);
            Appointments = clsTestAppointments.GetAllAppointmentTests(_AppID, (int)_TestType);
            dgvLicenseTestAppointments.DataSource = Appointments;
            labelRecords.Text = dgvLicenseTestAppointments.Rows.Count.ToString();
            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {
                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 130;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 200;

                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 150;

                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 100;
            }




        }

        private void editApppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormScheduleTest frm = new FormScheduleTest(_AppID, _TestType, (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
            FormListAppointmentTest_Load(null, null);
        }

        private void deleteAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this appointment ? ", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (clsTestAppointments.Delete((int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Deleted Successfully", "Done", MessageBoxButtons.OK);
                    FormListAppointmentTest_Load(null, null);


                }
                else
                {

                    MessageBox.Show("Failed Delete the Appointment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

        private void btnAddAppoinment_Click(object sender, EventArgs e)
        {
            clsLocaleDrivingLicenseApplication localeDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(_AppID);

            if (localeDrivingLicenseApplication.IsThereAnActiveScheduleTest(_TestType))
            {

                MessageBox.Show("there is an active appointment for this test type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            clsTests test = localeDrivingLicenseApplication.GetLastTest(_TestType);
            if (test == null)
            {
                FormScheduleTest frm1 = new FormScheduleTest(_AppID, _TestType);
                frm1.StartPosition = FormStartPosition.CenterScreen;
                frm1.ShowDialog();
                FormListAppointmentTest_Load(null, null);
                return;

            }
            if (test.TestResult)
            {
                MessageBox.Show(("This person Passed the test "), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FormScheduleTest frm = new FormScheduleTest(_AppID, _TestType);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
            FormListAppointmentTest_Load(null, null);






        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTakeaTest frm = new FormTakeaTest(_TestType, (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
            FormListAppointmentTest_Load(null, null);
        }

        private void dgvLicenseTestAppointments_DoubleClick(object sender, EventArgs e)
        {

            FormTakeaTest frm = new FormTakeaTest(_TestType, (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
            FormListAppointmentTest_Load(null, null);

        }
    }
}
