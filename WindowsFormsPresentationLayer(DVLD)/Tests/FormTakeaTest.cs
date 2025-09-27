using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormTakeaTest : Form
    {
        
        private int _AppointmentID;
        private clsTests test;
        private clsTestTypes.enTestType _testType;
        public FormTakeaTest(clsTestTypes.enTestType Test, int TestAppointmetID)
        {
            InitializeComponent();
            _AppointmentID = TestAppointmetID;
            _testType = Test;

        }

        private void LoadData()
        {
          
        }
        private void FormTakeaTest_Load(object sender, EventArgs e)
        {
            scheduledTest1.TestTypeID = _testType;
            scheduledTest1.LoadInfo(_AppointmentID);
            if (scheduledTest1.TestAppointmetID == -1)
            {
                buttonSave.Enabled = false;

            }
            else
            {
                if (scheduledTest1.TestID != -1)
                {

                    test = clsTests.Find(scheduledTest1.TestID);

                    if (test.TestResult)
                    {
                        radioButtonPass.Checked = true;
                    }
                    else
                    {
                        radioButtonFail.Checked = true;
                    }
                    textBoxNotes.Text = test.Notes;
                    labelUserMessage.Visible = true;
                    radioButtonFail.Enabled = false;
                    radioButtonPass.Enabled = false;
                }
                else
                {
                    test = new clsTests();
                }
            }
            
        
        }

    

        private void buttonSave_Click(object sender, EventArgs e)
        {
          if(MessageBox.Show("Are you sure you want to save ?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            test.TestResult = radioButtonPass.Checked;
            test.TestAppointmentID = _AppointmentID;
            test.Notes = textBoxNotes.Text.Trim();
            test.UserID=clsUserSettings.CurrentUser.UserID;
            if (test.Save())
            {
                scheduledTest1.labelTestID.Text=test.TestID.ToString();
                MessageBox.Show("Data saved Successfully");

            }
            else
            {
                MessageBox.Show("Failed save data");
            }
           

        }

    }
}
