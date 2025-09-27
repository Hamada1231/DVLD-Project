using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsTestTypes
    {
       public enum enTestType { VisionTest=1,WrittenTest=2,streetTest=3};
         public  enum  enMode { Add=0,Update=1 };
       public enMode Mode = enMode.Add;
        public clsTestTypes.enTestType ID { set; get; }
        public string Title {  get; set; }
        public string Description { get; set; }
        public float Fees {  get; set; }

        private clsTestTypes(clsTestTypes.enTestType TestID,string Title , string Decsription,float fees)
        {
            this.ID=TestID;  
            this.Title = Title;
            this.Description = Decsription;
            this.Mode = enMode.Update;

            this.Fees = fees;

        }
        public clsTestTypes()
        {
            this.ID=enTestType.VisionTest;
            this.Mode = enMode.Add;
            this.Title = "";
            this.Fees = 0;
            this.Description = "";

        }

        static public DataTable GetAllTestTypes()
        {
            return clsTestTypesDataAccess.GetAllTestTypes();
        }
        static public clsTestTypes FindByID(clsTestTypes.enTestType TestID)
        {
            string Title = "", Desc = "";
            float fees = 0;
            if (clsTestTypesDataAccess.FindByID((int)TestID, ref Title, ref Desc, ref fees))
            {

                return new clsTestTypes(TestID, Title, Desc, fees);
            }
            else
            {
                return null;
            }


        }
        
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                   return true;
                   
                    case enMode.Update:
                  return  _Update();
                


            }
            return false;
        }

        public bool _Update()
        {
            return clsTestTypesDataAccess.Update((int)this.ID,this.Title,this.Description,this.Fees);

        }
    }
}
