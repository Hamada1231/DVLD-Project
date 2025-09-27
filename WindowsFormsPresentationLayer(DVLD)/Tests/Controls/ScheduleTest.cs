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

namespace WindowsFormsPresentationLayer_DVLD_.Tests.TestTypes
{
    public partial class ScheduleTest : UserControl
    {
       enum enMode { Add=0,Update=1}
        enMode Mode = enMode.Add;

        enum enModeCreation { FirstTime=0, RetakeTest=1}

        enModeCreation modeCreation=enModeCreation.FirstTime;

        private clsTestTypes.enTestType _TestTypeID=clsTestTypes.enTestType.VisionTest;
        private clsTestAppointments _TestAppointment;
        private int _TestAppointmentID=-1;
        private clsLocaleDrivingLicenseApplication _LocaleDrivingLicenseApplication;
        private int _LocaleDrivingLicenseApplicationID = -1;
        
        public clsTestTypes.enTestType TestType
        {

            get { return _TestTypeID; }

            set { _TestTypeID = value;
                switch (_TestTypeID)
                {
                    case clsTestTypes.enTestType.VisionTest:
                        groupBoxTestType.Text = "Vision Test";
                        pictureBoxTest.Image = Properties.Resources.eye;
                        break;

                    case clsTestTypes.enTestType.WrittenTest:
                        groupBoxTestType.Text = "Written Test";

                        pictureBoxTest.Image = Properties.Resources.test__2_;
                        break;
                    case clsTestTypes.enTestType.streetTest:

                        groupBoxTestType.Text = "Street Test";
                        pictureBoxTest.Image = Properties.Resources.car;
                        break;
                }
            
            
           }
        }
        public ScheduleTest()
        {
            InitializeComponent();
        }
        public void LoadInfo(int LocalAppID, int TestAppointmentID = -1)
        {
            if (TestAppointmentID == -1)
            {
                Mode = enMode.Add;
            }
            else
            {
                Mode = enMode.Update;
            }

            _LocaleDrivingLicenseApplicationID = LocalAppID;
            _TestAppointmentID = TestAppointmentID;
            _LocaleDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(_LocaleDrivingLicenseApplicationID);
            if (_LocaleDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error : this localApplicationID is not Exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonSave.Enabled = false;
                return;
            }

            if (_LocaleDrivingLicenseApplication.DoesAttend(_TestTypeID))
            {
                modeCreation = enModeCreation.RetakeTest;

            }
            else
            {
                modeCreation = enModeCreation.FirstTime;
            }
            if (modeCreation == enModeCreation.RetakeTest)
            {
                labelTestTitle.Text = "Schedule Retake Test";
                groupBoxRetakeTest.Enabled = true;
                labelRetakTestID.Text = "0";
                labelFeesRetakeTest.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).Fees.ToString();
              
                


            }
            else
            {

                labelTestTitle.Text = "Schedule Test";
                groupBoxRetakeTest.Enabled = false;
                labelRetakTestID.Text = "N/A";
                labelFeesRetakeTest.Text = "0";

            }

            {
                labelLocal.Text = _LocaleDrivingLicenseApplicationID.ToString();
                labelTrial.Text = clsLocaleDrivingLicenseApplication.TotalTrialsPerTest(_LocaleDrivingLicenseApplicationID, _TestTypeID).ToString();

                labelName.Text = _LocaleDrivingLicenseApplication.FullName;

                labelClassName.Text = _LocaleDrivingLicenseApplication.ClassInfo.ClassName;
                if (Mode == enMode.Add)
                {
                    labelFees.Text = clsTestTypes.FindByID(_TestTypeID).Fees.ToString();

                    dateTimePicker1.MinDate = DateTime.Now;

                    labelRetakTestID.Text = "N/A";

                    _TestAppointment = new clsTestAppointments();


                }
                else
                {
                    if (!_LoadTestAppointmentData())
                        return;

                }

                if (!_HandleIsThereActiveTestAppointment())
                    return;

                if (!_HandleLockedAppointment())
                    return;

                if (!_HandlePrviousTestConstraint())
                    return;

                labelTotalFees.Text = (Convert.ToSingle(labelFees.Text) + Convert.ToSingle(labelFeesRetakeTest.Text)).ToString();
            }

        }
        private bool _HandlePrviousTestConstraint()
        {
            //we need to make sure that this person passed the prvious required test before apply to the new test.
            //person cannno apply for written test unless s/he passes the vision test.
            //person cannot apply for street test unless s/he passes the written test.

            switch (_TestTypeID)
            {
                case clsTestTypes.enTestType.VisionTest:
                    //in this case no required prvious test to pass.
                    labelUSerMessage.Visible = false;

                    return true;

                case clsTestTypes.enTestType.WrittenTest:
                    //Written Test, you cannot sechdule it before person passes the vision test.
                    //we check if pass visiontest 1.
                    if (!_LocaleDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestType.VisionTest))
                    {
                        labelUSerMessage.Text = "Cannot Schedule, Vision Test should be passed first";
                        groupBoxRetakeTest.Enabled = false;
                        labelUSerMessage.Visible = true;
                        buttonSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        return false;
                    }
                    else
                    {
                        labelUSerMessage.Visible = false;
                        buttonSave.Enabled = true;
                        dateTimePicker1.Enabled = true;
                    }


                    return true;

                case clsTestTypes.enTestType.streetTest:

                    //Street Test, you cannot sechdule it before person passes the written test.
                    //we check if pass Written 2.
                    if (!_LocaleDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestType.WrittenTest))
                    {
                        labelUSerMessage.Text = "Cannot Sechule, Written Test should be passed first";
                        labelUSerMessage.Visible = true;
                        buttonSave.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        return false;
                    }
                    else
                    {
                        labelUSerMessage.Visible = false;
                        buttonSave.Enabled = true;
                        dateTimePicker1.Enabled = true;
                    }


                    return true;

            }
            return true;

        }
        private bool _HandleLockedAppointment()
        {

            if (_TestAppointment.Locked)
            {
                labelUSerMessage.Visible = true;
                labelUSerMessage.Text = "Person already sat for the test, appointment loacked.";
                dateTimePicker1.Enabled = false;
                groupBoxRetakeTest.Enabled = false;
                buttonSave.Enabled = false;
                return false;

            }
            return true;
        }
        private bool _HandleIsThereActiveTestAppointment()
        {
            if (Mode == enMode.Add && _LocaleDrivingLicenseApplication.IsThereAnActiveScheduleTest(_TestTypeID))
            {
                labelUSerMessage.Visible = true;
                labelUSerMessage.Text = "There is an active appointment for this person { " + _LocaleDrivingLicenseApplication.FullName + " } ";
                buttonSave.Enabled = false;
                groupBoxRetakeTest.Enabled=false;
                dateTimePicker1.Enabled = false;
                return false;

            }
            return true;
        }
        private bool _LoadTestAppointmentData()
        {

            _TestAppointment = clsTestAppointments.Find(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show("Error : this appointment is not exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonSave.Enabled = false;
                return false;
            }
            labelFees.Text=_TestAppointment.PaidFees.ToString() ;
            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 1)
            {
                dateTimePicker1.MinDate=DateTime.Now;

            }
            else
            {dateTimePicker1.MinDate=_TestAppointment.AppointmentDate;

            }
            dateTimePicker1.Value= _TestAppointment.AppointmentDate;

            if (_TestAppointment.RetakeAppID != -1)
            {
                labelRetakTestID.Text=_TestAppointment.RetakeAppID.ToString();
                labelFeesRetakeTest.Text=_TestAppointment.RetakeAppInfo.PaidFees.ToString();
            }
            return true;

        }
        private bool _HandleRetakeApplication()
        {
            if (Mode == enMode.Add && modeCreation == enModeCreation.RetakeTest)
            {
                clsApplication app = new clsApplication();
                app.AppStatus = clsApplication.enApplicationStatus.Completed;
                app.AppTypeID = (int)_TestTypeID;
                app.PaidFees = Convert.ToSingle(labelFeesRetakeTest.Text);
                app.PersonID = _LocaleDrivingLicenseApplication.PersonID;
                app.LastUpdate = DateTime.Now;
                app.AppDate = DateTime.Now;
                app.UserID = clsUserSettings.CurrentUser.UserID;
                if (!app.Save())
                {
                    MessageBox.Show("Error : Failed create application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                _TestAppointment.RetakeAppID = app.AppID;
                labelRetakTestID.Text=app.AppID.ToString();
            }
            return true;
        }
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.AppointmentDate = dateTimePicker1.Value;
            _TestAppointment.LocalDrivingLicenseAppID = _LocaleDrivingLicenseApplicationID;
            _TestAppointment.UserID = clsUserSettings.CurrentUser.UserID;
            _TestAppointment.PaidFees = Convert.ToSingle(labelFees.Text);
            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully","saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
                Mode = enMode.Update;
            }
            else
            {
                MessageBox.Show("Failed Add Appointment","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }




        }


    }
}
