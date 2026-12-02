using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop.DTO;
using WebShop.Logic;

namespace WebShop.Tests
{
    [TestClass]
    public class ValidationServiceTests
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

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(-100)]
        public void ValidationService_InvalidQuantity(int invalidQuantity)
        {
         
            var validation = new ValidationService();
            int row = 2;

           
            Assert.ThrowsException<Exception>(() => validation.ValidateQuantity(invalidQuantity, row));
        }

        [TestMethod]
        public void ValidationService_UnknownProduct()
        {
           
            var validation = new ValidationService();
            Product unknownProduct = null;
            string productCode = "NEM-LETEZO-999";
            int row = 2;

            
            var ex = Assert.ThrowsException<Exception>(() =>
                validation.ValidateProduct(unknownProduct, productCode, row)
            );

       
            Assert.IsTrue(ex.Message.Contains(productCode), "A hibaüzenetnek tartalmaznia kell az ismeretlen termékkódot.");
        }







    }
}
