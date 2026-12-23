using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsLicenseData
    {


        public static bool IsExist(int LicenseID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from Licenses where LicenseID = @LicenseID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

        public static bool Find(int LicenseID , ref int ApplicationID , ref int DriverID , ref int LicenseCalss ,ref DateTime IssueDate , ref DateTime ExpirationDate , ref string Notes , ref int PaidFees , ref bool IsActive , ref int IssueReason , ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from Licenses where LicenseID = @LicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(Reader["DriverID"]);
                    LicenseCalss = Convert.ToInt32(Reader["LicenseClass"]);
                    IssueDate = (DateTime)Reader["IssueDate"];
                    ExpirationDate = (DateTime)Reader["ExpirationDate"];
                    Notes = Reader["Notes"] != DBNull.Value ? (string)Reader["Notes"] : string.Empty;
                    PaidFees = Convert.ToInt32(Reader["PaidFees"]);
                    IsActive = (bool)Reader["IsActive"];
                    IssueReason = Convert.ToInt32(Reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);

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

        public static bool Find(int PersonID,int LicenseClassID,ref int LicenseID,ref int ApplicationID,ref int DriverID,ref DateTime IssueDate,ref DateTime ExpirationDate,ref string Notes,ref int PaidFees,ref bool IsActive,ref int IssueReason,ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"
                             SELECT Licenses.*
                             FROM Licenses
                             INNER JOIN Drivers
                                 ON Drivers.DriverID = Licenses.DriverID
                             WHERE Drivers.PersonID = @PersonID
                               AND Licenses.LicenseClass = @LicenseClassID
                             Order By Licenses.LicenseID desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    LicenseID = Convert.ToInt32(Reader["LicenseID"]);
                    ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(Reader["DriverID"]);
                    IssueDate = Convert.ToDateTime(Reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(Reader["ExpirationDate"]);
                    Notes = Reader["Notes"] != DBNull.Value ? (string)Reader["Notes"] : "";

                    Notes = Reader["Notes"] != DBNull.Value
                        ? Reader["Notes"].ToString()
                        : "";

                    if (string.IsNullOrWhiteSpace((string)Reader["Notes"]))


                    PaidFees = Convert.ToInt32(Reader["PaidFees"]);
                    IsActive = Convert.ToBoolean(Reader["IsActive"]);
                    IssueReason = Convert.ToInt32(Reader["IssueReason"]);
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

        public static int Add(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate,  string Notes, int PaidFees, bool IsActive,  int IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Insert into Licenses (ApplicationID,DriverID,LicenseClass,IssueDate,ExpirationDate,Notes,PaidFees,IsActive,IssueReason,CreatedByUserID)
                        values
                        (@ApplicationID,@DriverID,@LicenseClass,@IssueDate,@ExpirationDate,@Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUserID);
                        SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@IssueReason", IssueReason);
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
                    LicenseID = InsertedID;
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


            return LicenseID;

        }

        public static bool Update(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,DateTime IssueDate, DateTime ExpirationDate, string Notes, int PaidFees,bool IsActive, int IssueReason, int CreatedByUserID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"UPDATE Licenses
                     SET
                         ApplicationID = @ApplicationID,
                         DriverID = @DriverID,
                         LicenseClass = @LicenseClass,
                         IssueDate = @IssueDate,
                         ExpirationDate = @ExpirationDate,
                         Notes = @Notes,
                         PaidFees = @PaidFees,
                         IsActive = @IsActive,
                         IssueReason = @IssueReason,
                         CreatedByUserID = @CreatedByUserID
                     WHERE LicenseID = @LicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@IssueReason", IssueReason);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            if (!string.IsNullOrWhiteSpace(Notes))
                Command.Parameters.AddWithValue("@Notes", Notes);
            else
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);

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

        public static DataTable GetLicensesPerDriver(int DriverID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT LicenseID , ApplicationID , Class = (SELECT ClassName from LicenseClasses where LicenseClasses.LicenseClassID = Licenses.LicenseClass) , IssueDate , ExpirationDate ,IsActive
                     FROM Licenses 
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
    }
}
