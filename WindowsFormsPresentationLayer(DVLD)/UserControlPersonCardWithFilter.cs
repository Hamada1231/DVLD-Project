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
    public partial class UserControlPerosnCardWithFilter: UserControl
    {
       public clsPeople Person;
        public UserControlPerosnCardWithFilter
        {
            InitializeComponent();
        }

        private void userControlPersonInfo1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maskedTextBoxFilter.Text))
            {

                MessageBox.Show("Please Enter " + comboBox1.Text + "to filter for you");
                userControlPersonInfo1._ResetControl();
                Person=null;
                return;

            }
            Person = new clsPeople();
            switch (comboBox1.SelectedIndex)
            {

                case 0:
                    int PersonID = int.Parse(maskedTextBoxFilter.Text);
                    if (!clsPeople.IsExistByPersonID(PersonID))
                    {
                        MessageBox.Show("This Person with PersonID = " + maskedTextBoxFilter.Text + "  is not exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    userControlPersonInfo1.LoadData(PersonID);

                    break;
                case 1:
                    string NationalNum=maskedTextBoxFilter.Text.Trim();
                    if (!clsPeople.IsExistByNationalNum(NationalNum))
                    {

                        MessageBox.Show("This Person with National Number = " + maskedTextBoxFilter.Text + " is not exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }
                    userControlPersonInfo1.LoadData(NationalNum);
                    break;

            }
            if (Person == null)
            {

                MessageBox.Show("The person with the number (" + comboBox1.Text + " : " + maskedTextBoxFilter.Text.Trim() + ") is not exist", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                userControlPersonInfo1._ResetControl();
                
                return;
            }
        }

        private void buttonAddPerson_Click(object sender, EventArgs e)
        {
            FormAddAndUpdatePerson person = new FormAddAndUpdatePerson();
            person.DataBack+= LoadData;
            person.StartPosition=FormStartPosition.CenterParent;
            person.ShowDialog();
        }

        public void LoadData(int personID)
        {
            comboBox1.SelectedIndex = 0 ;
            maskedTextBoxFilter.Text = personID.ToString();
           userControlPersonInfo1.LoadData(personID);
      

        }

        private void linkLabelEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form person1 = new FormAddAndUpdatePerson(Person.Person_ID);
            //person1.DataBackPersonControl += LoadData;
            person1.StartPosition=FormStartPosition.CenterParent;
            person1.ShowDialog();

            
        }
       
    }
}
