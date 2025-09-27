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
using WindowsFormsPresentationLayer_DVLD_.Licenses;
using WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormManageInternationalLicenseApplication : Form
    {
        private static DataTable InterNationalLicensesTable;
        public FormManageInternationalLicenseApplication()
        {
            InitializeComponent();
        }
     
        private void FormManageInternationalLicenseApplication_Load(object sender, EventArgs e)
        {

            comboBoxFilter.SelectedIndex= 0;
            InterNationalLicensesTable = clsInterNationalLicense.GetAllLicense();
           dataGridView1.DataSource = InterNationalLicensesTable;
           labelRecord.Text = dataGridView1.Rows.Count.ToString();
            if (dataGridView1.Rows.Count > 0) {


             dataGridView1.Columns[0].HeaderText = "Int.License ID";
             dataGridView1.Columns[0].Width = 160;
             
             dataGridView1.Columns[1].HeaderText = "Application ID";
             dataGridView1.Columns[1].Width = 150;
             
             dataGridView1.Columns[2].HeaderText = "Driver ID";
             dataGridView1.Columns[2].Width = 130;
             
             dataGridView1.Columns[3].HeaderText = "L.License ID";
             dataGridView1.Columns[3].Width = 130;
             
             dataGridView1.Columns[4].HeaderText = "Issue Date";
             dataGridView1.Columns[4].Width = 180;
             
             dataGridView1.Columns[5].HeaderText = "Expiration Date";
             dataGridView1.Columns[5].Width = 180;
             
             dataGridView1.Columns[6].HeaderText = "Is Active";
             dataGridView1.Columns[6].Width = 120;

            }
            

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddInternationalLicense form = new FormAddInternationalLicense();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
            FormManageInternationalLicenseApplication_Load(null, null);
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowInternationalLicenseInfo license = new FormShowInternationalLicenseInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            license.StartPosition = FormStartPosition.CenterParent;
            license.ShowDialog();
        }

        private void showHistoryLicensesInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            clsDrivers driver = clsDrivers.FindByDriverID((int)dataGridView1.CurrentRow.Cells[2].Value);
           FormHistoryLicenses person = new FormHistoryLicenses(driver.PersonID);
            person.StartPosition = FormStartPosition.CenterParent;
            person.ShowDialog();

        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsDrivers driver = clsDrivers.FindByDriverID((int)dataGridView1.CurrentRow.Cells[2].Value);
            FormShowPersonDetails person = new FormShowPersonDetails(driver.PersonID);
            person.StartPosition = FormStartPosition.CenterParent;
            person.ShowDialog();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
           if(comboBoxFilter.Text=="Is Active")
            {

                textBoxFilter.Visible = false;
                comboBoxActive.Visible = true;
                comboBoxActive.SelectedIndex = 0;
                

            }
            else
            {
                comboBoxActive.Visible=false;
                textBoxFilter.Visible = comboBoxFilter.Text != "None";
                if(comboBoxFilter.Text == "None")
                {
                    textBoxFilter.Visible=false;
                    
                }
                else
                {
                    textBoxFilter.Visible=true;
                }

            }

                textBoxFilter.Text = "";
            textBoxFilter.Focus();

        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterName = "";
            switch (comboBoxFilter.Text) {

                case "Driver ID":
                    FilterName = "DriverID";
                    break;
                case "Application ID":
                    FilterName = "ApplicationID";
                    break;
                case "InterNational License ID":
                    FilterName = "InternationalLicenseID";
                    break;
                case "Local License ID":
                    FilterName = "IssuedUsingLocalLicenseID";
                    break;

                default:
                    FilterName = "None";
                    break;
            
            
            }
            if (FilterName == "None" || textBoxFilter.Text.Trim() == "")
            {
                InterNationalLicensesTable.DefaultView.RowFilter = "";
                labelRecord.Text=dataGridView1.Rows.Count.ToString();
                return;

            }
            InterNationalLicensesTable.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterName, textBoxFilter.Text.Trim());

            labelRecord.Text = dataGridView1.Rows.Count.ToString();


        }

        private void comboBoxActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterValue = "";
            string FilterColumn="Is Active";
            switch (comboBoxActive.Text) {
                case "All":
                    InterNationalLicensesTable.DefaultView.RowFilter = "";
                    
                    return;

                case "Active":
                  FilterValue = "1";
                  break;
                case "Not Active":
                    FilterValue = "0";
                    break;
             
            
            }
            InterNationalLicensesTable.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);
            labelRecord.Text += dataGridView1.Rows.Count.ToString();    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
