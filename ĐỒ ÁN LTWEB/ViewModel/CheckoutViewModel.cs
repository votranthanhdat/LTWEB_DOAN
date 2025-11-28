using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ĐỒ_ÁN_LTWEB.Models; // Namespace chứa CartItem

namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class CheckoutViewModel
    {
        // 1. Danh sách sản phẩm để hiển thị bên phải
        public List<CartItem> CartItems { get; set; }
        public decimal GrandTotal { get; set; }

        // 2. Thông tin người mua nhập vào
        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        [Display(Name = "Họ và tên")]
        public string TenNguoiNhan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Display(Name = "Số điện thoại")]
        public string SDT_GiaoHang { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [Display(Name = "Địa chỉ nhận hàng")]
        public string DiaChiGiao { get; set; }

        [Display(Name = "Email (Tùy chọn)")]
        public string EmailLienHe { get; set; }
        [Display(Name = "Hình thức thanh toán")]
        public int HinhThucTT { get; set; }
        // Constructor
        public CheckoutViewModel()
        {
            CartItems = new List<CartItem>();
        }
    }
}