using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsLocalDrivingLicenseApplicationsBusiness
    {
        enum enMode { Add, Update }


        public int LocalDrivingLicenseApplicationID {  get; set; }
        public int LicenseClassID { get; set; }

        //public int ApplicationID { get; set; }

        private enMode _Mode = enMode.Add;


        public clsApplicationsBusiness Application = new clsApplicationsBusiness();
        public clsLicenseClassesBusiness LicenseClass = new clsLicenseClassesBusiness();




        public clsLocalDrivingLicenseApplicationsBusiness()
        {
            LocalDrivingLicenseApplicationID = -1;
            LicenseClassID = -1;
            Application.ApplicantPersonID = -1;
            Application.ApplicationDate = DateTime.MinValue;
            Application.ApplicationTypeID = -1;
            Application.ApplicationStatus = -1;
            Application.LastStatusDate = DateTime.MinValue;
            Application.PaidFees = 0;
            Application.CreatedByUserID = 0;
            _Mode = enMode.Add;


        }

        clsLocalDrivingLicenseApplicationsBusiness(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.LicenseClassID = LicenseClassID;


            Application = clsApplicationsBusiness.FindApplication(ApplicationID);
            LicenseClass = clsLicenseClassesBusiness.Find(LicenseClassID);

            _Mode = enMode.Update;

        }




        private bool _AddLocalLicenseApplication()
        {
            LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsData.AddLocalLicenseApplication(Application.ApplicationID, LicenseClassID);
            return (LocalDrivingLicenseApplicationID > 0);
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                {
                        if (Application.Save())
                        {
                            if(_AddLocalLicenseApplication())
                            {
                                _Mode = enMode.Update;
                                return true;
                            }
                            else
                            {
                                clsApplicationsBusiness.DeleteApplication(Application.ApplicationID);
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }

                }
            }

            return false;

        }


        public static bool IsExist(int L_D_L_ApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.IsExist(L_D_L_ApplicationID);
        }
        public static clsLocalDrivingLicenseApplicationsBusiness FindL_D_L_Application(int L_D_L_ApplicationID)
        {
            int ApplicationID = -1,LicenseClassID = -1;

            if (clsLocalDrivingLicenseApplicationsData.FindL_D_L_Application(L_D_L_ApplicationID,ref ApplicationID ,ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseApplicationsBusiness(L_D_L_ApplicationID, ApplicationID, LicenseClassID);
            }
            return null;
        }

        public static bool Delete(int LocalDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.Delete(LocalDrivingLicenseApplicationID);
        }
        

        public static DataTable GetLocalApplications()
        {
            return clsLocalDrivingLicenseApplicationsData.GetLocalApplications();
        }
        public static DataTable GetLocalApplicationsByL_D_L_ApplicationID(int L_D_L_ApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsData.GetLocalApplicationsByL_D_L_Application(L_D_L_ApplicationID);
        }
        public static DataTable GetLocalApplicationsByNationalNo(string NationalNo)
        {
            return clsLocalDrivingLicenseApplicationsData.GetLocalApplicationsByNationalNo(NationalNo);
        }
        public static DataTable GetLocalApplicationsByFullName(string FullName)
        {
            return clsLocalDrivingLicenseApplicationsData.GetLocalApplicationsByFullName(FullName);
        }
        public static int GetLoaclDrivingLiceseApplicationIDByLicenseID(int LicenseID)
        {
            return clsLocalDrivingLicenseApplicationsData.GetLoaclDrivingLiceseApplicationIDByLicenseID(LicenseID);
        }

        public static bool HasAnActiveTestAppointment(int L_D_L_ApplicationID , int TestTypeID)
        {
            clsTestAppointmentsBusiness TestAppointment = clsTestAppointmentsBusiness.GetLastTestAppointment(L_D_L_ApplicationID, TestTypeID);

            if(TestAppointment != null)
            {
                if (TestAppointment.IsLocked)
                    return false;
                else
                    return true;
            }
            return false;

        }


        public bool DoseAttendTestType(int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.DoseAttendTestType(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        
        public static bool DosePassTestType(int L_D_L_ApplicationID, int TestTypeID)
        {
            return clsLocalDrivingLicenseApplicationsData.DosePassTestType(L_D_L_ApplicationID , TestTypeID);
        }

    }
}
