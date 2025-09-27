using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
   public class clsLicenseDataAccess
    {
        static public bool IsExistAnActiveLicenseClass(int DriverID,int ClassID)
        {

            bool IsActive = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select -1 from Licenses where DriverID=@Driver and LicenseClass=@Class and IsActive=1 ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Driver", DriverID);
            command.Parameters.AddWithValue("@Class",ClassID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsActive = true;

                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsActive;



        }


        static public int GetLicenseByPersonID(int PersonID, int ClassID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select L.LicenseID from Licenses L join Drivers D on L.DriverID=D.DriverID 

                       where D.PersonID=@PersonID and L.LicenseClass=@Class";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@Class", ClassID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {

                    LicenseID = ID;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return LicenseID;




        }
        static public int GetLicenseByAppID(int AppID,int ClassID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select LicenseID from Licenses 


                                   where ApplicationID=@AppID and LicenseClass=@Class ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@Class", ClassID);

            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    LicenseID = ID;

                }
            }
            catch (Exception ex) { Console.WriteLine(); }
            finally { connection.Close(); }
            return LicenseID;



        }
        static public int GetAnActiveLicense(int PersonID,int ClassID)

        { 

            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select L.LicenseID from Licenses L join Drivers D on L.DriverID=D.DriverID 

                       where D.PersonID=@PersonID and L.LicenseClass=@Class and L.IsActive=1  ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID",PersonID);
            command.Parameters.AddWithValue("@Class", ClassID);
            try
            {
                connection.Open();
                Object Result=command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {

                    LicenseID = ID;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return LicenseID;



        }
 

        static public bool CheckIfIsActive(int LicenseID)
        {
            bool IsActive = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select -1 from Licenses where LicenseID = @ID and IsActive=1";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsActive = true;

                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally{ connection.Close(); }
            return IsActive;
        }
      static public bool FindByAppID(int AppID,ref int LicenseID,ref int ClassID,ref int DriverID,ref DateTime IssueDate,ref DateTime ExpDate,ref string Notes,ref float PaidFees,ref bool IsActive,ref byte IssueReason,ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Licenses where ApplicationID=@ID";
            SqlCommand command= new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@ID",AppID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    ClassID = (int)reader["LicenseClass"];
                    DriverID = (int)reader["DriverID"];
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    Notes = reader["Notes"].ToString();
                    UserID = (int)reader["CreatedByUserID"];
                    IssueReason = byte.Parse(reader["IssueReason"].ToString());
                    PaidFees = float.Parse(reader["PaidFees"].ToString());







                }
                reader.Close();



            }catch (Exception ex) {Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return IsFound;
        }
        static public bool FindByLicenseID(int LicenseID, ref int AppID, ref int ClassID, ref int DriverID, ref DateTime IssueDate, ref DateTime ExpDate, ref string Notes, ref float PaidFees, ref bool IsActive, ref byte IssueReason, ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Licenses where LicenseID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    AppID = (int)reader["ApplicationID"];
                    ClassID = (int)reader["LicenseClass"];
                    DriverID = (int)reader["DriverID"];
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    IsActive = bool.Parse(reader["IsActive"].ToString());
                    Notes = reader["Notes"].ToString();
                    UserID = (int)reader["CreatedByUserID"];
                    IssueReason = byte.Parse(reader["IssueReason"].ToString());
                    PaidFees = float.Parse(reader["PaidFees"].ToString());







                }
                reader.Close();



            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;
        }

        static public bool FindByDriverID(int DriverID,ref int LicenseID, ref int AppID, ref int ClassID, ref DateTime IssueDate, ref DateTime ExpDate, ref string Notes, ref float PaidFees, ref bool IsActive, ref byte IssueReason, ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Licenses where LicenseID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    AppID = (int)reader["ApplicationID"];
                    ClassID = (int)reader["LicenseClass"];
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    IsActive = bool.Parse(reader["IsActive"].ToString());
                    Notes = reader["Notes"].ToString();
                    UserID = (int)reader["CreatedByUserID"];
                    IssueReason = byte.Parse(reader["IssueReason"].ToString());
                    PaidFees = float.Parse(reader["PaidFees"].ToString());







                }
                reader.Close();



            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;
        }

        static public int Add( int AppID, int ClassID, int DriverID, DateTime IssueDate, DateTime ExpDate, string Notes, float PaidFees, bool IsActive, short IssueReason, int UserID)
        {
            int InsertedAt = -1;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Insert into Licenses (ApplicationID,DriverID,LicenseClass,IssueDate,ExpirationDate,Notes,PaidFees,IsActive,IssueReason,CreatedByUserID)
                                                 values(@AppID,@Driver,@Class,@IssueDate,@ExpDate,@Notes,@PaidFees,@Active,@IssueReason,@User)
                                                  select Scope_Identity(); ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@Driver", DriverID);
            command.Parameters.AddWithValue("@Class", ClassID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpDate", ExpDate);
            if (Notes == "")
            {
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Notes", Notes);
            }
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@Active", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@User", UserID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int Num) ){

                    InsertedAt = Num;


                }


            } catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return InsertedAt;



        }

        static public DataTable GetAllLicenseDriver(int DriverID)
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT     
                           Licenses.LicenseID,
                           ApplicationID,
		                   LicenseClasses.ClassName, Licenses.IssueDate, 
		                   Licenses.ExpirationDate, Licenses.IsActive
                           FROM Licenses INNER JOIN
                                LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                            where DriverID=@ID
                            Order By IsActive Desc, ExpirationDate Desc";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);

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
            }catch(Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Table;

        }
        static public bool Update(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
             DateTime IssueDate, DateTime ExpirationDate, string Notes,
             float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);

            string query = @"UPDATE Licenses
                           SET ApplicationID=@ApplicationID, DriverID = @DriverID,
                              LicenseClass = @LicenseClass,
                              IssueDate = @IssueDate,
                              ExpirationDate = @ExpirationDate,
                              Notes = @Notes,
                              PaidFees = @PaidFees,
                              IsActive = @IsActive,IssueReason=@IssueReason,
                              CreatedByUserID = @CreatedByUserID
                         WHERE LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            if (Notes == "")
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);

            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        static public int NumLicense(int DriverID)
        {
            int Num = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select Count(*) as Num from Licenses where DriverID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Num = (int)reader["Num"];

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Num;
        }


        static public bool DeActivateLicense(int LicenseID)
        {
            int RowAffected = 0;
        
            SqlConnection connnection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"update Licenses 
                         set 
                              IsActive = 0
                               where licenseID=@ID";
            SqlCommand command = new SqlCommand(Query, connnection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            try
            {
                connnection.Open();
                RowAffected=command.ExecuteNonQuery();




            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connnection.Close(); }
            return RowAffected > 0;


        }
    }
}
