using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormFindPerson : Form
    {

        public delegate void DataBackSender(int PersonID);
        public event DataBackSender DataBack;
        public FormFindPerson()
        {
            InitializeComponent();
        }

        private void buttonCLose_Click(object sender, EventArgs e)
        {

            DataBack?.Invoke(userControlPersonWithFilter1.PersonID);
            this.Close();
        }
    }
}
