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
using WindowsFormsPresentationLayer_DVLD_.Applications.LocalDrivingLicesnseApplication;
using WindowsFormsPresentationLayer_DVLD_.Licenses;
using WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense;
using WindowsFormsPresentationLayer_DVLD_.Tests;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormManageLocalDrivingLicenseApplication : Form
    {
       private static DataTable _LocalDrivingApplications;

        public FormManageLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormManageLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
             comboBoxFilter.SelectedIndex = 0;
            _LocalDrivingApplications = clsLocaleDrivingLicenseApplication.GetAllApplications();

            if (_LocalDrivingApplications == null)
            {

                MessageBox.Show("Failed");
                this.Close();
                return;
            }
            dataGridView1.DataSource = _LocalDrivingApplications;

            labelRecords.Text = dataGridView1.Rows.Count.ToString();

            if (dataGridView1.Rows.Count > 0) {

                dataGridView1.Columns[0].HeaderText = "D.L.AppID";
                dataGridView1.Columns[0].Width = 95;


                dataGridView1.Columns[1].HeaderText = "App ID";
                dataGridView1.Columns[1].Width = 95;

                dataGridView1.Columns[2].HeaderText = "Class Name";
                dataGridView1.Columns[2].Width = 170;



                dataGridView1.Columns[4].HeaderText = "National Num";
                dataGridView1.Columns[4].Width = 130;



                dataGridView1.Columns[4].HeaderText = "Full Name";
                dataGridView1.Columns[4].Width = 230;

                dataGridView1.Columns[5].HeaderText = "App Date";
                dataGridView1.Columns[5].Width = 130;

                dataGridView1.Columns[6].HeaderText = "Passed Tests";
                dataGridView1.Columns[6].Width = 90;


                dataGridView1.Columns[7].HeaderText = "Status";
                dataGridView1.Columns[7].Width = 100;
            }

        }

        private void buttonAddLocal_Click(object sender, EventArgs e)
        {
            FormAddandUpdateLocalDrivingLicenseApplication App = new FormAddandUpdateLocalDrivingLicenseApplication();
            App.StartPosition = FormStartPosition.CenterParent;
            App.ShowDialog();

            FormManageLocalDrivingLicenseApplication_Load(null, null);
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxFilter.Text == "None")
            {
                comboBoxStatus.Visible = false;
                textBoxFilter.Visible = false;
                FormManageLocalDrivingLicenseApplication_Load(null, null);
                return;
            }

            if(comboBoxFilter.Text == "Status")
            {
                comboBoxStatus.Visible = true;
                textBoxFilter.Visible = false;
                comboBoxStatus.SelectedIndex = 0;
                return;
            }

            comboBoxStatus.Visible = false;
            textBoxFilter.Visible = true;
            textBoxFilter.Text = "";
            textBoxFilter.Focus();

           
        }


        private void comboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "Status";
            _LocalDrivingApplications.DefaultView.RowFilter = string.Format("[{0}] Like '%{1}%'", FilterColumn, comboBoxStatus.Text);
            labelRecords.Text=dataGridView1.Rows.Count.ToString();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
          
                clsLocaleDrivingLicenseApplication licenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID((int)dataGridView1.CurrentRow.Cells[0].Value);

                int NumPassedTests = (int)dataGridView1.CurrentRow.Cells[6].Value;
                bool IsLicenseExist = licenseApplication.IsLicenseIssued();
     
                toolStripMenuItemCaneled.Enabled = licenseApplication.AppStatus == clsApplication.enApplicationStatus.New;
            toolStripMenuItemShowLicenseDetalis.Enabled = IsLicenseExist;
                toolStripMenuItemDelete.Enabled = licenseApplication.AppStatus == clsApplication.enApplicationStatus.New; ;

                toolStripMenuItemEditAppliction.Enabled= licenseApplication.AppStatus == clsApplication.enApplicationStatus.New;

                toolStripMenuItemIssueDrivingLicense.Enabled = NumPassedTests == 3 && !IsLicenseExist&&licenseApplication.AppStatus==clsApplication.enApplicationStatus.New;



                toolStripMenuItemScheduleTests.Enabled = licenseApplication.AppStatus==clsApplication.enApplicationStatus.New && NumPassedTests != 3;

                bool PassedVision = licenseApplication.DoesPassTestType(clsTestTypes.enTestType.VisionTest);
                bool PassedWritten = licenseApplication.DoesPassTestType(clsTestTypes.enTestType.WrittenTest);
                bool PassedStreen = licenseApplication.DoesPassTestType(clsTestTypes.enTestType.streetTest);


                if (toolStripMenuItemScheduleTests.Enabled) {

                    visionTestToolStripMenuItem.Enabled = !PassedVision;
                    writtenTestToolStripMenuItem.Enabled = PassedVision && !PassedWritten;
                    drivingTestToolStripMenuItem.Enabled = PassedVision && PassedWritten&& ! PassedStreen;
                
                }
                
                   
                
                





            }

        private void toolStripMenuItemCaneled_Click(object sender, EventArgs e)
        {
            clsLocaleDrivingLicenseApplication localeDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID((int)dataGridView1.CurrentRow.Cells[0].Value);
            if(MessageBox.Show("Are You sure from Cancel this Application ( AppID = "+localeDrivingLicenseApplication.AppID.ToString()+" ) ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (localeDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Canceled Successfully");
                    FormManageLocalDrivingLicenseApplication_Load(null, null); 


                }
                else
                {
                    MessageBox.Show("Failed");
                }

            }
            
        }

        private void toolStripMenuItemEditApplication_Click(object sender, EventArgs e)
        {
          FormAddandUpdateLocalDrivingLicenseApplication app = new FormAddandUpdateLocalDrivingLicenseApplication((int)dataGridView1.CurrentRow.Cells[0].Value);
            app.StartPosition = FormStartPosition.CenterParent;
            app.ShowDialog();
            FormManageLocalDrivingLicenseApplication_Load(null, null);
        }

        private void toolStripMenuItemDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure from delete this Application ?", "Check", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!clsLocaleDrivingLicenseApplication.Delete((int)dataGridView1.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Failed Delete", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Deleted Successfully");

                FormManageLocalDrivingLicenseApplication_Load(null, null);
            }
        }

        private void toolStripMenuItemshowDetails_Click(object sender, EventArgs e)
        {
            FormShowAppLocalDrivingLicensesInfo App = new FormShowAppLocalDrivingLicensesInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            App.StartPosition = FormStartPosition.CenterParent;
            App.ShowDialog();

            FormManageLocalDrivingLicenseApplication_Load(null, null);

        }
        private void _ScheduleTest(clsTestTypes.enTestType testType)
        {

            FormListTestAppointments form = new FormListTestAppointments(testType, (int)dataGridView1.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            FormManageLocalDrivingLicenseApplication_Load(null, null);

        }
        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.VisionTest);
        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.WrittenTest);

        }

        private void drivingTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestType.streetTest);
        }

        private void toolStripMenuItemIssueDrivingLicense_Click(object sender, EventArgs e)
        {
            FormIssueLicense form = new FormIssueLicense((int)dataGridView1.CurrentRow.Cells[0].Value);
            form.StartPosition =(FormStartPosition.CenterParent);
            form.ShowDialog();

            FormManageLocalDrivingLicenseApplication_Load(null, null);

        }

        private void toolStripMenuItemShowLicenseDetalis_Click(object sender, EventArgs e)
        {
            clsLocaleDrivingLicenseApplication local = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID((int)dataGridView1.CurrentRow.Cells[0].Value);
            int licenseID = local.GetALicenseByAppID();
            FormShowLicensesInfo form = new FormShowLicensesInfo(licenseID);
            form.StartPosition =(FormStartPosition.CenterParent);
            form.ShowDialog();
        }

        private void toolStripMenuItemShowLicensesHistory_Click(object sender, EventArgs e)
        {
            clsLocaleDrivingLicenseApplication app = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID((int)dataGridView1.CurrentRow.Cells[0].Value);
            FormHistoryLicenses form = new FormHistoryLicenses(app.PersonID);
            form.StartPosition =(FormStartPosition.CenterParent);
            form.ShowDialog();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {

            FormShowAppLocalDrivingLicensesInfo App = new FormShowAppLocalDrivingLicensesInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            App.StartPosition = FormStartPosition.CenterParent;
            App.ShowDialog();

            FormManageLocalDrivingLicenseApplication_Load(null, null);
        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (comboBoxFilter.Text) 
            {
                case "L.D.ApplicationID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National Num":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;




            }
            if (textBoxFilter.Text.Trim() == "")
            {
                _LocalDrivingApplications.DefaultView.RowFilter = "";
                labelRecords.Text=dataGridView1.Rows.Count.ToString();
                return;
            }
            if (FilterColumn == "LocalDrivingLicenseApplicationID"){

                _LocalDrivingApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, textBoxFilter.Text.Trim());
                
            }
            else
            {

                _LocalDrivingApplications.DefaultView.RowFilter = string.Format("[{0}] Like '%{1}%'", FilterColumn, textBoxFilter.Text.Trim());
            }
            labelRecords.Text = dataGridView1.Rows.Count.ToString();
        }

        private void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (comboBoxFilter.SelectedIndex == 1 || comboBoxFilter.SelectedIndex == 2) { 
            
            
            e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
                    }

        }
    }
}
