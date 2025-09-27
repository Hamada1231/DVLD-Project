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
using WindowsFormsPresentationLayer_DVLD_.Licenses.DetainLicenses;
using WindowsFormsPresentationLayer_DVLD_.Licenses;
using WindowsFormsPresentationLayer_DVLD_.Licenses.LocalLicense;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public partial class HomeScreen : Form
    {
        LoginScreen _frm;
        int ColorIndex = 0;
        public HomeScreen(LoginScreen frm)
        {
            InitializeComponent();
            _frm = frm;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.UpdateStyles();
            this.Opacity = 0;

        }

        private void ManagementPeopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagementPeopleForm form = new ManagementPeopleForm();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += 0.3;

            }
            else
            {

                timer1.Stop();

                clsCheckExpiration.Check();
            }
            
        }

        private void HomeScreen_Load(object sender, EventArgs e)
        {
            labelLoggedInUser.Text = clsUserSettings.CurrentUser.UserName;
            timer1.Start();
           timer2.Start();
        }


        private void ManagementUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagementUsers form = new ManagementUsers();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUserInfo user = new FormUserInfo(clsUserSettings.CurrentUser.UserID);
            user.StartPosition= FormStartPosition.CenterParent;
            user.ShowDialog();


        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsUserSettings.CurrentUser = null;
            _frm.Show();
             this.Close();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormChangePassword user = new FormChangePassword(clsUserSettings.CurrentUser.UserID);
            user.StartPosition= FormStartPosition.CenterParent;
            user.ShowDialog();
        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListApplicationTypes form = new FormListApplicationTypes();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMangeTestTypes form = new FormMangeTestTypes();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void localDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddandUpdateLocalDrivingLicenseApplication application = new FormAddandUpdateLocalDrivingLicenseApplication();
            application.StartPosition= FormStartPosition.CenterParent;
            application.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManageLocalDrivingLicenseApplication Manage = new FormManageLocalDrivingLicenseApplication();
            Manage.StartPosition= FormStartPosition.CenterParent;
            Manage.ShowDialog();
        }

        private void managmentDriversToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void internationalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddInternationalLicense form = new FormAddInternationalLicense();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void internationalDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManageInternationalLicenseApplication form = new FormManageInternationalLicenseApplication();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRenewLicense form = new FormRenewLicense();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void replacmentForOstOrDamageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReplacementorDamagedLicenses form = new FormReplacementorDamagedLicenses();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManageLocalDrivingLicenseApplication form = new FormManageLocalDrivingLicenseApplication();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDetainLicense form = new FormDetainLicense();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void releaseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReleaseLicense form = new FormReleaseLicense();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void mangeDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListDetainedLicenses form = new FormListDetainedLicenses();
            form.StartPosition= FormStartPosition.CenterParent;
            form.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void showAllDriversToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormManageDrivers Driver = new FormManageDrivers();
            Driver.StartPosition = FormStartPosition.CenterParent;
            Driver.ShowDialog();
        }

        private void searchingAboutDriverToolStripMenuItem_Click(object sender, EventArgs e)
        {

            
            FormHistoryLicenses form = new FormHistoryLicenses();
            form.StartPosition = (FormStartPosition.CenterParent);
            form.ShowDialog();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Color[] colors = {Color.Aqua, Color.Lime, Color.Red, Color.Yellow};
          label1.ForeColor = colors[ColorIndex];
            labelLoggedInUser.ForeColor = label1.ForeColor;
            ColorIndex++;
            if (ColorIndex == colors.Length)
            {
                ColorIndex = 0;

            }
        }

    }           
}               
                