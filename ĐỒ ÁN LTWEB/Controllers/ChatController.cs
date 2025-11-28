using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ĐỒ_ÁN_LTWEB.Models;

namespace ĐỒ_ÁN_LTWEB.Controllers
{
    public class ChatController : Controller
    {
        private QL_BANHANGEntities db = new QL_BANHANGEntities();

        // 1. Trả về nội dung khung chat (Partial View)
        [ChildActionOnly]
        public ActionResult _ChatBox()
        {
            return PartialView();
        }

        // 2. Xử lý tin nhắn khách gửi và Bot trả lời
        [HttpPost]
        public ActionResult SendMessage(string message)
        {
            try
            {
                int? maKH = null;
                if (Session["MaKH"] != null) maKH = (int)Session["MaKH"];

                // --- A. LƯU TIN NHẮN KHÁCH ---
                var userMsg = new TINNHAN
                {
                    MaKH = maKH,
                    NoiDung = message,
                    NgayGui = DateTime.Now,
                    LaAdmin = false // Tin của khách
                };
                db.TINNHANs.Add(userMsg);

                // --- B. BOT SUY NGHĨ (LOGIC TỰ ĐỘNG) ---
                string botReply = GetAutoReply(message);

                // --- C. LƯU TIN NHẮN BOT ---
                var botMsg = new TINNHAN
                {
                    MaKH = maKH,
                    NoiDung = botReply,
                    NgayGui = DateTime.Now.AddSeconds(1), // Bot trả lời sau 1 giây
                    LaAdmin = true // Tin của Bot
                };
                db.TINNHANs.Add(botMsg);
                db.SaveChanges();

                return Json(new { success = true, reply = botReply });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // --- HÀM LOGIC CỦA BOT (BẠN CÓ THỂ TỰ THÊM TỪ KHÓA TẠI ĐÂY) ---
        private string GetAutoReply(string input)
        {
            input = input.ToLower(); // Chuyển về chữ thường để dễ so sánh

            if (input.Contains("xin chào") || input.Contains("hi") || input.Contains("hello"))
                return "Chào bạn! MY SHOP có thể giúp gì cho bạn ạ?";

            if (input.Contains("giá") || input.Contains("bao nhiêu"))
                return "Giá sản phẩm được niêm yết trực tiếp trên website ạ. Bạn đang quan tâm món nào?";

            if (input.Contains("giao hàng") || input.Contains("ship") || input.Contains("vận chuyển"))
                return "Bên mình giao hàng toàn quốc từ 2-4 ngày. Miễn phí ship cho đơn trên 1 triệu ạ.";

            if (input.Contains("bảo hành") || input.Contains("đổi trả"))
                return "Sản phẩm được bảo hành chính hãng 24 tháng và lỗi 1 đổi 1 trong 30 ngày đầu tiên.";

            if (input.Contains("tư vấn") || input.Contains("mua máy"))
                return "Dạ bạn cần tư vấn laptop gaming hay văn phòng ạ?";

            if (input.Contains("địa chỉ") || input.Contains("ở đâu"))
                return "Showroom tại: 140 Lê Trọng Tấn, Tân Phú, TP.HCM. Mời bạn ghé trải nghiệm ạ!";

            // Câu trả lời mặc định nếu Bot không hiểu
            return "Cảm ơn bạn đã nhắn tin. Admin sẽ phản hồi lại bạn trong giây lát nhé! (Hoặc gọi hotline 1800 1234 để được hỗ trợ gấp).";
        }
    }
}