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
using WindowsFormsPresentationLayer_DVLD_.Properties;

namespace WindowsFormsPresentationLayer_DVLD_
{

    public partial class UserControl_AddPerson : UserControl
    {
        private bool[] First = new bool[8];
        public int Count = 0;
        public enMode Mode = enMode.Add;
        clsPeople _Person;


        public UserControl_AddPerson()
        {
            InitializeComponent();
          
        }

        private void _LoadCountries()
        {
            DataTable Table = clsCountry.GetAllCountries();

            foreach (DataRow Row in Table.Rows)
            {

                comboBoxCountry.Items.Add(Row[1].ToString());

            }
            comboBoxCountry.SelectedIndex = comboBoxCountry.FindString(("Syria"));


        }
        private void UserControl_AddPerson_Load(object sender, EventArgs e)

        {
            
            _LoadCountries();
            _Person=new clsPeople();
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
            dateTimePicker1.Value = dateTimePicker1.MaxDate;
            dateTimePicker1.MinDate = DateTime.Now.AddYears(-100);
            if (radioButtonFemale.Checked)
            {
                pictureBoxImage.Image = Resources.user_female__1_;

            }
            else
            {
                pictureBoxImage.Image = Resources.user__1_;
            }

            linkLabelRemoveImage.Visible = (pictureBoxImage.ImageLocation != null);
            radioButtonMale.Checked = true;


            if (Mode == enMode.Add)
            {

                First[0] = true;
                First[1] = true;
                First[2] = true;
                First[3] = true;
                First[4] = true;
                First[5] = true;
                First[6] = true;
                First[7] = true;


            }
            else
            {

                First[0] = false;
                First[1] = false;
                First[2] = false;
                First[3] = false;
                First[4] = false;
                First[5] = false;
                First[6] = false;
                First[7] = false;
            }


        }


        private void linkLabelSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;
                pictureBoxImage.ImageLocation=path;
                linkLabelRemoveImage.Visible = true;

            }

        }


        private void linkLabelRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBoxImage.ImageLocation = null;
            if (radioButtonMale.Checked)
                pictureBoxImage.Image = Properties.Resources.user__1_;
            else
            {
                pictureBoxImage.Image = Properties.Resources.user_female__1_;
            }
            linkLabelSetImage.Visible = true;
        }

      

        
        private void maskedTextBoxEnter(object sender, EventArgs e)
        {

            MaskedTextBox maskedTextBox = (MaskedTextBox)sender;
          
            maskedTextBox.Parent.Text=maskedTextBox.Parent.Tag.ToString();
          if (First[int.Parse(maskedTextBox.Tag.ToString())])
            {
                maskedTextBox.Text = "";
                First[int.Parse(maskedTextBox.Tag.ToString())] = false;

            }
        }

        private void comboBoxCountryEnter(object sender, EventArgs e)
        { comboBoxCountry.Parent.Text=comboBoxCountry.Parent.Tag.ToString(); }
        

        private void maskedTextBox_Leave(object sender, EventArgs e)
        {
            MaskedTextBox maskedTextBox = (MaskedTextBox)sender;
            maskedTextBox.Parent.Text = "";


        }

        private void maskedTextBox_Validating(object sender, CancelEventArgs e)
        {
            MaskedTextBox maskedTextBox = (MaskedTextBox)sender;

            if (string.IsNullOrEmpty(maskedTextBox.Text.Trim()) || First[int.Parse(maskedTextBox.Tag.ToString())])
            {
                e.Cancel = true;
                errorProvider1.SetError(maskedTextBox, "This field is required!");

                return;
            }
            else
            {
                errorProvider1.SetError(maskedTextBox, null);
            }
         

        }
        public void LoadDataPersonToControl(clsPeople p)
        {
            _Person = p;

            maskedTextBoxFirstName.Text = _Person.FirstName;
            maskedTextBoxLastName.Text = _Person.LastName;
            maskedTextBoxEmail.Text = _Person.Email;
            maskedTextBoxPhone.Text = _Person.Phone;
            maskedTextBoxAddress.Text = _Person.Address;
            maskedTextBoxSecondName.Text = _Person.SecondName;
            maskedTextBoxthirdName.Text = _Person.ThirdName;
            comboBoxCountry.SelectedIndex =comboBoxCountry.FindString(clsCountry.FindByCountryID(_Person.Country_ID).CountryName);
            labelPersonID.Text = _Person.Person_ID.ToString();
            dateTimePicker1.Value = _Person.DateOfBirth;
            maskedTextBoxNAtionalNum.Text = _Person.National_Number;
            if (_Person.Gender == 0)
            {radioButtonMale.Checked = true;


            }
            else
            {
             radioButtonFemale.Checked = true;
            }
            if (_Person.ImagePath != "")
            {
             pictureBoxImage.ImageLocation = _Person.ImagePath;
             linkLabelRemoveImage.Visible = true;

            }





        }

        private void maskedTextBoxEmail_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(maskedTextBoxEmail.Text) || First[int.Parse(maskedTextBoxEmail.Tag.ToString())]) {

                e.Cancel = true;
                errorProvider1.SetError(maskedTextBoxEmail, "Enter Your Email");
                return;

            }
            else
            {
                errorProvider1.SetError(maskedTextBoxEmail, null);


            }
            if(!clsValidation.ValidateEmail(maskedTextBoxEmail.Text))
            {


                e.Cancel = true;
                errorProvider1.SetError(maskedTextBoxEmail, "Enter valid Email");
               


            }
            else
            {
                
                errorProvider1.SetError(maskedTextBoxEmail, null);
            }

        }




        private void radioButtonFemale_Click(object sender, EventArgs e)
        {
            if (pictureBoxImage.ImageLocation == null)
            {
                pictureBoxImage.Image = Resources.user_female__1_;

            }
        }

        private void radioButtonMale_Click(object sender, EventArgs e)
        {
            if (pictureBoxImage.ImageLocation == null)
            {

                pictureBoxImage.Image = Resources.user__1_;
            }
        }

        private void maskedTextBoxNationalNum_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(maskedTextBoxNAtionalNum.Text) || First[int.Parse(maskedTextBoxNAtionalNum.Tag.ToString())]) { 

                e.Cancel = true;
            errorProvider1.SetError(maskedTextBoxNAtionalNum, "this field is required");
                return;

        }
            else
            {
                errorProvider1.SetError(maskedTextBoxNAtionalNum, null);
               
            }

            if (!clsValidation.IsNumber(maskedTextBoxNAtionalNum.Text))
            {
                e.Cancel=true;
                errorProvider1.SetError(maskedTextBoxNAtionalNum, "the input is not valid");
                maskedTextBoxNAtionalNum.Focus();
                return;


            }
            else
            {
                errorProvider1.SetError(maskedTextBoxNAtionalNum, null);
               
            }

         
        }

        
        private void maskedTextBoxPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(maskedTextBoxPhone.Text)|| First[int.Parse(maskedTextBoxPhone.Tag.ToString())]) {
                e.Cancel = true;
                errorProvider1.SetError(maskedTextBoxPhone, "this is a required field");
                return;

            }
            else
            {
                errorProvider1.SetError(maskedTextBoxPhone, null);

            }

            if (!clsValidation.IsNumber(maskedTextBoxPhone.Text))
            {
                e.Cancel= true;
                errorProvider1.SetError(maskedTextBoxPhone, "Enter only numbers");




            }
            else
            {
                errorProvider1.SetError(maskedTextBoxPhone, null);
            }
        }
    }
    
}

