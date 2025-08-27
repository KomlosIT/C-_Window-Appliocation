using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models.Request
{
    public class OrderItemRequest
    {
        public int item_id {  get; set; }
        public int product_id {  get; set; }
        public int quantity { get; set; }
        public double list_price {  get; set; }
        public double discount {  get; set; }
    }
}
