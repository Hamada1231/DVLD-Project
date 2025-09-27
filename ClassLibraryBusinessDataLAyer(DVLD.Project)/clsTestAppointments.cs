using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
   public class clsTestAppointments
    {
        enum enMode { Add=0 , Update=1}
        enMode Mode=enMode.Add;
       public int TestAppointmentID {  get; set; }
        public int LocalDrivingLicenseAppID {  get; set; }
        public clsLocaleDrivingLicenseApplication localeDrivingLicenseApplication;
        public clsTestTypes.enTestType TestTypeID {  get; set; }
        public clsTestTypes TestTypeInfo;
        public DateTime AppointmentDate { get; set; }
        public float PaidFees {  get; set; }
        public int UserID {  get; set; }
        public clsUser CreatedByUserInfo;
        public bool Locked {  get; set; }
        public int RetakeAppID {  get; set; }
        public clsApplication RetakeAppInfo;

        public int TestID
        {

            get
            {
                return _GetTestID();
            }
        }

        public clsTestAppointments()
        {
            this.Mode = enMode.Add;
            this.TestAppointmentID = -2;
            this.LocalDrivingLicenseAppID = -1;
            this.UserID = -1 ;
            this.Locked = false ;
            this.PaidFees = 0;
            this.AppointmentDate = DateTime.Now;
            this.TestTypeID = clsTestTypes.enTestType.VisionTest;
            this.RetakeAppID = -1;

        }
        private clsTestAppointments(int AppointmentID,clsTestTypes.enTestType TestTypeID, int LocalDrivingApp, DateTime AppointDate, int UserID, float PaidFees, bool IsLocked,int RetakeAppID)
        {
            Mode = enMode.Update;
            this.TestAppointmentID = AppointmentID;
            this.TestTypeID = TestTypeID;
            this.TestTypeInfo = clsTestTypes.FindByID(this.TestTypeID);
            this.PaidFees=PaidFees;
            this.UserID = UserID;
            this.CreatedByUserInfo=clsUser.FindByUserID(UserID);
            this.Locked = IsLocked;
            this.LocalDrivingLicenseAppID = LocalDrivingApp;
            this.localeDrivingLicenseApplication = clsLocaleDrivingLicenseApplication.FindByLicenseLocalID(this.LocalDrivingLicenseAppID);
            this.AppointmentDate=AppointDate;
            this.RetakeAppID=RetakeAppID;
            this.RetakeAppInfo=clsApplication.FindByID(this.RetakeAppID);
        }

        private bool _AddNew()
        {
            this.TestAppointmentID = clsTestAppointmentsDataAccess.AddAppointment((int)this.TestTypeID,this.LocalDrivingLicenseAppID,this.AppointmentDate,this.UserID,this.PaidFees,false,this.RetakeAppID);
            return (this.TestAppointmentID!=-1);
            
        }
        static public bool Delete(int AppointmentID)
        {
            return clsTestAppointmentsDataAccess.Delete(AppointmentID);
        }
       public  bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddNew())
                    {
                        Mode=enMode.Update;
                        return true;
                    }
                    break;
                    case enMode.Update:
                    return _Update();
            }
            return false;

        } 

      public  bool _Update()
        {
            return clsTestAppointmentsDataAccess.UpdateTestAppointment(this.TestAppointmentID, (int)this.TestTypeID, this.LocalDrivingLicenseAppID, this.AppointmentDate, this.PaidFees, this.UserID, this.Locked, this.RetakeAppID);
        }


      public  static clsTestAppointments Find(int AppointmentID) {

            int TestTypeID = -1, Local = -1, UserID = -1,retakeTypeID=-1;
            float Fees = 0;
            
            bool IsLocked = false;
            DateTime appDate = DateTime.Now;
            if(clsTestAppointmentsDataAccess.GetTestAppointment(AppointmentID,ref TestTypeID,ref Local,ref appDate,ref UserID,ref Fees,ref IsLocked,ref retakeTypeID))
            {

                return new clsTestAppointments (AppointmentID,(clsTestTypes.enTestType)TestTypeID,Local,appDate,UserID,Fees,IsLocked,retakeTypeID);
            }
            else
            {
                return null;
            }

        }
        public static clsTestAppointments GetLastAppointment(int localID,clsTestTypes.enTestType enTestType) 
            {
             int UserID = -1, retakeTypeID = -1,TestAppointmentID=-1;
            float Fees = 0;

            bool IsLocked = false;
            DateTime appDate = DateTime.Now;
            if (clsTestAppointmentsDataAccess.GetLastTestAppointment(localID,(int)enTestType, ref TestAppointmentID, ref appDate, ref UserID, ref Fees, ref IsLocked, ref retakeTypeID))
            {

                return new clsTestAppointments(TestAppointmentID, enTestType,localID, appDate, UserID, Fees, IsLocked, retakeTypeID);
            }
            else
            {
                return null;
            }

        }
        static public DataTable GetAllAppointmentTests(int LocalID,int TestTypeID)
        {
            return clsTestAppointmentsDataAccess.GetAllTestAppointmentsPerTestType(LocalID,TestTypeID);
        }

        private int _GetTestID()
        {

            return clsTestAppointmentsDataAccess.GetTestID(this.TestAppointmentID);
        }
    }
}
