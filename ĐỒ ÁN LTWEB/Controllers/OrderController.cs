using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.ViewModel;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class OrderController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();
        private const string CartSession = "CartSession";

        // =============================================
        // 1. TRANG CHECKOUT (Hiển thị form xác nhận)
        // =============================================
        public ActionResult Checkout(string[] selectedItems)
        {
            // Kiểm tra đăng nhập
            if (Session["MaKH"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var cart = Session[CartSession] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // Lọc sản phẩm mua
            List<CartItem> itemsToBuy = new List<CartItem>();
            if (selectedItems != null && selectedItems.Length > 0)
            {
                itemsToBuy = cart.Where(x => selectedItems.Contains(x.ProductId)).ToList();
            }
            else
            {
                itemsToBuy = cart; // Nếu không chọn gì (hoặc mua ngay) thì lấy hết
            }

            if (itemsToBuy.Count == 0) return RedirectToAction("Index", "Cart");

            // --- SỬA LỖI TẠI ĐÂY: Dùng CartViewModel để khớp với View ---
            var viewModel = new CartViewModel
            {
                CartItems = itemsToBuy,
                GrandTotal = itemsToBuy.Sum(x => x.Price * x.Quantity)
            };

            return View(viewModel);
        }

        // =============================================
        // 2. XỬ LÝ LƯU ĐƠN HÀNG
        // =============================================
        [HttpPost]
        public ActionResult ProcessOrder(string[] selectedItems, int HinhThucTT,
                                         string TenNguoiNhan, string SDT_GiaoHang,
                                         string EmailLienHe, string DiaChiGiao)
        {
            // Kiểm tra đăng nhập
            if (Session["MaKH"] == null) return RedirectToAction("Login", "Account");

            var cart = Session[CartSession] as List<CartItem>;
            if (cart == null) return RedirectToAction("Index", "Cart");

            // Lấy danh sách món hàng
            List<CartItem> itemsToBuy = new List<CartItem>();
            if (selectedItems != null && selectedItems.Length > 0)
            {
                itemsToBuy = cart.Where(x => selectedItems.Contains(x.ProductId)).ToList();
            }
            else
            {
                itemsToBuy = cart;
            }

            if (itemsToBuy.Count == 0) return RedirectToAction("Index", "Cart");

            // --- BẮT ĐẦU LƯU DB ---
            int maKH = int.Parse(Session["MaKH"].ToString());

            // A. Lưu Đơn hàng (Master)
            DONDATHANG ddh = new DONDATHANG();
            ddh.MaKH = maKH;
            ddh.NgayDat = DateTime.Now;
            ddh.TrangThaiDonHang = "Chờ xử lý";
            ddh.HinhThucTT = HinhThucTT;
            ddh.TongTien = itemsToBuy.Sum(x => x.Price * x.Quantity);

            // QUAN TRỌNG: Lưu thông tin từ Form người dùng nhập
            ddh.TenNguoiNhan = TenNguoiNhan;
            ddh.SDT_GiaoHang = SDT_GiaoHang;
            ddh.EmailLienHe = EmailLienHe;
            ddh.DiaChiGiao = DiaChiGiao;

            db.DONDATHANGs.Add(ddh);
            db.SaveChanges(); // Lưu để lấy ID đơn hàng

            // B. Lưu Chi tiết & Trừ kho
            foreach (var item in itemsToBuy)
            {
                CHITIET_DDH ct = new CHITIET_DDH();
                ct.MaDDH = ddh.MaDDH;
                ct.MAHG = int.Parse(item.ProductId);
                ct.SoLuong = item.Quantity;
                ct.DonGia = item.Price;
                db.CHITIET_DDH.Add(ct);

                // --- CẬP NHẬT TỒN KHO (TRỪ SỐ LƯỢNG) ---
                var hangHoa = db.HANGHOAs.Find(ct.MAHG);
                if (hangHoa != null)
                {
                    // Nếu còn đủ hàng thì trừ
                    if (hangHoa.SOLUONGTON >= ct.SoLuong)
                    {
                        hangHoa.SOLUONGTON = hangHoa.SOLUONGTON - ct.SoLuong;
                    }
                    else
                    {
                        // Trường hợp hiếm (kho còn ít hơn khách mua) -> Set về 0
                        hangHoa.SOLUONGTON = 0;
                    }
                }
            }
            db.SaveChanges(); // Lưu cập nhật kho

            // C. Xóa các món đã mua khỏi giỏ hàng
            foreach (var item in itemsToBuy)
            {
                cart.Remove(item);
            }
            Session[CartSession] = cart;

            return RedirectToAction("OrderSuccess");
        }

        // 3. THÔNG BÁO THÀNH CÔNG
        public ActionResult OrderSuccess()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}