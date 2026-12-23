using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsTestAppointmentsBusiness
    {
        enum enMode { Add =1 ,Update }

        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }

        private enMode _Mode = enMode.Add;


        public clsTestAppointmentsBusiness()
        {
            TestAppointmentID = -1;
            TestTypeID = -1;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.MinValue;
            PaidFees = -1;
            CreatedByUserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = -1;

            _Mode = enMode.Add;
        }


        clsTestAppointmentsBusiness(int TestAppointmentID,int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, int PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;

            this._Mode = enMode.Update;
        }


        private bool _AddTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentsData.AddTestAppointment(TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            return (TestAppointmentID > 0);
        }

        private bool _UpdateTestAppointmentInfo()
        {
            return ( clsTestAppointmentsData.UpdateTestAppointment(this.TestAppointmentID, this.TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID));
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    {
                        if(_AddTestAppointment())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        return false;
                    }
                case enMode.Update:
                    {
                        if (_UpdateTestAppointmentInfo())
                            return true;
                        else
                            return false;
                    }
            }
            return false;
        }






        public static bool IsExist(int L_D_L_ApplicationID , int TestTypeID)
        {
            return clsTestAppointmentsData.IsExist(L_D_L_ApplicationID , TestTypeID);
        }
        public static bool IsActiveAppointment(int L_D_L_ApplicationID, int TestTypeID)
        {
            return clsTestAppointmentsData.IsActiveAppointment(L_D_L_ApplicationID, TestTypeID);
        }

        public static DataTable GetTestAppointments()
        {
            return clsTestAppointmentsData.GetTestAppointments();
        }

        public static clsTestAppointmentsBusiness GetTestAppointmentInfoByID(int TestAppointmentID)
        {
            int TestTypeID = -1, LocalDrivingLicenseApplicationID = -1, PaidFees = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.MinValue;
            bool IsLocked = false;
            if (clsTestAppointmentsData.GetTestAppointmentInfoByID(TestAppointmentID,ref TestTypeID,ref LocalDrivingLicenseApplicationID,ref AppointmentDate,ref PaidFees,ref CreatedByUserID,ref IsLocked,ref RetakeTestApplicationID))
               return new clsTestAppointmentsBusiness(TestAppointmentID , TestTypeID , LocalDrivingLicenseApplicationID , AppointmentDate , PaidFees , CreatedByUserID , IsLocked , RetakeTestApplicationID );
            else
                return null;
        }
        public static clsTestAppointmentsBusiness GetLastTestAppointment(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
            int TestAppointmentID = -1, PaidFees = -1, CreatedByUserID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.MinValue;
            bool IsLocked = false;
            if (clsTestAppointmentsData.GetLastTestAppointment(ref TestAppointmentID,  TestTypeID,  LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
                return new clsTestAppointmentsBusiness(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            else
                return null;
        }



        public static DataTable GetTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID , int TestType)
        {
            return clsTestAppointmentsData.GetTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID , TestType);
        }

        public static int GetTestTypeID(int TestAppointmentID)
        {
            return clsTestAppointmentsData.GetTestTypeID(TestAppointmentID);
        }
        public static int GetTestID(int TestAppointmentID)
        {
            return clsTestAppointmentsData.GetTestID(TestAppointmentID);
        }


    }
}
