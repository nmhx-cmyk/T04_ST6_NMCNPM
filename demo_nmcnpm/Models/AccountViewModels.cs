using System.ComponentModel.DataAnnotations;

namespace demo_nmcnpm.Models
{
    public class LoginViewModel
    {
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
        [Required] public string FullName { get; set; }
        public string Phone { get; set; }
    }

    public class UserSession
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
    }
}
