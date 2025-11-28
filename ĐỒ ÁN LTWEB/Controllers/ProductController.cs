using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class ProductController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // --- HÀM HỖ TRỢ SẮP XẾP CHUNG ---
        private IEnumerable<HANGHOA> ApplySorting(IEnumerable<HANGHOA> items, string sortOrder)
        {
            switch (sortOrder)
            {
                case "price_asc": return items.OrderBy(s => s.GIABAN);
                case "price_desc": return items.OrderByDescending(s => s.GIABAN);
                case "name_asc": return items.OrderBy(s => s.TENHG);
                case "name_desc": return items.OrderByDescending(s => s.TENHG);
                default: return items;
            }
        }

        // 1. TRANG TẤT CẢ SẢN PHẨM (INDEX)
        public ActionResult Index(string sortOrder)
        {
            var products = db.HANGHOAs.AsQueryable();

            // Lưu trạng thái sắp xếp để View hiển thị
            ViewBag.Sort = sortOrder;

            // Áp dụng sắp xếp
            var sortedProducts = ApplySorting(products, sortOrder).ToList();

            ViewBag.Title = "Tất cả sản phẩm";
            return View(sortedProducts);
        }

        // 2. TRANG SẢN PHẨM MỚI (CÓ SẮP XẾP)
        public ActionResult SanPhamMoi(string sortOrder)
        {
            // Lấy mặc định mới nhất (ID giảm dần)
            var listSanPhamMoi = db.HANGHOAs.OrderByDescending(x => x.MAHG).ToList();

            // Áp dụng bộ lọc A-Z nếu người dùng chọn
            listSanPhamMoi = ApplySorting(listSanPhamMoi, sortOrder).ToList();

            ViewBag.Sort = sortOrder;
            ViewBag.Title = "Sản phẩm mới về";
            return View(listSanPhamMoi);
        }

        // 3. TRANG SẢN PHẨM BÁN CHẠY (CÓ SẮP XẾP)
        public ActionResult SanPhamBanChay(string sortOrder)
        {
            // Thống kê Top 20 bán chạy
            var bestSellers = db.CHITIET_DDH
                .GroupBy(ct => ct.MAHG)
                .Select(g => new { MaHang = g.Key, TongSoLuong = g.Sum(x => x.SoLuong) })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(20)
                .ToList();

            List<HANGHOA> listSanPham;

            if (bestSellers.Any())
            {
                var productIds = bestSellers.Select(x => x.MaHang).ToList();
                var unsorted = db.HANGHOAs.Where(p => productIds.Contains(p.MAHG)).ToList();

                // Mặc định sắp xếp theo độ bán chạy
                listSanPham = unsorted.OrderBy(p => productIds.IndexOf(p.MAHG)).ToList();
            }
            else
            {
                // Fallback
                listSanPham = db.HANGHOAs.OrderByDescending(x => x.GIABAN).Take(12).ToList();
            }

            // Nếu người dùng chọn sắp xếp khác (A-Z, Giá) thì ưu tiên sắp xếp đó
            if (!string.IsNullOrEmpty(sortOrder))
            {
                listSanPham = ApplySorting(listSanPham, sortOrder).ToList();
            }

            ViewBag.Sort = sortOrder;
            ViewBag.Title = "Top sản phẩm bán chạy";
            return View("SanPhamBanChay", listSanPham);
        }

        // 4. TRANG SẢN PHẨM NỔI BẬT (CÓ SẮP XẾP)
        public ActionResult SanPhamNoiBat(string sortOrder)
        {
            var listSanPham = db.HANGHOAs.OrderByDescending(x => x.GIABAN).ToList();

            listSanPham = ApplySorting(listSanPham, sortOrder).ToList();

            ViewBag.Sort = sortOrder;
            ViewBag.Title = "Sản phẩm nổi bật";
            return View("SanPhamNoiBat", listSanPham);
        }

        // 5. TRANG CHI TIẾT SẢN PHẨM
        public ActionResult ChiTiet(int id)
        {
            var product = db.HANGHOAs.Find(id);
            if (product == null) return HttpNotFound();

            var relatedProducts = db.HANGHOAs
                .Where(p => p.MALOAI == product.MALOAI && p.MAHG != id)
                .Take(5)
                .ToList();

            var reviews = db.DANHGIAs.Where(r => r.MAHG == id).OrderByDescending(r => r.NGAYDG).ToList();

            var viewModel = new ProductDetailViewModel
            {
                Product = product,
                RelatedProducts = relatedProducts,
                Reviews = reviews,
                ImageGallery = new List<string> { product.HINHANH }
            };

            ViewBag.Title = product.TENHG;
            return View("ChiTiet", viewModel);
        }

        // 6. GỬI ĐÁNH GIÁ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitReview(ProductDetailViewModel model)
        {
            try
            {
                int productId = model.Product.MAHG;
                var newReview = new DANHGIA
                {
                    MAHG = productId,
                    TENNGUOIDG = model.NewReviewName,
                    NOIDUNG = model.NewReviewComment,
                    SOSAO = model.NewRating,
                    NGAYDG = System.DateTime.Now
                };

                db.DANHGIAs.Add(newReview);
                db.SaveChanges();

                return RedirectToAction("ChiTiet", new { id = productId });
            }
            catch
            {
                return RedirectToAction("ChiTiet", new { id = model.Product.MAHG });
            }
        }

        // 7. SẢN PHẨM THEO LOẠI
        public ActionResult SanPhamTheoLoai(int? id)
        {
            var category = db.LOAIHANGs.Find(id);
            if (category == null) return HttpNotFound();

            var products = db.HANGHOAs
                .Where(p => p.MALOAI == id)
                .OrderBy(p => p.TENHG)
                .ToList();

            var viewModel = new CategoryProductViewModel
            {
                CategoryName = category.TENLOAI,
                Products = products
            };

            ViewBag.Title = category.TENLOAI;
            return View("SanPhamTheoLoai", viewModel);
        }

        // 8. TÌM KIẾM SẢN PHẨM
        public ActionResult Search(string query)
        {
            if (string.IsNullOrEmpty(query)) return RedirectToAction("Index", "Home");

            var products = db.HANGHOAs
                .Where(p => p.TENHG.Contains(query))
                .OrderBy(p => p.TENHG)
                .ToList();

            var viewModel = new CategoryProductViewModel
            {
                CategoryName = "Kết quả tìm kiếm: " + query,
                Products = products
            };

            ViewBag.Title = "Tìm kiếm: " + query;
            return View("SanPhamTheoLoai", viewModel);
        }

        [HttpPost]
        public JsonResult GetSearchSuggestions(string term)
        {
            var suggestions = db.HANGHOAs
                .Where(p => p.TENHG.Contains(term))
                .Select(p => p.TENHG)
                .Take(10)
                .ToList();

            return Json(suggestions, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}