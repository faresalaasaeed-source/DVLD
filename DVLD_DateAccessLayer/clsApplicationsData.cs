using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DateAccessLayer
{
    public class clsApplicationsData
    {
        public static bool IsExistByApplicationID(int ApplicationID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select Found = 1 from Applications where ApplicationID = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if(Reader != null)
                {
                    IsExist = true;
                }            

            }
            catch
            {

            }
            finally
            {

            }

            return IsExist;
        }

        public static bool FindApplicationByApplicationID(int ApplicationID,ref int ApplicantPersonID,ref DateTime ApplicationDate,ref int ApplicationTypeID,ref int ApplicationStatus,ref DateTime LastStatusDate,ref int PaidFees,ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from Applications where ApplicationID = @ApplicationID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ApplicantPersonID = (int)Reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)Reader["ApplicationDate"];
                    ApplicationTypeID = (int)Reader["ApplicationTypeID"];
                    ApplicationStatus = Convert.ToInt32( Reader["ApplicationStatus"]);
                    LastStatusDate = (DateTime)Reader["LastStatusDate"];
                    PaidFees = Convert.ToInt32( Reader["PaidFees"]);
                    CreatedByUserID = (int)Reader["CreatedByUserID"];
                    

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

        public static int AddApplication(int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, int PaidFees, int CreatedByUserID)
        {
            int ApplicationID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"insert into Applications(ApplicantPersonID ,ApplicationDate , ApplicationTypeID , ApplicationStatus , LastStatusDate , PaidFees,CreatedByUserID )
                             Values
                             (@ApplicantPersonID,@ApplicationDate ,@ApplicationTypeID , @ApplicationStatus , @LastStatusDate , @PaidFees, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, Connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                Connection.Open();

                object Reader = command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int InsertedID))
                {
                    ApplicationID = InsertedID;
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

            return ApplicationID;
        }
        public static bool UpdateApplication(int ApplicationID,int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, int PaidFees, int CreatedByUserID)
        {
            int RowsEffected = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Update Applications
                             SET
                             ApplicantPersonID = @ApplicantPersonID,
                             ApplicationDate = @ApplicationDate,
                             ApplicationTypeID = @ApplicationTypeID,
                             ApplicationStatus = @ApplicationStatus,
                             LastStatusDate = @LastStatusDate,
                             PaidFees = @PaidFees,
                             CreatedByUserID = @CreatedByUserID
                             where ApplicationID = @ApplicationID;
                             ";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            Command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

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

            return (RowsEffected > 0);
        }

        public static bool DeleteApplication(int ApplicationID)
        {

            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "Delete From Applications Where ApplicationID = @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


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

            return (RowsEffected > 0);
        }

        public static DataTable GetApplications()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from Applications;";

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

        public static DataTable GetApplicationsByApplicationID(int ApplicationID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from Applications where ApplicationID = @ApplicationID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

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
        public static DataTable GetApplicationsByPersonID(int ApplicantPersonID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select * from Applications where ApplicantPersonID = @ApplicantPersonID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);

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



        public static int IsActiveApplicationIDForLicenseClass(int ApplicantPersonID , int ApplicationTypeID , int LicenseClassID)
        {
            int ApplicationID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT Applications.ApplicationID From Applications
                             Inner join LocalDrivingLicenseApplications
                             ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             Where Applications.ApplicantPersonID = @ApplicantPersonID  
                             and Applications.ApplicationTypeID = @ApplicationTypeID
                             and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                             and Applications.ApplicationStatus = 1;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    ApplicationID = Convert.ToInt32(Reader);
                }


            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return ApplicationID;


        }

        public static int IsCompletedApplicationIDForLicenseClass(int ApplicantPersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ApplicationID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT Applications.ApplicationID From Applications
                             Inner join LocalDrivingLicenseApplications
                             ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             Where Applications.ApplicantPersonID = @ApplicantPersonID  
                             and Applications.ApplicationTypeID = @ApplicationTypeID
                             and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                             and Applications.ApplicationStatus = 3;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    ApplicationID = Convert.ToInt32(Reader);
                }


            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return ApplicationID;


        }

        public static bool CanceledApplicationStatus(int L_D_L_ApplicationID)
        {
            bool IsUpdated = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"UPDATE Applications 
                             SET Applications.ApplicationStatus = 2
                             FROM Applications inner join LocalDrivingLicenseApplications
                             ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             Where LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @L_D_L_ApplicationID;";



            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@L_D_L_ApplicationID", L_D_L_ApplicationID);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteNonQuery();
                if(Reader != null)
                {
                    IsUpdated = true;
                }


            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return IsUpdated;
        }

    }
}
