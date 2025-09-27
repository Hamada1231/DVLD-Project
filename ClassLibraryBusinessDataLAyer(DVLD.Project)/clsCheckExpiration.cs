using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryDataAccessLayer_DVLD.Project_;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsCheckExpiration
    {
        public static void Check()
        {


            DataTable table = clsCheckLocalDrivingLicensesExpiration.CheckExpiration();
            if (table != null) {
          
                foreach (DataRow row in table.Rows)
                {
                    
                    
                    clsLicense license = clsLicense.FindByLicenseID((int)row[0]);
                    clsLicense._sendEmail(license, "your Local Driving License of type " + license.ClassInfo.ClassName + "has expired today , You should to renew it ");



                }


                        }
            

        }



    }
}
