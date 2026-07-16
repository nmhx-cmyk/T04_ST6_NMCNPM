using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace demo_nmcnpm.Models
{
    public class SaleProductItemViewModel
    {
        public int ProductItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string SerialNumber { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CreateInvoiceViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại khách hàng")]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string CustomerPhone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(100)]
        [Display(Name = "Tên khách hàng")]
        public string CustomerName { get; set; }

        [StringLength(255)]
        [Display(Name = "Địa chỉ")]
        public string CustomerAddress { get; set; }

        [Range(typeof(decimal), "0", "999999999999", ErrorMessage = "Giảm giá không hợp lệ")]
        [Display(Name = "Giảm giá")]
        public decimal DiscountAmount { get; set; }

        public List<int> ProductItemIds { get; set; } = new List<int>();
        public List<SaleProductItemViewModel> AvailableItems { get; set; } = new List<SaleProductItemViewModel>();
    }

    public class InvoicePrintLineViewModel
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string SerialNumber { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class InvoicePrintViewModel
    {
        public int InvoiceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string SellerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount => TotalAmount - DiscountAmount;
        public List<InvoicePrintLineViewModel> Lines { get; set; } = new List<InvoicePrintLineViewModel>();
    }
}
