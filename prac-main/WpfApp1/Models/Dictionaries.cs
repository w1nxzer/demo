namespace WpfApp1.Models
{
    public class Category { public int Id { get; set; } public string CategoryName { get; set; } public override string ToString() => CategoryName; }
    public class Manufacturer { public int Id { get; set; } public string ManufacturerName { get; set; } public override string ToString() => ManufacturerName; }
    public class Supplier { public int Id { get; set; } public string SupplierName { get; set; } public string ContactInfo { get; set; } public override string ToString() => SupplierName; }
    public class Unit { public int Id { get; set; } public string UnitName { get; set; } public override string ToString() => UnitName; }
    public class OrderStatus { public int Id { get; set; } public string StatusName { get; set; } public override string ToString() => StatusName; }
}
