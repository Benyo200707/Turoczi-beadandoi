
using System;
using System.IO;
using WebShop.Logic;

namespace WebShop.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ImportService importService = new ImportService();
                CsvReader csvReader = new CsvReader();
                DatabaseService databaseService = new DatabaseService();

                string productsPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "products.csv"
                );

                string ordersPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "orders.csv"
                );

                Console.WriteLine("CSV fájlok beolvasása...");

                csvReader.Load(
                    productsPath,
                    ordersPath,
                    importService
                );

                Console.WriteLine("CSV beolvasás sikeres!");

                Console.WriteLine("Adatbázis kapcsolat ellenőrzése...");

                if (!databaseService.TestConnection())
                {
                    Console.WriteLine("Sikertelen adatbázis kapcsolat!");
                    return;
                }

                Console.WriteLine("Adatbázis kapcsolat sikeres!");

                Console.WriteLine("Adatok mentése...");

                databaseService.SaveData(importService);

                Console.WriteLine("Adatok sikeresen elmentve!");

                Console.WriteLine();
                Console.WriteLine("Kategóriák: " + importService.Categories.Count);
                Console.WriteLine("Termékek: " + importService.Products.Count);
                Console.WriteLine("Vásárlók: " + importService.Customers.Count);
                Console.WriteLine("Rendelések: " + importService.Orders.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine("HIBA: " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Nyomj meg egy gombot a kilépéshez!");
            Console.ReadKey();
        }
    }
}
