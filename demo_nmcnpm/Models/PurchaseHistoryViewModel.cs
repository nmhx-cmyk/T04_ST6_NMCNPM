using System;
using System.Collections.Generic;

namespace demo_nmcnpm.Models
{
    public class InvoiceDetailViewModel
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string SerialNumber { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class PurchaseHistoryItemViewModel
    {
        public int InvoiceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount => TotalAmount - DiscountAmount;
        public List<InvoiceDetailViewModel> Details { get; set; } = new List<InvoiceDetailViewModel>();
    }

    public class PurchaseHistoryViewModel
    {
        public string CustomerPhone { get; set; }
        public string CustomerName { get; set; }
        public bool IsFound { get; set; }
        public List<PurchaseHistoryItemViewModel> Invoices { get; set; } = new List<PurchaseHistoryItemViewModel>();
    }
}
