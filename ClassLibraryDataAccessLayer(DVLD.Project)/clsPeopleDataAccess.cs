using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsPeopleDataAccess
    {

        public static int AddNewPerson(string NationalNumber, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Insert Into People(NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
                           Values(@NaNum,@First,@Second,@Third,@Last,@DateOfBirth,@Gender,@Address,@Phone,@Email,@CountryID,@ImagePath)
                         select Scope_Identity()";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NaNum", NationalNumber);
            command.Parameters.AddWithValue("@First", FirstName);
            command.Parameters.AddWithValue("@Second", SecondName);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Third", ThirdName);
            command.Parameters.AddWithValue("@Last", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            if(Email!="")
            command.Parameters.AddWithValue("@Email", Email);
            else
            {
                command.Parameters.AddWithValue("@Email",System.DBNull.Value);
            }
                command.Parameters.AddWithValue("@CountryID", CountryID);
            if(ImagePath!="")
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
            {
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }

                try
                {
                    connection.Open();
                    Object Result = command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int InsertedAt))
                    {
                        return InsertedAt;

                    }


                }
                catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }

                finally { connection.Close(); }

            return -1;




        }

        public static bool FindPerson_ByPersonID(int PersonID, ref string NationalNum, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender, ref string Address, ref string Phone, ref string Email, ref int CountryID, ref string ImagePath)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from People where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    NationalNum = reader["NationalNo"].ToString();
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Gender = int.Parse(reader["Gendor"].ToString());
                    CountryID = (int)reader["NationalityCountryID"];
                    if (reader["Email"] != System.DBNull.Value)
                    {
                        Email = (string)reader["Email"];
                    }
                    else
                    {
                        Email = "";
                    }
                    if (reader["ImagePath"] != System.DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = "";
                    }

 IsFound = true;

                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            finally { connection.Close(); }
            return IsFound;


        }

        public static bool FindPersonByNationalName(string NationalNum, ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender, ref string Address, ref string Phone, ref string Email, ref int CountryID, ref string ImagePath)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from People where NationalNo=@NationalNum";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NationalNum", NationalNum);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    LastName = (string)reader["LastName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Gender = int.Parse(reader["Gendor"].ToString());
                    CountryID = int.Parse(reader["NationalityCountryID"].ToString());
                    Email = (string)reader["Email"];
                    if (reader["ImagePath"] == System.DBNull.Value)
                    {
                        ImagePath = "";
                    }
                    else
                    {

                        ImagePath = (string)reader["ImagePath"];
                    }
                    IsFound = true;

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            finally { connection.Close(); }
            return IsFound;




        }

        public static bool IsExistByPersonID(int PersonID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from People where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    IsFound=true;
                }
                reader.Close(); 
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); return false; }

            finally { connection.Close(); }
            return IsFound;


        }
        public static bool IsExistByNationalNum(string NationalNum)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Select * from People where NationalNo=@NationalNum";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@NationalNum", NationalNum);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); return false; }

            finally { connection.Close(); }
            return IsFound;


        }
        public static DataTable GetAllPeople()
        {
            DataTable Table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select P.PersonID,P.FirstName,P.SecondName,P.ThirdName,P.LastName,P.NationalNo,P.DateOfBirth,DATEDIFF(YEAR,P.DateOfBirth,GETDATE()) as Age,
                               Case 
                                when P.Gendor = 0 then 'Male'
                                when P.Gendor = 1 then 'Female'
                                end as Gendor
                                ,P.Address,P.Phone,P.Email,C.CountryName

                          from  People P  join  countries C on P.NationalityCountryID=C.CountryID;";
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
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { connection.Close(); }
            return Table ;
        }

        public static bool DeletePersonByPersonID(int PersonID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete From People where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();


            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); return false; }
            finally { connection.Close(); }
            return RowAffected > 0;


        }


        public static bool DeletePersonByNationalNum(string NationalNo)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "Delete From People where NationalNo=@National";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@National", NationalNo);

            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();


            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); return false; }
            finally { connection.Close(); }
            return RowAffected > 0;


        }

        public static bool UpdatePerson(int PersonID, string NationalNumber, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gender, string Address, string Phone, string Email, int CountryID, string ImagePath)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update People 
                           set NationalNo=@NationalNum,
                               FirstName= @FirstName,
                              SecondName=@Second,
                               ThirdName=@Third,
                                LastName=@Last,
                                DateOfBirth=@DateOfBirth,
                                 Gendor=@Gender, 
                                  Phone=@Phone,
                                     Address=@Address,
                                    Email=@Email,
                                      NationalityCountryID=@CountryID,
                                       ImagePath=@ImagePath
                                        where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNum", NationalNumber);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@Second", SecondName);
            command.Parameters.AddWithValue("@Third", ThirdName);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Last", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            if (Email != "")
            {
                command.Parameters.AddWithValue("@Email", Email);
            }
            else
            {
                command.Parameters.AddWithValue("@Email",System.DBNull.Value );
            }
                command.Parameters.AddWithValue("@CountryID", CountryID);
            if(ImagePath!=""&& ImagePath!=null)
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
            {
                command.Parameters.AddWithValue("@ImagePath",System.DBNull.Value);
            }
                try
                {
                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();


                }
                catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
                finally { connection.Close(); }
            return RowsAffected > 0;

        }

    }
}
