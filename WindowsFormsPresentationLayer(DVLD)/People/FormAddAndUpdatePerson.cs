using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormAddAndUpdatePerson : Form
    {



            public delegate void DataBackSender(int PersonID);
            public event DataBackSender DataBack;
            enMode Mode;
            private int _PersonID;
            private clsPeople _Person;

            public FormAddAndUpdatePerson()
            {
                 InitializeComponent();
                Mode = enMode.Add;
            userControl_AddPerson1.Mode= enMode.Add;    

            }
            public FormAddAndUpdatePerson(int PersonID)
            {

            InitializeComponent();
            _PersonID = PersonID;

                Mode = enMode.Update;

            userControl_AddPerson1.Mode = enMode.Update;

        }
            private void LoadData()
            {

                _Person = clsPeople.FindPersonByID(_PersonID);

                if (_Person == null)
                {

                    MessageBox.Show("Failed this operation");
                    this.Close();
                    return;

                }

            labelTitle.Text = "Update person";
            userControl_AddPerson1.Mode = enMode.Update;
            userControl_AddPerson1.LoadDataPersonToControl(_Person);


        }
        private void _ResetDefaultValue()
            {
                if (Mode == enMode.Add)
                {

                    labelTitle.Text = "Add New Person";
                userControl_AddPerson1.Mode = enMode.Add;
                    _Person = new clsPeople();
                }
                else
                {
                    labelTitle.Text = "Update Person";


                }



            }


            private void AddandUpdatePerson_Load(object sender, EventArgs e)
            {
            userControl_AddPerson1.maskedTextBoxNAtionalNum.Validating += delegate (Object o1,CancelEventArgs e1)
            {
                if (userControl_AddPerson1.maskedTextBoxNAtionalNum.Text.Trim() != _Person.National_Number.Trim() && clsPeople.IsExistByNationalNum(userControl_AddPerson1.maskedTextBoxNAtionalNum.Text.Trim()))
                {
                    e1.Cancel= true;
                    userControl_AddPerson1.errorProvider1.SetError(userControl_AddPerson1.maskedTextBoxNAtionalNum, "this national number is exist");


                }
                else
                {



                    userControl_AddPerson1.errorProvider1.SetError(userControl_AddPerson1.maskedTextBoxNAtionalNum, null);
                }


            };
             

                   _ResetDefaultValue();

                if (Mode == enMode.Update)
                    LoadData();
            }



        private bool _HandleImageFolder()
        {
            if (_Person.ImagePath != userControl_AddPerson1.pictureBoxImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (Exception ex)
                    {


                    }


                }
                if (userControl_AddPerson1.pictureBoxImage.ImageLocation != null)
                {
                    string SourceImageFile = userControl_AddPerson1.pictureBoxImage.ImageLocation.ToString();
                    if (clsUtil.CopyPictureToProjectFolder(ref SourceImageFile))
                    {

                        userControl_AddPerson1.pictureBoxImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;


                    }
                }
            }
                return true;

            
        }





private void buttonSave_Click(object sender, EventArgs e)

        {
            if (!this.ValidateChildren())
            {

                MessageBox.Show("There are  required fields!","Check",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            if (!_HandleImageFolder()) {
                MessageBox.Show("there is a Problem","Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _Person.Email = userControl_AddPerson1.maskedTextBoxEmail.Text;
            _Person.Address = userControl_AddPerson1.maskedTextBoxAddress.Text;
            _Person.Gender = (userControl_AddPerson1.radioButtonMale.Checked) ? 0 : 1;
            _Person.Country_ID = clsCountry.FindCountryByName(userControl_AddPerson1.comboBoxCountry.Text).CountryID;
            _Person.SecondName = userControl_AddPerson1.maskedTextBoxSecondName.Text;
            _Person.ThirdName = userControl_AddPerson1.maskedTextBoxthirdName.Text;
            _Person.LastName = userControl_AddPerson1.maskedTextBoxLastName.Text;
            _Person.National_Number = userControl_AddPerson1.maskedTextBoxNAtionalNum.Text;
            _Person.Phone=userControl_AddPerson1.maskedTextBoxPhone.Text;
            _Person.FirstName = userControl_AddPerson1.maskedTextBoxFirstName.Text;
            _Person.DateOfBirth = userControl_AddPerson1.dateTimePicker1.Value;
            if (userControl_AddPerson1.pictureBoxImage.ImageLocation != null)
            {
                _Person.ImagePath=userControl_AddPerson1.pictureBoxImage.ImageLocation;
                

            }
            if (_Person.Save())
            {
                userControl_AddPerson1.labelPersonID.Text=_Person.Person_ID.ToString();
                Mode = enMode.Update;
                labelTitle.Text = "Update Person";
                

                MessageBox.Show("Data Saved Successfully");
                DataBack?.Invoke(_Person.Person_ID);
            }
            else
            {
                MessageBox.Show("Failed save Data","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

                

        }





        private void buttonClose_Click(object sender, EventArgs e)
            {
                this.Close();
            }

        }
    }




