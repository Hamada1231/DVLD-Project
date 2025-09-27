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
using WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense;

namespace WindowsFormsPresentationLayer_DVLD_.Licenses.DetainLicenses
{
    public partial class FormListDetainedLicenses : Form
    {
       
        private static DataTable DetainedLicenses;
      
    public FormListDetainedLicenses()
        {
            InitializeComponent();
        }

        
        private void FormManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            comboBoxFilter.SelectedIndex = 0;
            DetainedLicenses = clsDetainLicense.GetAll();
            dataGridView1.DataSource = DetainedLicenses;

            labelREcords.Text = dataGridView1.Rows.Count.ToString();
            if (dataGridView1.Rows.Count > 0)
            {

                dataGridView1.Columns[0].HeaderText = "Detain ID";
                dataGridView1.Columns[0].Width = 100;
                dataGridView1.Columns[1].HeaderText = "License ID";
                dataGridView1.Columns[1].Width = 100;
                dataGridView1.Columns[2].HeaderText = "National Num";
                dataGridView1.Columns[2].Width = 150;
                dataGridView1.Columns[3].HeaderText = "Full Name";
                dataGridView1.Columns[3].Width = 200;
                dataGridView1.Columns[4].HeaderText = "Detain Date";
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[5].HeaderText = "Fine Fees";
                dataGridView1.Columns[5].Width = 120;
                dataGridView1.Columns[6].HeaderText = "Is Released";
                dataGridView1.Columns[6].Width = 120;
                dataGridView1.Columns[7].HeaderText = "Release Date";
                dataGridView1.Columns[7].Width = 150;
                dataGridView1.Columns[8].HeaderText = "Release App ID";
                dataGridView1.Columns[8].Width = 160;



            }
        }

        private void buttonDetain_Click(object sender, EventArgs e)
        {
            FormDetainLicense form = new FormDetainLicense();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
            FormManageDetainedLicenses_Load(null, null);
        }

        private void buttonRelease_Click(object sender, EventArgs e)
        {
            FormReleaseLicense form = new FormReleaseLicense();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
            FormManageDetainedLicenses_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowLicensesInfo form = new FormShowLicensesInfo((int)dataGridView1.CurrentRow.Cells[1].Value);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDetainLicense form = new FormDetainLicense((int)dataGridView1.CurrentRow.Cells[1].Value);
            form.StartPosition = (FormStartPosition.CenterParent);
            form.ShowDialog();
            FormManageDetainedLicenses_Load(null, null);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            detainLicenseToolStripMenuItem.Enabled = ((bool)dataGridView1.CurrentRow.Cells[6].Value);
            releaseLicenseToolStripMenuItem.Enabled = !detainLicenseToolStripMenuItem.Enabled;

        }

        private void releasseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReleaseLicense form = new FormReleaseLicense((int)dataGridView1.CurrentRow.Cells[1].Value);
            form.StartPosition = (FormStartPosition.CenterParent);
            form.ShowDialog();
            FormManageDetainedLicenses_Load(null, null);
        }


        private void textBoxFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (comboBoxFilter.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;
                case "License ID":
                    FilterColumn = "LicenseID";
                    break;

                case "National Number":
                    FilterColumn = "National No";
                    break;
                case "Release Application ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }
            if (textBoxFilter.Text == "")
            {
                DetainedLicenses.DefaultView.RowFilter = "";
                labelREcords.Text = dataGridView1.Rows.Count.ToString();

                return;
            }

            if (comboBoxFilter.Text == "Full Name")
            {
                DetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] Like '%{1}%'", FilterColumn, textBoxFilter.Text.Trim());

            }
            else
            {

                DetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, textBoxFilter.Text.Trim());


            }

        }

        private void textBoxFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxFilter.Text != "Full Name")
            {

                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void showHistoryLicnesesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPeople person = clsPeople.FindPersonByNationalNum((string)dataGridView1.CurrentRow.Cells[2].Value);

            FormHistoryLicenses frm = new FormHistoryLicenses(person.Person_ID);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            textBoxFilter.Visible = (comboBoxFilter.Text != "None");

            textBoxFilter.Text = "";
            textBoxFilter.Focus();
        }
    }
}
