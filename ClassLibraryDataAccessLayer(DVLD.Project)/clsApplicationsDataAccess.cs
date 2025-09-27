using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsApplicationsDataAccess
    {
        public static bool FindByID(int AppID, ref int PersonID, ref DateTime AppDate, ref int AppTypeID, ref byte Appstatus, ref DateTime LastStatus, ref float Fees, ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString);
            string Query = @"select * from Applications where ApplicationID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", AppID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                    IsFound = true;
                    PersonID = (int)reader["ApplicationPersonID"];
                    AppDate = (DateTime)reader["ApplicationDate"];
                    AppTypeID = (int)reader["ApplicationTypeID"];
                    Appstatus = byte.Parse(reader["ApplicationStatus"].ToString());
                    LastStatus = (DateTime)reader["LastStatusDate"];
                    Fees = float.Parse(reader["PaidFees"].ToString());
                    UserID = (int)reader["CreatedByUserID"];

                }
                reader.Close();

        } catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;
        }
    
        public static bool Delete(int AppID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = " Delete from Applications where ApplicationID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", AppID);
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

        static public bool Update(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID,
             byte ApplicationStatus, DateTime LastStatusDate,
             float PaidFees, int CreatedByUserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string query = @"Update  Applications  
                            set ApplicationTypeID = @ApplicationTypeID,
                                ApplicationStatus = @ApplicationStatus, 
                                LastStatusDate = @LastStatusDate,
                                PaidFees = @PaidFees,
                                CreatedByUserID=@CreatedByUserID
                            where ApplicationID=@ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("ApplicationDate", @ApplicationDate);
            command.Parameters.AddWithValue("ApplicationTypeID", @ApplicationTypeID);
            command.Parameters.AddWithValue("ApplicationStatus", @ApplicationStatus);
            command.Parameters.AddWithValue("LastStatusDate", @LastStatusDate);
            command.Parameters.AddWithValue("PaidFees", @PaidFees);
            command.Parameters.AddWithValue("CreatedByUserID", @CreatedByUserID);


            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return RowAffected > 0;

        }
        static public DataTable GetAllApplications()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Applications";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    table.Load(reader);

                }
                else
                {
                    table = null;
                }
                reader.Close();
            }catch (Exception ex) { Console.WriteLine(ex.Message, ex); }    
            finally { connection.Close(); }
            return table;

        }
  
      static  public int CheckExistAppCompleted(int PersonID ,int ClassID)
        {
            int AppID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Select L.LicenseID from LocalDrivingLicenseApplications L join Applications A on L.ApplicationID=A.ApplicationID  


                 where A.ApplicationStatus ==3 and A.ApplicationPersonID=@PersonID and L.LicenseClassID=@Class ;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@Class", ClassID);
            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    AppID=(int)reader["ApplicationID"];
                }
                reader.Close();
            }catch (Exception ex) { Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return AppID;

        }
        public static bool DoesHaveAnActiveApplicationIDForLicanesClass(int PersonID,int ApplicationTypeID,int ClassID)
        {
            return GetAnActiveApplicationForLicenseClass(PersonID, ApplicationTypeID, ClassID) != -1;

        }
        static public int GetAnActiveApplicationForLicenseClass(int PersonID,int AppTypeID, int ClassID)
        {
            int AppID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Select ActiveApplicationID = A.ApplicationID from LocalDrivingLicenseApplications L join Applications A on L.ApplicationID=A.AppLicationID  


                 where A.ApplicationStatus=1 and A.ApplicationPersonID=@PersonID and L.LicenseClassID=@Class and ApplicationTypeID=@AppID ;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@Class", ClassID);
            command.Parameters.AddWithValue("@AppID", AppTypeID);
            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    AppID = (int)reader["ActiveApplicationID"];
                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return AppID;

        }
        public static int AddNewApplication(int PersonID, DateTime AppDate, int AppTypeID, byte AppStatus, DateTime LastStatus, float Fees, int UserID)
        {



            int ApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"insert into Applications (ApplicationPersonID,ApplicationDate,ApplicationTypeID,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID)
                                  Values(@Person,@Date,@TypeID,@Status,@Last,@Fees,@UserID)
                                   select Scope_Identity();";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Person", PersonID);
            command.Parameters.AddWithValue("@Date", AppDate);
            command.Parameters.AddWithValue("@TypeID", AppTypeID);
            command.Parameters.AddWithValue("@Status", AppStatus);
            command.Parameters.AddWithValue("@Last", LastStatus);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int Insertedat))
                {

                  ApplicationID = Insertedat;

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return ApplicationID;





        }
        public static bool IsExistApplication(int AppID)
        {
            bool IsExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select 1 from Applications where ApplicationID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", AppID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsExist = reader.HasRows;
                reader.Close();

            }catch(Exception ex)
            {

                IsExist = false;
            }
            finally { connection.Close(); }
            return IsExist;

        }
        static public bool UpdateStatus(int AppID,short NewStatus) 
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @" Update Applications 
                                    set ApplicationStatus=@status,
                                        LastStatusDate=@Date
                                     where ApplicationID=@ID";

            SqlCommand sqlCommand = new SqlCommand(Query, connection);
            sqlCommand.Parameters.AddWithValue("@ID", AppID);
            sqlCommand.Parameters.AddWithValue("@Date",DateTime.Now);
            sqlCommand.Parameters.AddWithValue("@status", NewStatus);

            try
            {
                connection.Open();
                RowAffected = sqlCommand.ExecuteNonQuery();

            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return RowAffected > 0;

        }

        public static bool DoesHaveAnActiveApplication(int PersonID,int ApplicationTypeID)
        {
            return (GetActiveApplicationID(PersonID,ApplicationTypeID)!=-1);

        }
        public static int GetActiveApplicationID(int PersonID, int ApplicationTypeID) {
            int ApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select ActiveApplicationID = ApplicationID from Applications where ApplicantPersonID=@Person and ApplicationTypeID=@TypeID and ApplicationStatus=1";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Person", PersonID);
            command.Parameters.AddWithValue("@TypeID", ApplicationTypeID);
          
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = (int)reader["ActiveApplicationID"];

                }
            }catch(Exception ex) { }
            finally { connection.Close(); }
            return ApplicationID;
        }



    }
}
