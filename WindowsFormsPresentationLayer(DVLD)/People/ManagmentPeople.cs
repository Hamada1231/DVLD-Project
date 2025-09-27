using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibraryBusinessDataLAyer_DVLD;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class ManagementPeopleForm : Form
    {
        private static   DataTable TableAll = clsPeople.GetAllPeople();
        private DataTable Table = TableAll.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "DateOfBirth","Age", "CountryName", "Email");
        public ManagementPeopleForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvPeople.DataSource = Table;
            if (dgvPeople.Rows.Count > 0) {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width= 110;


                dgvPeople.Columns[1].HeaderText = "National No";
                dgvPeople.Columns[1].Width = 120;


                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 120;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 140;


                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 120;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 120;

                dgvPeople.Columns[6].HeaderText = "Gendor";
                dgvPeople.Columns[6].Width = 120;
               

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 140;

                dgvPeople.Columns[8].HeaderText = "Age";
                dgvPeople.Columns[8].Width = 110;


                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 120;


                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 170;




            }

        }

        private void _RefreshData()
        {


            TableAll = clsPeople.GetAllPeople();
            Table = TableAll.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "Age", "DateOfBirth", "CountryName", "Email");
            dgvPeople.DataSource= TableAll;
            LabelRecordNumber.Text = dgvPeople.RowCount.ToString();
        }


        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxFilter.Visible=(comboBoxFilter.Text !="None");
            if (textBoxFilter.Visible)
            {

                textBoxFilter.Text = "";
                textBoxFilter.Focus();
            }
        }

        private void TextBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterName = "";
            switch (comboBoxFilter.Text)
            {
                case "Person ID":
                    FilterName = "PersonID";
                         break;
                case "National No":
                    FilterName = "NationalNo";
                    break;
                case "First Name":
                    FilterName = "FirstName";
                    break;
                case "Second Name":
                    FilterName = "SecondName";
                    break;
                case "Third Name":
                    FilterName = "ThirdName";
                    break;
                case "Last Name":
                    FilterName = "LastName";
                    break;
                case "Email":
                    FilterName = "Email";
                    break;
                case "Address":
                    FilterName = "Address";
                    break;
                default:
                    FilterName = "None";
                    break;

            }
            if(FilterName=="None" || textBoxFilter.Text.Trim() == "")
            {
                Table.DefaultView.RowFilter = "";
                labelRecord.Text=dgvPeople.RowCount.ToString();
                return;

            }
            if (FilterName == "PersonID")
            {
                Table.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterName, textBoxFilter.Text.Trim());


            }
            else
            {

                Table.DefaultView.RowFilter=string.Format("[{0}] Like '%{1}%'",FilterName, textBoxFilter.Text.Trim());
            }

        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonAddPerson_Click(object sender, EventArgs e)
        {
            Form person = new FormAddAndUpdatePerson();
            person.ShowDialog();
            _RefreshData();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form person = new FormAddAndUpdatePerson();
            person.StartPosition = FormStartPosition.CenterParent;
            person.ShowDialog();
            _RefreshData();
        }

        private void editInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form person = new FormAddAndUpdatePerson((int)dgvPeople.CurrentRow.Cells[0].Value);       
                person.StartPosition = FormStartPosition.CenterParent;
            person.ShowDialog();
            _RefreshData();
        }

        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure to delete this person ","Check",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsPeople.DeleteByPersonID((int)dgvPeople.CurrentRow.Cells[0].Value))
                {

                    MessageBox.Show("Deleted successfully");
                    _RefreshData();
                }
                else
                {
                    MessageBox.Show("Failed Delete Because there are Data linked with it");

                }

            }

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowPersonDetails form = new FormShowPersonDetails((int)dgvPeople.CurrentRow.Cells[0].Value);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
            _RefreshData();
        }

        private void TextBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilter.Text == "PersonID")
            {

                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

        private void dgvPeople_DoubleClick(object sender, EventArgs e)
        {
            FormShowPersonDetails frm = new FormShowPersonDetails((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
