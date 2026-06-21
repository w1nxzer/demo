namespace WpfApp1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string PhotoPath { get; set; }
        public int CategoryID { get; set; }
        public int ManufacturerID { get; set; }
        public int SupplierID { get; set; }
        public int UnitID { get; set; }

        public string CategoryName { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public string UnitName { get; set; }
        public int Quantity { get; set; }

        public decimal PriceWithDiscount => Discount > 0
            ? System.Math.Round(Price * (100m - Discount) / 100m, 2)
            : Price;

        public string PriceDisplay => Discount > 0
            ? $"{PriceWithDiscount:0.##} ₽"
            : $"{Price:0.##} ₽";

        public string OldPriceDisplay => Discount > 0 ? $"{Price:0.##} ₽" : "";

        public string DiscountDisplay => Discount > 0 ? $"-{Discount:0.##}%" : "";

        public bool IsBigDiscount => Discount >= 15m;
    }
}
