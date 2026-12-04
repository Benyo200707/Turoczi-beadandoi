using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using WebShop.DTO;


namespace WebShop.Logic
{
    public class DatabaseService
    {
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=webshopdb;Uid=root;Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("MySQL hiba: " + ex.Message);
                return false;
            }
        }

        public void SaveData(ImportService service)
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (Category category in service.Categories)
                        {
                            using (MySqlCommand command = new MySqlCommand(
                                @"INSERT INTO Categories (CategoryName)
                                  VALUES (@name)
                                  ON DUPLICATE KEY UPDATE CategoryName = VALUES(CategoryName)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@name", category.CategoryName);
                                command.ExecuteNonQuery();
                            }
                        }

                        foreach (Product product in service.Products)
                        {
                            int categoryId = GetId(
                                connection, transaction,
                                "SELECT CategoryId FROM Categories WHERE CategoryName = @name",
                                "@name", product.Category.CategoryName);

                            using (MySqlCommand command = new MySqlCommand(
                                @"INSERT INTO Products
                                  (ProductCode, ProductName, CategoryId, Unit, ListPrice)
                                  VALUES (@code, @name, @categoryId, @unit, @price)
                                  ON DUPLICATE KEY UPDATE
                                  ProductName = VALUES(ProductName),
                                  CategoryId = VALUES(CategoryId),
                                  Unit = VALUES(Unit),
                                  ListPrice = VALUES(ListPrice)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@code", product.ProductCode);
                                command.Parameters.AddWithValue("@name", product.ProductName);
                                command.Parameters.AddWithValue("@categoryId", categoryId);
                                command.Parameters.AddWithValue("@unit", product.Unit);
                                command.Parameters.AddWithValue("@price", product.ListPrice);
                                command.ExecuteNonQuery();
                            }
                        }

                        foreach (Customer customer in service.Customers)
                        {
                            using (MySqlCommand command = new MySqlCommand(
                                @"INSERT INTO Customers (Email, CustomerName, City)
                                  VALUES (@email, @name, @city)
                                  ON DUPLICATE KEY UPDATE
                                  CustomerName = VALUES(CustomerName),
                                  City = VALUES(City)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@email", customer.Email);
                                command.Parameters.AddWithValue("@name", customer.CustomerName);
                                command.Parameters.AddWithValue("@city", customer.City);
                                command.ExecuteNonQuery();
                            }
                        }

                        foreach (Order order in service.Orders)
                        {
                            int customerId = GetId(
                                connection, transaction,
                                "SELECT CustomerId FROM Customers WHERE Email = @email",
                                "@email", order.Customer.Email);

                            using (MySqlCommand command = new MySqlCommand(
                                @"INSERT INTO Orders (OrderNumber, OrderDate, CustomerId, Status)
                                  VALUES (@number, @date, @customerId, @status)
                                  ON DUPLICATE KEY UPDATE
                                  OrderDate = VALUES(OrderDate),
                                  CustomerId = VALUES(CustomerId),
                                  Status = VALUES(Status)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@number", order.OrderNumber);
                                command.Parameters.AddWithValue("@date", order.OrderDate);
                                command.Parameters.AddWithValue("@customerId", customerId);
                                command.Parameters.AddWithValue("@status", "New");
                                command.ExecuteNonQuery();
                            }
                        }

                        foreach (Order order in service.Orders)
                        {
                            int orderId = GetId(
                                connection, transaction,
                                "SELECT OrderId FROM Orders WHERE OrderNumber = @number",
                                "@number", order.OrderNumber);

                            foreach (OrderItem item in order.Items)
                            {
                                int productId = GetId(
                                    connection, transaction,
                                    "SELECT ProductId FROM Products WHERE ProductCode = @code",
                                    "@code", item.Product.ProductCode);

                                using (MySqlCommand command = new MySqlCommand(
                                    @"INSERT INTO OrderItems
                                      (OrderId, ProductId, Quantity, UnitPrice)
                                      VALUES (@orderId, @productId, @quantity, @price)
                                      ON DUPLICATE KEY UPDATE
                                      Quantity = VALUES(Quantity),
                                      UnitPrice = VALUES(UnitPrice)",
                                    connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@orderId", orderId);
                                    command.Parameters.AddWithValue("@productId", productId);
                                    command.Parameters.AddWithValue("@quantity", item.Quantity);
                                    command.Parameters.AddWithValue("@price", item.UnitPrice);
                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


       
        public void LegdragabbEsLegolcsobbTermek()
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                Console.WriteLine();
                Console.WriteLine("=========================================");
                Console.WriteLine("       TERMEKEK ARSTATISZTIKAJA");
                Console.WriteLine("=========================================");

               
                string legdragabbSql = @"
            SELECT p.ProductName, c.CategoryName, p.ListPrice
            FROM Products p
            INNER JOIN Categories c ON p.CategoryId = c.CategoryId
            WHERE p.ListPrice = (SELECT MAX(ListPrice) FROM Products)";

                using (MySqlCommand command = new MySqlCommand(legdragabbSql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("LEGDRAGABB TERMEK");
                    Console.WriteLine("-----------------------------------------");

                    while (reader.Read())
                    {
                        Console.WriteLine($"Termek neve: {reader["ProductName"]}");
                        Console.WriteLine($"Kategoriája: {reader["CategoryName"]}");
                        Console.WriteLine($"Ar: {Convert.ToDecimal(reader["ListPrice"]):N0} Ft");
                    }
                }

               
                string legolcsobbSql = @"
            SELECT p.ProductName, c.CategoryName, p.ListPrice
            FROM Products p
            INNER JOIN Categories c ON p.CategoryId = c.CategoryId
            WHERE p.ListPrice = (SELECT MIN(ListPrice) FROM Products)";

                using (MySqlCommand command = new MySqlCommand(legolcsobbSql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("=========================================");
                    Console.WriteLine("LEGOLCSOBB TERMEK");
                    Console.WriteLine("-----------------------------------------");

                    while (reader.Read())
                    {
                        Console.WriteLine($"Termek neve: {reader["ProductName"]}");
                        Console.WriteLine($"Kategoriája: {reader["CategoryName"]}");
                        Console.WriteLine($"Ar: {Convert.ToDecimal(reader["ListPrice"]):N0} Ft");
                    }
                }

               
                string atlagSql = @"
            SELECT AVG(ListPrice)
            FROM Products";

                using (MySqlCommand command = new MySqlCommand(atlagSql, connection))
                {
                    object eredmeny = command.ExecuteScalar();

                    decimal atlag = Convert.ToDecimal(eredmeny);

                    Console.WriteLine("-----------------------------------------");
                    Console.WriteLine($"Atlagos termekar: {atlag:N0} Ft");
                    Console.WriteLine("-----------------------------------------");
                }
            }
        }

        public void LegnagyobbEsLegkisebbRendeles()
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                o.OrderNumber,
                c.CustomerName,
                o.OrderDate,
                SUM(oi.Quantity * oi.UnitPrice) AS Total
            FROM Orders o
            INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
            INNER JOIN Customers c ON o.CustomerId = c.CustomerId
            GROUP BY
                o.OrderId,
                o.OrderNumber,
                c.CustomerName,
                o.OrderDate";

                var rendelesek = new List<(
                    string OrderNumber,
                    string CustomerName,
                    DateTime OrderDate,
                    decimal Total)>();

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rendelesek.Add((
                            reader["OrderNumber"].ToString(),
                            reader["CustomerName"].ToString(),
                            Convert.ToDateTime(reader["OrderDate"]),
                            Convert.ToDecimal(reader["Total"])
                        ));
                    }
                }

                if (rendelesek.Count == 0)
                {
                    Console.WriteLine("Nincsenek rendelesek az adatbazisban.");
                    return;
                }

                var legnagyobb = rendelesek.OrderByDescending(x => x.Total).First();
                var legkisebb = rendelesek.OrderBy(x => x.Total).First();

                decimal atlag = rendelesek.Average(x => x.Total);

                Console.WriteLine();
                Console.WriteLine("=========================================");
                Console.WriteLine("       RENDELESI STATISZTIKA");
                Console.WriteLine("=========================================");

                Console.WriteLine("LEGNAGYOBB RENDELES");
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine($"Rendelesazonosito: {legnagyobb.OrderNumber}");
                Console.WriteLine($"Vasarlo: {legnagyobb.CustomerName}");
                Console.WriteLine($"Datum: {legnagyobb.OrderDate:yyyy.MM.dd.}");
                Console.WriteLine($"Vegosszeg: {legnagyobb.Total:N0} Ft");

                Console.WriteLine("=========================================");
                Console.WriteLine("LEGKISEBB RENDELES");
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine($"Rendelesazonosito: {legkisebb.OrderNumber}");
                Console.WriteLine($"Vasarlo: {legkisebb.CustomerName}");
                Console.WriteLine($"Datum: {legkisebb.OrderDate:yyyy.MM.dd.}");
                Console.WriteLine($"Vegosszeg: {legkisebb.Total:N0} Ft");

                Console.WriteLine("-----------------------------------------");
                Console.WriteLine($"Atlagos rendelesi ertek: {atlag:N0} Ft");
                Console.WriteLine("-----------------------------------------");
            }
        }

        public void VasarlokOsszesitettVasarlasa()
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                c.CustomerName,
                c.Email,
                c.City,
                COUNT(DISTINCT o.OrderId) AS OrderCount,
                SUM(oi.Quantity * oi.UnitPrice) AS TotalPurchase
            FROM Customers c
            INNER JOIN Orders o ON c.CustomerId = o.CustomerId
            INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
            GROUP BY
                c.CustomerId,
                c.CustomerName,
                c.Email,
                c.City
            ORDER BY TotalPurchase DESC";

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine();
                    Console.WriteLine("=============================================================================================");
                    Console.WriteLine("                 VASARLOI OSSZESITES");
                    Console.WriteLine("=============================================================================================");

                    Console.WriteLine(
                        $"{"Nev",-20} {"E-mail",-25} {"Telepules",-15} {"Rendelesek",-12} {"Osszesen",-15}");

                    Console.WriteLine("---------------------------------------------------------------------------------------------");

                    while (reader.Read())
                    {
                        string nev = reader["CustomerName"].ToString() ?? "";
                        string email = reader["Email"].ToString() ?? "";
                        string telepules = reader["City"].ToString() ?? "";

                        int rendelesek = Convert.ToInt32(reader["OrderCount"]);
                        decimal osszesen = Convert.ToDecimal(reader["TotalPurchase"]);

                        Console.WriteLine(
                            $"{nev,-20} {email,-25} {telepules,-15} {rendelesek,-12} {osszesen:N0} Ft");
                    }

                    Console.WriteLine("---------------------------------------------------------------------------------------------");
                }
            }
        }

        public void TermekekRendezeseEsSzurese(string rendezes, string kategoria)
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string sorrend = rendezes == "1"
                    ? "p.ListPrice ASC"
                    : rendezes == "2"
                        ? "p.ListPrice DESC"
                        : "p.ProductName ASC";

                string sql = @"
                    SELECT p.ProductCode, p.ProductName, c.CategoryName, p.ListPrice
                    FROM Products p
                    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                    WHERE (@category = '' OR c.CategoryName LIKE @category)
                    ORDER BY " + sorrend;

                using (MySqlCommand command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@category",
                        string.IsNullOrWhiteSpace(kategoria) ? "" : "%" + kategoria + "%");

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        Console.WriteLine("\nTermekek:");

                        while (reader.Read())
                        {
                            Console.WriteLine(
                                $"{reader["ProductCode"]} | {reader["ProductName"]} | " +
                                $"{reader["CategoryName"]} | " +
                                $"{Convert.ToDecimal(reader["ListPrice"]):N0} Ft");
                        }
                    }
                }
            }
        }

        // 5. Rendelesek keresese vasarlo e-mail-cime alapjan
        public void RendelesekKereseseVasarloAlapjan(string keresettEmail)
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string vasarloSql = @"
            SELECT CustomerName, City
            FROM Customers
            WHERE Email = @Email";

                string vasarloNev = "";
                string telepules = "";

                using (MySqlCommand command = new MySqlCommand(vasarloSql, connection))
                {
                    command.Parameters.AddWithValue("@Email", keresettEmail);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            Console.WriteLine("Nem talalhato vasarlo ezzel az e-mail-cimmel!");
                            return;
                        }

                        vasarloNev = reader["CustomerName"].ToString() ?? "";
                        telepules = reader["City"].ToString() ?? "";
                    }
                }

                Console.WriteLine();
                Console.WriteLine("=========================================");
                Console.WriteLine("          VASARLOI RENDELESEK");
                Console.WriteLine("=========================================");
                Console.WriteLine($"Vasarlo: {vasarloNev}");
                Console.WriteLine($"Telepules: {telepules}");
                Console.WriteLine("---------------------------------------------------------");

                string rendelesSql = @"SELECT o.OrderNumber, o.OrderDate, o.Status,
                COUNT(oi.ProductId) AS ProductCount, SUM(oi.Quantity * oi.UnitPrice) AS Total
                FROM Orders o 
                INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
                WHERE c.Email = @Email
                GROUP BY
                o.OrderId,
                o.OrderNumber,
                o.OrderDate,
                o.Status
            ORDER BY o.OrderDate ASC";

                int rendelesekSzama = 0;
                decimal osszesVasarlas = 0;

                using (MySqlCommand command = new MySqlCommand(rendelesSql, connection))
                {
                    command.Parameters.AddWithValue("@Email", keresettEmail);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        Console.WriteLine(
                            $"{"Rendeles",-12} {"Datum",-15} {"Statusz",-15} {"Termekek",-10} {"Vegosszeg"}");

                        Console.WriteLine("---------------------------------------------------------");

                        while (reader.Read())
                        {
                            string rendelesAzonosito = reader["OrderNumber"].ToString() ?? "";
                            DateTime datum = Convert.ToDateTime(reader["OrderDate"]);
                            string statusz = reader["Status"].ToString() ?? "";
                            int termekekSzama = Convert.ToInt32(reader["ProductCount"]);
                            decimal vegosszeg = Convert.ToDecimal(reader["Total"]);

                            Console.WriteLine(
                                $"{rendelesAzonosito,-12} {datum:yyyy.MM.dd.} {statusz,-15} {termekekSzama,-10} {vegosszeg:N0} Ft");

                            rendelesekSzama++;
                            osszesVasarlas += vegosszeg;
                        }
                    }
                }

                if (rendelesekSzama == 0)
                {
                    Console.WriteLine("A vasarlohoz nem tartozik egyetlen rendeles sem.");
                }

                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine($"Rendelesek szama: {rendelesekSzama}");
                Console.WriteLine($"Osszes vasarlas: {osszesVasarlas:N0} Ft");
                Console.WriteLine("---------------------------------------------------------");
            }
        }


        public void RendelesiStatisztika()
        {
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                Console.WriteLine();
                Console.WriteLine("=========================================");
                Console.WriteLine("          WEBSHOP STATISZTIKA");
                Console.WriteLine("=========================================");

                
                string statisztikaSql = @"
            SELECT
                (SELECT COUNT(*) FROM Orders) AS OrderCount,
                (SELECT COUNT(*) FROM OrderItems) AS ItemCount,
                (SELECT COALESCE(SUM(Quantity * UnitPrice), 0)
                 FROM OrderItems) AS TotalRevenue,
                (SELECT COALESCE(AVG(OrderTotal), 0)
                 FROM (
                     SELECT SUM(Quantity * UnitPrice) AS OrderTotal
                     FROM OrderItems
                     GROUP BY OrderId
                 ) AS OrderTotals) AS AverageOrderValue";

                using (MySqlCommand command = new MySqlCommand(statisztikaSql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int rendelesek = Convert.ToInt32(reader["OrderCount"]);
                        int tetelek = Convert.ToInt32(reader["ItemCount"]);
                        decimal bevetel = Convert.ToDecimal(reader["TotalRevenue"]);
                        decimal atlag = Convert.ToDecimal(reader["AverageOrderValue"]);

                        Console.WriteLine($"Osszes rendeles: {rendelesek}");
                        Console.WriteLine($"Osszes rendelesi tetel: {tetelek}");
                        Console.WriteLine($"Osszes bevetel: {bevetel:N0} Ft");
                        Console.WriteLine($"Atlagos rendelesi ertek: {atlag:N0} Ft");
                    }
                }

                
                string termekSql = @"
            SELECT
                p.ProductName,
                SUM(oi.Quantity) AS SoldQuantity
            FROM OrderItems oi
            INNER JOIN Products p ON oi.ProductId = p.ProductId
            GROUP BY p.ProductId, p.ProductName
            ORDER BY SoldQuantity DESC
            LIMIT 1";

                using (MySqlCommand command = new MySqlCommand(termekSql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("-----------------------------------------");
                    Console.WriteLine("LEGNEPSZERUBB TERMEK");
                    Console.WriteLine("-----------------------------------------");

                    if (reader.Read())
                    {
                        string termekNev = reader["ProductName"].ToString() ?? "";
                        int mennyiseg = Convert.ToInt32(reader["SoldQuantity"]);

                        Console.WriteLine(termekNev);
                        Console.WriteLine($"Eladott mennyiseg: {mennyiseg} db");
                    }
                }

               
                string vasarloSql = @"
            SELECT
                c.CustomerName,
                COUNT(o.OrderId) AS OrderCount
            FROM Customers c
            INNER JOIN Orders o ON c.CustomerId = o.CustomerId
            GROUP BY c.CustomerId, c.CustomerName
            ORDER BY OrderCount DESC
            LIMIT 1";

                using (MySqlCommand command = new MySqlCommand(vasarloSql, connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("-----------------------------------------");
                    Console.WriteLine("LEGAKTIVABB VASARLO");
                    Console.WriteLine("-----------------------------------------");

                    if (reader.Read())
                    {
                        string vasarloNev = reader["CustomerName"].ToString() ?? "";
                        int rendelesekSzama = Convert.ToInt32(reader["OrderCount"]);

                        Console.WriteLine(vasarloNev);
                        Console.WriteLine($"Rendelesek szama: {rendelesekSzama}");
                    }
                }

                Console.WriteLine("=========================================");
            }
        }






        private int GetId(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string query,
            string parameterName,
            object value)
        {
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(parameterName, value);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}