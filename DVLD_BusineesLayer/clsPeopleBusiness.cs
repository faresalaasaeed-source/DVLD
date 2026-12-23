using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace DVLD_BusineesLayer
{
    public class clsPeopleBusiness
    {

        public const string ImageFile = @"D:\C#\DVLD\Images";


        enum enMode { Add   = 0, Update = 1 }


        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }  
        public string ThirdName { get; set; }
        public string LastName { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
        }

        public DateTime DateOfBirth { get; set; }
        public int Gender { get; set; }
        public string Address { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string NationalityCountryName
        {
            get
            {
                return clsCountriesBusiness.GetCountryName(NationalityCountryID);
            }
        }
        public string ImagePath { get; set; }
        public string OldImagePath { get; set; }



        enMode Mode = enMode.Add;

        public string GetGenderText
        {
            get
            {
                return (this.Gender == 0 ? "Male" : "Female");
            }
        }

        public clsPeopleBusiness()
        {
            PersonID = -1;
            NationalNo = string.Empty;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = DateTime.Now;
            Gender = -1;
            Address = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            NationalityCountryID = -1;
            ImagePath = string.Empty;

            Mode = enMode.Add;
        }
        clsPeopleBusiness(int personID , string nationalNo,string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth, int gender, string address, string phone, string email, int nationalityCountryID, string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            OldImagePath = imagePath;

            Mode = enMode.Update;

        }




        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleData.AddNewPerson(NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            return (PersonID != -1);
        }
        private bool _UpdatePersonInfo()
        {
            return clsPeopleData.UpdatePersonInfo(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);
        }
        public static bool DeletePerson(int PersonID)
        {
            if (!clsPeopleData.IsPersonExistByPersonID(PersonID))
                return false;

            clsPeopleBusiness Person = clsPeopleBusiness.FindByPersonID(PersonID);

            clsFileManagementBusiness.RemoveImage(Person.ImagePath);
            return (clsPeopleData.DeletePersonByPersonID(PersonID));
        }
        public static DataTable GetPeople()
        {
            return (clsPeopleData.LoadPeople());
        }
        public static DataTable GetPeopleByPersonID(int PersonID)
        {
            return (clsPeopleData.GetPeopleByPersonID(PersonID));
        }
        public static DataTable GetPeopleByNationalNo(string NationalNo)
        {
            return (clsPeopleData.GetPeopleByNationalNo(NationalNo));
        }
        public static DataTable GetPeopleByFirstName(string FirstName)
        {
            return (clsPeopleData.GetPeopleByFirstName(FirstName));
        }
        public static DataTable GetPeopleBySecondName(string SecondName)
        {
            return (clsPeopleData.GetPeopleBySecondName(SecondName));
        }
        public static DataTable GetPeopleByThirdName(string ThirdName)
        {
            return (clsPeopleData.GetPeopleByThirdName(ThirdName));
        }
        public static DataTable GetPeopleByLastName(string LastName)
        {
            return (clsPeopleData.GetPeopleByLastName(LastName));
        }
        public static DataTable GetPeopleByGender(string Gender)
        {
            return (clsPeopleData.GetPeopleByGender(Gender));
        }
        public static DataTable GetPeopleByPhone(string Phone)
        {
            return (clsPeopleData.GetPeopleByPhone(Phone));
        }
        public static DataTable GetPeopleByEmail(string Email)
        {
            return (clsPeopleData.GetPeopleByEmail(Email));
        }
        public static DataTable GetPeopleByNationality(string Nationality)
        {
            return (clsPeopleData.GetPeopleByNationality(Nationality));
        }

        
        public static bool IsExistByPersonID(int PersonID)
        {
            return (clsPeopleData.IsPersonExistByPersonID(PersonID));
        }
        public static clsPeopleBusiness FindByPersonID(int PersonID)
        {
            string NationalNo = "", FirstName = "",  SecondName = "",  ThirdName = "",LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            int Gender = -1, NationalityCountryID = -1;
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleData.FindPersonUsingPersonID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeopleBusiness(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone,Email, NationalityCountryID, ImagePath);
            }
            else
                return null;
        }
        public static bool IsExistByNationalNo(string NationalNo)
        {
            return clsPeopleData.IsPersonExistByNationalNo(NationalNo);
        }
        public static clsPeopleBusiness FindByNationalNo(string NationalNo)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            int PersonID = -1, Gender = -1, NationalityCountryID = -1;
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleData.FindPersonUsingNationalNo(ref PersonID, NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeopleBusiness(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;
        }



        public bool Save()
        {

            if (string.IsNullOrWhiteSpace(ImagePath))
            {
                if (Gender == 0)
                {
                    ImagePath = @"D:\C#\DVLD\Resources\Man.png";
                }
                else
                {
                    ImagePath = @"D:\C#\DVLD\Resources\Woman.png";
                }

            }


            switch (Mode)
            {

                case enMode.Add:

                    if(!string.IsNullOrWhiteSpace(ImagePath))
                        ImagePath = clsFileManagementBusiness.CopyImage(ImagePath, ImageFile);
                    
                    if (_AddNewPerson())
                    {


                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        clsFileManagementBusiness.RemoveImage(ImagePath);
                        return false;
                    }
                case enMode.Update:

                    if (ImagePath == OldImagePath)
                        return _UpdatePersonInfo();

                    if (!string.IsNullOrWhiteSpace(ImagePath)) 
                        ImagePath = clsFileManagementBusiness.CopyImage(ImagePath, ImageFile);

                    if (_UpdatePersonInfo())
                    {
                        clsFileManagementBusiness.RemoveImage(OldImagePath);
                        OldImagePath = ImagePath;
                        return true;
                    }
                    else
                    {
                        clsFileManagementBusiness.RemoveImage(ImagePath);
                        ImagePath = OldImagePath;
                        return false;
                    }    
            }

            return false;
        }






    }
}
