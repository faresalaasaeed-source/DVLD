using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsManageTestTypesBusiness
    {

        public enum enTestType { VisionTest = 1 , WrittenTest , PractecalTest }

        public int TestTypeID { get; set; }
        public string TestTitle { get; set; }
        public string TestDescription { get; set; }
        public int TestFees { get; set; }


        clsManageTestTypesBusiness()
        {
            TestTypeID = -1;
            TestTitle = string.Empty;
            TestDescription = string.Empty;
            TestFees = 0;
        }
        clsManageTestTypesBusiness(int TestTypeID , string TestTitle , string TestDescription , int TestFees)
        {
            this.TestTypeID = TestTypeID;
            this.TestTitle = TestTitle;
            this.TestDescription = TestDescription;
            this.TestFees = TestFees;
        }


        public static bool IsExist(int TestTypeID)
        {
            return clsManageTestTypesData.IsExist(TestTypeID);
        }
        public static clsManageTestTypesBusiness FindTest(int TestTypeID)
        {
            string TestTitle = string.Empty;
            string TestDescription = string.Empty;
            int TestFees = 0;
            if (clsManageTestTypesData.FindTest(TestTypeID, ref TestTitle, ref TestDescription, ref TestFees))
            {
                return new clsManageTestTypesBusiness(TestTypeID, TestTitle, TestDescription, TestFees);
            }
            else
            {
                return null;
            }
        }

        public bool UpdateTest()
        {
            return clsManageTestTypesData.UpdateTest(this.TestTypeID, this.TestTitle, this.TestDescription, this.TestFees);
        }

        
        public static DataTable GetTests()
        {
            return clsManageTestTypesData.GetTests();
        }




    }
}
