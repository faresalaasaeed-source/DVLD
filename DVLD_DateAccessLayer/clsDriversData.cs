using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DateAccessLayer
{
    public class clsDriversData
    {
        public static bool IsExist(int DriverID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT Found = 1
                             FROM Drivers
                             WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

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
        public static bool IsExistByPersonID(int PersonID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT Found = 1
                             FROM Drivers
                             WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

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

        public static bool Find(int DriverID,ref int PersonID,ref int CreatedByUserID,ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                             FROM Drivers
                             WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    PersonID = Convert.ToInt32(Reader["PersonID"]);
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                    CreatedDate = (DateTime)Reader["CreatedDate"];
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
        public static bool FindByPersonID(int PersonID,ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                             FROM Drivers
                             WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    DriverID = Convert.ToInt32(Reader["DriverID"]);
                    CreatedByUserID = Convert.ToInt32(Reader["CreatedByUserID"]);
                    CreatedDate = (DateTime)Reader["CreatedDate"];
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

        public static bool Delete(int DriverID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"DELETE FROM Drivers
                     WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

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

            return (RowsAffected > 0);
        }


        public static int Add(int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            int DriverID = -1;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Drivers
                            (
                                PersonID,
                                CreatedByUserID,
                                CreatedDate
                            )
                            VALUES
                            (
                                @PersonID,
                                @CreatedByUserID,
                                @CreatedDate
                            );

                            SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                    DriverID = InsertedID;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return DriverID;
        }

        public static bool Update(int DriverID,int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"UPDATE Drivers
                             SET
                                PersonID = @PersonID,
                                CreatedByUserID = @CreatedByUserID,
                                CreatedDate = @CreatedDate
                             WHERE DriverID = @DriverID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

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

        public static DataTable GetDrivers()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                     FROM Drivers_View;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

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

            return dt;
        }

        public static DataTable GetDriversByDriverID(int DriverID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                     FROM Drivers_View
                     WHERE DriverID = @DriverID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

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

            return dt;
        }
        public static DataTable GetDriversByPersonID(int PersonID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                     FROM Drivers_View
                     WHERE PersonID = @PersonID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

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

            return dt;
        }

        public static DataTable GetDriversByNationalNumber(string NationalNumber)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                     FROM Drivers_View
                     WHERE NationalNo LIKE @NationalNo;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNumber + "%");

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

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

            return dt;
        }

        public static DataTable GetDriversByFullName(string FullName)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"SELECT *
                     FROM Drivers_View
                     WHERE FullName LIKE @FullName;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@FullName", FullName + "%");

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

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

            return dt;
        }
    }
}