using System.IO;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;
using WindowsFormsPresentationLayer_DVLD_.Properties;

namespace WindowsFormsPresentationLayer_DVLD_
{
 
    public partial class UserControlPersonInfo : UserControl
    {

        private int _PersonID = -1;

        private clsPeople _Person;

        public int PersonID
        {

            get { return _PersonID; }

        }
        public clsPeople SelectedPerson {  get { return _Person; } }
        public UserControlPersonInfo()
        {
            InitializeComponent();
        }


        private void _LoadImage() { 
            if (_Person.Gender == 0)
            {
                pictureBoxPersonl.Image = Resources.user__1_;
            }
            else
            {
                pictureBoxPersonl.Image = Properties.Resources.user_female__1_;
            }
            if (_Person.ImagePath != "")
            {
                string Path = _Person.ImagePath;

                if (!File.Exists(Path))
                {
                    MessageBox.Show("Could not find the image ", "Failed",MessageBoxButtons.OK ,MessageBoxIcon.Error);
                    return;

                }
                pictureBoxPersonl.ImageLocation = _Person.ImagePath;
            }

        }
        private void _LoadDataPerson()
        {
            _PersonID = _Person.Person_ID;

            labelPersonID.Text = _Person.Person_ID.ToString();
            labelFullName.Text = _Person.FullName;
            labelNtionalnum.Text = _Person.National_Number;
            labelPhone.Text = _Person.Phone;
            labelCountry.Text = clsCountry.FindByCountryID(_Person.Country_ID).CountryName;
            labelDataeOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            labelEmail.Text = _Person.Email;
            labelAddress.Text = _Person.Address;
            labelGendor.Text = (_Person.Gender == 0) ? "Male" : "Female";
            _LoadImage();


        }
        public void LoadData(int PersonID)
        {
            _Person=clsPeople.FindPersonByID(PersonID);
            if (_Person == null)
            {
                _ResetControl();
                MessageBox.Show("this person is not exist","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
               
            }


            _LoadDataPerson();





        }

        public void LoadData(string NationalNum)
        {
            _Person = clsPeople.FindPersonByNationalNum(NationalNum);
            if (_Person == null)
            {
                _ResetControl();

                MessageBox.Show("this person is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }


            _LoadDataPerson();





        }
        public  void _ResetControl()
        {
            
            labelPersonID.Text = "[???????]";
            labelFullName.Text = "[???????]";
            labelEmail.Text = "[???????]";
            labelCountry.Text = "[???????]";
            labelAddress.Text = "[???????]";
            labelGendor.Text = "[???????]";
            labelNtionalnum.Text = "[???????]";
            labelPhone.Text = "[???????]";
            labelGendor.Text = "[???????]";
            labelDataeOfBirth.Text = "[???????]";
            pictureBoxPersonl.Image = Resources.user__1_;
            

        }

        private void linkLabelEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new FormAddAndUpdatePerson(_PersonID);
            frm.ShowDialog();
            LoadData(_PersonID);
        }

        private void UserControlPersonInfo_Load(object sender, System.EventArgs e)
        {

        }
    }
}
