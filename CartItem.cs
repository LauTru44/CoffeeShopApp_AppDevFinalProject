using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SweetBeanHomeScreen
{
    internal class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int SizeId { get; set; }
        public string Size { get; set; }
        public decimal BasePrice { get; set; }
        public List<string> AddOns { get; set; } = new List<string>();
        public decimal TotalPrice { get; set; }
        public int Quantity { get; set; } = 1;
        
    }
}
