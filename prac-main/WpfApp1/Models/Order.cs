using System;

namespace WpfApp1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserID { get; set; }
        public int StatusID { get; set; }
        public decimal TotalAmount { get; set; }
        public string StatusName { get; set; }
        public string UserFullName { get; set; }
    }
}
