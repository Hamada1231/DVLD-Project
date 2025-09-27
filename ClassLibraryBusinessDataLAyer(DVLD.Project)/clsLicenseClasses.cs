using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsLicenseClasses
    {
        enum enMode { Add=0,Update=1}
        enMode Mode= enMode.Add;    
        public int ClassID {  get; set; }
        public string ClassName {  get; set; }
        public string Description { get; set; }
        public short Age { get; set; }
        public short Validity { get; set; }
        public float Fees {  get; set; }

        public clsLicenseClasses()
        {
            this.ClassID = -1;
            this.Validity = 0;
            this.Fees = 0;
            this.Description = "";
            this.Age = 0;
            this.ClassName = "";
            Mode= enMode.Add;

        }
        private clsLicenseClasses(int ClassID,string ClassName,string Description,short Age,short Validity,float Fees)
        {
            this.ClassID= ClassID;
            this.ClassName= ClassName;
            this.Description= Description;
            this.Age= Age;
            this.Validity = Validity;
            this.Fees = Fees;
            Mode = enMode.Update;

        }



        static public clsLicenseClasses FindByID(int ClassID)
        {
            string ClassName = "", Description = "";
            short Age=0, Validity = 0;float Fees = 0;
            if (clsLicenseClassesDataAccess.FindByID(ClassID, ref ClassName, ref Description, ref Age, ref Validity, ref Fees)) { 
             
            return new clsLicenseClasses(ClassID,ClassName,Description,Age,Validity,Fees); 
            
            }
            else
            {
                return null;
            }

        }
        static public clsLicenseClasses FindByName(string ClassName)
        {
            string  Description = "";
            int ClassID = -1; short Age = 0, Validity = 0; float Fees = 0;
            if (clsLicenseClassesDataAccess.FindByClassName(ClassName, ref ClassID, ref Description, ref Age, ref Validity, ref Fees))
            {

                return new clsLicenseClasses(ClassID, ClassName, Description, Age, Validity, Fees);

            }
            else
            {
                return null;
            }


         
        }
        static public DataTable GetAllClassName()
        {
            return clsLicenseClassesDataAccess.GetAllClassNames();
        }
        static public DataTable GetAllClasses()
        {
            return clsLicenseClassesDataAccess.GetAllClasses();
        }

    }
}
