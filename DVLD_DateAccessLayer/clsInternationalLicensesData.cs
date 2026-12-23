using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DateAccessLayer
{
    public class clsInternationalLicensesData
    {
        public static bool IsExist(int InternationalLicenseID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT 1
                             FROM InternationalLicenses
                             WHERE InternationalLicenseID = @InternationalLicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();
                IsFound = (Result != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }
        public static bool IsExistByLocalLicenseID(int LocalLicenseID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT 1
                             FROM InternationalLicenses
                             WHERE IssuedUsingLocalLicenseID = @LocalLicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LocalLicenseID", LocalLicenseID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();
                IsFound = (Result != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool Find(int InternationalLicenseID,ref int ApplicationID,ref int DriverID,ref int IssuedUsingLocalLicenseID,ref DateTime IssueDate,ref DateTime ExpirationDate,ref bool IsActive,ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                             FROM InternationalLicenses
                             WHERE InternationalLicenseID = @InternationalLicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(Reader["DriverID"]);
                    IssuedUsingLocalLicenseID = Convert.ToInt32(Reader["IssuedUsingLocalLicenseID"]);
                    IssueDate = Convert.ToDateTime(Reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(Reader["ExpirationDate"]);
                    IsActive = Convert.ToBoolean(Reader["IsActive"]);
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int Add(int ApplicationID,int DriverID,int IssuedUsingLocalLicenseID,DateTime IssueDate,DateTime ExpirationDate,bool IsActive,int CreatedByUserID)
        {
            int InternationalLicenseID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO InternationalLicenses
                             (
                                 ApplicationID,
                                 DriverID,
                                 IssuedUsingLocalLicenseID,
                                 IssueDate,
                                 ExpirationDate,
                                 IsActive,
                                 CreatedByUserID
                             )
                             VALUES
                             (
                                 @ApplicationID,
                                 @DriverID,
                                 @IssuedUsingLocalLicenseID,
                                 @IssueDate,
                                 @ExpirationDate,
                                 @IsActive,
                                 @CreatedByUserID
                             );

                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null)
                    InternationalLicenseID = Convert.ToInt32(Result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return InternationalLicenseID;
        }

        public static bool Update(int InternationalLicenseID,int ApplicationID,int DriverID,int IssuedUsingLocalLicenseID,DateTime IssueDate,DateTime ExpirationDate,bool IsActive,int CreatedByUserID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"UPDATE InternationalLicenses
                             SET
                                 ApplicationID = @ApplicationID,
                                 DriverID = @DriverID,
                                 IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
                                 IssueDate = @IssueDate,
                                 ExpirationDate = @ExpirationDate,
                                 IsActive = @IsActive,
                                 CreatedByUserID = @CreatedByUserID
                             WHERE InternationalLicenseID = @InternationalLicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }
        
        public static bool HasInternationalLicense(int DriverID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT 1
                             FROM InternationalLicenses
                             WHERE DriverID = @DriverID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();
                IsFound = (Result != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }
    
        public static DataTable GetLicensesPerDriver(int DriverID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT InternationalLicenseID,DriverID , IssueDate , ExpirationDate ,IsActive
                     FROM InternationalLicenses 
                     Where DriverID = @DriverID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }

        public static DataTable GetLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT InternationalLicenseID,DriverID , IssueDate , ExpirationDate ,IsActive From InternationalLicenses;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }


    }
}