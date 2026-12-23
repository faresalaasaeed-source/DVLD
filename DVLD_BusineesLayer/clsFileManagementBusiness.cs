using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DVLD_BusineesLayer
{
    public class clsFileManagementBusiness
    {
        public static string CopyImage(string Source , string ImageTo)
        {

            string GUID = Guid.NewGuid().ToString();

            string Destination =Path.Combine(ImageTo , GUID + Path.GetExtension(Source));

            if (Directory.Exists(ImageTo))
            {
                File.Copy(Source, Destination);
            }

            return Destination;
        }

        public static void RemoveImage(string Source)
        {
            File.Delete(Source);
        }

        public static bool IsExist(string Source)
        {
            return File.Exists(Source);
        }

    }
}
