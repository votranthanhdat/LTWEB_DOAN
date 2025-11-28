using System.Web;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Filters
{
    public class AdminAuthorize : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // 1. Check đăng nhập: Sửa "MaKH" thành "MaTK"
            // (Vì Admin có thể không phải là Khách hàng, nên check MaTK mới đúng)
            if (HttpContext.Current.Session["MaTK"] == null)
            {
                // Chưa đăng nhập -> Đá về trang Login
                filterContext.Result = new RedirectResult("/Account/Login");
                return;
            }

            // 2. Check quyền Admin
            int isAdmin = 0;
            if (HttpContext.Current.Session["IsAdmin"] != null)
            {
                isAdmin = int.Parse(HttpContext.Current.Session["IsAdmin"].ToString());
            }

            if (isAdmin != 1)
            {
                // Đã đăng nhập nhưng không phải Admin -> Đá về trang chủ
                filterContext.Result = new RedirectResult("/Home/Index");
            }
        }
    }
}