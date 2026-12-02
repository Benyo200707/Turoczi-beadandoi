using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WebShop.DTO;
using WebShop.Logic;

[TestClass]
public class CsvReaderTests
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
    public void CsvReader_ReadProducts()
    {
       
        string csvContent = "ProductCode;ProductName;Category;Unit;ListPrice\n" +
                            "P001;Egerek;Periféria;db;5990\n" +
                            "P002;Billentyűzetek;Periféria;db;4990";
        File.WriteAllText(_testFilePath, csvContent);

        var reader = new CsvReader();
        var service = new ImportService(); 

       
        reader.ReadProducts(_testFilePath, service);
        var products = service.Products;

       
        Assert.AreEqual(2, products.Count);

       
        Assert.AreEqual("P001", products[0].ProductCode);
        Assert.AreEqual("Egerek", products[0].ProductName);
        Assert.AreEqual("Periféria", products[0].Category.CategoryName); // (Ha CategoryName a property neve)
        Assert.AreEqual("db", products[0].Unit);
        Assert.AreEqual(5990m, products[0].ListPrice);

  
        Assert.AreEqual("P002", products[1].ProductCode);
        Assert.AreEqual("Billentyűzetek", products[1].ProductName);
        Assert.AreEqual(4990m, products[1].ListPrice);
    }

    [TestMethod]
    public void CsvReader_ReadOrders()
    {
       
        var reader = new CsvReader();
        var service = new ImportService();
 
       
        var category = service.GetOrCreateCategory("Periféria");
        service.GetOrCreateProduct("P001", "Egér", category, "db", 5990m);

        
        string csvContent = "OrderNumber;OrderDate;CustomerEmail;CustomerName;City;ProductCode;Quantity;UnitPrice\n" +
                            "ORD-001;2026-12-01;teszt@pelda.hu;Kiss János;Budapest;P001;2;5990\n" +
                            "ORD-002;2026-12-02;nagy@pelda.hu;Nagy Anna;Debrecen;P001;1;5500";
        File.WriteAllText(_testFilePath, csvContent);

        
        reader.ReadOrders(_testFilePath, service);

        
        Assert.AreEqual(2, service.Orders.Count);
        Assert.AreEqual(2, service.Customers.Count);


        Assert.AreEqual("ORD-001", service.Orders[0].OrderNumber);
        Assert.AreEqual(new DateTime(2026, 12, 1), service.Orders[0].OrderDate);
        Assert.AreEqual("teszt@pelda.hu", service.Orders[0].Customer.Email);
        Assert.AreEqual("Kiss János", service.Orders[0].Customer.CustomerName);
        Assert.AreEqual("Budapest", service.Orders[0].Customer.City);

       
        Assert.AreEqual(1, service.Orders[0].Items.Count);
        Assert.AreEqual("P001", service.Orders[0].Items[0].Product.ProductCode);
        Assert.AreEqual(2, service.Orders[0].Items[0].Quantity);
        Assert.AreEqual(5990m, service.Orders[0].Items[0].UnitPrice);

       
        Assert.AreEqual("ORD-002", service.Orders[1].OrderNumber);
        Assert.AreEqual("Nagy Anna", service.Orders[1].Customer.CustomerName);
        Assert.AreEqual(1, service.Orders[1].Items[0].Quantity);
    }



}
