using ĐỒ_ÁN_LTWEB.Models;
using ĐỒ_ÁN_LTWEB.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class CartController : Controller
    {
        private const string CartSession = "CartSession";
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // ==========================================
        // 1. THÊM VÀO GIỎ (AJAX)
        // ==========================================
        [HttpPost]
        public ActionResult AddToCart(string id)
        {
            try
            {
                int productIdInt;
                if (!int.TryParse(id, out productIdInt)) return Json(new { success = false, message = "ID không hợp lệ." });

                var product = db.HANGHOAs.Find(productIdInt);
                if (product == null) return Json(new { success = false, message = "Sản phẩm không tồn tại." });

                // KIỂM TRA TỒN KHO
                if (product.SOLUONGTON <= 0) return Json(new { success = false, message = "Sản phẩm này đã hết hàng!" });
                if (product.TrangThai == false) return Json(new { success = false, message = "Sản phẩm đang tạm ngưng kinh doanh." });

                var cart = Session[CartSession] as List<CartItem>;
                if (cart == null) cart = new List<CartItem>();

                var existingItem = cart.Find(item => item.ProductId == id);
                if (existingItem != null)
                {
                    // Kiểm tra nếu mua thêm thì có vượt quá tồn kho không
                    if (existingItem.Quantity >= product.SOLUONGTON)
                        return Json(new { success = false, message = "Kho chỉ còn " + product.SOLUONGTON + " sản phẩm." });

                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductId = product.MAHG.ToString(),
                        ProductName = product.TENHG,
                        ProductImage = product.HINHANH,
                        Price = product.GIABAN,
                        Quantity = 1
                    });
                }

                Session[CartSession] = cart;
                return Json(new { success = true, message = "Đã thêm vào giỏ!", cartCount = cart.Sum(x => x.Quantity) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // ==========================================
        // 2. MUA NGAY
        // ==========================================
        public ActionResult BuyNow(int id)
        {
            var sp = db.HANGHOAs.Find(id);
            if (sp == null) return HttpNotFound();

            if (sp.SOLUONGTON <= 0) return RedirectToAction("ChiTiet", "Product", new { id = id }); // Hết hàng quay về

            var cart = Session[CartSession] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            var item = cart.FirstOrDefault(s => s.ProductId == id.ToString());
            if (item != null)
            {
                if (item.Quantity < sp.SOLUONGTON) item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = id.ToString(),
                    ProductName = sp.TENHG,
                    ProductImage = sp.HINHANH,
                    Price = sp.GIABAN,
                    Quantity = 1
                });
            }

            Session[CartSession] = cart;
            return RedirectToAction("Checkout", "Order", new { selectedItems = new string[] { id.ToString() } });
        }

        // ==========================================
        // 3. CẬP NHẬT SỐ LƯỢNG
        // ==========================================
        [HttpPost]
        public JsonResult UpdateQuantity(string id, int quantity)
        {
            var cart = Session[CartSession] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.ProductId == id);
                if (item != null)
                {
                    // Kiểm tra tồn kho trước khi cho update
                    var product = db.HANGHOAs.Find(int.Parse(id));
                    if (product != null && quantity > product.SOLUONGTON)
                    {
                        // Nếu nhập quá số lượng -> trả về số lượng tối đa
                        item.Quantity = product.SOLUONGTON;
                        Session[CartSession] = cart;
                        return Json(new { success = true, total = (item.Price * item.Quantity).ToString("N0"), warning = "Kho chỉ còn " + product.SOLUONGTON + " sản phẩm." });
                    }

                    item.Quantity = quantity;
                    Session[CartSession] = cart;
                    return Json(new { success = true, total = (item.Price * item.Quantity).ToString("N0") });
                }
            }
            return Json(new { success = false });
        }

        // ==========================================
        // 4. XEM GIỎ HÀNG
        // ==========================================
        public ActionResult Index()
        {
            var cart = Session[CartSession] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();
            var viewModel = new CartViewModel { CartItems = cart, GrandTotal = cart.Sum(item => item.Price * item.Quantity) };
            ViewBag.Title = "Giỏ hàng của bạn";
            return View(viewModel);
        }

        // ==========================================
        // 5. XÓA KHỎI GIỎ
        // ==========================================
        public ActionResult RemoveFromCart(string id)
        {
            var cart = Session[CartSession] as List<CartItem>;
            if (cart != null)
            {
                var itemToRemove = cart.Find(item => item.ProductId == id);
                if (itemToRemove != null) cart.Remove(itemToRemove);
                Session[CartSession] = cart;
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 6. MUA LẠI ĐƠN HÀNG CŨ
        // ==========================================
        public ActionResult Reorder(int orderId)
        {
            var oldOrder = db.DONDATHANGs.Find(orderId);
            if (oldOrder == null) return HttpNotFound();

            var cart = Session[CartSession] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            foreach (var item in oldOrder.CHITIET_DDH)
            {
                var product = db.HANGHOAs.Find(item.MAHG);
                // Chỉ thêm nếu còn hàng và đang bán
                if (product != null && product.SOLUONGTON > 0 && product.TrangThai == true)
                {
                    var existingItem = cart.FirstOrDefault(x => x.ProductId == item.MAHG.ToString());
                    if (existingItem != null)
                    {
                        // Kiểm tra tồn kho
                        if (existingItem.Quantity < product.SOLUONGTON) existingItem.Quantity++;
                    }
                    else
                    {
                        cart.Add(new CartItem
                        {
                            ProductId = product.MAHG.ToString(),
                            ProductName = product.TENHG,
                            ProductImage = product.HINHANH,
                            Price = product.GIABAN,
                            Quantity = 1
                        });
                    }
                }
            }

            Session[CartSession] = cart;
            return RedirectToAction("Index", "Cart");
        }

        // ==========================================
        // 7. ICON GIỎ HÀNG
        // ==========================================
        [ChildActionOnly]
        public ActionResult CartSummary()
        {
            var cart = Session[CartSession] as List<CartItem>;
            ViewBag.CartCount = (cart != null) ? cart.Sum(item => item.Quantity) : 0;
            return PartialView("_CartSummary");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}