using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DateAccessLayer
{
    public class clsPeopleData
    {
        public static bool IsPersonExistByPersonID(int PersonID)
        {
            bool IsExist = false;   

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from People where PersonID = @PersonID";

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
        public static bool IsPersonExistByNationalNo(string NationalNo)
        {
            bool IsExist = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select Found = 1 from People where NationalNo = @NationalNo";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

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
        public static bool FindPersonUsingPersonID(int PersonID , ref string NationalNo,ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from People where PersonID = @PersonID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    NationalNo = (string)Reader["NationalNo"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "NULL";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = Convert.ToInt32(Reader["Gender"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "NULL";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "NULL";


                }
                else
                    IsFound = false;
                Reader.Close();
                
            }
            catch(Exception ex)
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
        public static bool FindPersonUsingNationalNo(ref int PersonID, string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref int Gender, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "select * from People where NationalNo = @NationalNo;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);


            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    ThirdName = Reader["ThirdName"] != DBNull.Value ? (string)Reader["ThirdName"] : "NULL";
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gender = Convert.ToInt32(Reader["Gender"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    Email = Reader["Email"] != DBNull.Value ? (string)Reader["Email"] : "NULL";
                    NationalityCountryID = (int)Reader["NationalityCountryID"];
                    ImagePath = Reader["ImagePath"] != DBNull.Value ? (string)Reader["ImagePath"] : "NULL";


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

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth , int Gender , string Address , string Phone , string Email , int NationalityCountryID, string ImagePath)  
        {
            int PersonID = -1;


            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);


            string Query = @"Insert into People (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gender,Address,Phone,Email,NationalityCountryID,ImagePath)
                        values
                        (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName , @DateOfBirth,@Gender,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
                        SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (!string.IsNullOrWhiteSpace(ThirdName))
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);

            else
                Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

           
            if (!string.IsNullOrWhiteSpace(Email))
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(ImagePath))
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);



            try
            {
                Connection.Open();

                Object Reader = Command.ExecuteScalar();

                if (Reader != null && int.TryParse(Reader.ToString(), out int InsertedID))
                {
                    PersonID = InsertedID;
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


            return PersonID;
        }
        //Update person Info
        public static bool UpdatePersonInfo(int PersonID,string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gender, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {

            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"Update People
                             SET
                             NationalNo = @NationalNo,
                             FirstName = @FirstName,
                             SecondName = @SecondName,
                             ThirdName = @ThirdName,
                             LastName = @LastName,
                             DateOfBirth = @DateOfBirth,
                             Gender = @Gender,
                             Address = @Address,
                             Phone = @Phone,
                             Email = @Email,
                             NationalityCountryID = @NationalityCountryID,
                             ImagePath = @ImagePath
                             where PersonID = @PersonID;
                             ";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);


            if (!string.IsNullOrWhiteSpace(ThirdName))
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);

            else
                Command.Parameters.AddWithValue("@ThirdName", DBNull.Value);


            if (!string.IsNullOrWhiteSpace(Email))
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(ImagePath))
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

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
        //Delete Person 
        public static bool DeletePersonByPersonID(int PersonID)
        {

            int RowsEffected = 0;

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = "Delete From People Where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);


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
        //Load people List 
        public static DataTable LoadPeople()
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader(); 

                if(Reader != null)
                {
                    Table.Load(Reader);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine (ex.ToString());
            }
            finally
            {
                Connection.Close();
            }

            return Table;
        }
        //GetPeopleByPersonID
        public static DataTable GetPeopleByPersonID(int PersonID)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                              where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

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
        //GetPeopleByNationalNo
        public static DataTable GetPeopleByNationalNo(string NationalNo)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where NationalNo like @NationalNo + '%'";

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
        //GetPeopleByFirstName
        public static DataTable GetPeopleByFirstName(string FirstName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where FirstName like @FirstName + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@FirstName", FirstName);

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
        //GetPeopleBySecondName
        public static DataTable GetPeopleBySecondName(string SecondName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where SecondName like @SecondName + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@SecondName", SecondName);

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
        //GetPeopleByThirdName
        public static DataTable GetPeopleByThirdName(string ThirdName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where ThirdName like @ThirdName + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ThirdName", ThirdName);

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
        //GetPeopleByLastName
        public static DataTable GetPeopleByLastName(string LastName)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where LastName like @LastName + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LastName", LastName);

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
        //GetPeopleByGender
        public static DataTable GetPeopleByGender(string Gender)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end like @Gender + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Gender", Gender);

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
        //GetPeopleByPhoneNumber
        public static DataTable GetPeopleByPhone(string Phone)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where Phone like @Phone + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Phone", Phone);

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
        //GetPeopleByEmail
        public static DataTable GetPeopleByEmail(string Email)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where Email like @Email + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Email", Email);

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
        //GetPeopleByNationality
        public static DataTable GetPeopleByNationality(string Nationality)
        {
            DataTable Table = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDVLD_DataAccessSettings.ConnectionString);

            string Query = @"select PersonID , NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                             case 
                             	when Gender = 0 then 'Male'
                             	when Gender = 1 then 'Female'
                             end as Gender,
                             Phone,Email , CountryName 
                             from People inner join Countries 
                             ON
                             NationalityCountryID = CountryID
                             where CountryName like @Nationality + '%'";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Nationality", Nationality);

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
