using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicaDental.Data;

namespace ClinicaDental.Controllers
{
    public class PacienteLoginController : Controller
    {
        private readonly AppDbContext _context;

        public PacienteLoginController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
           
            ViewBag.Pacientes = new SelectList(
                _context.Pacientes
                    .OrderBy(p => p.Nombre)
                    .Select(p => new { Codigo = p.Codigo, Nombre = p.Nombre + " (" + p.Codigo + ")" }),
                "Codigo",
                "Nombre"
            );

            return View();
        }

        [HttpPost]
        public IActionResult Index(string pacienteCodigo)
        {
            if (string.IsNullOrEmpty(pacienteCodigo))
            {
                ModelState.AddModelError("", "Debe seleccionar un paciente.");
                ViewBag.Pacientes = new SelectList(
                    _context.Pacientes
                        .OrderBy(p => p.Nombre)
                        .Select(p => new { Codigo = p.Codigo, Nombre = p.Nombre + " (" + p.Codigo + ")" }),
                    "Codigo",
                    "Nombre"
                );
                return View();
            }

           
            HttpContext.Session.SetString("PacienteCodigo", pacienteCodigo);
            return RedirectToAction("Panel", "Paciente");
        }

        public IActionResult Regresar()
        {
            
            return RedirectToAction("Index", "Home");
        }
    }
}
