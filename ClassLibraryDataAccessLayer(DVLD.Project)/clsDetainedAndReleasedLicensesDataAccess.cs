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
    public class clsDetainedAndReleasedLicensesDataAccess
    {
        public static int IsLicenseDetained(int LicenseID)
        {
            int IsDetained = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select DetainID from DetainedLicenses where LicenseID=@ID and IsReleased=0";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {

                    IsDetained =(int) reader["DetainID"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return IsDetained;
        }

        static public int AddDetainedLicense(int licenseID,DateTime DateDetain,float FineFees,int CreatedByUserID)
        {
            int AddedAt = -1;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Insert into DetainedLicenses (LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased)
                                 values(@LicenseID,@Date,@Fine,@User,0)
                              select Scope_Identity();
";
            SqlCommand command = new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@Date", DateDetain);
            command.Parameters.AddWithValue("@Fine", FineFees);
            command.Parameters.AddWithValue("@User", CreatedByUserID);
            try
            {
                connection.Open();
                Object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int Num)) {

                    AddedAt = Num;
                }



            }catch(Exception ex) {  Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return AddedAt;

        }
        
        static public bool UpdateDetainLicense(int DetainID,int licenseID, DateTime DateDetain, float FineFees, int CreatedByUserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update DetainedLicenses 
                            set LicenseID=@LicenseID,
                                DetainDate=@Date,
                                CreatedByUserID=@User,
                                FineFees = @Fees   
                                   where DetainID=@DetainID";
            SqlCommand command =new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@Date", DateDetain);
            command.Parameters.AddWithValue("@User", CreatedByUserID);
            command.Parameters.AddWithValue("Fees", FineFees);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch(Exception ex) {
                Console.WriteLine()
                    ;
                RowAffected = 0;
            }
            finally { connection.Close(); }
            return RowAffected > 0;

        }

        static public bool ReleaseLicense(int DetainID,DateTime ReleasedDate,int ReleasedUserID,int ReleasedApp)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update DetainedLicenses
                                set IsReleased=1,
                                    ReleaseDate=@Date,
                                    ReleasedByUserID=@User,
                                    ReleaseApplicationID=@App
                                        Where DetainID=@ID;
                                 

";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Date", ReleasedDate);
            command.Parameters.AddWithValue("@User", ReleasedUserID);
            command.Parameters.AddWithValue("@App", ReleasedApp);
            command.Parameters.AddWithValue("@ID", DetainID);
            try
            {

                connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return RowAffected > 0;
             




        }

        static public DataTable GetDetainedAndReleasedLicenses()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"SELECT DetainedLicenses.DetainID, DetainedLicenses.LicenseID ,People.NationalNo,FullName = People.FirstName +' '+ People.LastName,DetainedLicenses.DetainDate, DetainedLicenses.FineFees, DetainedLicenses.IsReleased, 
                  DetainedLicenses.ReleaseDate, DetainedLicenses.ReleaseApplicationID
FROM    
DetainedLicenses  join Licenses on DetainedLicenses.LicenseID=Licenses.LicenseID join Applications
on Licenses.ApplicationID =Applications.ApplicationID join

                  People ON Applications.ApplicationPersonID = People.PersonID

 ";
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

            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return table;



            
        }


        static public bool GetDetainedLicenseByLicenseID(int licenseID, ref int DetainID, ref DateTime DetainDate, ref float FineFees, ref int User, ref bool IsReleased, ref DateTime ReleaseDate,
            ref int ReleasedByUserID, ref int ReleaseApplicationID)
        { bool Isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"
				  SELECT top 1 * FROM DetainedLicenses WHERE LicenseID =@ID order by DetainID desc";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", licenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Isfound = true;
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = float.Parse(reader["FineFees"].ToString());
                    User = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                   if(reader["ReleasedByUserID"]==DBNull.Value)
                    {
                        ReleasedByUserID = -1;

                    }
                    else
                    {
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];
                    }
                    if (reader["ReleaseApplicationID"]== DBNull.Value   )
                    {
                        ReleaseApplicationID = -1;
                    }
                    else
                    {
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
                    }
                    if (reader["ReleaseDate"] == DBNull.Value)
                    {

                        ReleaseDate = DateTime.MaxValue;
                    }
                    else
                    {
                        ReleaseDate = Convert.ToDateTime(reader["ReleaseDate"]);
                    }

                }
                reader.Close();
            } catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Isfound;
        }

        static public bool GetDetainedLicenseByDetainID(int DetainID ,ref int licenseID, ref DateTime DetainDate, ref float FineFees, ref int User, ref bool IsReleased, ref DateTime ReleaseDate,
            ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool Isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select * where DetainID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", DetainID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Isfound = true;
                    licenseID = (int)reader["LicenseID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = float.Parse(reader["FineFees"].ToString());
                    User = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleasedByUserID"] == DBNull.Value)
                    {
                        ReleasedByUserID = -1;

                    }
                    else
                    {
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];
                    }
                    if (reader["ReleaseApplicationID"] == DBNull.Value)
                    {
                        ReleaseApplicationID = -1;
                    }
                    else
                    {
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
                    }
                    if (reader["ReleaseDate"] == DBNull.Value)
                    {

                        ReleaseDate = DateTime.MaxValue;
                    }
                    else
                    {
                        ReleaseDate = Convert.ToDateTime(reader["ReleaseDate"]);
                    }

                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Isfound;
        }



    }
}
