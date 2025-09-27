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
    public partial class FormAddAndUpdateUser : Form
    {
        public enum enMode { AddNew=0,Update=1}
        enMode Mode;
        int _UserID;
        clsUser _User;
       

        public FormAddAndUpdateUser()
        {

            InitializeComponent();
            Mode= enMode.AddNew;

        }
        public FormAddAndUpdateUser(int UserID)
        {
            InitializeComponent();
            Mode=enMode.Update;
            _UserID = UserID;



        }

        private void LoadData()
        {
            _User = clsUser.FindByUserID(_UserID);
            if (_User == null)
            {
                MessageBox.Show("Failed the operation");
                this.Close();
                return;
            }
            userControlPersonWithFilter1.FilterEnabled = false;
            labelTitle.Text = "Update User";
            userControlPersonWithFilter1.LoadPersonInfo(_User.PersonID);
            labelUserID.Text = _User.UserID.ToString();
            textBoxUserName.Text = _User.UserName;
            textBoxPassword.Text = _User.Password;
            textBoxCofirmPassword.Text = _User.Password;
            checkBoxActive.Checked= _User.IsActive;
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _ResetData()
        {
            if (Mode == enMode.AddNew)
            {
                labelTitle.Text = "Add New User";
                _User = new clsUser();
                tabPageUserInfo.Enabled=false;
              userControlPersonWithFilter1.FocusTextBox();
            }
            else
            {
                labelTitle.Text = "Update User";
                this.Text = "Update User";

                tabPageUserInfo.Enabled = true;
                buttonSave.Enabled = true;


            }

            textBoxCofirmPassword.Text = "";
            textBoxUserName.Text = "";
            textBoxPassword.Text = "";
            checkBoxActive.Checked = true;

        }
        private void AddAndUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetData();
            if(Mode==enMode.Update)
            LoadData();
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {

            if (Mode == enMode.Update)
            {
                tabPageUserInfo.Enabled = true;
                buttonSave.Enabled=true;
                textBoxUserName.Focus();
                tabControl1.SelectedTab = tabControl1.TabPages["TabPageUserInfo"];
                return;
            }
            if (userControlPersonWithFilter1.PersonID != -1)
            {
                if (clsUser.IsExistByPersonID(userControlPersonWithFilter1.PersonID))
                {




                    MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   userControlPersonWithFilter1.FocusTextBox();

                }
                else
                {

                    tabPageUserInfo.Enabled = true;
                    buttonSave.Enabled = true;
                    textBoxUserName.Focus();
                    tabControl1.SelectedTab = tabControl1.TabPages["TabPageUserInfo"];

                }


            }
            else
            {


                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                userControlPersonWithFilter1.FocusTextBox();

            }
            }

        
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("There are Fields required","Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;

            }
            _User.UserName = textBoxUserName.Text;
            _User.Password = textBoxCofirmPassword.Text;
            _User.PersonID=userControlPersonWithFilter1.PersonID;
            _User.IsActive = checkBoxActive.Checked;
            if (_User.Save())
            {
                Mode = enMode.Update;
                labelUserID.Text = _User.UserID.ToString();    
                _UserID = _User.UserID;
                labelTitle.Text = "Update User";
                this.Text = "Update User";
               

                MessageBox.Show("Added successfully");

            }
            else
            {
                MessageBox.Show("Failed","",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }



        private void textBoxPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPassword.Text))

            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxPassword, "Please Enter password");
                textBoxPassword.Focus();
                return;

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxPassword, null);
               
            }
            if (textBoxPassword.Text.Length < 4) {
                e.Cancel = true;
                errorProvider1.SetError(textBoxPassword, "password length must be more than 4 characters long");

            
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxPassword, null);


            }
           
        }


        private void textBoxUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxUserName, "Please Enter User Name");
                textBoxUserName.Focus();
                return;


            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxUserName, null);
            }
            if (Mode == enMode.AddNew)
            {

                if (clsUser.IsExistUserName(textBoxUserName.Text))
                {
                    e.Cancel = true;

                    errorProvider1.SetError(textBoxUserName, "this Username is existed");
                    return;
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(textBoxUserName, null);

                }
            }
            else
            {
                if (_User.UserName != textBoxUserName.Text.Trim())
                {
                    if (clsUser.IsExistUserName(textBoxUserName.Text))
                    {

                        e.Cancel = true;

                        errorProvider1.SetError(textBoxUserName, "this Username is existed");
                        return;
                    }
                    else
                    {


                        errorProvider1.SetError(textBoxUserName, null);
                    }

                }



            }

        }

        private void textBoxCofirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (textBoxCofirmPassword.Text.Trim() != textBoxPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxCofirmPassword, "Password does not match");


            }
            else
            {
                errorProvider1.SetError(textBoxCofirmPassword, null);

            }
        }

        private void FormAddAndUpdateUser_Activated(object sender, EventArgs e)
        {
            userControlPersonWithFilter1.FocusTextBox();
        }

        private void tabPageUserInfo_Enter(object sender, EventArgs e)
        {

            textBoxUserName.Focus();
        }


        private void tabControl1_TabIndexChanged(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex == 1)
            {
                textBoxUserName.Focus();
            }
        }
    }
}
