using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsUsersManagementBusiness
    {
        enum enMode { Add , Update}


        public int UserID { get; set;}

        public int PersonID {  get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int IsActive {  get; set; }
        enMode _Mode = enMode.Add;


        public clsUsersManagementBusiness()
        {
            UserID = -1;
            PersonID = -1;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = 0;
            _Mode = enMode.Add;
        }

        clsUsersManagementBusiness(int UserID , int PersonID , string UserName , string Password , int IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            _Mode = enMode.Update;
        }




        private bool _AddUser(int PersonID, string UserName, string Password, int IsActive)
        {
             this.UserID = clsUsersManagementData.AddNewUser(PersonID, UserName, Password, IsActive);
            return (this.UserID > 0);
        }
        private bool _UpdateUser()
        {
            return clsUsersManagementData.UpdateUserInfo(UserID, UserName, Password, IsActive);
        }
        public static bool DeleteUser(int UserID)
        {
            if (clsUsersManagementData.IsExistByUserID(UserID))
            {
                return clsUsersManagementData.DeleteUser(UserID);
            }
            return false;
        }

        public static DataTable GetUsers()
        {
            return clsUsersManagementData.GetUsers();
        }
        public static DataTable GetUsersByUserID(int UserID)
        {
            return clsUsersManagementData.GetUsersByUserID(UserID);
        }
        public static DataTable GetUsersByUserName(string UserName)
        {
            return clsUsersManagementData.GetUsersByUserName(UserName);
        }

        public static clsUsersManagementBusiness FindUserByUserID(int UserID)
        {
            string UserName = "", Password = "";
            int PersonID = -1, IsActive = -1;

            if (clsUsersManagementData.FindUserByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
                return new clsUsersManagementBusiness(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        public static clsUsersManagementBusiness FindUserByPersonID(int PersonID)
        {
            string UserName = "", Password = "";
            int UserID = -1, IsActive = -1;

            if (clsUsersManagementData.FindUserByPersonID(ref UserID,  PersonID, ref UserName, ref Password, ref IsActive))
                return new clsUsersManagementBusiness(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }

        public static clsUsersManagementBusiness FindUserByUserName(string UserName)
        {
            string Password = "";
            int UserID = -1 , PersonID = -1, IsActive = -1;

            if (clsUsersManagementData.FindUserByUserName(ref UserID, ref PersonID, UserName, ref Password, ref IsActive))
                return new clsUsersManagementBusiness(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        
        public static bool IsExistByUserID(int UserID)
        {
            return clsUsersManagementData.IsExistByUserID(UserID);
        }
        public static bool IsExistByUserName(string UserName)
        {
            return clsUsersManagementData.IsExistByUserName(UserName);
        }
        public static bool IsExistByPersonID(int PersonID)
        {
            return clsUsersManagementData.IsExistByPersonID(PersonID);
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    {
                        if (_AddUser(PersonID, UserName, Password, IsActive))
                        {
                            _Mode = enMode.Update;
                            return true;
                        }                        
                        break;
                    }
                case enMode.Update:
                    {
                        return _UpdateUser();
                    }
            }
            return false;
        } 


    }
}
