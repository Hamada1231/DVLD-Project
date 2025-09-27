using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http.Headers;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsInterNationalLicensesDataAccess
    {
        static public DataTable GetAllInterLicensesForDriver(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from InternationalLicenses where DriverID=@ID";
            SqlCommand command= new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
               

                reader.Close();
            }catch (Exception ex) {Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return dt;




        }
        static public DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive
                       FROM     InternationalLicenses";
            SqlCommand command = new SqlCommand(Query, connection);
         
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }


                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return dt;




        }

       public static bool Update(int InterLciensesID,int DriverID,int AppID,int LicenseID,bool IsActive ,DateTime IssueDate,DateTime ExpirationDate,int CreatedByUserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update InternationalLicenses
                                      set DriverID=@DriverID,
                                           ApplicationID=@AppID,
                                                IsActive=@ISActive,
                                                 IssueDate=@Issue,
                                                  ExpirationDate=@ExpDate ,
                                                    IssuedUsingLicenseID=@License,
                                                        CreatedByUserID=@User
                                                       where InterNationalLicenseID=@InterID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@ApplicationID", AppID);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@Issue", IssueDate);
            command.Parameters.AddWithValue("@ExpDate", ExpirationDate);
            command.Parameters.AddWithValue("@License", LicenseID);
            command.Parameters.AddWithValue("@User", CreatedByUserID);
            command.Parameters.AddWithValue("@InterID", InterLciensesID);

            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();


            }catch(Exception ex)
            {
                RowAffected = 0;

            }
            finally { connection.Close(); }
            return RowAffected > 0;



        }
        static public int Add(int AppID,int DriverID,int LicenseID,DateTime IssueDate,DateTime ExpDate,int UserID)
        {
            int InsertedAt = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"
                            Update InterNationalLicenses 
                                  set IsActive =0 
                                          where DriverID=@DriverID;

                                 insert into InternationalLicenses(ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID)
                                     values(@AppID,@DriverID,@LicenseID,@IssueDate,@ExpDate,@Active,@UserID)
                                  select Scope_Identity();
                                      ";
            SqlCommand command= new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpDate", ExpDate);
            command.Parameters.AddWithValue("@Active", 1);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if(Result!=null&&int.TryParse(Result.ToString(),out int Num))
                {

                    InsertedAt = Num;

                }
            }catch(Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return InsertedAt;

            


        }
        static public int IsExistActiveLicense(int LocalLicenseID)
        {
           int Num = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select InternationalLicenseID from InternationalLicenses where IssuedUsingLocalLicenseID=@ID and IsActive=1";
            SqlCommand command  =new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalLicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                    Num = (int)reader["InternationalLicenseID"];
                }
                reader.Close();

            }catch(Exception ex) { Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return Num;




        }
        static public int GetAnActiveLicenseIDByDriverID(int DriverID)
        {
            int Num = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
      string Query = @"
             SELECT Top 1 InternationalLicenseID
             FROM InternationalLicenses 
             where DriverID=@ID and GetDate() between IssueDate and ExpirationDate 
             order by ExpirationDate Desc";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID",DriverID);
            try
            {
                connection.Open();
           Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    Num = ID;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Num;




        }

        static public bool Find(int ILicenseID, ref int AppID, ref int DriverID,ref int IssueID, ref DateTime IssueDate, ref DateTime ExpDate, ref bool IsActive, ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from InternationalLicenses where InternationalLicenseID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", ILicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    AppID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssueID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    IsActive = bool.Parse(reader["IsActive"].ToString());
                    UserID = (int)reader["CreatedByUserID"];







                }
                reader.Close();



            }
            catch (Exception ex) { Console.Write(ex.Message); }
            finally { connection.Close(); }
            return IsFound;
            }

    }
}
