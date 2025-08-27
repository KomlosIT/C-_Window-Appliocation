using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models.Request
{
    public class OrderItemsDisplayResponse
    {
        public int item_id { get; set; }
        public int product_id { get; set; }
        public string product_name {  get; set; }
        public int quantity { get; set; }
        public string list_price { get; set; }
        public string discount { get; set; }
        public string total {  get; set; }
    }
}
