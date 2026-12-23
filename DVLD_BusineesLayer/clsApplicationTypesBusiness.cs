using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsApplicationTypesBusiness
    {
        public enum enApplicationType { New = 1 , Renew , ReplacementForLost , ReplacementForDamaged , ReleaseDetained , International , RetakeTest }


        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public int ApplicationTypeFees { get; set; }

        public clsApplicationTypesBusiness()
        {
            ApplicationTypeID = -1;
            ApplicationTypeTitle = string.Empty;
            ApplicationTypeFees = 0;
        }
        clsApplicationTypesBusiness(int ApplicationID, string ApplicationTypeTitle , int ApplicationFees) 
        {
            this.ApplicationTypeID = ApplicationID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationTypeFees = ApplicationFees;
        }

        public static bool IsExist(int ApplicationID)
        {
            return clsApplicationTypesData.IsExist(ApplicationID);
        }

        public static clsApplicationTypesBusiness FindApplicationType(int ApplicatinoID)
        {
            int ApplicationFees = 0;
            string ApplicationTypeTitle = string.Empty;

            if (clsApplicationTypesData.FindApplicationType(ApplicatinoID, ref ApplicationTypeTitle, ref ApplicationFees))
            {
                return new clsApplicationTypesBusiness(ApplicatinoID, ApplicationTypeTitle, ApplicationFees);
            }
            else
            {
                return null;
            }

        }

        public bool UpdateApplication()
        {
            return clsApplicationTypesData.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationTypeFees);
        }

        public static DataTable GetApplicationTypes()
        {
            return clsApplicationTypesData.GetApplicationTypes();
        }

        public static int GetFees(int ApplicationTypeID)
        {

            clsApplicationTypesBusiness ApplicationType = clsApplicationTypesBusiness.FindApplicationType(ApplicationTypeID);

            return ApplicationType.ApplicationTypeFees;

        }






    }
}
