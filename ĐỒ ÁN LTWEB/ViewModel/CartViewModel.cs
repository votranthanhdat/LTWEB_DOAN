using System.Collections.Generic;
using System.Linq;


namespace ĐỒ_ÁN_LTWEB.ViewModel
{
    public class CartViewModel
    {
        public List<CartItem> CartItems { get; set; }
        public decimal GrandTotal { get; set; } 

        public CartViewModel()
        {
            CartItems = new List<CartItem>();
            GrandTotal = 0;
        }
    }
}