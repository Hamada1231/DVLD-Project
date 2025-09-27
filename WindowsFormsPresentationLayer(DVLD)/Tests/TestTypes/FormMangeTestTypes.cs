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
    public partial class FormMangeTestTypes : Form
    {

        public static DataTable TestTypes;
        public FormMangeTestTypes()
        {
            InitializeComponent();
        }

      

        private void FormMangeTestTypes_Load(object sender, EventArgs e)
        {
            TestTypes = clsTestTypes.GetAllTestTypes();
            dgvTestTypes.DataSource = TestTypes;
            labelRecorde.Text=dgvTestTypes.Rows.Count.ToString();
            if (dgvTestTypes.Rows.Count > 0)
            {

                dgvTestTypes.Columns[0].HeaderText = "ID";
                dgvTestTypes.Columns[0].Width = 120;

                dgvTestTypes.Columns[1].HeaderText = "Title";
                dgvTestTypes.Columns[1].Width = 200;

                dgvTestTypes.Columns[2].HeaderText = "Description";
                dgvTestTypes.Columns[2].Width = 400;

                dgvTestTypes.Columns[3].HeaderText = "Fees";
                dgvTestTypes.Columns[3].Width = 100;

            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEditTestType form = new FormEditTestType((clsTestTypes.enTestType)dgvTestTypes.CurrentRow.Cells[0].Value);
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
            FormMangeTestTypes_Load(null, null);
        }
    }
}
