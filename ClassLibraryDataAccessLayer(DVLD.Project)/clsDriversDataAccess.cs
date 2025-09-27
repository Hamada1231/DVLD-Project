using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Server;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsDriversDataAccess
    {
        static public int AddNewDriver(int PersonID, int UserID)
        {
            int InesrtedAt = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"insert into Drivers (PersonID,CreatedDate,CreatedByUserID)
                              values(@PersonID,@Date,@UserID)
                              select Scope_Identity();
                                                  ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@Date", DateTime.Now);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if ((Result != null) && int.TryParse(Result.ToString(), out int Num))
                {
                    InesrtedAt = Num;
                }


            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return InesrtedAt;

        }

        public static bool Delete(int DriverID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete from Drivers where DriverID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return RowAffected > 0;


        }

        static public DataTable GetAllDrivers()
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Select Drivers.DriverID,People.PersonID,People.FirstName + ' ' +People.SecondName+' '+ People.LastName as FullName,People.NationalNo,Drivers.CreatedDate,Drivers.CreatedByUserID
                               from Drivers join People on Drivers.PersonID=People.PersonID
;";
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

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Table;


        }

        static public bool FindByPersonID(int PersonID, ref int DriverID, ref int UserID, ref DateTime Date)
        {
            bool ISFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Drivers where PersonID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ISFound = true;
                   DriverID = (int)reader["DriverID"];
                    UserID = (int)reader["CreatedByUserID"];
                    Date = Convert.ToDateTime(reader["CreatedDate"]);


                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            finally { connection.Close(); }
            return ISFound;



        }
        static public bool FindByDriverID(int DriverID, ref int PersonID, ref int UserID, ref DateTime Date)
        {
            bool ISFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select * from Drivers
                            where DriverID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ISFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserID = (int)reader["CreatedByUserID"];
                    Date = Convert.ToDateTime(reader["CreatedDate"]);


                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            finally { connection.Close(); }
            return ISFound;



        }

        static public bool UpdateDriverID(int DriverID, int PersonID,  int UserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update Drivers
                               set PersonID=@Person,
                                     CreatedByUserID=@User
                                    
                                
                                   where DriverID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);
            command.Parameters.AddWithValue("@Person", PersonID);
            command.Parameters.AddWithValue("@User", UserID);
            try
            {
                connection.Open();
                RowAffected=command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            finally { connection.Close(); }
            return RowAffected>0;



        }
        static public bool ISExistDriver(int PersonID)
        {
            bool ISExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select -1 from Drivers where PersonID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                ISExist = reader.Read();


            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return ISExist;
        }
    }
}