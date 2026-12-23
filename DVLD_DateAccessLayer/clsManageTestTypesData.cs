using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsManageTestTypesData
    {
        public static bool IsExist(int TestID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from TestTypes where TestTypeID = @TestID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                connection.Open();

                object Reader = command.ExecuteScalar();

                IsFound = (Reader != null);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in IsExist: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;

        }
        public static bool FindTest(int TestID, ref string TestTitle, ref string TestDescription, ref int TestFees)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "select * from TestTypes where TestTypeID = @TestID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestTitle = reader["TestTypeTitle"].ToString();
                    TestDescription = reader["TestTypeDescription"].ToString();
                    TestFees = Convert.ToInt32(reader["TestTypeFees"]);
                    IsFound = true;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in FindTest: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static bool UpdateTest(int TestID, string TestTitle, string TestDescription, int TestFees)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "update TestTypes set TestTypeTitle = @TestTitle, TestTypeDescription = @TestDescription, TestTypeFees = @TestFees where TestTypeID = @TestID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);
            command.Parameters.AddWithValue("@TestTitle", TestTitle);
            command.Parameters.AddWithValue("@TestDescription", TestDescription);
            command.Parameters.AddWithValue("@TestFees", TestFees);
            try
            {
                connection.Open();
                int Reader = command.ExecuteNonQuery();
                RowsAffected = Reader;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in UpdateTest: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);

        }
        public static DataTable GetTests()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "select * from TestTypes";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetTests: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}