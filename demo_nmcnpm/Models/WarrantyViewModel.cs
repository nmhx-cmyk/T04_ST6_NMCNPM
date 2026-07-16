using System;

namespace demo_nmcnpm.Models
{
    public class WarrantyViewModel
    {
        public string SerialNumber { get; set; }
        public bool IsFound { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime? SaleDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string ProductStatus { get; set; }
        public string Status { get; set; }
    }
}
