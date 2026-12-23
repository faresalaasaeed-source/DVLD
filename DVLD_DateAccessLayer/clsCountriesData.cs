using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsCountriesData
    {
        public static DataTable GetCountries()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "Select * from Countries";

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
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return Table;
        }

        public static string GetCountryName(int CountryID)
        {
            string CountryName = "";

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select CountryName from Countries where CountryID = @CountryID;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if (Reader != null)
                {
                    CountryName = (string) Reader;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return CountryName;
        }
    }
}
