using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryDataAccessLayer_DVLD.Project_
{
    public class clsTestTypesDataAccess
    {
        static public DataTable GetAllTestTypes()
        {
            DataTable Table = new DataTable();

            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from TestTypes";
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

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return Table;
        }



    

    public static bool FindByID(int testID, ref string Title, ref string Description,ref float fees)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = "select * from TestTypes where TestTypeID=@ID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ID", testID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    Title = (string)reader["TestTypeTitle"];
                    Description = (string)reader["TestTypeDescription"];
                    fees = float.Parse(reader["TestTypeFees"].ToString());


                }
                reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFound;
        } 
        static public bool Update(int testID, string Title, string Description, float fees)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionPath);
            string Query = @"Update TestTypes 
                                set TestTypeTitle=@Title,
                                    TestTypeDescription=@Des,
                                      TestTypeFees=@Fees
                                      Where TestTypeID=@ID";
                                          ;
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Des", Description);
            command.Parameters.AddWithValue("@Fees", fees);
            command.Parameters.AddWithValue("@ID", testID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();


            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return RowAffected > 0;
        }
    }
}
