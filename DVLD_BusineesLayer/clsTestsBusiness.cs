using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsTestsBusiness
    {

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }


        public clsTestsBusiness()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = string.Empty;
            CreatedByUserID = -1;
        }

        clsTestsBusiness(int TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
        }

        public bool AddTest()
        {

            this.TestID = clsTestsData.AddTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);

            return (this.TestID > 0);

        }

        public bool UpdateTest()
        {
            return clsTestsData.UpdateTestInfo(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }

        public static bool IsExist(int TestID)
        {
            return clsTestsData.IsExist(TestID);
        }
        public static int GetTestIDByTestAppointmentID(int TestAppointmentID)
        {
            return clsTestsData.GetTestIDByTestAppointmentID(TestAppointmentID);
        }
        public static int GetNumberOfPassedTests(int LocalDrivingLicenseApplicationID)
        {
            return clsTestsData.GetNumberOfPassedTests(LocalDrivingLicenseApplicationID);
        }

        public static clsTestsBusiness Find(int TestID)
        {
            int TestAppointmentID = -1 , CreatedByUserID = -1;
            string Notes = string.Empty;
            bool TestResult = false;

            if (clsTestsData.FindTestByID(TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
                return new clsTestsBusiness(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            else
                return null;
        }

        public static DataTable GetTests()
        {
            return clsTestsData.GetTests();
        }
        public static DataTable GetTestsByTestID(int TestID)
        {
            return clsTestsData.GetTestsByTestID(TestID);
        }














    }
}
