using System.Linq;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.Filters;
using ĐỒ_ÁN_LTWEB.ViewModels;

namespace ĐỒ_ÁN_LTWEB.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class DashboardController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        public ActionResult Index()
        {
            var model = new DashboardViewModel();

            // Đếm số lượng
            model.SoLuongSanPham = db.HANGHOAs.Count();
            model.SoLuongDonHang = db.DONDATHANGs.Count();
            model.SoLuongKhachHang = db.KHACHHANGs.Count();

            // --- ĐOẠN ĐÃ SỬA: TÍNH DOANH THU ---
            // Logic: Lấy tất cả đơn hàng -> Lọc bỏ đơn có trạng thái "Hủy" -> Mới tính tổng tiền
            model.TongDoanhThu = db.DONDATHANGs
                .Where(x => x.TrangThaiDonHang != "Hủy")
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            // Lấy 5 đơn mới nhất
            model.DonHangMoiNhat = db.DONDATHANGs
                                         .OrderByDescending(x => x.NgayDat)
                                         .Take(5)
                                         .ToList();

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}