using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public class clsLocalDrivingLicenseApplicationsData
    {
        public static int AddLocalLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int LocalLicenseID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"insert into LocalDrivingLicenseApplications(ApplicationID , LicenseClassID)
                             Values
                             (@ApplicationID , @LicenseClassID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int InsertedID))
                {
                    LocalLicenseID = InsertedID;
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

            return LocalLicenseID;
        }

        public static DataTable GetLocalApplications()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from LocalDrivingLicenseApplications_View ;";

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

        public static DataTable GetLocalApplicationsByL_D_L_Application(int L_D_L_ApplicationID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from LocalDrivingLicenseApplications_View where LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);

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
        public static DataTable GetLocalApplicationsByNationalNo(string NationalNo)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from LocalDrivingLicenseApplications_View where NationalNo LIKE @NationalNo + '%';";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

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

        public static DataTable GetLocalApplicationsByFullName(string FullName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from LocalDrivingLicenseApplications_View where FullName LIKE @FullName + '%';";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@FullName", FullName);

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

        public static bool IsExist(int L_D_L_ApplicationID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                IsExist = (Reader != null);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return IsExist;
        }

        public static bool FindL_D_L_Application(int L_D_L_ApplicationID ,ref int ApplicationID ,ref int LicenseClassID )
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from LocalDrivingLicenseApplications where LocalDrivinglicenseApplicationID = @L_D_L_ApplicationID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                    LicenseClassID = Convert.ToInt32(Reader["LicenseClassID"]);
                }
                else
                    IsFound = false;
                Reader.Close();

            }
            catch (Exception ex)
            {
                IsFound = false;
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }

        public static bool DoseAttendTestType(int L_D_L_ApplicationID , int TestTypeID)
        {
            bool IsAttend = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select top 1 IsFound = 1 from 
                             LocalDrivingLicenseApplications inner join TestAppointments   
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID inner join 
                             Tests ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             where 
                             LocalDrivingLicenseApplications.LocalDrivinglicenseApplicationID = @L_D_L_ApplicationID 
                             AND TestAppointments.TestTypeID = @TestTypeID
                             Order by TestAppointments.TestAppointmentID desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    IsAttend = true;
                }
                else
                    IsAttend = false;

            }
            catch (Exception ex)
            {
                IsAttend = false;
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }
            return IsAttend;
        }

        public static bool DosePassTestType(int L_D_L_ApplicationID, int TestTypeID)
        {

            bool IsPass = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select top 1 Tests.TestResult from 
                             LocalDrivingLicenseApplications inner join TestAppointments
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                             inner join Tests   
                             ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             Where
                             LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID   
                             And TestAppointments.TestTypeID = @TestTypeID
                             AND Tests.TestResult = 1
                             order by TestAppointments.TestAppointmentID desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", L_D_L_ApplicationID);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    IsPass = true;
                }
                else
                    IsPass = false;

            }
            catch (Exception ex)
            {
                IsPass = false;
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }
            return IsPass;



        }

        public static bool Delete(int L_D_L_ApplicationID)
        {
            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "Delete From LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID ;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);

            try
            {
                Connection.Open();
                int Reader = Command.ExecuteNonQuery();

                RowsEffected = Reader;
                

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return (RowsEffected >0);
        }

        public static int GetLoaclDrivingLiceseApplicationIDByLicenseID(int LicenseID)
        {
            int LocalDrivingLicenseApplicationID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID 
                             From Licenses inner join LocalDrivingLicenseApplications
                             ON Licenses.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             where Licenses.LicenseID = @LicenseID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();
                
                if(Reader != null)
                    LocalDrivingLicenseApplicationID = (int)Reader;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return LocalDrivingLicenseApplicationID;
        }




    }
}
