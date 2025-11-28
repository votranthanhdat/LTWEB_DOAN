using System;
using System.Linq;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class OrderLookupController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // GET: OrderLookup
        public ActionResult Index(string searchId, string searchPhone) // Đổi searchId thành string để dễ xử lý
        {
            // Trường hợp 1: Mới vào trang, chưa nhập gì
            if (string.IsNullOrEmpty(searchId) && string.IsNullOrEmpty(searchPhone))
            {
                return View();
            }

            // Trường hợp 2: Nhập thiếu thông tin
            if (string.IsNullOrEmpty(searchId) || string.IsNullOrEmpty(searchPhone))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Mã đơn hàng và Số điện thoại!";
                return View();
            }

            // Trường hợp 3: Xử lý tìm kiếm
            int orderId;
            // Cố gắng chuyển đổi mã đơn hàng sang số
            if (!int.TryParse(searchId, out orderId))
            {
                ViewBag.Error = "Mã đơn hàng phải là số!";
                return View();
            }

            // Tìm đơn hàng khớp cả ID và SĐT
            var order = db.DONDATHANGs.FirstOrDefault(
                o => o.MaDDH == orderId &&
                o.SDT_GiaoHang == searchPhone
            );

            if (order == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng! Vui lòng kiểm tra lại Mã đơn và SĐT.";
                return View();
            }

            // Tìm thấy -> Trả về kết quả
            return View(order);
        }
    }
}