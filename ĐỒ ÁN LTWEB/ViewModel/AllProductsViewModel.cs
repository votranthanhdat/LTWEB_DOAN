using System.Collections.Generic;
using ĐỒ_ÁN_LTWEB.Models;

namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class AllProductsViewModel
    {
        public List<HANGHOA> Products { get; set; }

        // Thông tin phân trang
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        // Thông tin sắp xếp
        public string SortOrder { get; set; } // "price_asc", "price_desc", "name"
    }
}