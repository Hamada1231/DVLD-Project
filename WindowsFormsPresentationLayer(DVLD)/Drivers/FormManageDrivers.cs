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
    public partial class FormManageDrivers : Form
    {

        private static DataTable DriversTable;
        public FormManageDrivers()
        {
            InitializeComponent();
        }

        private void FormManageDrivers_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;

            DriversTable = clsDrivers.GetAllDrivers();
            if (DriversTable == null)
            {


                MessageBox.Show("Failed");
                this.Close();
                return;
            }
            dataGridView1.DataSource = DriversTable;
            labelRecord.Text = dataGridView1.Rows.Count.ToString();
            if (dataGridView1.Rows.Count > 0) {
                dataGridView1.Columns[0].HeaderText = "Driver ID";
                dataGridView1.Columns[0].Width = 110;


                dataGridView1.Columns[1].HeaderText = "Person ID";
                dataGridView1.Columns[1].Width = 110;


                dataGridView1.Columns[2].HeaderText = "Full Name";
                dataGridView1.Columns[2].Width = 200;

                dataGridView1.Columns[3].HeaderText = "National Num";
                dataGridView1.Columns[3].Width = 150;

                dataGridView1.Columns[4].HeaderText = "Created Date";
                dataGridView1.Columns[4].Width = 150;

                dataGridView1.Columns[5].HeaderText = "Created By User";
                dataGridView1.Columns[5].Width = 140;

            }


        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowPersonDetails person = new FormShowPersonDetails(clsDrivers.FindByDriverID((int)dataGridView1.CurrentRow.Cells[0].Value).PersonID);
            person.StartPosition = FormStartPosition.CenterParent;
            person.ShowDialog();

        }

        private void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text != "Name")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxFilter.Visible = cbFilter.Text != "None";

            textBoxFilter.Text = "";

            textBoxFilter.Focus();





        }

        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterName = "";
            switch (cbFilter.Text) {

                case "Driver ID":
                    FilterName = "DriverID";
                    break;
                case "National Number":
                    FilterName = "NationalNo";
                    break;
                case "Person ID":
                    FilterName = "PersonID";
                    break;
                case "Name":
                    FilterName = "FullName";
                    break;
             
                case "User":
                    FilterName = "CreatedByUserID";
                    break;


                default:
                    FilterName = "None";
                    break;
            }
            if(FilterName == "None" || textBoxFilter.Text == "")
            {
                DriversTable.DefaultView.RowFilter = "";
                labelRecord.Text=dataGridView1.Rows.Count.ToString();
                return;
            }
            if (FilterName=="FullName")
            {
                DriversTable.DefaultView.RowFilter = string.Format(@"[{0}] Like '%{1}%'", FilterName, textBoxFilter.Text.Trim());
            }
            else
            {

                DriversTable.DefaultView.RowFilter = string.Format(@"[{0}] = {1}", FilterName, textBoxFilter.Text.Trim());
            }

            labelRecord.Text = dataGridView1.Rows.Count.ToString();
        }

        private void showLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHistoryLicenses frm = new FormHistoryLicenses((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {

            FormHistoryLicenses frm = new FormHistoryLicenses((int)dataGridView1.CurrentRow.Cells[1].Value);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();

        }
    }
}