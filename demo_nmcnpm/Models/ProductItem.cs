using System;
using System.ComponentModel.DataAnnotations; // Cần dòng này để bắt lỗi dữ liệu

namespace demo_nmcnpm.Models
{
    public class ProductItem
    {
        public int ProductItemId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn linh kiện")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã Serial")]
        [StringLength(50, ErrorMessage = "Mã Serial không được vượt quá 50 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Serial chỉ được chứa chữ, số, dấu gạch ngang và gạch dưới")]
        public string SerialNumber { get; set; }

        public string Status { get; set; }
        public DateTime ImportDate { get; set; }
    }
}
