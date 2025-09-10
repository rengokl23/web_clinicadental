using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;

namespace ClinicaDental.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string nombre, string clave)
        {
            
            var admin = _context.Administradores
                .FirstOrDefault(a => a.Nombre == nombre && a.Clave == clave);

            if (admin != null)
            {
                HttpContext.Session.SetString("Admin", admin.Nombre);
                return RedirectToAction("Panel", "Admin");
            }

            ModelState.AddModelError("", "Nombre o clave incorrectos.");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Admin");
            return RedirectToAction("Index");
        }
    }
}
