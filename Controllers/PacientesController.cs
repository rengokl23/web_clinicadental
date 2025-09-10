using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;
using ClinicaDental.Models;

namespace ClinicaDental.Controllers
{
    public class PacientesController : Controller
    {
        private readonly AppDbContext _context;

        public PacientesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pacientes = _context.Pacientes.ToList();
            return View(pacientes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Paciente paciente)
        {
            if (_context.Pacientes.Any(p => p.Codigo == paciente.Codigo))
            {
                ModelState.AddModelError("Codigo", "Este código ya está asignado a otro paciente.");
            }

            if (ModelState.IsValid)
            {
                _context.Pacientes.Add(paciente);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles();
            return View(paciente);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var paciente = _context.Pacientes.Find(id);
            if (paciente == null) return NotFound();

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles(paciente.Codigo);
            return View(paciente);
        }

        [HttpPost]
        public IActionResult Edit(Paciente paciente)
        {
            if (_context.Pacientes.Any(p => p.Codigo == paciente.Codigo && p.Id != paciente.Id))
            {
                ModelState.AddModelError("Codigo", "Este código ya está asignado a otro paciente.");
            }

            if (ModelState.IsValid)
            {
                _context.Pacientes.Update(paciente);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles(paciente.Codigo);
            return View(paciente);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var paciente = _context.Pacientes.Find(id);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var paciente = _context.Pacientes.Find(id);
            if (paciente != null)
            {
                _context.Pacientes.Remove(paciente);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

      
        private List<string> ObtenerCodigosDisponibles(string codigoActual = null)
        {
            var todos = Enumerable.Range(1, 20)
                                  .Select(n => n.ToString("D2"))
                                  .ToList();

            var ocupados = _context.Pacientes
                                   .Where(p => p.Codigo != codigoActual)
                                   .Select(p => p.Codigo)
                                   .ToList();

            return todos.Except(ocupados).ToList();
        }
    }
}
