using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace StroyMaterialsWinForms.Data
{
    public static class DatabaseInitializer
    {
        public static void EnsureCreated()
        {
            string databaseDirectory = Path.GetDirectoryName(Db.DatabasePath);
            if (!string.IsNullOrEmpty(databaseDirectory))
            {
                Directory.CreateDirectory(databaseDirectory);
            }

            Directory.CreateDirectory(Db.ImagesDirectory);

            Exception lastError = null;
            string[] providers = new string[]
            {
                "Microsoft.ACE.OLEDB.16.0",
                "Microsoft.ACE.OLEDB.12.0"
            };

            foreach (string provider in providers)
            {
                Db.ProviderName = provider;

                try
                {
                    if (!File.Exists(Db.DatabasePath))
                    {
                        CreateAccessDatabaseByAdoX();
                    }

                    using (OleDbConnection connection = Db.CreateConnection())
                    {
                        connection.Open();

                        if (NeedsRebuild(connection))
                        {
                            DropSchema(connection);
                            CreateSchema(connection);
                            Seed(connection);
                        }
                        else if (!TableExists(connection, "Roles"))
                        {
                            CreateSchema(connection);
                            Seed(connection);
                        }
                        else if (!HasRows(connection, "Roles"))
                        {
                            Seed(connection);
                        }
                    }

                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            throw new InvalidOperationException(
                @"Не удалось открыть или подготовить базу Microsoft Access. Проверьте, что установлен 64-разрядный Microsoft Access/Access Database Engine и что файл Database\StroyMaterials.accdb не открыт в Access.",
                lastError);
        }

        private static void CreateAccessDatabaseByAdoX()
        {
            Type catalogType = Type.GetTypeFromProgID("ADOX.Catalog");
            if (catalogType == null)
            {
                throw new InvalidOperationException(@"В проекте не найдена Database\StroyMaterials.accdb и на компьютере не установлен компонент ADOX/ACE для создания базы Access.");
            }

            object catalog = null;
            try
            {
                catalog = Activator.CreateInstance(catalogType);
                catalogType.InvokeMember("Create", BindingFlags.InvokeMethod, null, catalog, new object[] { Db.ConnectionString });
            }
            finally
            {
                if (catalog != null && Marshal.IsComObject(catalog))
                {
                    Marshal.FinalReleaseComObject(catalog);
                }
            }
        }

        private static bool TableExists(OleDbConnection connection, string tableName)
        {
            DataTable schema = connection.GetSchema("Tables", new string[] { null, null, tableName, "TABLE" });
            return schema.Rows.Count > 0;
        }

        private static bool ColumnExists(OleDbConnection connection, string tableName, string columnName)
        {
            if (!TableExists(connection, tableName))
            {
                return false;
            }

            DataTable schema = connection.GetSchema("Columns", new string[] { null, null, tableName, columnName });
            return schema.Rows.Count > 0;
        }

        private static bool NeedsRebuild(OleDbConnection connection)
        {
            if (!TableExists(connection, "Roles"))
            {
                return false;
            }

            // Пересоздаем БД, если осталась старая/перенормализованная структура.
            return ColumnExists(connection, "Users", "FullName")
                || ColumnExists(connection, "PickupPoints", "Address")
                || ColumnExists(connection, "Products", "UnitId")
                || TableExists(connection, "Units")
                || TableExists(connection, "Cities")
                || TableExists(connection, "Streets")
                || !ColumnExists(connection, "OrderItems", "UnitPrice")
                || !ColumnExists(connection, "OrderItems", "Discount");
        }

        private static void DropSchema(OleDbConnection connection)
        {
            string[] tables = new string[]
            {
                "ViewOrderItemsFull",
                "ViewOrdersFull",
                "ViewProductsFull",
                "OrderItems",
                "Orders",
                "Products",
                "Users",
                "OrderStatuses",
                "PickupPoints",
                "Units",
                "Streets",
                "Cities",
                "Suppliers",
                "Manufacturers",
                "Categories",
                "Roles"
            };

            foreach (string table in tables)
            {
                TryExecute(connection, "DROP VIEW [" + table + "]");
                TryExecute(connection, "DROP TABLE [" + table + "]");
            }
        }

        private static bool HasRows(OleDbConnection connection, string tableName)
        {
            object count = Scalar(connection, "SELECT COUNT(*) FROM [" + tableName + "]");
            return Convert.ToInt32(count, CultureInfo.InvariantCulture) > 0;
        }

        private static void CreateSchema(OleDbConnection connection)
        {
            Execute(connection, "CREATE TABLE [Roles] ([RoleId] AUTOINCREMENT PRIMARY KEY, [RoleName] TEXT(80) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Roles_RoleName] ON [Roles] ([RoleName])");

            Execute(connection, "CREATE TABLE [Users] ([UserId] AUTOINCREMENT PRIMARY KEY, [RoleId] LONG NOT NULL, [LastName] TEXT(80) NOT NULL, [FirstName] TEXT(80) NOT NULL, [MiddleName] TEXT(80), [Login] TEXT(120) NOT NULL, [UserPassword] TEXT(120) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Users_Login] ON [Users] ([Login])");
            Execute(connection, "ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([RoleId])");

            Execute(connection, "CREATE TABLE [Categories] ([CategoryId] AUTOINCREMENT PRIMARY KEY, [CategoryName] TEXT(150) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Categories_Name] ON [Categories] ([CategoryName])");

            Execute(connection, "CREATE TABLE [Manufacturers] ([ManufacturerId] AUTOINCREMENT PRIMARY KEY, [ManufacturerName] TEXT(150) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Manufacturers_Name] ON [Manufacturers] ([ManufacturerName])");

            Execute(connection, "CREATE TABLE [Suppliers] ([SupplierId] AUTOINCREMENT PRIMARY KEY, [SupplierName] TEXT(150) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Suppliers_Name] ON [Suppliers] ([SupplierName])");

            Execute(connection, "CREATE TABLE [Products] ([ProductId] AUTOINCREMENT PRIMARY KEY, [Article] TEXT(30) NOT NULL, [ProductName] TEXT(255) NOT NULL, [ProductUnit] TEXT(50) NOT NULL, [Price] CURRENCY NOT NULL, [SupplierId] LONG NOT NULL, [ManufacturerId] LONG NOT NULL, [CategoryId] LONG NOT NULL, [Discount] INTEGER NOT NULL, [StockQuantity] INTEGER NOT NULL, [ProductDescription] LONGTEXT, [PhotoPath] TEXT(255))");
            Execute(connection, "CREATE UNIQUE INDEX [UX_Products_Article] ON [Products] ([Article])");
            Execute(connection, "ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId])");
            Execute(connection, "ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Manufacturers] FOREIGN KEY ([ManufacturerId]) REFERENCES [Manufacturers] ([ManufacturerId])");
            Execute(connection, "ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId])");

            Execute(connection, "CREATE TABLE [PickupPoints] ([PickupPointId] AUTOINCREMENT PRIMARY KEY, [PostalCode] TEXT(10) NOT NULL, [City] TEXT(100) NOT NULL, [Street] TEXT(150) NOT NULL, [HouseNumber] TEXT(30) NOT NULL)");

            Execute(connection, "CREATE TABLE [OrderStatuses] ([StatusId] AUTOINCREMENT PRIMARY KEY, [StatusName] TEXT(80) NOT NULL)");
            Execute(connection, "CREATE UNIQUE INDEX [UX_OrderStatuses_Name] ON [OrderStatuses] ([StatusName])");

            Execute(connection, "CREATE TABLE [Orders] ([OrderId] AUTOINCREMENT PRIMARY KEY, [OrderDate] DATETIME NOT NULL, [DeliveryDate] DATETIME NOT NULL, [PickupPointId] LONG NOT NULL, [ClientUserId] LONG NOT NULL, [ReceiveCode] LONG NOT NULL, [StatusId] LONG NOT NULL)");
            Execute(connection, "ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_PickupPoints] FOREIGN KEY ([PickupPointId]) REFERENCES [PickupPoints] ([PickupPointId])");
            Execute(connection, "ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_Clients] FOREIGN KEY ([ClientUserId]) REFERENCES [Users] ([UserId])");
            Execute(connection, "ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_Statuses] FOREIGN KEY ([StatusId]) REFERENCES [OrderStatuses] ([StatusId])");

            Execute(connection, "CREATE TABLE [OrderItems] ([OrderItemId] AUTOINCREMENT PRIMARY KEY, [OrderId] LONG NOT NULL, [ProductId] LONG NOT NULL, [Quantity] INTEGER NOT NULL, [UnitPrice] CURRENCY NOT NULL, [Discount] INTEGER NOT NULL)");
            Execute(connection, "ALTER TABLE [OrderItems] ADD CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId])");
            Execute(connection, "ALTER TABLE [OrderItems] ADD CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId])");

            CreateReadableQueries(connection);
        }

        private static void Seed(OleDbConnection connection)
        {
            Dictionary<string, int> roles = new Dictionary<string, int>();
            foreach (string roleName in SeedData.Roles)
            {
                roles[roleName] = InsertAndGetId(connection, "INSERT INTO [Roles] ([RoleName]) VALUES (?)", roleName);
            }

            foreach (UserSeed user in SeedData.Users)
            {
                NameParts name = SplitFullName(user.FullName);
                Execute(connection, "INSERT INTO [Users] ([RoleId], [LastName], [FirstName], [MiddleName], [Login], [UserPassword]) VALUES (?, ?, ?, ?, ?, ?)", roles[user.RoleName], name.LastName, name.FirstName, name.MiddleName, user.Login, user.Password);
            }

            Dictionary<string, int> categories = new Dictionary<string, int>();
            Dictionary<string, int> manufacturers = new Dictionary<string, int>();
            Dictionary<string, int> suppliers = new Dictionary<string, int>();
            Dictionary<string, int> products = new Dictionary<string, int>();

            foreach (ProductSeed product in SeedData.Products)
            {
                int categoryId = GetOrCreate(connection, categories, "Categories", "CategoryId", "CategoryName", product.CategoryName);
                int manufacturerId = GetOrCreate(connection, manufacturers, "Manufacturers", "ManufacturerId", "ManufacturerName", product.ManufacturerName);
                int supplierId = GetOrCreate(connection, suppliers, "Suppliers", "SupplierId", "SupplierName", product.SupplierName);

                int productId = InsertAndGetId(connection,
                    "INSERT INTO [Products] ([Article], [ProductName], [ProductUnit], [Price], [SupplierId], [ManufacturerId], [CategoryId], [Discount], [StockQuantity], [ProductDescription], [PhotoPath]) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
                    product.Article,
                    product.Name,
                    product.UnitName,
                    product.Price,
                    supplierId,
                    manufacturerId,
                    categoryId,
                    product.Discount,
                    product.StockQuantity,
                    product.Description,
                    product.PhotoPath);
                products[product.Article] = productId;
            }

            foreach (string address in SeedData.PickupPoints)
            {
                PickupPointSeed point = ParsePickupPoint(address);
                Execute(connection, "INSERT INTO [PickupPoints] ([PostalCode], [City], [Street], [HouseNumber]) VALUES (?, ?, ?, ?)", point.PostalCode, point.City, point.Street, point.HouseNumber);
            }

            Dictionary<string, int> statuses = new Dictionary<string, int>();
            foreach (OrderSeed order in SeedData.Orders)
            {
                int statusId = GetOrCreate(connection, statuses, "OrderStatuses", "StatusId", "StatusName", order.StatusName);
                NameParts clientName = SplitFullName(order.ClientFullName);
                int clientId = Convert.ToInt32(Scalar(connection, "SELECT [UserId] FROM [Users] WHERE [LastName] = ? AND [FirstName] = ? AND [MiddleName] = ?", clientName.LastName, clientName.FirstName, clientName.MiddleName), CultureInfo.InvariantCulture);

                int orderId = InsertAndGetId(connection,
                    "INSERT INTO [Orders] ([OrderDate], [DeliveryDate], [PickupPointId], [ClientUserId], [ReceiveCode], [StatusId]) VALUES (?, ?, ?, ?, ?, ?)",
                    order.OrderDate,
                    order.DeliveryDate,
                    order.PickupPointId,
                    clientId,
                    order.ReceiveCode,
                    statusId);

                foreach (OrderItemSeed item in order.Items)
                {
                    if (products.ContainsKey(item.Article))
                    {
                        object[] priceData = GetProductPriceData(connection, products[item.Article]);
                        Execute(connection, "INSERT INTO [OrderItems] ([OrderId], [ProductId], [Quantity], [UnitPrice], [Discount]) VALUES (?, ?, ?, ?, ?)", orderId, products[item.Article], item.Quantity, priceData[0], priceData[1]);
                    }
                }
            }
        }

        private static object[] GetProductPriceData(OleDbConnection connection, int productId)
        {
            using (OleDbCommand command = new OleDbCommand("SELECT [Price], [Discount] FROM [Products] WHERE [ProductId] = ?", connection))
            {
                command.Parameters.AddWithValue("@id", productId);
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    if (reader != null && reader.Read())
                    {
                        return new object[] { reader["Price"], reader["Discount"] };
                    }
                }
            }

            return new object[] { 0m, 0 };
        }

        private static void CreateReadableQueries(OleDbConnection connection)
        {
            TryExecute(connection, "DROP VIEW [ViewOrderItemsFull]");
            TryExecute(connection, "DROP VIEW [ViewOrdersFull]");
            TryExecute(connection, "DROP VIEW [ViewProductsFull]");

            TryExecute(connection, @"CREATE VIEW [ViewOrderItemsFull] AS
SELECT oi.OrderItemId, oi.OrderId, p.Article, p.ProductName, oi.Quantity, oi.UnitPrice, oi.Discount,
       CCur(oi.Quantity * oi.UnitPrice * (100 - oi.Discount) / 100) AS LineTotal
FROM [OrderItems] AS oi INNER JOIN [Products] AS p ON oi.ProductId = p.ProductId");

            TryExecute(connection, @"CREATE VIEW [ViewOrdersFull] AS
SELECT o.OrderId, o.OrderDate, o.DeliveryDate,
       u.LastName & ' ' & u.FirstName & IIF(u.MiddleName IS NULL OR u.MiddleName = '', '', ' ' & u.MiddleName) AS ClientFullName,
       pp.PostalCode & ', г. ' & pp.City & ', ул. ' & pp.Street & ', ' & pp.HouseNumber AS PickupAddress,
       o.ReceiveCode, os.StatusName
FROM (([Orders] AS o INNER JOIN [Users] AS u ON o.ClientUserId = u.UserId)
INNER JOIN [PickupPoints] AS pp ON o.PickupPointId = pp.PickupPointId)
INNER JOIN [OrderStatuses] AS os ON o.StatusId = os.StatusId");

            TryExecute(connection, @"CREATE VIEW [ViewProductsFull] AS
SELECT p.ProductId, p.Article, p.ProductName, p.ProductUnit, p.Price, p.Discount, p.StockQuantity,
       c.CategoryName, m.ManufacturerName, s.SupplierName, p.ProductDescription, p.PhotoPath
FROM ((([Products] AS p INNER JOIN [Categories] AS c ON p.CategoryId = c.CategoryId)
INNER JOIN [Manufacturers] AS m ON p.ManufacturerId = m.ManufacturerId)
INNER JOIN [Suppliers] AS s ON p.SupplierId = s.SupplierId)");
        }

        private sealed class PickupPointSeed
        {
            public string PostalCode { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public string HouseNumber { get; set; }
        }

        private sealed class NameParts
        {
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
        }

        private static NameParts SplitFullName(string fullName)
        {
            string[] parts = (fullName ?? string.Empty).Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return new NameParts
            {
                LastName = parts.Length > 0 ? parts[0] : string.Empty,
                FirstName = parts.Length > 1 ? parts[1] : string.Empty,
                MiddleName = parts.Length > 2 ? parts[2] : string.Empty
            };
        }

        private static PickupPointSeed ParsePickupPoint(string address)
        {
            string normalized = (address ?? string.Empty).Replace(" ", " ").Replace("г.Лесной", "г. Лесной").Trim();
            Match match = Regex.Match(normalized, @"^\s*(\d{6})\s*,\s*г\.\s*([^,]+?)\s*,?\s*ул\.\s*([^,]+?)\s*,\s*(.+?)\s*$", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return new PickupPointSeed
                {
                    PostalCode = match.Groups[1].Value.Trim(),
                    City = match.Groups[2].Value.Trim(),
                    Street = match.Groups[3].Value.Trim(),
                    HouseNumber = match.Groups[4].Value.Trim()
                };
            }

            string[] parts = normalized.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            return new PickupPointSeed
            {
                PostalCode = parts.Length > 0 ? parts[0].Trim() : string.Empty,
                City = parts.Length > 1 ? parts[1].Replace("г.", string.Empty).Trim() : "Лесной",
                Street = parts.Length > 2 ? parts[2].Replace("ул.", string.Empty).Trim() : string.Empty,
                HouseNumber = parts.Length > 3 ? parts[3].Trim() : string.Empty
            };
        }

        private static int GetOrCreate(OleDbConnection connection, Dictionary<string, int> cache, string tableName, string idColumn, string nameColumn, string name)
        {
            string key = (name ?? string.Empty).Trim();
            if (cache.ContainsKey(key))
            {
                return cache[key];
            }

            object found = Scalar(connection, "SELECT [" + idColumn + "] FROM [" + tableName + "] WHERE [" + nameColumn + "] = ?", key);
            if (found != null && found != DBNull.Value)
            {
                int id = Convert.ToInt32(found, CultureInfo.InvariantCulture);
                cache[key] = id;
                return id;
            }

            int newId = InsertAndGetId(connection, "INSERT INTO [" + tableName + "] ([" + nameColumn + "]) VALUES (?)", key);
            cache[key] = newId;
            return newId;
        }

        private static int InsertAndGetId(OleDbConnection connection, string sql, params object[] values)
        {
            Execute(connection, sql, values);
            return Convert.ToInt32(Scalar(connection, "SELECT @@IDENTITY"), CultureInfo.InvariantCulture);
        }

        private static object Scalar(OleDbConnection connection, string sql, params object[] values)
        {
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                AddParameters(command, values);
                return command.ExecuteScalar();
            }
        }

        private static void TryExecute(OleDbConnection connection, string sql)
        {
            try
            {
                Execute(connection, sql);
            }
            catch
            {
            }
        }

        private static void Execute(OleDbConnection connection, string sql, params object[] values)
        {
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                AddParameters(command, values);
                command.ExecuteNonQuery();
            }
        }

        private static void AddParameters(OleDbCommand command, params object[] values)
        {
            if (values == null)
            {
                return;
            }

            for (int i = 0; i < values.Length; i++)
            {
                command.Parameters.AddWithValue("@p" + i.ToString(CultureInfo.InvariantCulture), values[i] ?? DBNull.Value);
            }
        }
    }
}
