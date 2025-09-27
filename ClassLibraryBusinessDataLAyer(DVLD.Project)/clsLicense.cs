using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsLicense
    {
        public delegate IAsyncResult _SendEmail(clsLicense license,string Message);
        static public _SendEmail _sendEmail = clsSendEmail.SendEmailAsync;
        enum enMode { Add = 0, Update = 1 }

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 }


        enMode Mode = enMode.Add;
        public int LicenseID { get; set; }
        public int AppID { get; set; }
        public int DriverID
        {
            get; set;
        }
        public clsDrivers DriverInfo;
        public int CLassID { get; set; }
        public clsLicenseClasses ClassInfo;
        public enIssueReason IssueReason { get; set; }

        public string IssueReasonText
        {
            get
            {
                switch (IssueReason)
                {

                    case enIssueReason.FirstTime:
                        return "First Time";
                    case enIssueReason.Renew:
                        return "Renew";
                    case enIssueReason.LostReplacement:
                        return "Replacement for Lost";
                    case enIssueReason.DamagedReplacement:
                        return "Replacement for Damaged";
                }
                return "First Time";


            }
        }
        public int UserID { get; set; }
        public clsUser UserInfo;
        public float PaidFees { get; set; }
        public bool ISActive { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpDate { get; set; }
        public string Notes { get; set; }

        public clsDetainLicense DetainInfo { get; set; }

        public bool IsDetained
        {
            get { return clsDetainLicense.GetDetainedID(this.LicenseID) != -1; }
        }


        public clsLicense()
        {
            this.LicenseID = -1;
            this.DriverID = -1;
            this.IssueReason = 0;
            this.AppID = -1;
            this.UserID = -1;
            this.PaidFees = -1;
            this.ISActive = false;
            this.Notes = "";
            this.ExpDate = DateTime.Now;
            this.IssueDate = DateTime.Now;
            this.Mode = enMode.Add;



        }


        private clsLicense(int LicenseID, int AppID, int ClassID, int DriverID, DateTime IssueDate, DateTime ExpDate, string Notes, float PaidFees, bool IsActive, enIssueReason IssueReason, int UserID)
        {
            this.LicenseID = LicenseID;
            this.AppID = AppID;
            this.CLassID = ClassID;
            this.ClassInfo = clsLicenseClasses.FindByID(ClassID);
            this.DriverID = DriverID;
            this.DriverInfo = clsDrivers.FindByDriverID(this.DriverID);
            this.IssueDate = IssueDate;
            this.ExpDate = ExpDate;
            this.Notes = Notes;
            this.ISActive = IsActive;
            this.IssueReason = IssueReason;
            this.UserID = UserID;
            this.UserInfo=clsUser.FindByUserID(UserID);
            this.PaidFees = PaidFees;
            this.DetainInfo = clsDetainLicense.FindByLicenseID(this.LicenseID);
            this.Mode = enMode.Update;




        }

        static public DataTable GetAllLicense(int DriverID)
        {

            return clsLicenseDataAccess.GetAllLicenseDriver(DriverID);
        }
        public bool Add()
        {
            this.LicenseID = clsLicenseDataAccess.Add(this.AppID, this.CLassID, this.DriverID, this.IssueDate, this.ExpDate, this.Notes, this.PaidFees, this.ISActive, (byte)this.IssueReason, this.UserID);

            if (this.LicenseID != -1)
            {

                return true;


            }
            return false;
        }
        static public clsLicense FindByAppID(int AppID)
        {
            int LicenseID = -1, User = -1, Driver = -1, Class = -1;
            byte IssueReason = 0;
            DateTime IssueDate = DateTime.Now, ExpDate = DateTime.Now;
            float PaidFees = -1;
            string Notes = "";
            bool IsActive = false;
            if (clsLicenseDataAccess.FindByAppID(AppID, ref LicenseID, ref Class, ref Driver, ref IssueDate, ref ExpDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref User))
            {

                return new clsLicense(LicenseID, AppID, Class, Driver, IssueDate, ExpDate, Notes, PaidFees, IsActive, (enIssueReason)IssueReason, User);

            }
            else
            {
                return null;
            }

        }
        static public clsLicense FindByLicenseID(int LicenseID)
        {
            int AppID = -1, User = -1, Driver = -1, Class = -1;
            byte IssueReason = 0;
            DateTime IssueDate = DateTime.Now, ExpDate = DateTime.Now;
            float PaidFees = -1;
            string Notes = "";
            bool IsActive = false;
            if (clsLicenseDataAccess.FindByLicenseID(LicenseID, ref AppID, ref Class, ref Driver, ref IssueDate, ref ExpDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref User))
            {

                return new clsLicense(LicenseID, AppID, Class, Driver, IssueDate, ExpDate, Notes, PaidFees, IsActive, (enIssueReason)IssueReason, User);

            }
            else
            {
                return null;
            }

        }
        static public int NumLicense(int DriverID)
        {
            return clsLicenseDataAccess.NumLicense(DriverID);

        }
        static public bool IsActivate(int LicenseID)
        {
            return clsLicenseDataAccess.CheckIfIsActive(LicenseID);
        }

        static public bool DeActivate(int licenseID)
        {
            return clsLicenseDataAccess.DeActivateLicense(licenseID);

        }

        public bool DeActivate()
        {
            return clsLicenseDataAccess.DeActivateLicense(this.LicenseID);

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (Add())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;
                case enMode.Update:
                    return true;



            }
            return false;

        }
        public void Update()
        {
            clsLicenseDataAccess.Update(this.LicenseID, this.AppID, this.DriverID, this.CLassID, this.IssueDate, this.ExpDate, this.Notes, this.PaidFees, this.ISActive, (byte)this.IssueReason, this.UserID);

        }
        static public bool IsExistAnActiveLicenseClass(int PersonID, int ClassID)
        {

            return clsLicenseDataAccess.GetAnActiveLicense(PersonID, ClassID) != -1;
        }


        static public int GetAnActiveLicensebyPersonID(int PersonID, int ClassID)
        {


            return clsLicenseDataAccess.GetAnActiveLicense(PersonID, ClassID);
        }

        static public int GetLicenseByAppID(int AppID, int ClassID)
        {


            return clsLicenseDataAccess.GetLicenseByAppID(AppID, ClassID);
        }

        public bool IsExpired()
        {

            return this.ExpDate < DateTime.Now;


        }

        public int Detain(float Fees, int CreatedByUserID)
        {
            clsDetainLicense detainLicense = new clsDetainLicense();
            detainLicense.LicenseID = this.LicenseID;
            detainLicense.FineFees = Fees;
            detainLicense.DetainedDate = DateTime.Now;
            detainLicense.DetainedByUserID = CreatedByUserID;
            if (!detainLicense.Save())
            {
                return -1;

            }

            return detainLicense.DetainID;
        }

        public bool ReleaseLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            clsApplication application = new clsApplication();
            application.PersonID = this.DriverInfo.PersonID;
            application.AppDate = DateTime.Now;
            application.LastUpdate = DateTime.Now;
            application.AppStatus = clsApplication.enApplicationStatus.Completed;
            application.UserID = ReleasedByUserID;
            application.AppTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense;
            application.PaidFees = clsApplicationTypes.Find(application.AppTypeID).Fees;
            if (!application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = application.AppID;
            this.DetainInfo.ReleasedDate=DateTime.Now;
            this.DetainInfo.ReleasedAppID = application.AppID;
            this.DetainInfo.ReleasedByUserID = ReleasedByUserID;

          return  this.DetainInfo.ReleaseLicense();
        }

        public clsLicense RenewLicense(string Notes, int UserID)
        {
            clsApplication App = new clsApplication();
            App.AppStatus = clsApplication.enApplicationStatus.Completed;
            App.AppDate = DateTime.Now;
            App.LastUpdate = DateTime.Now;
            App.AppTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            App.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees;
            App.UserID = UserID;
            App.PersonID = this.DriverInfo.PersonID;
            if (App.Save())
            {
                clsLicense NewLicense = new clsLicense();
                NewLicense = new clsLicense();
                NewLicense.AppID = App.AppID;
                NewLicense.DriverID = this.DriverID;
                NewLicense.UserID = UserID;
                NewLicense.CLassID = this.CLassID;
                NewLicense.Notes = Notes;
                NewLicense.IssueDate = DateTime.Now;
                NewLicense.ExpDate = DateTime.Now.AddYears(this.ClassInfo.Validity);
                NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
                NewLicense.ISActive = true;
                NewLicense.PaidFees = clsLicenseClasses.FindByID(this.CLassID).Fees;

                if (!NewLicense.Save())
                    return null;


                return NewLicense;

            }




            return null;
        }
        public clsLicense Relpace(clsLicense.enIssueReason issueReason ,int userID)
        {
            clsApplication App = new clsApplication();
            App.AppStatus = clsApplication.enApplicationStatus.Completed;
            App.AppDate = DateTime.Now;
            App.LastUpdate = DateTime.Now;
            App.AppTypeID = (issueReason==clsLicense.enIssueReason.DamagedReplacement)? (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense:(int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            App.PaidFees = clsApplicationTypes.Find(App.AppTypeID).Fees;
            App.UserID = userID;
            App.PersonID = this.DriverInfo.PersonID;
            if (App.Save())
            {
                clsLicense NewLicense = new clsLicense();
                NewLicense.AppID = App.AppID;
                NewLicense.DriverID = this.DriverID;
                NewLicense.UserID = userID;
                NewLicense.CLassID = this.CLassID;
                NewLicense.Notes = Notes;
                NewLicense.IssueDate = DateTime.Now;
                NewLicense.ExpDate = DateTime.Now.AddYears(this.ClassInfo.Validity);
                NewLicense.IssueReason = issueReason;
                NewLicense.ISActive = true;
                NewLicense.PaidFees = 0;

                if (!NewLicense.Save())
                {
                    return null;
                }

                this.DeActivate();
                return NewLicense;

            }




            return null;

        }
    }
}
