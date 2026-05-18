using System;
using System.Collections.Generic;

namespace StroyMaterialsWinForms.Models
{
    public sealed class OrderView
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string PickupAddress { get; set; }
        public string ClientFullName { get; set; }
        public int ReceiveCode { get; set; }
        public string StatusName { get; set; }
        public string ItemsText { get; set; }

        public string OrderDateText
        {
            get { return OrderDate.ToString("dd.MM.yyyy"); }
        }

        public string DeliveryDateText
        {
            get { return DeliveryDate.ToString("dd.MM.yyyy"); }
        }
    }

    public sealed class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int ClientUserId { get; set; }
        public int ReceiveCode { get; set; }
        public int StatusId { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
        }
    }

    public sealed class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int Discount { get; set; }
    }
}
