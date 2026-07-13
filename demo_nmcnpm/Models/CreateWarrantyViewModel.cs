using System.ComponentModel.DataAnnotations;

namespace demo_nmcnpm.Models
{
    public class CreateWarrantyViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số serial")]
        public string SerialNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string CustomerPhone { get; set; }

        [Required(ErrorMessage = "Vui lòng mô tả lỗi")]
        public string IssueDescription { get; set; }

        public int UserId { get; set; }
    }
}
