using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsLicenseClassesDataAccess
    {
        static public bool FindByID(int ClassID, ref string ClassName, ref string Description, ref short Age, ref short Validity, ref float fees)
        {
            bool ISFound = false;


            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select * from LicenseClasses where LicenseClassID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", ClassID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ISFound = true;
                    ClassName = (string)reader["ClassName"];
                    Description = (string)reader["ClassDescription"];
                    Age = short.Parse(reader["MinimumAllowedAge"].ToString());
                    Validity = short.Parse(reader["DefaultValidityLength"].ToString());
                    fees = float.Parse(reader["ClassFees"].ToString());



                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return ISFound;


        }

        static public bool FindByClassName(string ClassName, ref int ClassID, ref string Description, ref short Age, ref short Validity, ref float fees)
        {
            bool ISFound = false;


            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"select * from LicenseClasses where ClassName=@Name";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Name", ClassName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ISFound = true;
                    ClassID = (int)reader["LicenseClassID"];
                    Description = (string)reader["ClassDescription"];
                    Age = short.Parse(reader["MinimumAllowedAge"].ToString());
                    Validity = short.Parse(reader["DefaultValidityLength"].ToString());
                    fees = float.Parse(reader["ClassFees"].ToString());



                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return ISFound;

        }


        static public DataTable GetAllClassNames()
        {
            DataTable table= new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select ClassName from LicenseClasses";
            SqlCommand command =new SqlCommand(Query, connection);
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

            }catch(Exception ex) { Console.WriteLine(ex.Message); } finally { connection.Close(); } 
            return table;


        }
        static public DataTable GetAllClasses()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from LicenseClasses";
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

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return table;


        }
    }




}
