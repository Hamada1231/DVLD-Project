using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        private clsCountry(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;


        }
       public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        } 

        public static clsCountry FindByCountryID(int CountryID)
        {
            string countryName = "";
            if (clsCountryDataAccess.FindCountryByID(CountryID,ref countryName))
            {
                return new clsCountry(CountryID,countryName);

            }
            else
            {
                return null;
            }
        }

        public static clsCountry FindCountryByName(string name) {

            int CountryID = -1;
            if (clsCountryDataAccess.FindCountryByName(name,ref CountryID))
            {
                return new clsCountry(CountryID,name);

            }
            else
            {

                return null;
            }
        }
    }
}
