using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using StroyMaterialsWinForms.Models;

namespace StroyMaterialsWinForms.Data
{
    public sealed class ProductRepository
    {
        public List<Product> GetProducts()
        {
            const string sql = @"SELECT p.ProductId, p.Article, p.ProductName, p.ProductUnit AS UnitName, p.Price,
p.SupplierId, s.SupplierName, p.ManufacturerId, m.ManufacturerName, p.CategoryId, c.CategoryName,
p.Discount, p.StockQuantity, p.ProductDescription, p.PhotoPath
FROM ((Products AS p INNER JOIN Suppliers AS s ON p.SupplierId = s.SupplierId)
INNER JOIN Manufacturers AS m ON p.ManufacturerId = m.ManufacturerId)
INNER JOIN Categories AS c ON p.CategoryId = c.CategoryId
ORDER BY p.ProductId";

            List<Product> result = new List<Product>();
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                connection.Open();
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader != null && reader.Read())
                    {
                        result.Add(ReadProduct(reader));
                    }
                }
            }

            return result;
        }

        public Product GetProduct(int productId)
        {
            const string sql = @"SELECT p.ProductId, p.Article, p.ProductName, p.ProductUnit AS UnitName, p.Price,
p.SupplierId, s.SupplierName, p.ManufacturerId, m.ManufacturerName, p.CategoryId, c.CategoryName,
p.Discount, p.StockQuantity, p.ProductDescription, p.PhotoPath
FROM ((Products AS p INNER JOIN Suppliers AS s ON p.SupplierId = s.SupplierId)
INNER JOIN Manufacturers AS m ON p.ManufacturerId = m.ManufacturerId)
INNER JOIN Categories AS c ON p.CategoryId = c.CategoryId
WHERE p.ProductId = ?";

            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                connection.Open();
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    if (reader != null && reader.Read())
                    {
                        return ReadProduct(reader);
                    }
                }
            }

            return null;
        }

        public List<LookupItem> GetCategories()
        {
            return GetLookupItems("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        }

        public List<LookupItem> GetManufacturers()
        {
            return GetLookupItems("SELECT ManufacturerId, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName");
        }

        public List<LookupItem> GetManufacturersForFilter()
        {
            List<LookupItem> items = new List<LookupItem>();
            items.Add(new LookupItem(0, "Все производители"));
            items.AddRange(GetManufacturers());
            return items;
        }

        public int SaveProduct(Product product)
        {
            if (product.ProductId == 0)
            {
                if (string.IsNullOrWhiteSpace(product.Article))
                {
                    product.Article = GenerateArticle();
                }

                using (OleDbConnection connection = Db.CreateConnection())
                using (OleDbCommand command = new OleDbCommand(@"INSERT INTO Products (Article, ProductName, ProductUnit, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, ProductDescription, PhotoPath) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", connection))
                {
                    AddProductParameters(command, product);
                    connection.Open();
                    command.ExecuteNonQuery();
                    command.CommandText = "SELECT @@IDENTITY";
                    command.Parameters.Clear();
                    product.ProductId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                }
            }
            else
            {
                using (OleDbConnection connection = Db.CreateConnection())
                using (OleDbCommand command = new OleDbCommand(@"UPDATE Products SET Article = ?, ProductName = ?, ProductUnit = ?, Price = ?, SupplierId = ?, ManufacturerId = ?, CategoryId = ?, Discount = ?, StockQuantity = ?, ProductDescription = ?, PhotoPath = ? WHERE ProductId = ?", connection))
                {
                    AddProductParameters(command, product);
                    command.Parameters.AddWithValue("@id", product.ProductId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            return product.ProductId;
        }

        public bool ProductUsedInOrders(int productId)
        {
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand("SELECT COUNT(*) FROM OrderItems WHERE ProductId = ?", connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                connection.Open();
                int count = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                return count > 0;
            }
        }

        public void DeleteProduct(int productId)
        {
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand("DELETE FROM Products WHERE ProductId = ?", connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public int GetOrCreateSupplier(string supplierName)
        {
            return GetOrCreateLookup("Suppliers", "SupplierId", "SupplierName", supplierName);
        }

        public int GetOrCreateUnit(string unitName)
        {
            return 0;
        }

        public string GenerateArticle()
        {
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand("SELECT MAX(ProductId) FROM Products", connection))
            {
                connection.Open();
                object value = command.ExecuteScalar();
                int next = value == null || value == DBNull.Value ? 1 : Convert.ToInt32(value, CultureInfo.InvariantCulture) + 1;
                return "NEW" + next.ToString("0000", CultureInfo.InvariantCulture);
            }
        }

        private static void AddProductParameters(OleDbCommand command, Product product)
        {
            command.Parameters.AddWithValue("@article", product.Article);
            command.Parameters.AddWithValue("@name", product.Name);
            command.Parameters.AddWithValue("@unit", product.UnitName);
            command.Parameters.AddWithValue("@price", product.Price);
            command.Parameters.AddWithValue("@supplier", product.SupplierId);
            command.Parameters.AddWithValue("@manufacturer", product.ManufacturerId);
            command.Parameters.AddWithValue("@category", product.CategoryId);
            command.Parameters.AddWithValue("@discount", product.Discount);
            command.Parameters.AddWithValue("@stock", product.StockQuantity);
            command.Parameters.AddWithValue("@description", product.Description ?? string.Empty);
            command.Parameters.AddWithValue("@photo", product.PhotoPath ?? "Images\\picture.png");
        }

        private static Product ReadProduct(OleDbDataReader reader)
        {
            return new Product
            {
                ProductId = Convert.ToInt32(reader["ProductId"], CultureInfo.InvariantCulture),
                Article = Convert.ToString(reader["Article"]),
                Name = Convert.ToString(reader["ProductName"]),
                UnitId = 0,
                UnitName = Convert.ToString(reader["UnitName"]),
                Price = Convert.ToDecimal(reader["Price"], CultureInfo.InvariantCulture),
                SupplierId = Convert.ToInt32(reader["SupplierId"], CultureInfo.InvariantCulture),
                SupplierName = Convert.ToString(reader["SupplierName"]),
                ManufacturerId = Convert.ToInt32(reader["ManufacturerId"], CultureInfo.InvariantCulture),
                ManufacturerName = Convert.ToString(reader["ManufacturerName"]),
                CategoryId = Convert.ToInt32(reader["CategoryId"], CultureInfo.InvariantCulture),
                CategoryName = Convert.ToString(reader["CategoryName"]),
                Discount = Convert.ToInt32(reader["Discount"], CultureInfo.InvariantCulture),
                StockQuantity = Convert.ToInt32(reader["StockQuantity"], CultureInfo.InvariantCulture),
                Description = Convert.ToString(reader["ProductDescription"]),
                PhotoPath = Convert.ToString(reader["PhotoPath"])
            };
        }

        private static List<LookupItem> GetLookupItems(string sql)
        {
            List<LookupItem> items = new List<LookupItem>();
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                connection.Open();
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader != null && reader.Read())
                    {
                        items.Add(new LookupItem(Convert.ToInt32(reader[0], CultureInfo.InvariantCulture), Convert.ToString(reader[1])));
                    }
                }
            }

            return items;
        }

        private static int GetOrCreateLookup(string tableName, string idColumn, string nameColumn, string value)
        {
            string normalized = value.Trim();
            using (OleDbConnection connection = Db.CreateConnection())
            {
                connection.Open();
                using (OleDbCommand select = new OleDbCommand("SELECT " + idColumn + " FROM " + tableName + " WHERE " + nameColumn + " = ?", connection))
                {
                    select.Parameters.AddWithValue("@value", normalized);
                    object id = select.ExecuteScalar();
                    if (id != null && id != DBNull.Value)
                    {
                        return Convert.ToInt32(id, CultureInfo.InvariantCulture);
                    }
                }

                using (OleDbCommand insert = new OleDbCommand("INSERT INTO " + tableName + " (" + nameColumn + ") VALUES (?)", connection))
                {
                    insert.Parameters.AddWithValue("@value", normalized);
                    insert.ExecuteNonQuery();
                }

                using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection))
                {
                    return Convert.ToInt32(identity.ExecuteScalar(), CultureInfo.InvariantCulture);
                }
            }
        }
    }
}
