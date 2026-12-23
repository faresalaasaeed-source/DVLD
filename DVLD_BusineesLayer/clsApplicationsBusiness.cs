using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsApplicationsBusiness
    {

        enum enMode { Add =1 , Update}
        public enum enStatus { New = 1 , Cancel , Compelet }

        public int ApplicationID {  get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public int ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public int PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        private enMode _Mode = enMode.Add;

        public clsApplicationsBusiness()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1;
            ApplicationDate = DateTime.MinValue;
            ApplicationTypeID = -1;
            ApplicationStatus = -1;
            LastStatusDate = DateTime.MinValue;
            PaidFees = 0;
            CreatedByUserID = 0;
            _Mode = enMode.Add;
        }

        clsApplicationsBusiness(int ApplicationID , int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, int PaidFees, int CreatedByUserID)
        {
            this.ApplicationID= ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus= ApplicationStatus;
            this.LastStatusDate= LastStatusDate;
            this.PaidFees= PaidFees;
            this.CreatedByUserID= CreatedByUserID;
            _Mode = enMode.Update;
        }


        private bool _AddApplication()
        {
            ApplicationID = clsApplicationsData.AddApplication(ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            return (ApplicationID > 0);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationsData.UpdateApplication(ApplicationID, ApplicantPersonID , ApplicationDate ,ApplicationTypeID,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID);

        }


        public bool Save()
        {

            switch (_Mode)
            {
                case enMode.Add:
                    {
                        if(_AddApplication())
                        {

                            _Mode = enMode.Update;
                            return true;
                        }
                        return false;
                    }
                case enMode.Update:
                    {
                        if (_UpdateApplication())
                            return true;
                        return false;

                    }


            }

            return false;

        }

        public static bool CanceledApplictionStatus(int ApplicationID)
        {
            return clsApplicationsData.CanceledApplicationStatus(ApplicationID);
        }

        public static bool DeleteApplication(int ApplicationID)
        {
            return clsApplicationsData.DeleteApplication(ApplicationID);
        }

        public static clsApplicationsBusiness FindApplication(int ApplicationID)
        {
            int  ApplicantPersonID = -1, ApplicationTypeID = -1, ApplicationStatus = -1, PaidFees = -1, CreatedByUserID = -1;
            DateTime ApplicationDate = DateTime.MinValue, LastStatusDate = DateTime.MinValue;

            if (clsApplicationsData.FindApplicationByApplicationID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplicationsBusiness(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            return null;

        }

        public static bool IsExist(int ApplicationID)
        {
            return clsApplicationsData.IsExistByApplicationID(ApplicationID);
        }

        public static DataTable GetApplications()
        {
            return clsApplicationsData.GetApplications();
        }
        public static DataTable GetApplicationsByApplicationID(int ApplicationID)
        {
            return clsApplicationsData.GetApplicationsByApplicationID(ApplicationID);
        }
        public static DataTable GetApplicationsByPersonID(int PersonID)
        {
            return clsApplicationsData.GetApplicationsByPersonID(PersonID);
        }

        public static string GetStatusName(int ApplicationStatus)
        {

            switch (ApplicationStatus)
            {
                case 1:
                    return "New";
                case 2:
                    return "Cancelled";
                case 3:
                    return "Completed";

            }
            return "";
        }
        
        public static bool IsActiveApplicationIDForLicenseClass(int ApplicantPersonID , int ApplicationTypeID , int LicenseClass)
        {
            return (clsApplicationsData.IsActiveApplicationIDForLicenseClass(ApplicantPersonID, ApplicationTypeID, LicenseClass) > 0);
        }

        public static bool IsCompletedApplicationIDForLicenseClass(int ApplicantPersonID, int ApplicationTypeID, int LicenseClassID)
        {
            return (clsApplicationsData.IsCompletedApplicationIDForLicenseClass(ApplicantPersonID, ApplicationTypeID, LicenseClassID) > 0);
        }

    }
}
