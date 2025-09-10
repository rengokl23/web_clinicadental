using Microsoft.AspNetCore.Mvc;

namespace ClinicaDental.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
