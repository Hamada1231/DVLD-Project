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
    public partial class FormScheduleTest : Form
    {
        private int  _LocalAppID=-1;
        private int _AppointmentID = -1;
        private clsTestTypes.enTestType testType;


        public FormScheduleTest(int LocaID,clsTestTypes.enTestType testType ,int AppointmentID=-1) { 
            InitializeComponent();
        
        _LocalAppID = LocaID;
        this.testType = testType;
        _AppointmentID = AppointmentID;

        
        
        }

        private void FormBookTestappointment_Load(object sender, EventArgs e)
        {
            scheduleTest1.TestType = testType;
            scheduleTest1.LoadInfo(_LocalAppID, _AppointmentID);
        }

        private void scheduleTest1_Load(object sender, EventArgs e)
        {

        }
    }
}
