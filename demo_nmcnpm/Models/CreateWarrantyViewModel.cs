using System.ComponentModel.DataAnnotations;

namespace demo_nmcnpm.Models
{
    public class CreateWarrantyViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số serial")]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Serial không đúng định dạng")]
        public string SerialNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        public string CustomerPhone { get; set; }

        [Required(ErrorMessage = "Vui lòng mô tả lỗi")]
        public string IssueDescription { get; set; }

        public int UserId { get; set; }
    }
}
