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
using System.IO;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class FormChangePassword : Form
    {
        int _UserID;
        clsUser user;
        public FormChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;

        }

        private void _ResetControls()
        {

            textBoxConfirmPassword.Text = "";
            textBoxNewPassword.Text = "";
            textBoxCurrentPassword.Text = "";
            textBoxCurrentPassword.Focus();

        }
        private void FormChangePassword_Load(object sender, EventArgs e)
        {
            _ResetControls();
            user = clsUser.FindByUserID(_UserID);
            if (user!=null) {
                userControlUserInfo1.LoadData(_UserID);
                    }
            else
            {

                MessageBox.Show("Failed the operation", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        private void textBoxCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxCurrentPassword, "Please Enter Current Password");
              
                return;

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxCurrentPassword, null);
             

            }
            if(textBoxCurrentPassword.Text.Trim() != user.Password)
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxCurrentPassword, "this password does not match with Current User  ");

            }
            else
            {
              e.Cancel= false;
                errorProvider1.SetError(textBoxCurrentPassword, null);



            }
        }

        private void textBoxNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxNewPassword.Text.Trim()))
            {
                e.Cancel = true;    
                errorProvider1.SetError(textBoxNewPassword, "Please Enter new password first");
              

                return;
            }
            else
            {
                errorProvider1.SetError(textBoxNewPassword,null);
               
            }
            if (textBoxNewPassword.Text.Trim().Length < 4)
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxNewPassword, "Password must be 4 characters long");
              
              
            }
            else
            {
                errorProvider1.SetError(textBoxNewPassword, null);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("there are fields required","Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            user.Password=textBoxConfirmPassword.Text.Trim();
            if (user.Save())
            {
                MessageBox.Show("Updated successfully","Success",MessageBoxButtons.OK);
                _ResetControls();
                if (user.UserID == clsUserSettings.CurrentUser.UserID)
                {
                    clsUserSettings.RememberPasswordAndUserName(user.UserName, user.Password);
                }


            }
            else
            {
                MessageBox.Show("Failed update","Failed",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
          
        }

        private void textBoxConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (textBoxNewPassword.Text.Trim() != textBoxConfirmPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxConfirmPassword, "Password must be match with new password");

            }
            else
            {
                errorProvider1.SetError(textBoxConfirmPassword, null);
            }
        }
    }
}
