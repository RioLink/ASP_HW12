using Microsoft.AspNetCore.Mvc;
using ASP_HW12.Models;

namespace ASP_HW12.Controllers
{
    public class EventController : Controller
    {
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(EventRegistration registration)
        {
            if (ModelState.IsValid)
            {
                return Content($"Реєстрація учасника {registration.FirstName} успішна!");
            }
            return View(registration);
        }
    }
}
