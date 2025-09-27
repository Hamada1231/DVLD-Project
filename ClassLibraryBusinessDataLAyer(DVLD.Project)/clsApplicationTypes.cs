using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsApplicationTypes
    {
      enum  enMode { Add=0,Update=1}
        enMode Mode= enMode.Add;
        public int App_ID {  get; set; }
        public string App_Name { get; set; }
        public float Fees {  get; set; }

        private clsApplicationTypes(int App_ID,string App_Name,float fees) {
            this.App_ID = App_ID;
            this.App_Name = App_Name;
            this.Mode = enMode.Update;
            this.Fees = fees;
        
        }
        public clsApplicationTypes() { 
        
            this.App_ID = -1;
            this.Mode = enMode.Add;
            this.App_Name = "";
            this.Fees = 0;

        }

        static public DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesDataAccess.GetAllApplications();
        }

        private bool AddApplicationType()
        {
            
            return true;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (AddApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;
                    case enMode.Update:
                    _UpdateApplictionType();
                    return true;
                
                    
            }
            return false;

        }
        private bool _UpdateApplictionType()
        {
            return clsApplicationTypesDataAccess.UpdateApplication(this.App_ID,this.App_Name,this.Fees);

        }

        static public clsApplicationTypes Find(int AppID)
        {
            string Title = "";
            float Fees = 0;
            if(clsApplicationTypesDataAccess.FindByAppID(AppID,ref Title,ref Fees))
            {

                return new clsApplicationTypes(AppID,Title,Fees);

            }
            else
            {
                return null;
            }
        }

    }
}
