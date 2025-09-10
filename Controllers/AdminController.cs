using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;

namespace ClinicaDental.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Panel()
        {
            ViewBag.Doctores = _context.Doctores.ToList();
            ViewBag.Cubiculos = _context.Cubiculos.ToList();
            return View();
        }
    }
}
