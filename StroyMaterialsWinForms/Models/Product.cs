using System;

namespace StroyMaterialsWinForms.Models
{
    public sealed class Product
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Price { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }

        public decimal FinalPrice
        {
            get
            {
                if (Discount <= 0)
                {
                    return Price;
                }

                return Math.Round(Price * (100m - Discount) / 100m, 2);
            }
        }

        public string DisplayName
        {
            get { return Article + " - " + Name; }
        }
    }
}
