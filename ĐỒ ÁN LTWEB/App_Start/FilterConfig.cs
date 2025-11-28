using System.Web;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
