using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsTestsData
    {

        public static bool FindTestByID(int TestID ,ref int TestAppointmentID ,ref bool TestResult , ref string Notes , ref int CreatedByUserID )
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select * from Tests where TestID = @TestID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                   
                    TestAppointmentID = Convert.ToInt32(Reader["TestAppointmentID"]);
                    TestResult = (bool)Reader["TestResult"];
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);

                    if (Reader["Notes"] == DBNull.Value)
                        Notes = "Null";
                    else
                        Notes = (string)Reader["Notes"];


                    IsFound = true;

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool IsExist(int TestID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select Found = 1 from Tests where TestID = @TestID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader != null)
                {

                    IsExist = true;

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return IsExist;
        }

        public static int GetTestIDByTestAppointmentID(int TestAppointmentID)
        {
            int TestID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select TestID from Tests where TestAppointmentID = @TestAppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    TestID = Convert.ToInt32(Reader);
                    
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return TestID;




        }

        public static int GetNumberOfPassedTests(int LocalDrivingLicenseApplicationID)
        {
            int NumberOfTests = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = @"Select COUNT(*) from 
                             TestAppointments inner join Tests  
                             ON TestAppointments.TestAppointmentID =  Tests.TestAppointmentID
                             where TestAppointments.LocalDrivingLicenseApplicationID =  @LocalDrivingLicenseApplicationID
                             AND Tests.TestResult = 1";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    NumberOfTests = Convert.ToInt32(Reader);

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return NumberOfTests;



        }

        public static int AddTest( int TestAppointmentID, bool TestResult, string Notes,  int CreatedByUserID)
        {
            int TestID = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Insert into Tests (TestAppointmentID,TestResult,Notes,CreatedByUserID)
                        values
                        (@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
                        SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            Command.Parameters.AddWithValue("@TestResult", TestResult);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            if (!string.IsNullOrWhiteSpace(Notes))
                Command.Parameters.AddWithValue("@Notes", Notes);
            else
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);



            try
            {
                Connection.Open();

                Object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int InsertedID))
                {
                    TestID = InsertedID;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {


                Connection.Close();
            }


            return TestID;
        }

        public static bool UpdateTestInfo(int TestID,int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int RowsAffected = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Update Tests
                             SET
                             TestAppointmentID = @TestAppointmentID,
                             TestResult = @TestResult,
                             Notes = @Notes,
                             CreatedByUserID = @CreatedByUserID,                 
                             Where TestID = @TestID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            Command.Parameters.AddWithValue("@TestResult", TestResult);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@TestID", TestID);


            if (!string.IsNullOrWhiteSpace(Notes))
                Command.Parameters.AddWithValue("@Notes", Notes);
            else
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);



            try
            {
                Connection.Open();

                int Reader = Command.ExecuteNonQuery();
                RowsAffected = Reader;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {


                Connection.Close();
            }


            return (RowsAffected > 0);
        }

        public static DataTable GetTests()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from Tests;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader != null)
                {
                    Table.Load(Reader);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return Table;

        }

        public static DataTable GetTestsByTestID(int TestID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from Tests where TestID = @TestID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader != null)
                {
                    Table.Load(Reader);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return Table;

        }
















    }
}
