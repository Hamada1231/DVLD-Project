using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;

namespace WindowsFormsPresentationLayer_DVLD_.Tests.Controls
{
    public partial class ScheduledTest : UserControl
    {
        private clsTestAppointments TestAppointment;
        private clsTestTypes.enTestType _TestTypeID;

        private int _TestID = -1;
        public int TestID
        {
            get
            {
                return _TestID;
            }
        }
        private int _TestAppointmetID = -1;
        public int TestAppointmetID
        {
            get { return _TestAppointmetID; }
        }
        private clsLocaleDrivingLicenseApplication LocaleDrivingLicenseApplication;
        public clsTestTypes.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set { _TestTypeID = value;
                switch (_TestTypeID)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pictureBoxTest.Image = Properties.Resources.eye;
                        break;

                    case clsTestTypes.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";

                        pictureBoxTest.Image = Properties.Resources.test__2_;
                        break;
                    case clsTestTypes.enTestType.streetTest:

                        gbTestType.Text = "Street Test";
                        pictureBoxTest.Image = Properties.Resources.car;
                        break;
                }




            }
        }

        public ScheduledTest()
        {
            InitializeComponent();
        }

        public void LoadInfo(int AppointmentID)
        {
            _TestAppointmetID = AppointmentID;

            TestAppointment = clsTestAppointments.Find(AppointmentID);
            if (TestAppointment == null)
            {
                MessageBox.Show("Error : This Appointment is not Exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmetID = -1;

                return;
            }
            _TestID = TestAppointment.TestID;
            LocaleDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(TestAppointment.LocalDrivingLicenseAppID);
            if (LocaleDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error : this local Driving license application is not exist ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            labelLocal.Text=LocaleDrivingLicenseApplication.LocalLicenseAppID.ToString();
            labelName.Text = LocaleDrivingLicenseApplication.FullName;
            labelFees.Text=TestAppointment.PaidFees.ToString();
            labelClassName.Text = LocaleDrivingLicenseApplication.ClassInfo.ClassName;
            dateTimePicker1.Value = TestAppointment.AppointmentDate;

            labelTrial.Text=LocaleDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();

            labelTestID.Text = (_TestID == -1) ? "Not Taken yet " : _TestID.ToString();


        }
    } }