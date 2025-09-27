using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;


namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormAddandUpdateLocalDrivingLicenseApplication : Form
    {
        enMode Mode;
        clsApplicationTypes AppType = clsApplicationTypes.Find(1);
        int _SelectedPerson;
        int _LocalLicenseApplicationID;
        clsLocaleDrivingLicenseApplication LocalDrivingLicenseApplication;

        public delegate void DataBack(int AppID);
        public  DataBack Back;
        public FormAddandUpdateLocalDrivingLicenseApplication(int LocalAppID)
        {
            InitializeComponent();
            _LocalLicenseApplicationID=LocalAppID;
          Mode = enMode.Update;
        }
        public FormAddandUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            Mode = enMode.Add;
        }
        void LoadData()
        {
            userControlPersonWithFilter1.FilterEnabled = false;
          LocalDrivingLicenseApplication=clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(_LocalLicenseApplicationID);
            if (null == LocalDrivingLicenseApplication)
            {

               MessageBox.Show("the Operation Failed","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);  
                this.Close();
                return;
            }
            userControlPersonWithFilter1.LoadPersonInfo(LocalDrivingLicenseApplication.PersonID);
            comboBox1.SelectedIndex = comboBox1.FindString(clsLicenseClasses.FindByID(LocalDrivingLicenseApplication.ClassID).ClassName);
            labelApplicationID.Text=LocalDrivingLicenseApplication.LocalLicenseAppID.ToString();
            labelAppDAte.Text = LocalDrivingLicenseApplication.AppDate.ToString();
            labelUserName.Text=LocalDrivingLicenseApplication.UserID.ToString();
            labelFees.Text=LocalDrivingLicenseApplication.PaidFees.ToString();


         
        }
        private void _RefreshDefaultData()
        {

            _LoadLicenseClasses();
            if (Mode == enMode.Add)
            {
                labelTitle.Text = "Add New Local Driving Licenses Application";
                this.Text = "Add New Local Driving Licenses Application";
                LocalDrivingLicenseApplication = new clsLocaleDrivingLicenseApplication();
                tabPageApplicationInfo.Enabled = false;
                comboBox1.SelectedIndex = 2;
                labelFees.Text=clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString();
                labelUserName.Text=clsUserSettings.CurrentUser.UserName;
                labelAppDAte.Text=DateTime.Now.ToString();

              userControlPersonWithFilter1.FocusTextBox();


            }
            else
            {

                labelTitle.Text = "Update Local Driving Licenses Application";
                this.Text= "Update Local Driving Licenses Application";
                tabPageApplicationInfo.Enabled = true;
            }


            timer1.Enabled = true;
         

        }
        private void _LoadLicenseClasses()
        {
            DataTable Table = clsLicenseClasses.GetAllClassName();
            foreach (DataRow dt in Table.Rows)
            {
                comboBox1.Items.Add(dt["ClassName"]);



            }
        }
        private void FormAddNewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {

            _RefreshDefaultData();
            if (Mode == enMode.Update)
                LoadData();



            
        }

        

        private void buttonSave_Click_1(object sender, EventArgs e)
        {
            int LicenseClassID=clsLicenseClasses.FindByName(comboBox1.Text).ClassID;    
            if (DateTime.Now.Year -userControlPersonWithFilter1 .SelectedPersonInfo.DateOfBirth.Year < clsLicenseClasses.FindByName(comboBox1.Text).Age)
            {
                MessageBox.Show("this application Can not be accepted because the person's age smaller than the person's age required for this class ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            int n1 = clsLocaleDrivingLicenseApplication.GetActiveApplicationIDForLicenseClass(userControlPersonWithFilter1.PersonID, clsApplication.enApplicationType.NewDrivingLicense, clsLicenseClasses.FindByName(comboBox1.Text).ClassID);

            if (n1 != -1)
            {
                MessageBox.Show("this person has already activated Application from (" + comboBox1.Text + " ) it is Number ApplicationID = " + n1.ToString(), "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (clsLicense.IsExistAnActiveLicenseClass(userControlPersonWithFilter1.PersonID,LicenseClassID))
            {
                MessageBox.Show("this person has already Completed Application from (" + comboBox1.Text + " )", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            

            LocalDrivingLicenseApplication.ClassID = clsLicenseClasses.FindByName(comboBox1.Text).ClassID;
              LocalDrivingLicenseApplication.AppDate=DateTime.Now;
              LocalDrivingLicenseApplication.AppStatus=clsApplication.enApplicationStatus.New;
              LocalDrivingLicenseApplication.PersonID = _SelectedPerson;
              LocalDrivingLicenseApplication.LastUpdate=DateTime.Now;
              LocalDrivingLicenseApplication.AppTypeID = AppType.App_ID;
              LocalDrivingLicenseApplication.PaidFees= AppType.Fees;
              LocalDrivingLicenseApplication.UserID=clsUserSettings.CurrentUser.UserID;

            if (LocalDrivingLicenseApplication.Save())
            {
                labelApplicationID.Text = LocalDrivingLicenseApplication.LocalLicenseAppID.ToString();
                Mode = enMode.Update;

                labelTitle.Text = "Update Local Driving Licenses Application";
                this.Text = "Update Local Driving Licenses Application";

                MessageBox.Show("Added Successfully");

                Back?.Invoke(_LocalLicenseApplicationID);
           
            }
            else
            {
                MessageBox.Show("Failed the operation", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            }
        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update) {
                buttonSave.Enabled = true;
                tabPageApplicationInfo.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["tabPageApplicationInfo"];
                comboBox1.Focus();

                return ;
            
            
            
            }
            if (userControlPersonWithFilter1.PersonID ==-1)
            {
                MessageBox.Show("Please Select a person ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                tabPageApplicationInfo.Enabled = true;
                buttonSave.Enabled = true;  
                tabControl1.SelectedTab = tabControl1.TabPages["tabPageApplicationInfo"];
                comboBox1.Focus();


            }
         
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAddandUpdateLocalDrivingLicenseApplication_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(Back!= null)
            Back.Invoke(_LocalLicenseApplicationID);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelAppDAte.Text = DateTime.Now.ToString();
        }

        private void userControlPersonWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPerson = obj;
        }

        private void FormAddandUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            userControlPersonWithFilter1.FocusTextBox();
        }
    }
}
