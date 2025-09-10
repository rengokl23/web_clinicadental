using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicaDental.Data;
using ClinicaDental.Models;

namespace ClinicaDental.Controllers
{
    public class ConsultasController : Controller
    {
        private readonly AppDbContext _context;

        public ConsultasController(AppDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var consultas = _context.Consultas
                .Select(c => new
                {
                    c.Id,
                    c.PacienteCodigo,
                    PacienteNombre = _context.Pacientes
                        .Where(p => p.Codigo == c.PacienteCodigo)
                        .Select(p => p.Nombre)
                        .FirstOrDefault(),
                    c.DoctorCodigo,
                    DoctorNombre = _context.Doctores
                        .Where(d => d.Codigo == c.DoctorCodigo)
                        .Select(d => d.Nombre)
                        .FirstOrDefault(),
                    CubiculoNombre = _context.Cubiculos
                        .Where(cb => cb.Codigo == c.CubiculoCodigo)
                        .Select(cb => cb.Nombre)
                        .FirstOrDefault(),
                    c.Fecha,
                    c.Hora,
                    c.Motivo
                })
                .ToList();

            return View(consultas);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Pacientes = new SelectList(_context.Pacientes, "Codigo", "Nombre");
            ViewBag.Doctores = new SelectList(_context.Doctores, "Codigo", "Nombre");
            ViewBag.Cubiculos = new SelectList(_context.Cubiculos, "Codigo", "Nombre");
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Consulta consulta)
        {
            if (ModelState.IsValid)
            {
                _context.Consultas.Add(consulta);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pacientes = new SelectList(_context.Pacientes, "Codigo", "Nombre", consulta.PacienteCodigo);
            ViewBag.Doctores = new SelectList(_context.Doctores, "Codigo", "Nombre", consulta.DoctorCodigo);
            ViewBag.Cubiculos = new SelectList(_context.Cubiculos, "Codigo", "Nombre", consulta.CubiculoCodigo);
            return View(consulta);
        }

        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var consulta = _context.Consultas.Find(id);
            if (consulta == null) return NotFound();

            ViewBag.Pacientes = new SelectList(_context.Pacientes, "Codigo", "Nombre", consulta.PacienteCodigo);
            ViewBag.Doctores = new SelectList(_context.Doctores, "Codigo", "Nombre", consulta.DoctorCodigo);
            ViewBag.Cubiculos = new SelectList(_context.Cubiculos, "Codigo", "Nombre", consulta.CubiculoCodigo);
            return View(consulta);
        }

        
        [HttpPost]
        public IActionResult Edit(Consulta consulta)
        {
            if (ModelState.IsValid)
            {
                _context.Consultas.Update(consulta);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pacientes = new SelectList(_context.Pacientes, "Codigo", "Nombre", consulta.PacienteCodigo);
            ViewBag.Doctores = new SelectList(_context.Doctores, "Codigo", "Nombre", consulta.DoctorCodigo);
            ViewBag.Cubiculos = new SelectList(_context.Cubiculos, "Codigo", "Nombre", consulta.CubiculoCodigo);
            return View(consulta);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var consulta = _context.Consultas.Find(id);
            if (consulta == null) return NotFound();
            return View(consulta);
        }

        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var consulta = _context.Consultas.Find(id);
            if (consulta != null)
            {
                _context.Consultas.Remove(consulta);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
