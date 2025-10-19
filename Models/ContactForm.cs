using System.ComponentModel.DataAnnotations;

namespace ASP_HW12.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "Ім’я є обов’язковим")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email є обов’язковим")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Повідомлення є обов’язковим")]
        [StringLength(500, ErrorMessage = "Повідомлення не повинно перевищувати 500 символів")]
        public string Message { get; set; }
    }
}
