using DVLD_DateAccessLayer;
using System;
using System.Data;

namespace DVLD_BusineesLayer
{
    public class clsInternationalLicensesBusiness
    {
        enum enMode { Add = 1, Update }

        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        private enMode _Mode = enMode.Add;

        public clsInternationalLicensesBusiness()
        {
            InternationalLicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            IssuedUsingLocalLicenseID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            IsActive = false;
            CreatedByUserID = -1;

            _Mode = enMode.Add;
        }

        private clsInternationalLicensesBusiness(int InternationalLicenseID,int ApplicationID,int DriverID,int IssuedUsingLocalLicenseID,DateTime IssueDate,DateTime ExpirationDate,bool IsActive,int CreatedByUserID)
        {
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;

            _Mode = enMode.Update;
        }

        private bool _Add()
        {
            InternationalLicenseID = clsInternationalLicensesData.Add(ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID);

            return InternationalLicenseID != -1;
        }

        private bool _Update()
        {
            return clsInternationalLicensesData.Update(InternationalLicenseID,ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID);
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

        public static bool IsExist(int InternationalLicenseID)
        {
            return clsInternationalLicensesData.IsExist(InternationalLicenseID);
        }
        public static bool IsExistByLocalLicenseID(int LocalLicenseID)
        {
            return clsInternationalLicensesData.IsExistByLocalLicenseID(LocalLicenseID);
        }
        public static bool HasInternationalLicense(int DriverID)
        {
            return clsInternationalLicensesData.HasInternationalLicense(DriverID);
        }

        public static clsInternationalLicensesBusiness Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;

            if (clsInternationalLicensesData.Find(InternationalLicenseID,ref ApplicationID,ref DriverID,ref IssuedUsingLocalLicenseID,ref IssueDate,ref ExpirationDate,ref IsActive,ref CreatedByUserID))
            {
                return new clsInternationalLicensesBusiness(InternationalLicenseID,ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID);
            }

            return null;
        }

        public static DataTable GetLicensesPerDriver(int DriverID)
        {
            return clsInternationalLicensesData.GetLicensesPerDriver(DriverID);
        }

        public static DataTable GetLicenses()
        {
            return clsInternationalLicensesData.GetLicenses();
        }

    }
}