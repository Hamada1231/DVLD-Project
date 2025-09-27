using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsLocalDrivingLicenseAppDataAccess
    {

        static public bool FindByLicenseByID(int LicenseID, ref int AppID, ref int ClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID =@ID ";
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
                    ClassID = (int)reader["LicenseClassID"];


                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;

        }
        static public bool FindByLicenseByAppID(int AppID, ref int LicenseID, ref int ClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from LocalDrivingLicenseApplications where ApplicationID =@ID ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", AppID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    LicenseID = (int)reader["LocalDrivingLicenseApplicationID"];
                    ClassID = (int)reader["LicenseClassID"];


                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;

        }
        static public DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select * from LocalDrivingApplicationsList
                    order By ApplicationDate Desc;        
              ";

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
        static public bool Delete(int LocalLicenseID)
        {
              int RowAffected = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete from LocalDrivingLicenseApplications where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ID ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalLicenseID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
               
                


                


            } catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return RowAffected>0;






        }
        static public bool Update(int LicenseID, int ApplicationID, int ClassID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection((string)clsConnectionString.ConnectionPath);
            string Query = @" Update LocalDrivingLicenseApplications 
                                set LicenseClassID=@ClassID ,
                                    ApplicationID=@AppID
                               where LocalDrivingLicenseApplicationID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            command.Parameters.AddWithValue("@ClassID", ClassID);
            command.Parameters.AddWithValue("@AppID", ApplicationID);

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
        static public int Add(int AppID, int ClassID)
        {
            int ID = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "insert into LocalDrivingLicenseApplications values(@AppID,@ClassID) select Scope_Identity()";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AppID", AppID);
            command.Parameters.AddWithValue("@ClassID", ClassID);
            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedAt))
                {
                    ID = InsertedAt;

                }
                else
                {
                    ID = -1;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return ID;


        }

        public static bool DoesPassTestType(int LocalDrivingAppID, int TestTypeID)
        {



           int IsPassed = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT top 1 Found = 1
FROM     TestAppointments INNER JOIN
                  Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID

				  where TestAppointments.LocalDrivingLicenseApplicationID=@ID and Tests.TestResult=1  and TestAppointments.TestTypeID=@TypeID;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@TypeID", TestTypeID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int IsPass))
                {
                    IsPassed = IsPass;

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsPassed>0;

        }
        public static bool DoesAttendTestType(int LocalDrivingAppID, int TestTypeID)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT top 1 Found=1
FROM     TestAppointments INNER JOIN
                  Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID

				  where TestAppointments.LocalDrivingLicenseApplicationID=@ID  and TestAppointments.TestTypeID=@TypeID;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@TypeID", TestTypeID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null)
                {
                    IsFound = true;

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;

        }
        public static byte TotalTrialsPerTest(int LocalDrivingAppID, int TestTypeID)
        {
            byte NumTests = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT Trials = count(TestID)  
                  FROM     TestAppointments INNER JOIN
                  Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID inner join LocalDrivingLicenseApplications on 
                   TestAppointments.LocalDrivingLicenseApplicationID=LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID

				  where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@ID and TestAppointments.TestTypeID=@Test;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@Test", TestTypeID);
            try
            {
                connection.Open();
               Object Result = command.ExecuteScalar();
                if (Result!=null&&byte.TryParse(Result.ToString(),out byte Trials))
                {
                    NumTests = Trials;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return NumTests;


        }

        public static bool IsThereAnActiveScheduleTest(int LocalDrivingAppID, int TestTypeID)
        {

            bool Result = false;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    Result = true;
                }

            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }

            return Result;

        }
    


    }
}
