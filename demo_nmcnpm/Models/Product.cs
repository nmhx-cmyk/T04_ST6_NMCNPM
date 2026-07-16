using System.ComponentModel.DataAnnotations;

namespace demo_nmcnpm.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên linh kiện")]
        [Display(Name = "Tên linh kiện")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phân loại")]
        [Display(Name = "Phân loại")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }
    }
}