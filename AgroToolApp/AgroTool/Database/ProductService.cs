using System;
using System.Collections.Generic;
using System.Data.SQLite;
using AgroTool.Models;

namespace AgroTool.Database
{
    public class ProductService
    {
        private readonly DatabaseContext _context;

        public ProductService()
        {
            _context = new DatabaseContext();
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                string createTable = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Quantity REAL NOT NULL,
                        Unit TEXT NOT NULL,
                        ProductionDate DATETIME NOT NULL,
                        ExpiryDate DATETIME NOT NULL,
                        ResponsibleUserId INTEGER NOT NULL,
                        ResponsibleName TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        Notes TEXT,
                        CreatedAt DATETIME NOT NULL
                    );";

                using (var command = new SQLiteCommand(createTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Products ORDER BY ExpiryDate ASC";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapToProduct(reader));
                    }
                }
            }

            return products;
        }

        public void AddProduct(Product product)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
                    INSERT INTO Products (Name, Category, Quantity, Unit, ProductionDate, ExpiryDate, 
                                         ResponsibleUserId, ResponsibleName, Status, Notes, CreatedAt)
                    VALUES (@name, @category, @quantity, @unit, @productionDate, @expiryDate,
                           @responsibleUserId, @responsibleName, @status, @notes, @createdAt)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", product.Name);
                    command.Parameters.AddWithValue("@category", product.Category);
                    command.Parameters.AddWithValue("@quantity", product.Quantity);
                    command.Parameters.AddWithValue("@unit", product.Unit);
                    command.Parameters.AddWithValue("@productionDate", product.ProductionDate);
                    command.Parameters.AddWithValue("@expiryDate", product.ExpiryDate);
                    command.Parameters.AddWithValue("@responsibleUserId", product.ResponsibleUserId);
                    command.Parameters.AddWithValue("@responsibleName", product.ResponsibleName);
                    command.Parameters.AddWithValue("@status", product.Status);
                    command.Parameters.AddWithValue("@notes", product.Notes ?? "");
                    command.Parameters.AddWithValue("@createdAt", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(Product product)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
                    UPDATE Products 
                    SET Name = @name, Category = @category, Quantity = @quantity, 
                        Unit = @unit, ProductionDate = @productionDate, ExpiryDate = @expiryDate,
                        ResponsibleUserId = @responsibleUserId, ResponsibleName = @responsibleName,
                        Status = @status, Notes = @notes
                    WHERE Id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", product.Id);
                    command.Parameters.AddWithValue("@name", product.Name);
                    command.Parameters.AddWithValue("@category", product.Category);
                    command.Parameters.AddWithValue("@quantity", product.Quantity);
                    command.Parameters.AddWithValue("@unit", product.Unit);
                    command.Parameters.AddWithValue("@productionDate", product.ProductionDate);
                    command.Parameters.AddWithValue("@expiryDate", product.ExpiryDate);
                    command.Parameters.AddWithValue("@responsibleUserId", product.ResponsibleUserId);
                    command.Parameters.AddWithValue("@responsibleName", product.ResponsibleName);
                    command.Parameters.AddWithValue("@status", product.Status);
                    command.Parameters.AddWithValue("@notes", product.Notes ?? "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int productId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Products WHERE Id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", productId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Product> GetProductsByStatus(string status)
        {
            var products = new List<Product>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Products WHERE Status = @status ORDER BY ExpiryDate ASC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@status", status);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapToProduct(reader));
                        }
                    }
                }
            }

            return products;
        }

        public List<Product> SearchProducts(string searchText)
        {
            var products = new List<Product>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT * FROM Products 
                    WHERE Name LIKE @search OR Category LIKE @search OR ResponsibleName LIKE @search
                    ORDER BY ExpiryDate ASC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@search", $"%{searchText}%");

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapToProduct(reader));
                        }
                    }
                }
            }

            return products;
        }

        private Product MapToProduct(SQLiteDataReader reader)
        {
            return new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString(),
                Category = reader["Category"].ToString(),
                Quantity = Convert.ToDecimal(reader["Quantity"]),
                Unit = reader["Unit"].ToString(),
                ProductionDate = Convert.ToDateTime(reader["ProductionDate"]),
                ExpiryDate = Convert.ToDateTime(reader["ExpiryDate"]),
                ResponsibleUserId = Convert.ToInt32(reader["ResponsibleUserId"]),
                ResponsibleName = reader["ResponsibleName"].ToString(),
                Status = reader["Status"].ToString(),
                Notes = reader["Notes"]?.ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }

        public string[] GetCategories()
        {
            return new string[] { "Молочная", "Мясная", "Овощи", "Фрукты", "Зерновые", "Яйца", "Другое" };
        }

        public string[] GetUnits()
        {
            return new string[] { "кг", "л", "шт", "тонн", "г" };
        }

        public string DetermineStatus(DateTime expiryDate)
        {
            var daysUntilExpiry = (expiryDate - DateTime.Now).Days;

            if (daysUntilExpiry < 0)
                return "Expired";
            else if (daysUntilExpiry <= 3)
                return "Expiring";
            else
                return "Fresh";
        }
    }
}