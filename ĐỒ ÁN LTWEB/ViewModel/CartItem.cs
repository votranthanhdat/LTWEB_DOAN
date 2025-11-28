using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class CartItem
    {
        public string ProductId { get; set; }

        public string ProductName { get; set; }

        public string ProductImage { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}