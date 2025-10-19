using Microsoft.AspNetCore.Mvc;
using ASP_HW12.Models;

namespace ASP_HW12.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Send() => View();

        [HttpPost]
        public IActionResult Send(ContactForm feedback)
        {
            if (ModelState.IsValid)
            {
                return Content($"Ваше повідомлення надіслано: {feedback.Message}");
            }
            return View(feedback);
        }
    }
}
