using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using StroyMaterialsWinForms.Models;

namespace StroyMaterialsWinForms.Data
{
    public sealed class OrderRepository
    {
        public List<OrderView> GetOrders()
        {
            const string sql = @"SELECT o.OrderId, o.OrderDate, o.DeliveryDate, (p.PostalCode & ', г. ' & p.City & ', ул. ' & p.Street & ', ' & p.HouseNumber) AS PickupAddress, (u.LastName & ' ' & u.FirstName & IIF(u.MiddleName IS NULL OR u.MiddleName = '', '', ' ' & u.MiddleName)) AS ClientFullName, o.ReceiveCode, s.StatusName
FROM ((Orders AS o INNER JOIN PickupPoints AS p ON o.PickupPointId = p.PickupPointId)
INNER JOIN Users AS u ON o.ClientUserId = u.UserId)
INNER JOIN OrderStatuses AS s ON o.StatusId = s.StatusId
ORDER BY o.OrderId";

            List<OrderView> result = new List<OrderView>();
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                connection.Open();
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader != null && reader.Read())
                    {
                        result.Add(new OrderView
                        {
                            OrderId = Convert.ToInt32(reader["OrderId"], CultureInfo.InvariantCulture),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"], CultureInfo.CurrentCulture),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"], CultureInfo.CurrentCulture),
                            PickupAddress = Convert.ToString(reader["PickupAddress"]),
                            ClientFullName = Convert.ToString(reader["ClientFullName"]),
                            ReceiveCode = Convert.ToInt32(reader["ReceiveCode"], CultureInfo.InvariantCulture),
                            StatusName = Convert.ToString(reader["StatusName"]),
                            ItemsText = string.Empty
                        });
                    }
                }

                foreach (OrderView order in result)
                {
                    order.ItemsText = GetItemsText(connection, order.OrderId);
                }
            }

            return result;
        }

        public Order GetOrder(int orderId)
        {
            const string sql = "SELECT OrderId, OrderDate, DeliveryDate, PickupPointId, ClientUserId, ReceiveCode, StatusId FROM Orders WHERE OrderId = ?";
            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", orderId);
                connection.Open();
                Order order = null;
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    if (reader != null && reader.Read())
                    {
                        order = new Order
                        {
                            OrderId = Convert.ToInt32(reader["OrderId"], CultureInfo.InvariantCulture),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"], CultureInfo.CurrentCulture),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"], CultureInfo.CurrentCulture),
                            PickupPointId = Convert.ToInt32(reader["PickupPointId"], CultureInfo.InvariantCulture),
                            ClientUserId = Convert.ToInt32(reader["ClientUserId"], CultureInfo.InvariantCulture),
                            ReceiveCode = Convert.ToInt32(reader["ReceiveCode"], CultureInfo.InvariantCulture),
                            StatusId = Convert.ToInt32(reader["StatusId"], CultureInfo.InvariantCulture)
                        };
                    }
                }

                if (order == null)
                {
                    return null;
                }

                order.Items = GetOrderItems(connection, orderId);
                return order;
            }
        }

        public List<LookupItem> GetClients()
        {
            return GetLookup("SELECT u.UserId, (u.LastName & ' ' & u.FirstName & IIF(u.MiddleName IS NULL OR u.MiddleName = '', '', ' ' & u.MiddleName)) AS FullName FROM Users AS u INNER JOIN Roles AS r ON u.RoleId = r.RoleId WHERE r.RoleName = 'Авторизированный клиент' ORDER BY u.LastName, u.FirstName, u.MiddleName");
        }

        public List<LookupItem> GetPickupPoints()
        {
            return GetLookup("SELECT PickupPointId, (PostalCode & ', г. ' & City & ', ул. ' & Street & ', ' & HouseNumber) AS AddressText FROM PickupPoints ORDER BY PickupPointId");
        }

        public List<LookupItem> GetStatuses()
        {
            return GetLookup("SELECT StatusId, StatusName FROM OrderStatuses ORDER BY StatusId");
        }

        public void SaveOrder(Order order)
        {
            using (OleDbConnection connection = Db.CreateConnection())
            {
                connection.Open();
                OleDbTransaction transaction = connection.BeginTransaction();
                try
                {
                    if (order.OrderId == 0)
                    {
                        using (OleDbCommand insert = new OleDbCommand("INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, ClientUserId, ReceiveCode, StatusId) VALUES (?, ?, ?, ?, ?, ?)", connection, transaction))
                        {
                            AddOrderParameters(insert, order);
                            insert.ExecuteNonQuery();
                        }

                        using (OleDbCommand identity = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                        {
                            order.OrderId = Convert.ToInt32(identity.ExecuteScalar(), CultureInfo.InvariantCulture);
                        }
                    }
                    else
                    {
                        using (OleDbCommand update = new OleDbCommand("UPDATE Orders SET OrderDate = ?, DeliveryDate = ?, PickupPointId = ?, ClientUserId = ?, ReceiveCode = ?, StatusId = ? WHERE OrderId = ?", connection, transaction))
                        {
                            AddOrderParameters(update, order);
                            update.Parameters.AddWithValue("@id", order.OrderId);
                            update.ExecuteNonQuery();
                        }

                        using (OleDbCommand deleteItems = new OleDbCommand("DELETE FROM OrderItems WHERE OrderId = ?", connection, transaction))
                        {
                            deleteItems.Parameters.AddWithValue("@id", order.OrderId);
                            deleteItems.ExecuteNonQuery();
                        }
                    }

                    foreach (OrderItem item in order.Items)
                    {
                        using (OleDbCommand insertItem = new OleDbCommand("INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Discount) VALUES (?, ?, ?, ?, ?)", connection, transaction))
                        {
                            insertItem.Parameters.AddWithValue("@order", order.OrderId);
                            insertItem.Parameters.AddWithValue("@product", item.ProductId);
                            insertItem.Parameters.AddWithValue("@quantity", item.Quantity);
                            ProductPriceData priceData = GetProductPriceData(connection, transaction, item.ProductId);
                            insertItem.Parameters.AddWithValue("@price", priceData.UnitPrice);
                            insertItem.Parameters.AddWithValue("@discount", priceData.Discount);
                            insertItem.ExecuteNonQuery();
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

        public void DeleteOrder(int orderId)
        {
            using (OleDbConnection connection = Db.CreateConnection())
            {
                connection.Open();
                OleDbTransaction transaction = connection.BeginTransaction();
                try
                {
                    using (OleDbCommand deleteItems = new OleDbCommand("DELETE FROM OrderItems WHERE OrderId = ?", connection, transaction))
                    {
                        deleteItems.Parameters.AddWithValue("@id", orderId);
                        deleteItems.ExecuteNonQuery();
                    }

                    using (OleDbCommand deleteOrder = new OleDbCommand("DELETE FROM Orders WHERE OrderId = ?", connection, transaction))
                    {
                        deleteOrder.Parameters.AddWithValue("@id", orderId);
                        deleteOrder.ExecuteNonQuery();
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

        private sealed class ProductPriceData
        {
            public decimal UnitPrice { get; set; }
            public int Discount { get; set; }
        }

        private static ProductPriceData GetProductPriceData(OleDbConnection connection, OleDbTransaction transaction, int productId)
        {
            using (OleDbCommand command = new OleDbCommand("SELECT Price, Discount FROM Products WHERE ProductId = ?", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", productId);
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    if (reader != null && reader.Read())
                    {
                        return new ProductPriceData
                        {
                            UnitPrice = Convert.ToDecimal(reader["Price"], CultureInfo.InvariantCulture),
                            Discount = Convert.ToInt32(reader["Discount"], CultureInfo.InvariantCulture)
                        };
                    }
                }
            }

            return new ProductPriceData();
        }

        private static void AddOrderParameters(OleDbCommand command, Order order)
        {
            command.Parameters.AddWithValue("@orderDate", order.OrderDate);
            command.Parameters.AddWithValue("@deliveryDate", order.DeliveryDate);
            command.Parameters.AddWithValue("@pickup", order.PickupPointId);
            command.Parameters.AddWithValue("@client", order.ClientUserId);
            command.Parameters.AddWithValue("@code", order.ReceiveCode);
            command.Parameters.AddWithValue("@status", order.StatusId);
        }

        private static string GetItemsText(OleDbConnection connection, int orderId)
        {
            List<string> parts = new List<string>();
            const string sql = @"SELECT p.Article, p.ProductName, oi.Quantity, oi.UnitPrice, oi.Discount
FROM OrderItems AS oi INNER JOIN Products AS p ON oi.ProductId = p.ProductId
WHERE oi.OrderId = ?
ORDER BY oi.OrderItemId";
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", orderId);
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader != null && reader.Read())
                    {
                        parts.Add(Convert.ToString(reader["Article"]) + " - " + Convert.ToString(reader["ProductName"]) + " x " + Convert.ToString(reader["Quantity"]) + " шт., цена " + Convert.ToString(reader["UnitPrice"]) + ", скидка " + Convert.ToString(reader["Discount"]) + "%");
                    }
                }
            }

            return string.Join("; ", parts.ToArray());
        }

        private static List<OrderItem> GetOrderItems(OleDbConnection connection, int orderId)
        {
            List<OrderItem> items = new List<OrderItem>();
            const string sql = @"SELECT oi.OrderItemId, oi.OrderId, oi.ProductId, p.Article, p.ProductName, oi.Quantity, oi.UnitPrice, oi.Discount
FROM OrderItems AS oi INNER JOIN Products AS p ON oi.ProductId = p.ProductId
WHERE oi.OrderId = ?
ORDER BY oi.OrderItemId";
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", orderId);
                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    while (reader != null && reader.Read())
                    {
                        items.Add(new OrderItem
                        {
                            OrderItemId = Convert.ToInt32(reader["OrderItemId"], CultureInfo.InvariantCulture),
                            OrderId = Convert.ToInt32(reader["OrderId"], CultureInfo.InvariantCulture),
                            ProductId = Convert.ToInt32(reader["ProductId"], CultureInfo.InvariantCulture),
                            Article = Convert.ToString(reader["Article"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            Quantity = Convert.ToInt32(reader["Quantity"], CultureInfo.InvariantCulture),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"], CultureInfo.InvariantCulture),
                            Discount = Convert.ToInt32(reader["Discount"], CultureInfo.InvariantCulture)
                        });
                    }
                }
            }

            return items;
        }

        private static List<LookupItem> GetLookup(string sql)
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
    }
}
