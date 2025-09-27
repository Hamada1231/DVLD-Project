using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public  class clsApplicationTypesDataAccess
    {
        public static DataTable GetAllApplications()
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString);
            string Query = "select * from ApplicationTypes";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    Table.Load(reader);

                }
                else
                {
                    Table = null;
                }
                reader.Close();

            }catch (Exception ex) {Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return Table;

        }
        public static bool UpdateApplication(int AppID,string Title,float Fees)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"update ApplicationTypes 
                              set ApplicationTypeTitle=@Title,
                                  ApplicationFees=@Fees  
                                     where ApplicationTypeID=@AppID";
            SqlCommand command = new SqlCommand(@Query, connection);
            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Fees", Fees);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();



            }catch(Exception ex) {Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return RowAffected > 0;



        }
       public static bool FindByAppID(int AppID,ref string AppName,ref float Fees)
        {

            bool IsFound=false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath) ;
            string Query = "select * from ApplicationTypes where ApplicationTypeID=@AppID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AppID", AppID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    AppName = (string)reader["ApplicationTypeTitle"];
                    Fees = float.Parse( reader["ApplicationFees"].ToString());


                }
                reader.Close();
            }catch(System.Exception ex) {Console.WriteLine(ex.Message); return false;}
            finally { connection.Close(); }
            return IsFound;

        } 


    }
}
