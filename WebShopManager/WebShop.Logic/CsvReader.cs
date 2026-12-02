
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class CsvReader
    {
        private ValidationService validation = new ValidationService();

        public void Load(
            string productsPath,
            string ordersPath,
            ImportService service)
        {
            validation.ValidateFile(productsPath);
            validation.ValidateFile(ordersPath);

            ReadProducts(productsPath, service);
            ReadOrders(ordersPath, service);
        }

      
        public void ReadProducts(
            string path,
            ImportService service)
        {
            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                int row = i + 1;
                string[] data = lines[i].Split(';');

                validation.ValidateFields(data, 5, row);

                string code = data[0];
                string name = data[1];
                string categoryName = data[2];
                string unit = data[3];

                decimal price = validation.ValidateDecimal(
                    data[4], row, "ListPrice"
                );

                validation.ValidatePrice(price, row);

                if (service.Products.Any(p => p.ProductCode == code))
                {
                    throw new Exception(
                        $"Ismétlődő ProductCode a(z) {row}. sorban: {code}"
                    );
                }

                Category category =
                    service.GetOrCreateCategory(categoryName);

                service.GetOrCreateProduct(
                    code,
                    name,
                    category,
                    unit,
                    price
                );
            }
        }

       
       public void ReadOrders(
            string path,
            ImportService service)
        {
            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                int row = i + 1;
                string[] data = lines[i].Split(';');

                validation.ValidateFields(data, 8, row);

                string orderNumber = data[0];

                DateTime orderDate = validation.ValidateDate(
                    data[1], row
                );

                string email = data[2];
                string customerName = data[3];
                string city = data[4];
                string productCode = data[5];

                int quantity = validation.ValidateInteger(
                    data[6], row, "Quantity"
                );

                decimal unitPrice = validation.ValidateDecimal(
                    data[7], row, "UnitPrice"
                );

                
                validation.ValidateQuantity(quantity, row);

            
                validation.ValidatePrice(unitPrice, row);

                
                Customer customer =
                    service.GetOrCreateCustomer(
                        email,
                        customerName,
                        city
                    );

               
                Order existingOrder = service.Orders
                    .FirstOrDefault(o => o.OrderNumber == orderNumber);

                
                if (existingOrder != null)
                {
                    validation.ValidateOrderDate(
                        existingOrder.OrderDate,
                        orderDate,
                        orderNumber,
                        row
                    );
                }

                Order order =
                    service.GetOrCreateOrder(
                        orderNumber,
                        orderDate,
                        customer
                    );

              
                Product product = service.Products
                    .FirstOrDefault(p => p.ProductCode == productCode);

                validation.ValidateProduct(
                    product,
                    productCode,
                    row
                );

                
                service.AddOrderItem(
                    order,
                    product,
                    quantity,
                    unitPrice
                );
            }
        }

        
    }
}
