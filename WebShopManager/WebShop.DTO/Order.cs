using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WebShop.DTO
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public Customer Customer { get; set; } = null!;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}

