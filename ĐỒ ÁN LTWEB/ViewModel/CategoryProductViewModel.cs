using ĐỒ_ÁN_LTWEB.Models;
using System.Collections.Generic;

namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class CategoryProductViewModel
    {
        public string CategoryName { get; set; }
        public List<HANGHOA> Products { get; set; }

        public CategoryProductViewModel()
        {
            Products = new List<HANGHOA>();
        }
    }
}