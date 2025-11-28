using System.Collections.Generic;
using ĐỒ_ÁN_LTWEB.Models;

namespace ĐỒ_ÁN_LTWEB.ViewModels
{
    public class DashboardViewModel
    {
        public int SoLuongSanPham { get; set; }
        public int SoLuongDonHang { get; set; }
        public int SoLuongKhachHang { get; set; }
        public decimal TongDoanhThu { get; set; }
        public List<DONDATHANG> DonHangMoiNhat { get; set; }
    }
}