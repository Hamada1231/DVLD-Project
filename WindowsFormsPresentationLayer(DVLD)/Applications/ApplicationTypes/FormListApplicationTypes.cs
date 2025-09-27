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
    public partial class FormListApplicationTypes : Form
    {
        private static DataTable ApplicationTypes;

        public FormListApplicationTypes()
        {
            InitializeComponent();
        }
        private void FormManageApplications_Load(object sender, EventArgs e)
        {

            ApplicationTypes = clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = ApplicationTypes;
            labelRecord.Text = dgvApplicationTypes.Rows.Count.ToString();
            if (ApplicationTypes.Rows.Count > 0)
            {
                dgvApplicationTypes.Columns[0].HeaderText = "ID";
                dgvApplicationTypes.Columns[0].Width = 110;
                
                dgvApplicationTypes.Columns[1].HeaderText = "Title";
                dgvApplicationTypes.Columns[1].Width = 400;
             
                dgvApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvApplicationTypes.Columns[2].Width = 100;





            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormEditApplicationType form = new FormEditApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            form.StartPosition = FormStartPosition.CenterParent; ;
            form.ShowDialog();
            FormManageApplications_Load(null,null);
        }
    }
}
