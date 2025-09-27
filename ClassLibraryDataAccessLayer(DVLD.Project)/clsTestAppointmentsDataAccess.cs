using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
   public class clsTestAppointmentsDataAccess
    {
        static public bool GetTestAppointment(int AppointmentID,ref int TestTypeID,ref int LocalDrivingApp,ref DateTime AppointDate ,ref int UserID,ref float PaidFees,ref bool IsLocked ,ref int RetakeAppID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from TestAppointments where TestAppointmentID=@ID";
            SqlCommand command = new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@ID", AppointmentID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound=true;
                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDrivingApp = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointDate =Convert.ToDateTime( reader["AppointmentDate"]);
                    UserID = (int)reader["CreatedByUserID"];
                    PaidFees = float.Parse(reader["PaidFees"].ToString());
                    IsLocked = bool.Parse(reader["IsLocked"].ToString());
                    if (reader["RetakeTestApplicationID"] == System.DBNull.Value)
                    {
                        RetakeAppID = -1;


                    }
                    else
                    {
                        RetakeAppID = (int)reader["RetakeTestApplicationID"];
                    }
                






                }
                reader.Close();
            }catch(Exception ex) {Console.WriteLine(ex.Message);}
            finally { connection.Close(); }
            return IsFound;

        }


        static public bool GetLastTestAppointment(int LocalDrivingApp,  int TestTypeID, ref int TestAppointmnetID, ref DateTime AppointDate, ref int UserID, ref float PaidFees, ref bool IsLocked, ref int RetakeAppID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select top 1 * from TestAppointments where LocalDrivingLicenseApplicationID=@ID and TestTypeID=@Test order by AppointmentDate Desc";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LocalDrivingApp);
            command.Parameters.AddWithValue("@Test", TestTypeID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestAppointmnetID = (int)reader["TestAppointmentID"];
                    AppointDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    UserID = (int)reader["CreatedByUserID"];
                    PaidFees = float.Parse(reader["PaidFees"].ToString());
                    IsLocked = bool.Parse(reader["IsLocked"].ToString());
                    if (reader["RetakeTestApplicationID"] == System.DBNull.Value)
                    {
                        RetakeAppID = -1;


                    }
                    else
                    {
                        RetakeAppID = (int)reader["RetakeTestApplicationID"];
                    }







                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;

        }




        public static bool Delete(int AppintmentID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete from TestAppointments where TestAppointmentID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", AppintmentID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return RowAffected > 0;
        }

        public static bool UpdateTestAppointment(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID,
             DateTime AppointmentDate, float PaidFees,
             int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);

            string query = @"Update  TestAppointments  
                            set TestTypeID = @TestTypeID,
                                LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                                AppointmentDate = @AppointmentDate,
                                PaidFees = @PaidFees,
                                CreatedByUserID = @CreatedByUserID,
                                IsLocked=@IsLocked,
                                RetakeTestApplicationID=@RetakeTestApplicationID
                                where TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);

            if (RetakeTestApplicationID == -1)

                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);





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


        static public int AddAppointment(int TestTypeID, int LocalDrivingApp, DateTime AppointDate, int UserID, float PaidFees, bool IsLocked,int RetakeAppID)
        {
            int InerstedAt = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Insert into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID) 
                               values(@TestTypeID,@LocalID,@Date,@PaidFees,@UserID,@Locked,@AppID)      
                                   select Scope_Identity()";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalID", LocalDrivingApp);
            command.Parameters.AddWithValue("@Date", AppointDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Locked", IsLocked);
            if (RetakeAppID == -1)
            {
                command.Parameters.AddWithValue("@AppID",System.DBNull.Value);

            }
            else
            {

                command.Parameters.AddWithValue("@AppID",RetakeAppID);

            }

                try
                {
                    connection.Open();
                    Object Result = command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int Num))
                    {

                        InerstedAt = Num;
                    }


                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
                finally { connection.Close(); }
            return InerstedAt; }
        public static DataTable GetAllTestAppointmentsPerTestType(int Local,int TestTypeID)
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select TestAppointmentID,AppointmentDate,PaidFees,IsLocked from TestAppointments where LocalDrivingLicenseAppLicationID=@ID and TestTypeID=@TestID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", Local);
            command.Parameters.AddWithValue("@TestID", TestTypeID);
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
                    Table.Load(null);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Table;
        }


        public static int GetTestID(int TestAppointmentID)
        {
            int TestID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select TestID from  Tests where TestAppointmentID=@ID ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", TestAppointmentID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID)) {
                    TestID = ID;                }

            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return TestID;  
            }
        
    }
}
