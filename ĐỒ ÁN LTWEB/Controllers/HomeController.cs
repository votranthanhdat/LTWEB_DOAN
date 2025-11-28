using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.ViewModels;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class HomeController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        public ActionResult Index()
        {
            var viewModel = new HomePageViewModel();

            try
            {
                // 1. DANH MỤC SẢN PHẨM
                viewModel.DanhMuc = db.LOAIHANGs.OrderBy(lh => lh.MALOAI).ToList();

                // 2. SẢN PHẨM MỚI NHẤT (Chỉ lấy sản phẩm ĐANG KINH DOANH)
                viewModel.SanPhamMoi = db.HANGHOAs
                    .Where(h => h.TrangThai == true) // Lọc trạng thái
                    .OrderByDescending(h => h.MAHG)
                    .Take(10)
                    .ToList();

                // 3. SẢN PHẨM BÁN CHẠY (HOT)
                var topOnline = db.CHITIET_DDH
                    .GroupBy(ct => ct.MAHG)
                    .Select(g => new { MaHang = g.Key, TongBan = g.Sum(x => x.SoLuong) })
                    .OrderByDescending(x => x.TongBan)
                    .Take(10)
                    .ToList();

                if (topOnline.Count > 0)
                {
                    var ids = topOnline.Select(x => x.MaHang).ToList();
                    viewModel.SanPhamBanChay = db.HANGHOAs
                        .Where(h => ids.Contains(h.MAHG) && h.TrangThai == true) // Lọc trạng thái
                        .ToList()
                        .OrderBy(h => ids.IndexOf(h.MAHG))
                        .ToList();
                }
                else
                {
                    // Fallback: Lấy từ hóa đơn offline
                    viewModel.SanPhamBanChay = db.CHITIETHDs
                        .GroupBy(ct => ct.MAHG)
                        .OrderByDescending(g => g.Sum(x => x.SOLUONG))
                        .Take(10)
                        .Select(g => g.FirstOrDefault().HANGHOA)
                        .Where(h => h.TrangThai == true) // Lọc trạng thái
                        .ToList();

                    // Fallback cuối cùng
                    if (viewModel.SanPhamBanChay.Count == 0)
                    {
                        viewModel.SanPhamBanChay = db.HANGHOAs
                            .Where(h => h.TrangThai == true)
                            .OrderByDescending(x => x.GIABAN)
                            .Take(10)
                            .ToList();
                    }
                }

                // 4. SẢN PHẨM NỔI BẬT (Chỉ lấy sản phẩm ĐANG KINH DOANH)
                viewModel.ChuotBanChay = db.HANGHOAs
                    .Where(h => h.TrangThai == true) // Lọc trạng thái
                    .OrderByDescending(h => h.GIABAN)
                    .Take(10)
                    .ToList();

                viewModel.SanPhamManHinh = new List<HANGHOA>();
                viewModel.SanPhamVGA = new List<HANGHOA>();
            }
            catch (Exception)
            {
                viewModel.SanPhamMoi = new List<HANGHOA>();
                viewModel.SanPhamBanChay = new List<HANGHOA>();
                viewModel.ChuotBanChay = new List<HANGHOA>();
                viewModel.DanhMuc = new List<LOAIHANG>();
            }

            return View(viewModel);
        }

        [ChildActionOnly]
        public ActionResult _CategoryMenu()
        {
            var categories = db.LOAIHANGs.OrderBy(lh => lh.TENLOAI).ToList();
            return PartialView("_CategoryMenu", categories);
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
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