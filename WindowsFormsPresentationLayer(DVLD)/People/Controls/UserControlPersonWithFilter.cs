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
    public partial class UserControlPersonWithFilter : UserControl
    {
        public UserControlPersonWithFilter()
        {
            InitializeComponent();
        }

        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int personId)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null) { 
            
            
            handler(personId);
            }


        }
        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {

            get { return _ShowAddPerson; }
            set
            {
                _ShowAddPerson = value;
                buttonAddNewPerson.Visible = _ShowAddPerson;
            }
        }
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {

            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                groupBoxFilter.Enabled = _FilterEnabled;

            }
        }
        private int _PersonID = -1;
        public int PersonID
        {
            get { return userControlPersonInfo1.PersonID; }

        }
        public clsPeople SelectedPersonInfo
        {
            get { return userControlPersonInfo1.SelectedPerson; }

        }
        public  void LoadPersonInfo(int PersonID)
        {
            comboBoxFilter.SelectedIndex = 0;
            textBoxFilter.Text=PersonID.ToString();
            FindNow();

        }
        private void FindNow()
        {
            switch (comboBoxFilter.SelectedIndex)
            {
                case 0:
                    userControlPersonInfo1.LoadData(int.Parse(textBoxFilter.Text));
                    break;
                    case 1:
                    userControlPersonInfo1.LoadData(textBoxFilter.Text);
                    break;

            }
            if (OnPersonSelected !=null) {

                OnPersonSelected(userControlPersonInfo1.PersonID);
            }
        }

        private void userControlPersonInfo1_Load(object sender, EventArgs e)
        {
            comboBoxFilter.SelectedIndex = 0;
            textBoxFilter.Focus();

        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxFilter.Text = "";
            textBoxFilter.Focus();
        }

        private void textBoxFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxFilter.Text))
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxFilter, "This Field required");

            }
            else
            {
                errorProvider1.SetError(textBoxFilter, null);

            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("there is field required", "Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FindNow();
        }
         public void FocusTextBox() {


            textBoxFilter.Focus();

        }

        private void buttonAddNewPerson_Click(object sender, EventArgs e)
        {
            FormAddAndUpdatePerson frm = new FormAddAndUpdatePerson();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }
        private void DataBackEvent(int PersonID)
        {
            comboBoxFilter.SelectedIndex = 0;
            textBoxFilter.Text=PersonID.ToString();
            userControlPersonInfo1.LoadData(PersonID);


        }

        public void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                buttonSearch.PerformClick();
            }

            if (comboBoxFilter.SelectedIndex == 0) { 
            e.Handled = !char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

    }
}
