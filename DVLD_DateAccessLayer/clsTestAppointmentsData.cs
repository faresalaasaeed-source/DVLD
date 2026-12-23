using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DateAccessLayer
{
    public class clsTestAppointmentsData
    {
        
        public static bool IsExist(int L_D_L_ApplicationID , int TestTypeID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select Found = 1 from TestAppointments where LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID And TestTypeID = @TestTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    IsExist = true;
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return IsExist;
        }

        public static bool IsActiveAppointment(int L_D_L_ApplicationID, int TestTypeID)
        {
            bool IsActive = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select IsActive = 1 from TestAppointments where LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID And TestTypeID = @TestTypeID AND IsLocked = True";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    IsActive = true;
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

            return IsActive;
        }
        public static int AddTestAppointment(int TestTypeID ,int LocalDrivingLicenseApplicationID , DateTime AppointmentDate , int PaidFees , int CreatedByUserID ,bool IsLocked , int RetakeTestApplicationID  )
        {
            int AppointmentID = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Insert into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID)
                        values
                        (@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID , @IsLocked,@RetakeTestApplicationID);
                        SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@IsLocked", IsLocked);
            

            if (RetakeTestApplicationID > 0)
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            else
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);



            try
            {
                Connection.Open();

                Object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int InsertedID))
                {
                    AppointmentID = InsertedID;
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


            return AppointmentID;


        }
        public static bool UpdateTestAppointment(int TestAppointmentID,int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, int PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            int RowsAffected = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Update TestAppointments
                             SET
                             TestTypeID = @TestTypeID,
                             LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                             AppointmentDate = @AppointmentDate,
                             PaidFees = @PaidFees,
                             CreatedByUserID = @CreatedByUserID,
                             IsLocked = @IsLocked,
                             RetakeTestApplicationID  =@RetakeTestApplicationID                          
                             Where TestAppointmentID = @TestAppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            Command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@IsLocked", IsLocked);


            if (RetakeTestApplicationID > 0)
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            else
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);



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


            return (RowsAffected>0);


        }






        public static DataTable GetTestAppointments()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from TestAppointments;";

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

        public static bool GetTestAppointmentInfoByID(int TestAppointmentID ,ref int TestTypeID,ref int LocalDrivingLicenseApplicationID,ref DateTime AppointmentDate,ref int PaidFees,ref int CreatedByUserID,ref bool IsLocked,ref int RetakeTestApplicationID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from TestAppointments where TestAppointmentID = @TestAppointmentID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    TestTypeID = Convert.ToInt32(Reader["TestTypeID"]);
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(Reader["LocalDrivingLicenseApplicationID"]);
                    AppointmentDate = (DateTime)Reader["AppointmentDate"];
                    PaidFees = Convert.ToInt32(Reader["PaidFees"]);
                    IsLocked = (bool)Reader["IsLocked"];
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);



                    if (Reader["RetakeTestApplicationID"] != DBNull.Value)
                        RetakeTestApplicationID = Convert.ToInt32(Reader["RetakeTestApplicationID"]);
                    else
                        RetakeTestApplicationID = -1;

                    IsFound = true;

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;

        }
        public static bool GetLastTestAppointment(ref int TestAppointmentID,  int TestTypeID, int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref int PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select Top 1 * from TestAppointments 
                             where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                             AND TestTypeID = @TestTypeID 
                             order by TestAppointmentID desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    TestAppointmentID = Convert.ToInt32(Reader["TestAppointmentID"]);
                    TestTypeID = Convert.ToInt32(Reader["TestTypeID"]);
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(Reader["LocalDrivingLicenseApplicationID"]);
                    AppointmentDate = (DateTime)Reader["AppointmentDate"];
                    PaidFees = Convert.ToInt32(Reader["PaidFees"]);
                    IsLocked = (bool)Reader["IsLocked"];
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);



                    if (Reader["RetakeTestApplicationID"] != DBNull.Value)
                        RetakeTestApplicationID = Convert.ToInt32(Reader["RetakeTestApplicationID"]);
                    else
                        RetakeTestApplicationID = -1;

                    IsFound = true;

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;

        }

        public static DataTable GetTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from TestAppointments 
                             Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                             AND TestTypeID = @TestTypeID
                             Order by TestAppointmentID Desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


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

        public static int GetTestTypeID(int TestAppointmentID)
        {
            int TestTypeID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select TestTypeID from TestAppointments where TestAppointmentID = @TestAppointmentID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString() , out int TestID))
                {

                    TestTypeID = TestID;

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

            return TestTypeID;
        }

        public static int GetTestID(int TestAppointmentID)
        {
            int TestTypeID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select TestID from Tests where TestAppointmentID = @TestAppointmentID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int TestID))
                {

                    TestTypeID = TestID;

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

            return TestTypeID;
        }

    }
}
