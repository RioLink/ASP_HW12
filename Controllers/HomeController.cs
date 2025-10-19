using Microsoft.AspNetCore.Mvc;

namespace ASP_HW12.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
