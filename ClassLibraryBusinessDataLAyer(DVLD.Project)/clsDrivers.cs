using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
   public class clsDrivers
    {
        enum enMode { Add = 0, Update }

        enMode Mode=enMode.Add;
        public int DriverID {  get; set; }

        public int PersonID {  get; set; }
        public clsPeople Person{  get; set; }

        public int UserID {  get; set; }
        public DateTime Date { get; set; }

        public clsDrivers()
        {
            DriverID = -1;
            Date = DateTime.Now;
            UserID = -1;


        }

        public clsDrivers(int DriverID,int PersonID, int UserID,DateTime Date)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.Person=clsPeople.FindPersonByID(PersonID);
            this.UserID = UserID;
            this.Date = Date;

        }

        private bool _Add()
        {
            this.DriverID = clsDriversDataAccess.AddNewDriver(this.PersonID,this.UserID);

            return (DriverID != -1);


        }
        private bool _Update()
        {
            return clsDriversDataAccess.UpdateDriverID(this.DriverID,this.PersonID,this.UserID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_Add())
                    {
                        Mode = enMode.Update;
                        return true;

                    }
                    break;
                    case enMode.Update:
                    return _Update();
            }
            return false;
        }
        public static DataTable GetAllDrivers()
        {
            return clsDriversDataAccess.GetAllDrivers();

        }
        public static bool Delete(int DriverID)
        {
            return clsDriversDataAccess.Delete(DriverID);
        }

        public static bool IsExist(int PersonID)
        {

            return clsDriversDataAccess.ISExistDriver(PersonID); 
        }
        static public clsDrivers FindByPersonID(int PersonID)
        {
            int DriverID = -1, UserID = -1;
            DateTime Date = DateTime.Now;   
            if(clsDriversDataAccess.FindByPersonID(PersonID,ref DriverID,ref UserID,ref Date))
            {

                return  new clsDrivers(DriverID,PersonID,UserID,Date);
            }
            else
            {
                return null;
            }

        }
        static public clsDrivers FindByDriverID(int DriverID)
        {
            int PersonID = -1, UserID = -1;
            DateTime Date = DateTime.Now;
            if (clsDriversDataAccess.FindByDriverID(DriverID, ref PersonID, ref UserID, ref Date))
            {

                return new clsDrivers(DriverID, PersonID, UserID, Date);
            }
            else
            {
                return null;
            }

        }
    }
}
