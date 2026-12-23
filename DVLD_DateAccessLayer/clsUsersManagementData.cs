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
    public class clsUsersManagementData
    {
        public static int AddNewUser(int PersonID , string UserName , string Password , int IsActive)
        {
            int UserID = -1;
            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"insert into Users (PersonID , UserName , Password , IsActive)
                             Values
                             (@PersonID , @UserName ,@Password , @IsActive);
                             SELECT SCOPE_IDENTITY();";


            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                Connection.Open();

                object Reader = Command.ExecuteScalar();

                if(Reader != null && int.TryParse(Reader.ToString() , out int InsertedID))
                {
                    UserID = InsertedID;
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

            return UserID;
        }
        public static bool UpdateUserInfo(int UserID , string UserName, string Password, int IsActive)
        {

            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Update Users
                             SET
                             UserName = @UserName,
                             Password = @Password,
                             IsActive = @IsActive
                             where UserID = @UserID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@UserID", UserID);
            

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
        public static bool DeleteUser(int UserID)
        {
            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Delete from Users where UserID = @UserID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);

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
        public static bool IsExistByUserName(string UserName)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from Users where UserName = @UserName";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserName", UserName);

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
        public static bool IsExistByUserID(int UserID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from Users where UserID = @UserID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@UserID", UserID);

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
        public static bool IsExistByPersonID(int PersonID)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from Users where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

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

        public static bool FindUserByUserName(ref int UserID,ref int PersonID,string UserName,ref string Password,ref int IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from Users where UserName = @UserName;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserName", UserName);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    UserID = (int)Reader["UserID"];
                    PersonID = (int)Reader["PersonID"];
                    Password = (string)Reader["Password"];
                    IsActive = Convert.ToInt32(Reader["IsActive"]);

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
        public static bool FindUserByUserID(int UserID,ref int PersonID,ref string UserName,ref string Password,ref int IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from Users where UserID = @UserID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    PersonID = (int)Reader["PersonID"];
                    UserName = (string)Reader["UserName"];
                    Password = (string)Reader["Password"];
                    IsActive = Convert.ToInt32(Reader["IsActive"]);//bit in database is converted to bool in C#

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
        public static bool FindUserByPersonID(ref int UserID, int PersonID, ref string UserName, ref string Password, ref int IsActive)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from Users where PersonID = @PersonID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    UserID = (int)Reader["UserID"];
                    UserName = (string)Reader["UserName"];
                    Password = (string)Reader["Password"];
                    IsActive = Convert.ToInt32(Reader["IsActive"]);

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

        public static DataTable GetUsers()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Select UserID , Users.PersonID , FullName = FirstName + ' ' + SecondName + ' ' + ThirdName + ' ' + LastName , UserName , IsActive
                             from Users inner join People
                             ON
                             People.PersonID = Users.PersonID;";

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
        public static DataTable GetUsersByUserID(int UserID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Select UserID , Users.PersonID , FullName = FirstName + ' ' + SecondName + ' ' + ThirdName + ' ' + LastName , UserName , IsActive
                             from Users inner join People
                             ON
                             People.personID = Users.PersonID
                             Where UserID = @UserID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);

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
        public static DataTable GetUsersByUserName(string UserName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Select UserID , Users.PersonID , FullName = FirstName + ' ' + SecondName + ' ' + ThirdName + ' ' + LastName , UserName , IsActive
                             from Users inner join People
                             ON
                             People.personID = Users.PersonID
                             Where UserName like @UserName + '%' ";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserName", UserName);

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
