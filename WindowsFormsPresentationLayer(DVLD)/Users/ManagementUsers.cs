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
    public partial class ManagementUsers : Form
    {

        private static DataTable Users;
        public ManagementUsers()
        {
            InitializeComponent();
            

        }

       

        private void ManagementUsers_Load(object sender, EventArgs e)
        {
            Users=clsUser.GetAllUsers();
           dgvUsers.DataSource=Users;
            comboBoxFilter.Focus();
            if (dgvUsers.Rows.Count > 0) {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;


                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "User Name";
                dgvUsers.Columns[3].Width = 120;

                dgvUsers.Columns[4].HeaderText = "Is Active";

                dgvUsers.Columns[4].Width = 120;
            
            }
            labelNumRecords.Text=dgvUsers.RowCount.ToString();
            comboBoxFilter.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBoxFilter.Text=="Is Active")
            {
                textBoxFilter.Visible = false;
                comboBoxACtiveFilter.Visible = true;
                comboBoxACtiveFilter.SelectedIndex = 0;
                comboBoxACtiveFilter.Focus();

            }
            else
            {
                textBoxFilter.Visible = (comboBoxFilter.Text != "None");
                textBoxFilter.Text = "";
                comboBoxACtiveFilter.Visible=false;
                textBoxFilter.Focus();

            }
        


            
        }

        private void TextBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterName = "";

            switch (comboBoxFilter.Text) {
                case "Person ID":
                    FilterName = "PersonID";
                    break;
                case "User ID":
                    FilterName = "UserID";
                    break;
                case "Full Name":
                    FilterName = "FullName";
                    break;
                case "User Name":
                    FilterName = "UserName";
                    break;
                case "Is Active":
                    FilterName = "IsActive";
                    break;
                default:
                    FilterName = "None";
                    break;

            }
            if (FilterName == "None" || textBoxFilter.Text =="") {

                Users.DefaultView.RowFilter = "";
                labelNumRecords.Text=dgvUsers.Rows.Count.ToString();

                return;
            }
            if(FilterName=="Full Name"||FilterName=="User Name")
            {
                Users.DefaultView.RowFilter = string.Format("[{0}] Like '%{1}%'", FilterName, textBoxFilter.Text.Trim());
             

            }
            else
            {

                Users.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterName, textBoxFilter.Text.Trim());


            }
            labelNumRecords.Text=dgvUsers.RowCount.ToString();

          
        }

        private void comboBoxActiveFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            string FilterName = "IsActive";
            string FilterValue ="" ;


            switch (comboBoxACtiveFilter.Text)
            {
                case "All":
                    FilterValue = "All";
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }
            if (FilterValue == "All")
            {
                Users.DefaultView.RowFilter = "";

            }
            else
            {
                Users.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterName, FilterValue);
            }
            labelNumRecords.Text = dgvUsers.RowCount.ToString();
          
        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            FormAddAndUpdateUser User = new FormAddAndUpdateUser();
            User.StartPosition = FormStartPosition.CenterParent;
            User.ShowDialog();
            ManagementUsers_Load(null, null);
             
        }

       

        private void UpdateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddAndUpdateUser User= new FormAddAndUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            User.StartPosition =(FormStartPosition.CenterParent);
            User.ShowDialog();
            ManagementUsers_Load(null, null);
        }

        private void DeleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure from delete this user ? ", "Check",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                if (clsUser.Delete((int)dgvUsers.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Deleted successfully");
                    ManagementUsers_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed delete");
                }

            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUserInfo user = new FormUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value);
            user.StartPosition =(FormStartPosition.CenterParent);
            user.ShowDialog();
            ManagementUsers_Load(null, null);

          

        }

        private void toolStripChangePassword_Click(object sender, EventArgs e)
        {
            FormChangePassword Password = new FormChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            Password.StartPosition=(FormStartPosition.CenterParent);
            Password.ShowDialog();
            ManagementUsers_Load(null, null);
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            FormUserInfo user = new FormUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value);
            user.StartPosition = (FormStartPosition.CenterParent);
            user.ShowDialog();
            ManagementUsers_Load(null, null);


        }

        private void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(comboBoxFilter.Text=="Person ID"||comboBoxFilter.Text=="User ID")
            {

                e.Handled = !char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormAddAndUpdateUser User = new FormAddAndUpdateUser();
            User.StartPosition = FormStartPosition.CenterParent;
            User.ShowDialog();
            ManagementUsers_Load(null, null);
        }
    }
}
