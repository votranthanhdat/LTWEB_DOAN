using ĐỒ_ÁN_LTWEB.Models;
using System.Collections.Generic;

namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class ProductDetailViewModel
    {
        public HANGHOA Product { get; set; }
        public List<string> ImageGallery { get; set; }
        public List<HANGHOA> RelatedProducts { get; set; }

        // === THÊM LẠI 4 DÒNG SAU ===
        public List<DANHGIA> Reviews { get; set; }
        public int NewRating { get; set; }
        public string NewReviewComment { get; set; }
        public string NewReviewName { get; set; }
    }
}