using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsTests
    {
        enum enMode { Add=0,Update=1}
        enMode Mode = enMode.Add;   
        public int TestID {  get; set; }
        public int TestAppointmentID {  get; set; }

        public clsTestAppointments TestAppointment { get; set; }
        public bool TestResult {  get; set; }
        public string Notes {  get; set; }
        public int UserID {  get; set; }

        public clsTests() {

            Mode= enMode.Add;

            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult=false;
            this.Notes = "";
            this.UserID = -1;

        
        
        }

        private clsTests(int TestID, int TestAppointment, bool Result, string Notes, int UserID)
        {
            Mode = enMode.Update;
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointment;
            this.TestAppointment = clsTestAppointments.Find(TestAppointmentID);
            this.TestResult = Result;
            this.Notes = Notes;
            this.UserID = UserID;



        }

        public static clsTests Find(int TestID)
        {
            int TestAppointmentID = -1;
            bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

            if (clsTestsDataAccess.FindTest(TestID,
            ref TestAppointmentID, ref TestResult,
            ref Notes, ref CreatedByUserID))

                return new clsTests(TestID,
                        TestAppointmentID, TestResult,
                        Notes, CreatedByUserID);
            else
                return null;

        }


        public bool AddTest()
        {
            this.TestID = clsTestsDataAccess.AddTest(TestAppointmentID, this.TestResult, this.Notes, this.UserID);
            return this.TestID != -1;


        }


        private bool _UpdateTest()
        {
            //call DataAccess Layer 

            return clsTestsDataAccess.UpdateTest(this.TestID, this.TestAppointmentID,
                this.TestResult, this.Notes, this.UserID);
        }
        public static byte GetPassedCount(int LocalDrivingLicesesAppID)
        {
            return clsTestsDataAccess.GetPassedTests(LocalDrivingLicesesAppID);


        } 
        public static bool DidPassAllTests(int LocalID)
        {
            return GetPassedCount(LocalID) == 3;
        }

     public static clsTests GetLastTest(int LocalDrivingLicesesAppID,clsTestTypes.enTestType testType,int ClassID)
        {
            int TestID = -1, UserID = -1, TestAppointmentID = -1;
            string Notes = ""; bool TestResult = false;

            if (clsTestsDataAccess.GetLastTestPerTestTypeForLicenseClass(LocalDrivingLicesesAppID, (int)testType, ClassID,ref TestID,ref TestAppointmentID,ref TestResult,ref Notes,ref UserID)){

                return new  clsTests (TestID,TestAppointmentID,TestResult,Notes,UserID);    
            }
            else
            {
                return null;
            }


        }

        public static DataTable GetAllTests()
        {
            return clsTestsDataAccess.GetAllTests();

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (AddTest())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTest();

            }

            return false;
        }

    }
}
