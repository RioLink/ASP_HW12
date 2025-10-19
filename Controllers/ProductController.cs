using Microsoft.AspNetCore.Mvc;
using ASP_HW12.Models;

namespace ASP_HW12.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(Product product)
        {
            if (ModelState.IsValid)
            {
                return Content($"Товар '{product.Name}' успішно додано!");
            }
            return View(product);
        }
    }
}
