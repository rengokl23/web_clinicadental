using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Data;
using ClinicaDental.Models;

namespace ClinicaDental.Controllers
{
    public class DoctoresController : Controller
    {
        private readonly AppDbContext _context;

        public DoctoresController(AppDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var doctores = _context.Doctores.ToList();
            return View(doctores);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Doctor doctor)
        {
            if (_context.Doctores.Any(d => d.Codigo == doctor.Codigo))
            {
                ModelState.AddModelError("Codigo", "Este código ya está en uso por otro doctor.");
            }

            if (ModelState.IsValid)
            {
                _context.Doctores.Add(doctor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var doctor = _context.Doctores.Find(id);
            if (doctor == null) return NotFound();
            return View(doctor);
        }

        
        [HttpPost]
        public IActionResult Edit(Doctor doctor)
        {
            if (_context.Doctores.Any(d => d.Codigo == doctor.Codigo && d.Id != doctor.Id))
            {
                ModelState.AddModelError("Codigo", "Este código ya está en uso por otro doctor.");
            }

            if (ModelState.IsValid)
            {
                _context.Doctores.Update(doctor);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctores.Find(id);
            if (doctor == null) return NotFound();
            return View(doctor);
        }

        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = _context.Doctores.Find(id);
            if (doctor != null)
            {
                _context.Doctores.Remove(doctor);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
