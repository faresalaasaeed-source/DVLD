using DVLD_DateAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusineesLayer
{
    public class clsCountriesBusiness
    {
        public static DataTable GetCountries()
        {
            return clsCountriesData.GetCountries();
        }
        public static string GetCountryName(int CountryID)
        {
            return clsCountriesData.GetCountryName(CountryID);
        }
    }
}
