using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsApplication
    {
        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicense = 5, NewInternationalLicense = 6, RetakeTest = 8
        };
        public enum enMode { Add=0,Update=1}
        public enum enApplicationStatus { New =1 , Canceled=2,Completed=3}

      public  enMode Mode;
        public int AppID { get; set; }
        public int PersonID { get; set; }
        public clsPeople PersonInfo;
        public string ApplicantFullName
        {
            get
            {

                return this.PersonInfo.FullName;
            }
        }
        public DateTime AppDate { get; set; }
        public int AppTypeID { get; set; }
        public clsApplicationTypes ApplicationTypeInfo;
        public enApplicationStatus AppStatus { get; set; }
        public string status
        {
            get
            {
                switch(AppStatus)
                {
                    case enApplicationStatus.New:

                        return "New";
                     case enApplicationStatus.Canceled:
                        return "Canceled";
                        case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "UnKnown";


                }


            }

        }
        public DateTime LastUpdate { get; set; }
        public float PaidFees { get; set; }
        public int UserID { get; set; }
        public clsUser CreatedUserInfo;

        private clsApplication(int AppID, int PersonID, DateTime AppDate, int AppTypeID, enApplicationStatus Appstatus, DateTime LastStatus, float Fees, int UserID)
        {
            Mode = enMode.Update;
            this.AppID = AppID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPeople.FindPersonByID(this.PersonID);
            this.AppDate = AppDate;
            this.AppTypeID = AppTypeID;
            this.ApplicationTypeInfo=clsApplicationTypes.Find(AppTypeID);
            this.AppStatus = Appstatus;
            this.LastUpdate = LastStatus;
            this.PaidFees = Fees;
            this.UserID = UserID;
            this.CreatedUserInfo=clsUser.FindByUserID(UserID);

        }
        public clsApplication()
        {
            this.Mode = enMode.Add;
            this.AppID = -1;
            this.PersonID = -1;
            this.AppStatus =enApplicationStatus.New;
            this.AppDate = DateTime.Now;
            this.AppTypeID = -1;
            this.PaidFees = 0;
            this.LastUpdate = DateTime.Now;
            this.UserID = -1;
        }

    

    static public clsApplication FindByID(int AppID)
        {
            int PersonID = -1, ApptypeID = -1, UserID = -1;
            DateTime AppDate = DateTime.Now, LastUpdate = DateTime.Now;
            byte AppStatus = 1;
            float PaidFees = 0;
            if (clsApplicationsDataAccess.FindByID(AppID, ref PersonID, ref AppDate,ref ApptypeID,ref AppStatus, ref LastUpdate, ref PaidFees, ref UserID))
            {
               return new clsApplication(AppID, PersonID, AppDate, ApptypeID, (enApplicationStatus)AppStatus, LastUpdate, PaidFees, UserID);


            }
            else
            {
                return null;
            }


        }

       static public int CheckISExistAppCopmleted(int PersonID,int ClassID)
        {

            return clsApplicationsDataAccess.CheckExistAppCompleted(PersonID, ClassID);
        }

        private bool AddNewApplication()
        {
          
            this.AppID = clsApplicationsDataAccess.AddNewApplication(this.PersonID, this.AppDate, this.AppTypeID,(byte)this.AppStatus, this.LastUpdate, this.PaidFees, this.UserID);
            return (this.AppID != -1);

        }

      public bool Delete()
        {

            return clsApplicationsDataAccess.Delete(AppID);

        }
      static  public bool Delete(int AppID)
        {

            return clsApplicationsDataAccess.Delete(AppID);

        }
        private bool Update()
        {

            return clsApplicationsDataAccess.Update(this.AppID,this.PersonID,this.AppDate,this.AppTypeID,(byte) this.AppStatus, this.LastUpdate,this.PaidFees,this.UserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (AddNewApplication())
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

        static public bool CancelApp(int AppID) {

            return clsApplicationsDataAccess.UpdateStatus(AppID,(int)enApplicationStatus.Canceled);
        }

        public bool CancelApp()
        {

            return clsApplicationsDataAccess.UpdateStatus(this.AppID, (int)enApplicationStatus.Canceled);
        }


        static public bool CompleteApp(int AppID)
        {

            return clsApplicationsDataAccess.UpdateStatus(AppID, (int)enApplicationStatus.Completed);
        }

        public bool CompleteApp()
        {

            return clsApplicationsDataAccess.UpdateStatus(this.AppID, (int)enApplicationStatus.Completed);
        }


        static public DataTable GetAllApplications()
        {

            return (clsApplicationsDataAccess.GetAllApplications());

        }
        public bool IsApplicationExist(int AppID)
        {

            return clsApplicationsDataAccess.IsExistApplication(AppID);
        }
        public static  bool DoesHaveAnActiveApplication(int PersonID,int ApplicationID)
        {
            return clsApplicationsDataAccess.DoesHaveAnActiveApplication(PersonID, ApplicationID);

        }

        public bool DoesHaveAnActiveApplication( int ApplicationID)
        {
            return clsApplicationsDataAccess.DoesHaveAnActiveApplication(this.PersonID, ApplicationID);

        }
        public static int GetActiveApplicationID(int PersonID,enApplicationType AppType)
        {
            return clsApplicationsDataAccess.GetActiveApplicationID(PersonID, (int)AppType);

        }

        public  int GetActiveApplicationID(enApplicationType AppType)
        {
            return clsApplicationsDataAccess.GetActiveApplicationID(this.PersonID, (int)AppType);

        }
        public static int GetActiveApplicationIDForLicenseClass(int PersonID, enApplicationType AppTypeID, int ClassID) {

            return clsApplicationsDataAccess.GetAnActiveApplicationForLicenseClass(PersonID, (int)AppTypeID, ClassID);
        }
    } }
