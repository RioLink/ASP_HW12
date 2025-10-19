using System.ComponentModel.DataAnnotations;

namespace ASP_HW12.Models
{
    public class EventRegistration
    {
        [Required(ErrorMessage = "Ім’я є обов’язковим")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Прізвище є обов’язковим")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Вік є обов’язковим")]
        [Range(18, 65, ErrorMessage = "Вік повинен бути між 18 і 65 роками")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Email є обов’язковим")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }
    }
}
