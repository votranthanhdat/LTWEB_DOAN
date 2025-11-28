using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.ViewModel;
using System.Linq;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class AccountController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var checkEmail = db.TAIKHOANs.FirstOrDefault(s => s.Email == model.Email);
                if (checkEmail == null)
                {
                    var newUser = new TAIKHOAN
                    {
                        TENDN = model.Email,
                        Email = model.Email,
                        MATKHAU = model.MatKhau,
                        VAITRO = "Khách hàng",
                        TRANGTHAI = "Hoạt động",
                        NGAYTAO = System.DateTime.Now
                    };
                    db.TAIKHOANs.Add(newUser);
                    db.SaveChanges();

                    var newCustomer = new KHACHHANG
                    {
                        MATK = newUser.MATK,
                        HOTENKH = model.HoTen,
                        EMAIL = model.Email,
                        SDT = model.SDT,
                        DIACHI = model.DiaChi ?? "Chưa cập nhật",
                        NGAYSINH = System.DateTime.Now,
                        GIOITINH = "Khác"
                    };
                    db.KHACHHANGs.Add(newCustomer);
                    db.SaveChanges();

                    Session["TenKH"] = newCustomer.HOTENKH;
                    Session["MaKH"] = newCustomer.MAKH;
                    Session["IsAdmin"] = 0;

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Email này đã được sử dụng!";
                    return View(model);
                }
            }
            return View(model);
        }

        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = db.TAIKHOANs.FirstOrDefault(s => s.Email == model.Email && s.MATKHAU == model.MatKhau);

                if (user != null)
                {
                    if (user.TRANGTHAI == "Khóa")
                    {
                        ViewBag.Error = "Tài khoản của bạn đã bị khóa!";
                        return View(model);
                    }

                    Session["MaTK"] = user.MATK;
                    Session["Email"] = user.Email;
                    Session["Role"] = user.VAITRO;

                    string vaiTro = user.VAITRO != null ? user.VAITRO.Trim().ToLower() : "";
                    int isAdmin = (vaiTro.Contains("admin") || vaiTro.Contains("quản trị")) ? 1 : 0;
                    Session["IsAdmin"] = isAdmin;

                    var khachhang = db.KHACHHANGs.FirstOrDefault(k => k.MATK == user.MATK);
                    if (khachhang != null)
                    {
                        Session["TenKH"] = khachhang.HOTENKH;
                        Session["MaKH"] = khachhang.MAKH;
                    }
                    else
                    {
                        Session["TenKH"] = user.Email;
                    }

                    if (isAdmin == 1)
                    {
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }

                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);
                    else
                        return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Email hoặc mật khẩu không đúng!";
                    return View(model);
                }
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        // --- HÀM HỦY ĐƠN HÀNG ---
        public ActionResult CancelOrder(int id)
        {
            // 1. Kiểm tra đăng nhập
            if (Session["MaKH"] == null) return RedirectToAction("Login");

            int maKH = (int)Session["MaKH"];

            // 2. Tìm đơn hàng
            var donHang = db.DONDATHANGs.FirstOrDefault(d => d.MaDDH == id && d.MaKH == maKH);

            if (donHang != null)
            {
                // 3. Chỉ cho phép hủy nếu đang "Chờ xử lý"
                if (donHang.TrangThaiDonHang == "Chờ xử lý")
                {
                    // A. Đổi trạng thái thành "Hủy"
                    donHang.TrangThaiDonHang = "Hủy";

                    // B. Hoàn lại số lượng tồn kho cho từng sản phẩm
                    // (Lấy danh sách chi tiết của đơn hàng này)
                    var chiTiet = db.CHITIET_DDH.Where(ct => ct.MaDDH == id).ToList();
                    foreach (var item in chiTiet)
                    {
                        var sanPham = db.HANGHOAs.Find(item.MAHG);
                        if (sanPham != null)
                        {
                            sanPham.SOLUONGTON += item.SoLuong; // Cộng lại kho
                        }
                    }

                    db.SaveChanges();
                    TempData["Message"] = "Đã hủy đơn hàng thành công!";
                }
                else
                {
                    TempData["Error"] = "Không thể hủy đơn hàng đã được xử lý hoặc đang giao.";
                }
            }

            // Quay lại trang lịch sử
            return RedirectToAction("OrderHistory");
        }
        // --- HÀM KHÁCH HÀNG XÁC NHẬN ĐÃ NHẬN ĐƯỢC HÀNG ---
        public ActionResult ConfirmReceipt(int id)
        {
            // 1. Kiểm tra đăng nhập
            if (Session["MaKH"] == null) return RedirectToAction("Login");

            int maKH = (int)Session["MaKH"];

            // 2. Tìm đơn hàng
            var donHang = db.DONDATHANGs.FirstOrDefault(d => d.MaDDH == id && d.MaKH == maKH);

            if (donHang != null)
            {
                // 3. Chỉ cho phép xác nhận nếu đơn hàng đang "Đang giao"
                if (donHang.TrangThaiDonHang == "Đang giao")
                {
                    donHang.TrangThaiDonHang = "Hoàn thành";

                    // Nếu bạn có trường NgayGiao trong DB thì cập nhật luôn:
                    // donHang.NgayGiao = DateTime.Now; 

                    db.SaveChanges();
                    TempData["Message"] = "Cảm ơn bạn! Đơn hàng đã được đánh dấu là hoàn thành.";
                }
            }

            return RedirectToAction("OrderHistory");
        }
        public ActionResult OrderHistory()
        {
            if (Session["MaKH"] == null)
            {
                return RedirectToAction("Login");
            }

            int maKH = int.Parse(Session["MaKH"].ToString());

            var orders = db.DONDATHANGs
                           .Where(d => d.MaKH == maKH)
                           .OrderByDescending(d => d.NgayDat)
                           .ToList();

            ViewBag.Title = "Lịch sử đơn hàng";
            return View(orders);
        }
    }
}