using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class InfoController : Controller
    {
        // 1. Chính sách bảo hành
        public ActionResult BaoHanh()
        {
            ViewBag.Title = "Chính sách bảo hành";
            return View();
        }

        // 2. Chính sách đổi trả
        public ActionResult DoiTra()
        {
            ViewBag.Title = "Chính sách đổi trả";
            return View();
        }

        // 3. Chính sách bảo mật
        public ActionResult BaoMat()
        {
            ViewBag.Title = "Chính sách bảo mật";
            return View();
        }

        // 4. Chính sách vận chuyển
        public ActionResult VanChuyen()
        {
            ViewBag.Title = "Chính sách vận chuyển";
            return View();
        }

        // 5. Hướng dẫn thanh toán
        public ActionResult ThanhToan()
        {
            ViewBag.Title = "Hướng dẫn thanh toán";
            return View();
        }
    }
}