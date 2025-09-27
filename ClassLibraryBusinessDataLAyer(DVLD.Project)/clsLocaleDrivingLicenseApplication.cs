using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsLocaleDrivingLicenseApplication : clsApplication
    {
        public enum enMode { Add = 0, Update = 1 }
        public enMode Mode = enMode.Add;
        public int LocalLicenseAppID { set; get; }


        public int ClassID { set; get; }
        public clsLicenseClasses ClassInfo;
        public string FullName
        {
            get
            {

                return base.ApplicantFullName;
            }
        }

        private clsLocaleDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int ApplicantPersonID,clsPeople Person,
            DateTime ApplicationDate, int ApplicationTypeID,clsApplicationTypes AppType,
             enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
             float PaidFees, int CreatedByUserID,clsUser User,int LicenseClassID)
        {
             
            Mode = enMode.Update;
           base.AppID = ApplicationID;
           base.PersonID = ApplicantPersonID;
           base.PersonInfo = Person;
           base.AppDate = ApplicationDate;
           base.AppTypeID = ApplicationTypeID;
           base.ApplicationTypeInfo = AppType;
           base.AppStatus = ApplicationStatus;
           base.LastUpdate = LastStatusDate;
           base.PaidFees = PaidFees;
           base.UserID = CreatedByUserID;
           base.CreatedUserInfo = User;
            this.LocalLicenseAppID = LocalDrivingLicenseApplicationID;
            this.ClassID = LicenseClassID;
            this.ClassInfo = clsLicenseClasses.FindByID(this.ClassID);
           

        }
        public clsLocaleDrivingLicenseApplication()
        {
            Mode = enMode.Add;
            this.LocalLicenseAppID = -1;
            this.ClassID = -1;
        }

        public static clsLocaleDrivingLicenseApplication FindByLicenseLocalID(int LicenseAppID)
        {
            int AppID = -1, ClassID = -1;
            if (clsLocalDrivingLicenseAppDataAccess.FindByLicenseByID(LicenseAppID, ref AppID, ref ClassID))
            {
                clsApplication App = clsApplication.FindByID(AppID);
                return new clsLocaleDrivingLicenseApplication(LicenseAppID, AppID, App.PersonID, App.PersonInfo,App.AppDate, App.AppTypeID,App.ApplicationTypeInfo, App.AppStatus, App.LastUpdate, App.PaidFees, App.UserID,App.CreatedUserInfo, ClassID);

            }
            else
            {
                return null;
            }



        }

        public static clsLocaleDrivingLicenseApplication FindByLicenseAppID(int AppID)
        {
            int LocalLicenseID = -1, ClassID = -1;
            if (clsLocalDrivingLicenseAppDataAccess.FindByLicenseByAppID(AppID, ref LocalLicenseID, ref ClassID))
            {
                clsApplication App = clsApplication.FindByID(AppID);
                return new clsLocaleDrivingLicenseApplication(LocalLicenseID, AppID, App.PersonID, App.PersonInfo, App.AppDate, App.AppTypeID, App.ApplicationTypeInfo, App.AppStatus, App.LastUpdate, App.PaidFees, App.UserID, App.CreatedUserInfo, ClassID);

            }
            else
            {
                return null;
            }



        }



        private bool AddNew()
        {
            this.LocalLicenseAppID = clsLocalDrivingLicenseAppDataAccess.Add(this.AppID, this.ClassID);
            return (this.LocalLicenseAppID != -1);

        }
        private bool Update()
        {
            return clsLocalDrivingLicenseAppDataAccess.Update(this.LocalLicenseAppID, this.AppID, this.ClassID);

        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode)this.Mode;
            if (!base.Save()) return false;



            switch (Mode)
            {
                case enMode.Add:
                    if (AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;
                case enMode.Update:

                    return Update();


            }
            return false;

        }

        static public DataTable GetAllApplications()
        {

            return clsLocalDrivingLicenseAppDataAccess.GetAllLocalDrivingLicenseApplications();
        }

        public bool Delete()
        {
            bool IsLocalDrivingLicenseAppDeleted = false;
            bool ISBaseApplicationDeleted = false;

            if (clsLocalDrivingLicenseAppDataAccess.Delete(this.LocalLicenseAppID))
            {

                if (base.Delete())
                {

                    return true;

                }



            }
            return false;

        }

        static public bool Delete(int LocalLicenseID)
        {
            clsLocaleDrivingLicenseApplication LocaleDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(LocalLicenseID);
            if (LocaleDrivingLicenseApplication != null)
            {

                if (clsLocalDrivingLicenseAppDataAccess.Delete(LocaleDrivingLicenseApplication.LocalLicenseAppID))
                {

                    if (clsApplication.Delete(LocaleDrivingLicenseApplication.AppID))
                    {

                        return true;

                    }



                }
            }
            return false;

        }

        public bool DoesPassTestType(clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.DoesPassTestType(this.LocalLicenseAppID, (int)enTestType);

        }

        public static bool DoesPassTestType(int LocalLicenseAppID, clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.DoesPassTestType(LocalLicenseAppID, (int)enTestType);

        }
        public bool DoesPassPreviousTest(clsTestTypes.enTestType enTestType)
        {

            switch (enTestType)
            {
                case clsTestTypes.enTestType.VisionTest: return true;
                case clsTestTypes.enTestType.WrittenTest:
                    return this.DoesPassTestType(enTestType);
                case clsTestTypes.enTestType.streetTest:
                    return this.DoesPassTestType(enTestType);

                default: return false;
            }
        }

        static public bool DoesAttendTestType(int LocalLicenseID, clsTestTypes.enTestType enTestType)
        {
            return clsLocalDrivingLicenseAppDataAccess.DoesAttendTestType(LocalLicenseID, (int)enTestType);

        }
        public bool DoesAttend(clsTestTypes.enTestType enTestType)
        {
            return clsLocalDrivingLicenseAppDataAccess.DoesAttendTestType(this.LocalLicenseAppID, (int)enTestType);

        }

        public int TotalTrialsPerTest(clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.TotalTrialsPerTest(this.LocalLicenseAppID, (int)enTestType);
        }
        static public int TotalTrialsPerTest(int LocalLicenseAppID, clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.TotalTrialsPerTest(LocalLicenseAppID, (int)enTestType);
        }

        static public bool IsThereAnActiveScheduleTest(int LocalLicenseID, clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.IsThereAnActiveScheduleTest(LocalLicenseID, (int)enTestType);

        }

        public bool IsThereAnActiveScheduleTest(clsTestTypes.enTestType enTestType)
        {

            return clsLocalDrivingLicenseAppDataAccess.IsThereAnActiveScheduleTest(this.LocalLicenseAppID, (int)enTestType);

        }

        


        public byte GetPassedTests()
        {

            return clsTests.GetPassedCount(this.LocalLicenseAppID);
        }

        public bool DoesPassedAllTests()
        {
            return GetPassedTests() == 3;
        }

        public int GetAnActiveLincenseByPersonID()
        {

            return clsLicense.GetAnActiveLicensebyPersonID(this.PersonID, this.ClassID);
        }
       public int GetALicenseByAppID()
        {

            return clsLicense.GetLicenseByAppID(this.AppID, this.ClassID);


        }

        public bool IsLicenseIssued()
        {

            return GetALicenseByAppID() != -1;
        }

        public bool Cancel()
        {
          return  clsApplication.CancelApp(this.AppID);
        }


        public clsTests GetLastTest(clsTestTypes.enTestType testType)
        {
            return clsTests.GetLastTest(this.LocalLicenseAppID,testType, this.ClassID);
        }

        public int IssueLicenseFirstTime(int CreatedByUserID, string Notes)
        {
            clsDrivers Driver;
            if (!clsDrivers.IsExist(this.PersonID))
            {
                Driver = new clsDrivers();
                Driver.Date = DateTime.Now;
                Driver.UserID = CreatedByUserID;
                Driver.PersonID = this.PersonID;
                if (!Driver.Save())
                {

                    return -1;
                }
            }
            else
            {
                Driver = clsDrivers.FindByPersonID(this.PersonID);
            }

            clsLicense license = new clsLicense();
            license.UserID = CreatedByUserID;
            license.DriverID = Driver.DriverID;
            license.ISActive = true;
            license.CLassID = this.ClassID;
            license.IssueReason = clsLicense.enIssueReason.FirstTime;
            license.IssueDate = DateTime.Now;
            license.ExpDate = DateTime.Now.AddYears(this.ClassInfo.Validity);
            license.AppID = this.AppID;
            license.Notes = Notes;
            license.PaidFees = this.ClassInfo.Fees;

            if (license.Save())
            {
                this.Completed();
                return license.LicenseID; ;
            }
            else
                return -1;


        


        }
        public bool Completed()
        {
            return clsApplication.CompleteApp(this.AppID);
        }
        public bool Canceled()
        {
            return clsApplication.CancelApp(this.AppID);
        }
}
}
