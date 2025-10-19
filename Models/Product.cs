using System.ComponentModel.DataAnnotations;

namespace ASP_HW12.Models
{
    public class Product
    {
        [Required(ErrorMessage = "Назва продукту є обов’язковою")]
        public string Name { get; set; }

        [StringLength(100, ErrorMessage = "Опис продукту не може бути довшим за 100 символів")]
        public string Description { get; set; }

        [Range(1, 10000, ErrorMessage = "Ціна повинна бути між 1 і 10000")]
        public decimal Price { get; set; }
    }
}
