using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsApplicationTypesData
    {
        public static bool UpdateApplicationType(int ApplicationID, string ApplicationTypeTitle, int NewFees)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"UPDATE ApplicationTypes 
                             Set
                             ApplicationTypeTitle = @ApplicationTypeTitle,
                             ApplicationFees = @NewFees
                             Where ApplicationTypeID = @ApplicationTypeID;";

            SqlCommand Command = new SqlCommand(Query, connection);

            Command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            Command.Parameters.AddWithValue("@NewFees", NewFees);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationID);

            try
            {
                connection.Open();
                RowsAffected = Command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw new Exception("Error in UpdateApplicationFees: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return RowsAffected > 0;
        }
        public static bool IsExist(int ApplicationID)
        {
            bool exists = false;
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = @"SELECT Found = 1 FROM ApplicationTypes WHERE ApplicationID = @ApplicationID;";
            SqlCommand Command = new SqlCommand(Query, connection);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                connection.Open();
                
                object Reader = Command.ExecuteScalar();

                exists = (Reader != null);

            }
            catch (Exception ex)
            {
                throw new Exception("Error in IsExist: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return exists;
        }
        public static bool FindApplicationType(int ApplicationID ,ref string ApplicationTypesTitle ,ref int ApplicatinoFees)
        {
            bool found = false;
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = @"SELECT * FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationID;";
            SqlCommand Command = new SqlCommand(Query, connection);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    found = true;

                    ApplicationTypesTitle = Reader["ApplicationTypeTitle"].ToString();
                    ApplicatinoFees = Convert.ToInt32(Reader["ApplicationFees"]);
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in FindApplicationType: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return found;
        }
        public static DataTable GetApplicationTypes()
        {
            DataTable dtApplicationTypes = new DataTable();
            SqlConnection connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = @"SELECT * FROM ApplicationTypes;";
            SqlCommand Command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(Command);
                adapter.Fill(dtApplicationTypes);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetApplicationTypes: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dtApplicationTypes;



        }
    }
}
