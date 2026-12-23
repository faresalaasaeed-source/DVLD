using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsLicenseClassesBusiness
    {

        public enum enClasses {Class1 = 1 , Class2 , Class3 , Class4 , Class5 , Class6 , Class7 }

        public int LicenseClassID {  get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public int ClassFees {  get; set; }


        public clsLicenseClassesBusiness()
        {
            LicenseClassID = -1;
            ClassName = string.Empty;
            ClassDescription = string.Empty;
            ClassFees = -1;
            MinimumAllowedAge = -1;
            DefaultValidityLength = -1;

        }

        clsLicenseClassesBusiness(int LicenseClassID, string ClassName, string ClassDescription, int MinimumAllowedAge, int DefaultValidityLength, int ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
        }



        public static clsLicenseClassesBusiness Find(int LicenseClassID)
        {
            int  MinimumAllowedAge = -1, ClassFees = -1, DefaultValidityLength = -1;
            string ClassName = string.Empty , ClassDescription = string.Empty;

            if(clsLicenseClassesData.FindLicenseClass(LicenseClassID , ref ClassName , ref ClassDescription , ref MinimumAllowedAge , ref DefaultValidityLength , ref ClassFees))
            {
                return new clsLicenseClassesBusiness(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            return null;
        }

        public static DataTable GetLicenseClasses()
        {
            return clsLicenseClassesData.GetLicenseClasses();
        }

        public static DataTable GetLicenseClassesName()
        {
            return clsLicenseClassesData.GetLicenseClassesName();
        }






    }
}
