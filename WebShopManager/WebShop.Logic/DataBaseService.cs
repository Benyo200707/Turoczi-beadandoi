
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using WebShop.DTO;

namespace WebShop.Logic
{
    public class DatabaseService
    {
        string connectionString = "Server=localhost;Database=WebShopDB;User=root;Password=;Port= 3307";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL hiba: " + ex.Message);
                return false;
            }
        }

        public void SaveData(ImportService service)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                       connection.BeginTransaction())
                {
                    try
                    {
                        
                        foreach (Category category in service.Categories)
                        {
                            using (SqlCommand command = new SqlCommand(
                                "INSERT INTO Categories (CategoryName) VALUES (@name)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@name", category.CategoryName);

                                command.ExecuteNonQuery();
                            }
                        }

                        
                        foreach (Product product in service.Products)
                        {
                            int categoryId = GetId(
                                connection, transaction,
                                "SELECT CategoryId FROM Categories WHERE CategoryName = @name",
                                "@name", product.Category.CategoryName);

                            using (SqlCommand command = new SqlCommand(
                                @"INSERT INTO Products
                                (ProductCode, ProductName, CategoryId, Unit, ListPrice)
                                VALUES
                                (@code, @name, @categoryId, @unit, @price)",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@code", product.ProductCode);
                                command.Parameters.AddWithValue("@name", product.ProductName);
                                command.Parameters.AddWithValue("@categoryId", categoryId);
                                command.Parameters.AddWithValue("@unit", product.Unit);
                                command.Parameters.Add("@price", SqlDbType.Decimal).Value = product.ListPrice;

                                command.ExecuteNonQuery();
                            }
                        }

                        
                        foreach (Customer customer in service.Customers)
                        {
                            using (SqlCommand command = new SqlCommand(
                                @"INSERT INTO Customers
                                (Email, CustomerName, City)
                                VALUES (@email, @name, @city)",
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

                            using (SqlCommand command = new SqlCommand(
                                @"INSERT INTO Orders
                                (OrderNumber, OrderDate, CustomerId, Status)
                                VALUES (@number, @date, @customerId, @status)",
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

                                using (SqlCommand command = new SqlCommand(
                                    @"INSERT INTO OrderItems
                                    (OrderId, ProductId, Quantity, UnitPrice)
                                    VALUES (@orderId, @productId, @quantity, @price)",
                                    connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@orderId", orderId);
                                    command.Parameters.AddWithValue("@productId", productId);
                                    command.Parameters.AddWithValue("@quantity", item.Quantity);
                                    command.Parameters.Add("@price", SqlDbType.Decimal).Value = item.UnitPrice;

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

        private int GetId(
            SqlConnection connection,
            SqlTransaction transaction,
            string query,
            string parameterName,
            object value)
        {
            using (SqlCommand command = new SqlCommand(
                query, connection, transaction))
            {
                command.Parameters.AddWithValue(parameterName, value);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
