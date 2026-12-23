using DVLD_DateAccessLayer;
using System;
using System.Data;

namespace DVLD_BusineesLayer
{
    public class clsDriversBusiness
    {
        enum enMode { Add = 1, Update }

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        private enMode _Mode = enMode.Add;

        public clsDriversBusiness()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;

            _Mode = enMode.Add;
        }

        private clsDriversBusiness(int DriverID,int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;

            _Mode = enMode.Update;
        }

        private bool _Add()
        {
            DriverID = clsDriversData.Add(PersonID,CreatedByUserID,CreatedDate);

            return DriverID > 0;
        }

        private bool _Update()
        {
            return clsDriversData.Update(DriverID,PersonID,CreatedByUserID,CreatedDate);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:

                    if (_Add())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _Update();
            }

            return false;
        }

        public static bool Delete(int DriverID)
        {
            return clsDriversData.Delete(DriverID);
        }

        public static bool IsExist(int DriverID)
        {
            return clsDriversData.IsExist(DriverID);
        }
        public static bool IsExistByPersonID(int PersonID)
        {
            return clsDriversData.IsExistByPersonID(PersonID);
        }

        public static clsDriversBusiness Find(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (clsDriversData.Find(DriverID,ref PersonID,ref CreatedByUserID,ref CreatedDate))
            {
                return new clsDriversBusiness( DriverID, PersonID, CreatedByUserID, CreatedDate);
            }

            return null;
        }
        public static clsDriversBusiness FindByPersonID(int PersonID)
        {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (clsDriversData.FindByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDriversBusiness(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }

            return null;
        }


        public static DataTable GetDrivers()
        {
            return clsDriversData.GetDrivers();
        }

        public static DataTable GetDriversByDriverID(int DriverID)
        {
            return clsDriversData.GetDriversByDriverID(DriverID);
        }
        public static DataTable GetDriversByPersonID(int PersonID)
        {
            return clsDriversData.GetDriversByPersonID(PersonID);
        }
        
        public static DataTable GetDriversByNationalNumber(string NationalNumber)
        {
            return clsDriversData.GetDriversByNationalNumber(NationalNumber);
        }

        public static DataTable GetDriversByFullName(string FullName)
        {
            return clsDriversData.GetDriversByFullName(FullName);
        }






    }
}