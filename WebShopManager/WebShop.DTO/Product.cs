using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop.DTO
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public Category Category { get; set; } = null!;
        public string Unit { get; set; } = string.Empty;
        public decimal ListPrice { get; set; }
    }
}

