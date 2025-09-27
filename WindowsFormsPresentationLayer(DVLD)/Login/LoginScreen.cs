using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;
using System.Diagnostics;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class LoginScreen : Form
    {
        private int Count = 0;
        private int RemainingTime = 2*60;
        public LoginScreen()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.Opacity = 0;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) {
                MessageBox.Show("There are fields required ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsUser user = clsUser.FindUserByUserNameAndPassword(textBoxUserName.Text.ToUpper().Trim(), textBoxPassword.Text.ToUpper().Trim());

            if (user != null)
            {
                if (!user.IsActive)
                {
                    MessageBox.Show("Your account is not active contact with Admin", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (checkBoxRemember.Checked)
                {
                    clsUserSettings.SavedUserInfoInWindowsRegistry(textBoxUserName.Text.Trim(), textBoxPassword.Text.Trim());

                }
                else
                {
                    clsUserSettings.SavedUserInfoInWindowsRegistry("", "");
                    textBoxPassword.Text = "";
                    textBoxUserName.Text = "";

                }


                clsUserSettings.CurrentUser = user;
                this.Hide();
                Form frm = new HomeScreen(this);
                frm.ShowDialog();
                LoginScreen_Load(null, null);

            }



            else
            {
                MessageBox.Show("Invaild UserName'\'Password ", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxUserName.Focus();
                Count++;
                if (Count == 3)
                {
                    MessageBox.Show("Error : sorry try later after two minutes","Errors",MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogEvent();
                    labelMinute.Text = "02:00";
                    buttonLogin.Enabled = false;
                    label4.Visible = true;
                    labelMinute.Visible = true;
                    timer2.Enabled = true;

                }
                return;

            }

        }

        private void LogEvent()
        {
            string source = "DVLD Application";

            if (!EventLog.SourceExists(source))
            {
                EventLog.CreateEventSource(source, "Application");

            }

            EventLog.WriteEntry(source, "There is user tried to login system  but failed", EventLogEntryType.Warning);

        }
        private void LoginScreen_Load(object sender, EventArgs e)
        {
            label4.Visible = !buttonLogin.Enabled;
            labelMinute.Visible = label4.Visible;
            timer1.Start();
            string UserName = "", Password = "";
            if (clsUserSettings.GetUserDataFromWindowsRegistry(ref UserName,ref Password))
            {
                textBoxPassword.Text= Password;
                textBoxUserName.Text = UserName;
                checkBoxRemember.Checked = true;

            }
            else
            {
                checkBoxRemember.Checked= false;
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
                this.Opacity += 0.05;
            else
                timer1.Stop();
        }

        private void checkBoxRemember_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxRemember.Checked)
            {

                checkBoxRemember.BackColor = Color.Lime;
            }
            else
            {
                checkBoxRemember.BackColor = Color.Red;
            }

        }

     
        private void buttonLogin_MouseLeave(object sender, EventArgs e)
        {
            buttonLogin.BackColor = Color.Black;
        }

      
        private void buttonLogin_MouseEnter(object sender, EventArgs e)
        {

            buttonLogin.BackColor = Color.Lime;
        }


        private void textBoxUserName_Validating(object sender, CancelEventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (string.IsNullOrEmpty(text.Text.Trim())){
             
                e.Cancel = true;
                errorProvider1.SetError(text, "this field required");


            }
            else
            {
                e.Cancel=false;
                errorProvider1.SetError(text, null);

            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            TimeSpan timeSpan = TimeSpan.FromSeconds(RemainingTime);

            if (RemainingTime == 10)
            {
                labelMinute.ForeColor = Color.Lime;
            }
            if (RemainingTime > 0)
            {
                RemainingTime--;

                labelMinute.Text = timeSpan.Minutes.ToString("00") + ":" + timeSpan.Seconds.ToString("00");

            }
            else
            {

                labelMinute.Text = timeSpan.Minutes.ToString("00") + ":" + timeSpan.Seconds.ToString("00");
                timer2.Enabled = false;
                MessageBox.Show("Now you can try to login now", "alarm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Count = 0;
                RemainingTime = 120;
                
                labelMinute.Visible = false;
                label4.Visible = false;
                buttonLogin.Enabled = true;
            }
        }
    }
}
