using System;
using System.Collections.Generic;
using System.Data;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsDetainLicense
    {
        enum enMode { Add=0,Update=1}

        enMode Mode=enMode.Add;
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        
        public DateTime DetainedDate { get; set; }

        public float FineFees {  get; set; }
        public int DetainedByUserID {  get; set; }
        public clsUser DetainedUserInfo;
        public bool IsReleased {  get; set; }

        public int ReleasedByUserID { get; set; }
        public clsUser ReleasedUserInfo;
        public DateTime ReleasedDate { get; set; }
        public int ReleasedAppID { get; set; }


        public clsDetainLicense()
        {
            Mode=enMode.Add;
            DetainID = -1;
            LicenseID = -1;
            DetainedByUserID=-1;
            FineFees = 0;
            ReleasedByUserID=-1;
            ReleasedDate = DateTime.MinValue;
            ReleasedAppID = -1;
            DetainedDate= DateTime.MinValue;

        }
        private clsDetainLicense(int DetainID,int LicenseID,DateTime DetainDate,float Fees,int DetainedUserID,bool IsReleased,int ReleasedUserID,DateTime ReleasedDate,int ReleasedAppID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainedDate = DetainDate;
            this.FineFees=Fees;
            this.DetainedByUserID = DetainedUserID;
            this.DetainedUserInfo = clsUser.FindByUserID(DetainedUserID);
            this.IsReleased=    IsReleased;
            this.ReleasedByUserID= ReleasedByUserID;
            this.ReleasedUserInfo = clsUser.FindByUserID(ReleasedUserID);
            this.ReleasedDate= ReleasedDate;
            this.ReleasedAppID = ReleasedAppID;

            Mode = enMode.Update;

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (AddDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;

                   case enMode.Update:
                    return  UpdateDetainLicense();
            }
            return false;
        }

        public bool UpdateDetainLicense()
        {

            return clsDetainedAndReleasedLicensesDataAccess.UpdateDetainLicense(this.DetainID, this.LicenseID, this.DetainedDate, this.FineFees, this.DetainedByUserID);
        }
        static public int GetDetainedID(int licenseID)
        {
            return clsDetainedAndReleasedLicensesDataAccess.IsLicenseDetained(licenseID);


        }

        static public bool IsDetained(int LicenseID)
        {

            return GetDetainedID(LicenseID) != -1;
        }
        public bool AddDetainedLicense()
        {
            this.DetainID=clsDetainedAndReleasedLicensesDataAccess.AddDetainedLicense(this.LicenseID,this.DetainedDate,this.FineFees,this.DetainedByUserID);
            return (this.DetainID!=-1);

        }

        static public DataTable GetAll()
        {
            return clsDetainedAndReleasedLicensesDataAccess.GetDetainedAndReleasedLicenses();
        }
        static public clsDetainLicense FindByDetainID(int DetainID) {

            int LicenseID = -1, DetainedUserID = -1, ReleasedUserID = -1, ReleasedAppID = -1;
            bool IsReleased = false;

            DateTime DetainDate = DateTime.MinValue, ReleaseDate = DateTime.MinValue;
            float fees = 0;
            if (clsDetainedAndReleasedLicensesDataAccess.GetDetainedLicenseByDetainID(DetainID,ref LicenseID, ref DetainDate, ref fees, ref DetainedUserID, ref IsReleased, ref ReleaseDate, ref ReleasedUserID, ref ReleasedAppID))
            {
                return new clsDetainLicense(DetainID, LicenseID, DetainDate, fees, DetainedUserID, IsReleased, ReleasedUserID, ReleaseDate, ReleasedAppID);

            }
            else
            {
                return null;
            }
        }

        static public clsDetainLicense FindByLicenseID(int licenseID)
        {
            int DetainID = -1, DetainedUserID = -1, ReleasedUserID=-1,ReleasedAppID=-1 ;
            bool IsReleased = false;

            DateTime DetainDate = DateTime.MinValue,ReleaseDate=DateTime.MinValue;
            float fees = 0;
            if (clsDetainedAndReleasedLicensesDataAccess.GetDetainedLicenseByLicenseID(licenseID, ref DetainID, ref DetainDate, ref fees, ref DetainedUserID,ref IsReleased,ref ReleaseDate,ref ReleasedUserID,ref ReleasedAppID ))
            {
                return new clsDetainLicense(DetainID, licenseID, DetainDate, fees, DetainedUserID,IsReleased,ReleasedUserID,ReleaseDate,ReleasedAppID);

            }
            else
            {
                return null;
            }
        }
        public bool ReleaseLicense()
        {

            return clsDetainedAndReleasedLicensesDataAccess.ReleaseLicense(this.DetainID, this.ReleasedDate, this.DetainedByUserID, this.ReleasedAppID);
        }

    }
}
