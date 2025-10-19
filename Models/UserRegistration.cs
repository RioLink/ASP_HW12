using System.ComponentModel.DataAnnotations;

namespace ASP_HW12.Models
{
    public class UserRegistration
    {
        [Required(ErrorMessage = "Ім’я є обов’язковим")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email є обов’язковим")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль є обов’язковим")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль має бути не менше 6 символів")]
        public string Password { get; set; }
    }
}
