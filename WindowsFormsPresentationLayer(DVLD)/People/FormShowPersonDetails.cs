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
    public partial class FormShowPersonDetails : Form
    {
        public FormShowPersonDetails(int PersonID )
        {
            InitializeComponent();
            userControlPersonInfo1.LoadData(PersonID);

        }

        public FormShowPersonDetails(string NationalNum)
        {
            InitializeComponent();
            userControlPersonInfo1.LoadData(NationalNum);

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
