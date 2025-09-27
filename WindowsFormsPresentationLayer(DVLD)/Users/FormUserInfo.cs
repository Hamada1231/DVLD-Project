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
    public partial class FormUserInfo : Form
    {
        private int _UserID;
        
        public FormUserInfo(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void userControlUserInfo1_Load(object sender, EventArgs e)
        {

            userControlUserInfo1.LoadData(_UserID);
        }
    }
}
