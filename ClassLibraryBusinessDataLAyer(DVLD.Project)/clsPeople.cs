using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;
namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public enum enMode { Add=0, Update=1}
    public class clsPeople
    {
        public int Person_ID { get; set; }
        public enMode Mode;
        public string National_Number { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Gender { get; set; }
        public string Address { get; set; }
        public int Country_ID { get; set; }
        public clsCountry countryInfo;
        public string ImagePath { get; set; }

        private clsPeople(int PersonID, string NationalNum, string FirstName, string SecondName, string ThirdName, string LastName, string Phone, string Email, DateTime DateOfBirth, int Gender, string Address, int Country_ID, string ImagePath)
        {

            Mode = enMode.Update;
            this.Person_ID = PersonID;
            this.National_Number = NationalNum;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.FullName = this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName;
            this.Phone = Phone;
            this.Email = Email;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Country_ID = Country_ID;
            this.countryInfo=clsCountry.FindByCountryID(this.Country_ID);
            this.ImagePath = ImagePath;

        }
        public clsPeople()
        {
            Mode = enMode.Add;
            this.Person_ID = -1;
            this.Email = "";
            this.DateOfBirth = DateTime.Now;
            this.FirstName = "";
            this.LastName = "";
            this.ThirdName = "";
            this.SecondName = "";
            this.Phone = "";
            this.National_Number = "";
            this.Gender = -1;
            this.Address = "";
            this.Country_ID = -1;
            this.ImagePath = "";

        }

        private bool _AddNewPeople()
        {
            this.Person_ID = clsPeopleDataAccess.AddNewPerson(this.National_Number, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.Country_ID, this.ImagePath);

            return (this.Person_ID != -1);
        }
        private bool _UpdatePerson()
        {

            return clsPeopleDataAccess.UpdatePerson(this.Person_ID, this.National_Number, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.Country_ID, this.ImagePath);
        }
        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.Add:
                    if (_AddNewPeople())
                    {
                        this.Mode = enMode.Update;
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePerson();
            }

            return false;

        }


        public static clsPeople FindPersonByID(int PersonID)
        {
            string NationalNum = ""; int Gender = -1, CountryID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", ImagePath = "", Address = "", Phone = "", Email = "";
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleDataAccess.FindPerson_ByPersonID(PersonID, ref NationalNum, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {

                return new clsPeople(PersonID, NationalNum, FirstName, SecondName, ThirdName, LastName, Phone, Email, DateOfBirth, Gender, Address, CountryID, ImagePath);
            }
            else
            {

                return null;
            }



        }


        public static clsPeople FindPersonByNationalNum(string NationalNum)
        {
            int PersonID = 0, Gender = -1, CountryID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", ImagePath = "", Address = "", Phone = "", Email = "";
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleDataAccess.FindPersonByNationalName(NationalNum, ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref CountryID, ref ImagePath))
            {

                return new clsPeople(PersonID, NationalNum, FirstName, SecondName, ThirdName, LastName, Phone, Email, DateOfBirth, Gender, Address, CountryID, ImagePath);
            }
            else
            {

                return null;
            }



        }

        public static bool DeleteByPersonID(int PersonID)
        {
            return clsPeopleDataAccess.DeletePersonByPersonID(PersonID);
        }


        public static bool DeleteByNationalNum(string NationalNum)
        {
            return clsPeopleDataAccess.DeletePersonByNationalNum(NationalNum);

        }


        public static bool IsExistByPersonID(int PersonID)
        {

            return clsPeopleDataAccess.IsExistByPersonID(PersonID);
        }


        public static bool IsExistByNationalNum(string NationalNum)
        {

            return clsPeopleDataAccess.IsExistByNationalNum(NationalNum);
        }


        public static DataTable GetAllPeople()
        {

            return clsPeopleDataAccess.GetAllPeople();
        }



    }
}
