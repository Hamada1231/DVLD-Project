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
    public partial class UserControlUserInfo : UserControl
    {
        private clsUser _User;
        private int _UserId=-1;
        public int UserID
        {
            get { return _UserId; } 
        }
        public UserControlUserInfo()
        {
            InitializeComponent();
        }
        private void _FillUserInfo()
        {
            userControlPersonInfo1.LoadData(_User.PersonID);
            labelUserName.Text = _User.UserName;
            labelUserPerson.Text = _User.person.FirstName + " " + _User.person.LastName;
            radioButtonAvtive.Checked = _User.IsActive;
            if (!_User.IsActive)
            {
                radioButtonAvtive.FlatAppearance.CheckedBackColor = Color.Red;
                radioButtonAvtive.BackColor = Color.Red;

            }
            else
            {
                radioButtonAvtive.FlatAppearance.CheckedBackColor = Color.Lime;
                radioButtonAvtive.BackColor = Color.Lime;
            }

        }

        public void LoadData(int UserID)
        {
            _UserId = UserID;
            _User=clsUser.FindByUserID(UserID);
            if (_User == null) {
                _ResetPersonInfo();
                MessageBox.Show("Failed find this User", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            
            }
            _FillUserInfo();


        }

      private void _ResetPersonInfo()
        {
            userControlPersonInfo1._ResetControl();
            labelUserName.Text = "[??????]";
            labelUserPerson.Text = "[??????]";
            radioButtonAvtive.Checked = false;
            if (!radioButtonAvtive.Checked)
            {
                radioButtonAvtive.FlatAppearance.CheckedBackColor = Color.Red;
                radioButtonAvtive.BackColor = Color.Red;

            }
            else
            {
                radioButtonAvtive.FlatAppearance.CheckedBackColor = Color.Lime;
                radioButtonAvtive.BackColor = Color.Lime;
            }

        }
    }
}
