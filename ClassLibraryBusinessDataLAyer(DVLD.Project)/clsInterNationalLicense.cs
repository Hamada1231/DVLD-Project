using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsInterNationalLicense:clsApplication
    {

        enum enMode { Add=0,Update=1}

        enMode Mode = enMode.Add;
        public int LicenseID { get; set; }
        public int DriverID
        {
            get; set;
        }
        public clsDrivers DriverInfo;
        public int IssuedUsingLocalLicenseID {  get; set; }
        public clsLicense IssuedUsingLocalLicenseInfo;
     
        public bool ISActive { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpDate { get; set; }

        public clsInterNationalLicense()
        {
            Mode = enMode.Add;
            this.ISActive = true;
            this.LicenseID = -1;
            this.AppID = -1;
            this.DriverID = -1;
            this.ExpDate = DateTime.Now;
            this.UserID = -1;
            this.IssueDate= DateTime.Now;
            this.IssuedUsingLocalLicenseID = -1;


        }
        private clsInterNationalLicense(int AppID,int PersonID,clsApplication.enApplicationStatus status,DateTime AppDate,DateTime LastUpdate,int ApplicationType,float PaidFees, int UserID, int LicenseID,int DriverID,int IssuedID, DateTime IssueDate,DateTime ExpDate,bool IsActive)
        {   base.AppID= AppID;
            base.PersonID= PersonID;
            base.AppDate= AppDate;
            base.AppStatus = status;
            base.LastUpdate= LastUpdate;
            base.AppTypeID = ApplicationType;
            base.UserID = UserID;
            base.PaidFees=PaidFees;




            this.LicenseID= LicenseID;
            this.DriverID= DriverID;
            this.DriverInfo=clsDrivers.FindByDriverID(DriverID);
            this.IssuedUsingLocalLicenseID= IssuedID;
            this.IssuedUsingLocalLicenseInfo=clsLicense.FindByLicenseID(IssuedID);
            this.IssueDate= IssueDate;
            this.ExpDate = ExpDate;
            this.ISActive= IsActive;


        }
         private bool Add()
        {
            this.LicenseID=clsInterNationalLicensesDataAccess.Add(this.AppID,this.DriverID,this.IssuedUsingLocalLicenseID,this.IssueDate,this.ExpDate,this.UserID);

           return (this.LicenseID!=-1);

        }
        static public int  IsExist(int LocalLicenseID)
        {
            return clsInterNationalLicensesDataAccess.IsExistActiveLicense(LocalLicenseID);
        }

        static public int GetAnActiveLicense(int DriverID)
        {
            return clsInterNationalLicensesDataAccess.GetAnActiveLicenseIDByDriverID(DriverID);
        }
        static public DataTable GetAllForDriver(int DriverID)
        {
            return clsInterNationalLicensesDataAccess.GetAllInterLicensesForDriver(DriverID);
        }
        static public DataTable GetAllLicense()
        {

            return clsInterNationalLicensesDataAccess.GetAllInternationalLicenses();

        }

        

        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if(!base.Save()) return false;

            switch (Mode)
            { case enMode.Add:


                    if (Add())
                    {
                        Mode = enMode.Update;
                          return true; } break;
                    case enMode.Update:
                    return Update();
            }
                return false;
        }

        private  bool Update()
        {
            return clsInterNationalLicensesDataAccess.Update(this.LicenseID,this.DriverID,this.AppID,this.IssuedUsingLocalLicenseID,this.ISActive,this.IssueDate,this.ExpDate,this.UserID);


        }
        static public clsInterNationalLicense Find(int LicenseID)
        {
            int AppID = -1, User = -1, Driver = -1,IssuedID=-1;
          
            DateTime IssueDate = DateTime.Now, ExpDate = DateTime.Now;
        
           
            bool IsActive = false;
            if (clsInterNationalLicensesDataAccess.Find(LicenseID, ref AppID, ref Driver,ref IssuedID, ref IssueDate, ref ExpDate, ref IsActive, ref User))
            {
                clsApplication App= clsApplication.FindByID(AppID);
                return new clsInterNationalLicense(App.AppID,App.PersonID,App.AppStatus,App.AppDate,App.LastUpdate,App.AppTypeID,App.PaidFees,App.UserID,LicenseID,Driver,IssuedID, IssueDate, ExpDate, IsActive);

            }
            else
            {
                return null;
            }

        }

    }
}
