using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public  class clsTestsDataAccess
    {

        static public bool FindTest(int TestID, ref int TestAppointment, ref bool TestResult, ref string Notes, ref int UserID)
        {
            bool Isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from Tests where TestID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", TestID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestAppointment = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    if ( reader["Notes"] == System.DBNull.Value)
                        Notes = "";
                    else 
                        Notes = (string)reader["Notes"];
                    UserID = (int)reader["CreatedByUserID"];

                    Isfound = true;

                }
                reader.Close();
            }
            catch (Exception ex) { }

            finally { connection.Close(); }
            return Isfound;
        }
       static  public int AddTest(int TestAppointment,bool Result,string Notes,int UserID)
        {
            int InsertedAt = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"insert into Tests (TestAppointmentID,TestResult,Notes,CreatedByUserID)
                             values(@TestAppointmentID,@Result,@Notes,@User)
                       
  
                            Update TestAppointments 
                            set IsLocked=1 
                            where TestAppointmentID = @TestAppointmentID

                            select scope_Identity();

                                      ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointment);
            command.Parameters.AddWithValue("@Result", Result);
            if (Notes == "")
            {
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
            }
            else {
                command.Parameters.AddWithValue("@Notes", Notes);
            }
            command.Parameters.AddWithValue("@User", UserID);

            try
            {
                connection.Open();
                Object R = command.ExecuteScalar();
            if(R!=null&&int.TryParse(R.ToString() , out int Num))
                {
                    InsertedAt = Num;

                }
            }catch(Exception ex) {Console.WriteLine(ex.Message); }
            finally{ connection.Close(); }
            return InsertedAt;


        }

        public static byte GetPassedTests(int LocalDrivingLicenseAppID)
        {
            byte NumTests = 0;

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Select PassedTests = Count( Tests.TestID ) from TestAppointments join Tests on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            where TestAppointments.LocalDrivingLicenseApplicationID=@ID and TestResult=1";
            SqlCommand command = new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@ID", LocalDrivingLicenseAppID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && byte.TryParse(Result.ToString(), out byte Num))
                {
                    NumTests = Num;

                }

            } catch (Exception ex) { Console.WriteLine(); }
            finally{ connection.Close(); }
            return NumTests;


        }

        public static bool GetLastTestPerTestTypeForLicenseClass(int LocallicenseAppID, int TestType, int ClassID, ref int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select T.TestID,T.TestAppointmentID,T.TestResult,T.Notes,T.CreatedByUserID from 
                               LocalDrivingLicenseApplications L join TestAppointments TP join Tests T 
                              on T.TestAppointmentID=TP.TestAppointmentID on L.LocalDrivingLicenseApplicationID=TP.LocalDrivingLicenseApplicationID
                              where L.LocalDrivingLicenseApplicationID=@ID and TP.TestTypeID=@TestType and L.LicenseClassID=@Class 
                                Order By TP.AppointmentDate";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Class", ClassID);
            command.Parameters.AddWithValue("@TestType", TestType);
            command.Parameters.AddWithValue("@ID", LocallicenseAppID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    UserID = (int)reader["CreatedByUserID"];
                    if (reader["Notes"] == System.DBNull.Value)
                    {

                        Notes = "";
                    }
                    else
                    {
                     Notes = (string)reader["Notes"];
                    }
                       



                }
                reader.Close();

            }
            catch (Exception ex) { }
            finally { connection.Close(); }
            return IsFound;
        }

        public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult,
        string Notes, int CreatedByUserID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);

            string query = @"Update  Tests  
                            set TestAppointmentID = @TestAppointmentID,
                                TestResult=@TestResult,
                                Notes = @Notes,
                                CreatedByUserID=@CreatedByUserID
                                where TestID = @TestID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", TestID);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            command.Parameters.AddWithValue("@Notes", Notes);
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

        public static DataTable GetAllTests()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);

            string query = "SELECT * FROM Tests order by TestID";

            SqlCommand command = new SqlCommand(query, connection);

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

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

    }
}
