using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsUsersDataAccess
    {

       public static bool FindByUserID(int UserID, ref string UserName, ref string Password, ref bool IsActive,ref int PersonID)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from Users where UserID=@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    PersonID = (int)reader["PersonID"];
                    IsFound = true;

                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            finally { connection.Close(); }
            return IsFound;



        }
     public    static bool FindByUserName(string UserName, ref int UserID, ref string Password, ref bool IsActive,ref int PersonID)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from Users where UserName=@UserName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    Password = (string)reader["Password"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    PersonID = (int)reader["PersonID"];
                   
                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            finally { connection.Close(); }
            return IsFound;



        }
        public static bool FindByPersonID(int PersonID, ref int UserID, ref string Password, ref bool IsActive, ref string UserName)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from Users where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                  

                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            finally { connection.Close(); }
            return IsFound;



        }
        public static bool FindUserByUserNameAndPassword(string UserName,string Password,ref int PersonID,ref int UserID,ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Users Where UserName=@Name and Password=@Password ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Name", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];


                }

                reader.Close();
            }
            catch (Exception ex) { IsFound = false; }
            finally { connection.Close(); }
            return IsFound;



        }

        static public DataTable GetAllUsers()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select U.UserID,U.PersonID,FullName=p.FirstName+' '+p.SecondName+' '+p.ThirdName +' '+p.LastName,U.UserName,U.IsActive
                                 from Users U join People p on U.PersonID=p.PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);

                }
                else
                {
                    dt = null;
                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine("Error :" + ex.Message); }
            finally { connection.Close(); }
            return dt;


        }

        static public bool DeleteUser(int UserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete from Users where UserID=@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return RowAffected > 0;
        }
        static public bool UpdateUser(int UserID, string UserName, string password, bool IsActive)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update Users
                         set UserName=@Name,
                             
                             Password=@password,
                             IsActive=@IsActive
                              where UserID=@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Name", UserName);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();



            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return RowAffected > 0;
        }
        static public bool IsExistByUserID(int UserID)
        {
            bool IsExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Users where UserID=@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    IsExist = true;


                }
                else
                {
                    IsExist = false;
                }

                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return IsExist;

        }

        static public bool IsExistPersonID(int PersonID)
        {
            bool IsExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Users where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    IsExist = true;


                }
                else
                {
                    IsExist = false;
                }

                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return IsExist;

        }
        static public bool IsExistUserName(string UserName)
        {
            bool IsExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Users where UserName=@Name";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Name", UserName);
            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    IsExist = true;


                }
                else
                {
                    IsExist = false;
                }

                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return IsExist;

        }

        static public bool ChangePassword(int UserID,string Password)
        {
            int RowAffected=0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update Users 
                              set Password = @Password
                                where UserID=@UserID";
            SqlCommand Command = new SqlCommand(Query, connection);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("UserID", UserID);

            try
            {
                connection.Open();
                RowAffected = Command.ExecuteNonQuery();

                 
            }
            catch (Exception ex) { RowAffected = 0; }
            finally { connection.Close(); }
            return RowAffected>0;
        }
        


        static public int AddNewUser(string UserName, int PersonID, string Password, bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Insert into Users (UserName,PersonID,Password,IsActive)
                                    values(@Name,@ID,@Pass,@Active)
                                      select Scope_Identity();";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Name", UserName);
            command.Parameters.AddWithValue("@ID", PersonID);
            command.Parameters.AddWithValue("@Pass", Password);
            command.Parameters.AddWithValue("@Active", IsActive);
            try
            {

                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedAt))
                {

                    UserID = InsertedAt;
                }


            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return UserID;

        }
    }
}