using System.Web;
using System.Web.Mvc;

namespace DrivingSchoolSystem_Instructor
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
