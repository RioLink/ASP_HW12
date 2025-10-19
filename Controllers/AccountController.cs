using Microsoft.AspNetCore.Mvc;
using ASP_HW12.Models;

namespace ASP_HW12.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(UserRegistration user)
        {
            if (ModelState.IsValid)
            {
                return Content("Реєстрація пройшла успішно!");
            }
            return View(user);
        }
    }
}
