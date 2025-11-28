using ĐỒ_ÁN_LTWEB.Models;
using System.Collections.Generic;

namespace ĐỒ_ÁN_LTWEB.ViewModels
{
    public class HomePageViewModel
    {
        public List<HANGHOA> SanPhamMoi { get; set; }
        public List<HANGHOA> SanPhamBanChay { get; set; }
        public List<LOAIHANG> DanhMuc { get; set; }

        // Dòng này rất quan trọng, nếu thiếu sẽ gây lỗi
        public List<HANGHOA> ChuotBanChay { get; set; }

        // Các list này có thể giữ lại hoặc xóa đi
        public List<HANGHOA> SanPhamManHinh { get; set; }
        public List<HANGHOA> SanPhamVGA { get; set; }
    }
}