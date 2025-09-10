using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;
using ClinicaDental.Models;

namespace ClinicaDental.Controllers
{
    public class CubiculosController : Controller
    {
        private readonly AppDbContext _context;

        public CubiculosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cubiculos = _context.Cubiculos.ToList();
            return View(cubiculos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cubiculo cubiculo)
        {
            if (_context.Cubiculos.Any(c => c.Codigo == cubiculo.Codigo))
            {
                ModelState.AddModelError("Codigo", "Este código ya está asignado a otro cubículo.");
            }

            if (ModelState.IsValid)
            {
                _context.Cubiculos.Add(cubiculo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles();
            return View(cubiculo);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cubiculo = _context.Cubiculos.Find(id);
            if (cubiculo == null) return NotFound();

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles(cubiculo.Codigo);
            return View(cubiculo);
        }

        [HttpPost]
        public IActionResult Edit(Cubiculo cubiculo)
        {
            if (_context.Cubiculos.Any(c => c.Codigo == cubiculo.Codigo && c.Id != cubiculo.Id))
            {
                ModelState.AddModelError("Codigo", "Este código ya está asignado a otro cubículo.");
            }

            if (ModelState.IsValid)
            {
                _context.Cubiculos.Update(cubiculo);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CodigosDisponibles = ObtenerCodigosDisponibles(cubiculo.Codigo);
            return View(cubiculo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var cubiculo = _context.Cubiculos.Find(id);
            if (cubiculo == null) return NotFound();
            return View(cubiculo);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var cubiculo = _context.Cubiculos.Find(id);
            if (cubiculo != null)
            {
                _context.Cubiculos.Remove(cubiculo);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        
        private List<string> ObtenerCodigosDisponibles(string codigoActual = null)
        {
            var todos = Enumerable.Range(1, 10)
                                  .Select(n => n.ToString("D2"))
                                  .ToList();

            var ocupados = _context.Cubiculos
                                   .Where(c => c.Codigo != codigoActual)
                                   .Select(c => c.Codigo)
                                   .ToList();

            return todos.Except(ocupados).ToList();
        }
    }
}
