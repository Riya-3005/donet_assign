using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication13.App_Code
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get { return UnitPrice * Quantity; } }
    }
}