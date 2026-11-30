using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
