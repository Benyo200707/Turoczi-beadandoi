
using System.Collections.Generic;
using System.Linq;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class ImportService
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<Order> Orders { get; set; } = new List<Order>();

        private int categoryId = 1;
        private int productId = 1;
        private int customerId = 1;
        private int orderId = 1;

        public Category GetOrCreateCategory(string name)
        {
            Category category = Categories.FirstOrDefault(c => c.CategoryName == name);

            if (category == null)
            {
                category = new Category
                {
                    CategoryId = categoryId++,
                    CategoryName = name
                };

                Categories.Add(category);
            }

            return category;
        }

        public Product GetOrCreateProduct(
            string code,
            string name,
            Category category,
            string unit,
            decimal price)
        {
            Product product = Products
                .FirstOrDefault(p => p.ProductCode == code);

            if (product == null)
            {
                product = new Product
                {
                    ProductId = productId++,
                    ProductCode = code,
                    ProductName = name,
                    Category = category,
                    Unit = unit,
                    ListPrice = price
                };

                Products.Add(product);
                category.Products.Add(product);
            }

            return product;
        }

        public Customer GetOrCreateCustomer(
            string email,
            string name,
            string city)
        {
            Customer customer = Customers
                .FirstOrDefault(c => c.Email == email);

            if (customer == null)
            {
                customer = new Customer
                {
                    CustomerId = customerId++,
                    Email = email,
                    CustomerName = name,
                    City = city
                };

                Customers.Add(customer);
            }

            return customer;
        }

        public Order GetOrCreateOrder(
            string number,
            System.DateTime date,
            Customer customer)
        {
            Order order = Orders
                .FirstOrDefault(o => o.OrderNumber == number);

            if (order == null)
            {
                order = new Order
                {
                    OrderId = orderId++,
                    OrderNumber = number,
                    OrderDate = date,
                    Customer = customer
                };

                Orders.Add(order);
                customer.Orders.Add(order);
            }

            return order;
        }

        public void AddOrderItem(
            Order order,
            Product product,
            int quantity,
            decimal unitPrice)
        {
            OrderItem item = new OrderItem
            {
                Order = order,
                Product = product,
                Quantity = quantity,
                UnitPrice = unitPrice
            };

            order.Items.Add(item);
        }
    }
}
