using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
   public  class clsCheckLocalDrivingLicensesExpiration
    {

        static public DataTable  CheckExpiration()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"
UPDATE Licenses
    SET IsActive = 0
  OUTPUT 		 
    inserted.LicenseID
   
  WHERE ExpirationDate < GETDATE()
  AND IsActive = 1;
                                       "

                              ;
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows) { 
                table.Load(reader);
                }
                else
                {
                    table = null;
                }
                reader.Close();
            }
            catch
            (Exception ex)
            { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return table;
        }
 
    }
}
