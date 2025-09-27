using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsUser
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int UserID {  get; set; }
        public string UserName {  get; set; }
        public int PersonID {  get; set; }
        public clsPeople person { get; set; }

        public string Password {  get; set; }
        public bool IsActive {  get; set; }



        public clsUser()
        {
            Mode = enMode.AddNew;
            UserID = -1;
            UserName = "";
            PersonID = -1;
            person = null;
            Password = "";
            IsActive = false;

        }
        private bool _AddNew()
        {
            this.UserID=clsUsersDataAccess.AddNewUser(UserName,PersonID,Password,IsActive);

            return (UserID != -1);

        }
      private clsUser (int UserID,string username,int PersonID,string password,bool ISActive)
        {
            Mode = enMode.Update;

            this.UserID = UserID;
            this.UserName = username;
            this.Password = password;
            this.PersonID = PersonID;
            this.person = clsPeople.FindPersonByID(this.PersonID);
            this.IsActive = ISActive;
        }

        static public bool Delete(int UserID)
        {

              return clsUsersDataAccess.DeleteUser(UserID);
        }
        private bool _Update()
        {
            return clsUsersDataAccess.UpdateUser(this.UserID,this.UserName,this.Password,this.IsActive);



        }
        public bool Save()
        {
            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNew())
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

        static public clsUser FindByUserName(string UserName)
        {
            string Password = "";
            int UserID = -1;clsPeople person = new clsPeople();
            int personID = -1;
            bool IsActive = false;
            if(clsUsersDataAccess.FindByUserName(UserName,ref UserID,ref Password ,ref IsActive,ref personID))
            {
                return new clsUser(UserID,UserName,personID,Password,IsActive);

            }
            else
            {
                return null;
            }



        }
        static public clsUser FindByUserID(int UserID)
        {
            string Password = "",UserName="";
            int  personID = -1;
            bool IsActive = false;
            if (clsUsersDataAccess.FindByUserID(UserID, ref UserName, ref Password, ref IsActive, ref personID))
            {
                return new clsUser(UserID, UserName,personID, Password, IsActive);

            }
            else
            {
                return null;
            }



        }
        static public clsUser FindByPersonID(int PersonID)
        {
            string Password = "", UserName = "";
          
            int UserID = -1;
            bool IsActive = false;
            if (clsUsersDataAccess.FindByPersonID(PersonID, ref UserID, ref Password, ref IsActive,ref UserName))
            {
                return new clsUser(UserID, UserName,PersonID, Password, IsActive);

            }
            else
            {
                return null;
            }



        }
        static public DataTable GetAllUsers()
        {

            return clsUsersDataAccess.GetAllUsers();
        }


        static public clsUser FindUserByUserNameAndPassword(string UserName,string Password)
        {
            int PersonID = -1, UserID = -1;
            bool IsActive = false;
            if(clsUsersDataAccess.FindUserByUserNameAndPassword(UserName,Password,ref PersonID,ref UserID,ref IsActive))
            {
                return new clsUser(UserID,UserName,PersonID,Password,IsActive);

            }
            else
            {
                return null;
            }

        }

        static public bool ChangePassword(int UserID,string Password)
        {
            return clsUsersDataAccess.ChangePassword(UserID,Password);

        }
        static public bool IsExistUserName(string UserName) {

           return clsUsersDataAccess.IsExistUserName(UserName);
        }
        static public bool IsExistUserID(int UserID)
        {
            return clsUsersDataAccess.IsExistByUserID(UserID);
        }
        static public bool IsExistByPersonID(int PersonID) { 
        return clsUsersDataAccess.IsExistPersonID(PersonID);
        }
    }
}
