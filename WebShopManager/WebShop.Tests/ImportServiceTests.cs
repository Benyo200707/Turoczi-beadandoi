using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.Logic;

namespace WebShop.Tests
{
    [TestClass]
    public class ImportServiceTests
    {
        private string _testFilePath;

        [TestInitialize]
        public void Setup()
        {

            _testFilePath = Path.GetTempFileName();
        }

        [TestCleanup]
        public void Cleanup()
        {

            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }
        [TestMethod]
        public void ImportService_GroupOrders()
        {
         
            var service = new ImportService();
            var category = service.GetOrCreateCategory("Periféria");
            var product1 = service.GetOrCreateProduct("P001", "Egér", category, "db", 5990m);
            var product2 = service.GetOrCreateProduct("P002", "Billentyűzet", category, "db", 9990m);
            var customer = service.GetOrCreateCustomer("teszt@pelda.hu", "Kiss János", "Budapest");

            string orderNumber = "ORD-100";
            DateTime orderDate = new DateTime(2026, 12, 1);

        
            var order1 = service.GetOrCreateOrder(orderNumber, orderDate, customer);
            service.AddOrderItem(order1, product1, 2, 5990m);

            var order2 = service.GetOrCreateOrder(orderNumber, orderDate, customer);
            service.AddOrderItem(order2, product2, 1, 9990m);


            Assert.AreEqual(1, service.Orders.Count, "Azonos rendelésszámnál nem jöhet létre új rendelés.");
            Assert.AreSame(order1, order2, "A két hívásnak ugyanazt az Order példányt kell visszaadnia.");

            var savedOrder = service.Orders[0];
            Assert.AreEqual(2, savedOrder.Items.Count, "A rendeléshez pontosan 2 tételnek kell kapcsolódnia.");

           
            Assert.AreEqual("P001", savedOrder.Items[0].Product.ProductCode);
            Assert.AreEqual(2, savedOrder.Items[0].Quantity);

            Assert.AreEqual("P002", savedOrder.Items[1].Product.ProductCode);
            Assert.AreEqual(1, savedOrder.Items[1].Quantity);
        }


        [TestMethod]
        public void ImportService_GroupCustomers()
        {
           
            var service = new ImportService();
            string email = "kiss.janos@pelda.hu";

         
            var customer1 = service.GetOrCreateCustomer(email, "Kiss János", "Budapest");
            var customer2 = service.GetOrCreateCustomer(email, "Kiss János", "Budapest");

           
            Assert.AreEqual(1, service.Customers.Count, "Azonos e-mail-címnél nem jöhet létre új vásárló.");
            Assert.AreSame(customer1, customer2, "A két hívásnak ugyanazt a Customer példányt kell visszaadnia.");
            Assert.AreEqual(email, service.Customers[0].Email);
        }


    }
}
