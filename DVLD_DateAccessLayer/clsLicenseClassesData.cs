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
    public class clsLicenseClassesData
    {

        public static DataTable GetLicenseClasses()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Select * from LicenseClasses;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                 Table.Load(Reader);   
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
            return Table;
        }

        public static DataTable GetLicenseClassesName()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Select ClassName from LicenseClasses;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                {
                    Table.Load(Reader);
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
            return Table;
        }

        public static bool IsClassExist(int LicenseClassID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);
            string Query = "Select Found = 1 from LicenseClasses where LicenseClassID = @LicenseClassID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();
                object Reader = Command.ExecuteScalar();

                if (Reader != null)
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
        public static bool FindLicenseClass(int LicenseClassID, ref string ClassName, ref string ClassDescription, ref int MinimumAllowedAge, ref int DefaultValidityLength , ref int ClassFees)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from LicenseClasses where LicenseClassID = @LicenseClassID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ClassName = (string)Reader["ClassName"];
                    ClassDescription = (string)Reader["ClassDescription"];
                    MinimumAllowedAge = Convert.ToInt32( Reader["MinimumAllowedAge"]);
                    DefaultValidityLength = Convert.ToInt32(Reader["DefaultValidityLength"]);
                    ClassFees = Convert.ToInt32(Reader["ClassFees"]);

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






    }
}
